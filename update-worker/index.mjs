const installerRoute = /^\/api\/download\/(\d+\.\d+\.\d+)\/InfinityTube-Setup\.exe$/;

const encoder=new TextEncoder();
async function proof(env,request,version,time,signature){
  const key=await crypto.subtle.importKey("raw",encoder.encode(env.TICKET_KEY),{name:"HMAC",hash:"SHA-256"},false,["sign","verify"]);
  const data=encoder.encode(JSON.stringify([request.headers.get("X-Device"),version,time,request.headers.get("CF-Connecting-IP")||""]));
  if(signature)return crypto.subtle.verify("HMAC",key,Uint8Array.from(signature.match(/../g),x=>parseInt(x,16)),data);
  const bytes=new Uint8Array(await crypto.subtle.sign("HMAC",key,data));
  return time+"."+Array.from(bytes,x=>x.toString(16).padStart(2,"0")).join("");
}
const denied=()=>new Response(null,{status:403,headers:{"Cache-Control":"no-store"}});
const hex=bytes=>Array.from(new Uint8Array(bytes),b=>b.toString(16).padStart(2,"0")).join("");
const digest=async value=>hex(await crypto.subtle.digest("SHA-256",encoder.encode(value)));

async function device(request,env,path,now){
  const id=request.headers.get("X-Device")||"";
  const stamp=request.headers.get("X-Time")||"";
  const nonce=request.headers.get("X-Nonce")||"";
  const signature=request.headers.get("X-Proof")||"";
  if(!/^[a-f0-9]{64}$/.test(id)||!/^\d{10}$/.test(stamp)||Math.abs(now-Number(stamp))>90||
     !/^[a-f0-9]{32}$/.test(nonce)||!/^[a-zA-Z0-9+/]{342}==$/.test(signature))return false;
  const grant=request.headers.get("X-Channel")||"";
  if(!/^[0-9a-f]{64}:[a-zA-Z0-9+/=]{300,800}$/.test(grant))return false;
  const [build,cert]=grant.split(":");
  const issuer=await crypto.subtle.importKey("jwk",{kty:"RSA",e:"AQAB",n:env.CHANNEL_PUBLIC},{name:"RSASSA-PKCS1-v1_5",hash:"SHA-256"},false,["verify"]);
  if(!await crypto.subtle.verify("RSASSA-PKCS1-v1_5",issuer,Uint8Array.from(atob(cert),c=>c.charCodeAt(0)),encoder.encode("InfinityTube:v4:"+build)))return false;
  const access="access/"+id;
  const modulus=request.headers.get("X-Key")||"";
  if(!/^[a-zA-Z0-9_-]{342}$/.test(modulus))return false;
  const binding=await digest(modulus);
  if(binding!==id)return false;
  const key=await crypto.subtle.importKey("jwk",{kty:"RSA",e:"AQAB",n:modulus},{name:"RSASSA-PKCS1-v1_5",hash:"SHA-256"},false,["verify"]);
  const signed=[new URL(request.url).origin,request.method,path,id,stamp,nonce,grant].join("|");
  if(!await crypto.subtle.verify("RSASSA-PKCS1-v1_5",key,Uint8Array.from(atob(signature),c=>c.charCodeAt(0)),encoder.encode(signed)))return false;
  // Serialize accepted requests for this device and remember nonces until expiry.
  const item=await env.RELEASES.get(access);
  const registration=item?await item.json():{};
  if(registration.revoked)return false;
  const recent=(registration.recent||[]).filter(entry=>entry.until>=now);
  if(recent.some(entry=>entry.nonce===nonce)||recent.length>=60)return false;
  recent.push({nonce,until:Number(stamp)+90});
  return !!await env.RELEASES.put(access,JSON.stringify({binding,recent}),{onlyIf:item?{etagMatches:item.etag}:{etagDoesNotMatch:"*"}});
}

export default {
  async fetch(request, env) {
    if (request.method !== "GET" && request.method !== "HEAD") {
      return new Response(null, {status: 405, headers: {Allow: "GET, HEAD"}});
    }
    const path = new URL(request.url).pathname;
    const isFeed = path === "/api/update";
    const installer = installerRoute.exec(path);
    if (!isFeed && !installer) return new Response(null, {status: 404});
    const now=Math.floor(Date.now()/1000);
    if(installer||request.headers.get("X-InfinityTube-Update-Format")==="ticket-v1"){
      try{if(!await device(request,env,path,now))return denied();}catch{return denied();}
    }
    if(installer){
      const token=/^([0-9]{10})[.]([a-f0-9]{64})$/.exec(request.headers.get("X-InfinityTube-Ticket")||"");
      if(!env.TICKET_KEY||!token||Number(token[1])>now+5||now-Number(token[1])>90||
         !await proof(env,request,installer[1],Number(token[1]),token[2]))
        return new Response(null,{status:403,headers:{"Cache-Control":"no-store"}});
    }
    const key = isFeed ? "latest.json" : installer[1] + "/InfinityTube-Setup.exe";
    const object = request.method === "HEAD" ? await env.RELEASES.head(key) : await env.RELEASES.get(key);
    if (!object) return new Response(null, {status: 404,headers:{"Cache-Control":"no-store"}});
    if(isFeed && request.method==="GET"){
      const json=await object.text();
      try {
        const {Version,DownloadUrl}=JSON.parse(JSON.parse(json).Payload);
        if(!/^\d+\.\d+\.\d+$/.test(Version) || DownloadUrl!==new URL(request.url).origin+"/api/download/"+Version+"/InfinityTube-Setup.exe")throw Error();
        const binary=await env.RELEASES.head(Version+"/InfinityTube-Setup.exe");
        if(!binary || binary.size<1 || binary.size>1500000000)throw Error();
        const access={};
        if(request.headers.get("X-InfinityTube-Update-Format")==="ticket-v1" && env.TICKET_KEY)
          access["X-InfinityTube-Ticket"]=await proof(env,request,Version,now);
        return new Response(json,{headers:{...access,"Content-Type":"application/json; charset=utf-8","Cache-Control":"no-store","X-Content-Type-Options":"nosniff"}});
      }catch{return new Response(null,{status:503,headers:{"Cache-Control":"no-store","Retry-After":"900"}});}
    }
    const headers = new Headers({
      "Content-Type": isFeed ? "application/json; charset=utf-8" : "application/octet-stream",
      "Content-Length": String(object.size),
      "Cache-Control": isFeed ? "no-store" : "private, no-store",
      "X-Content-Type-Options": "nosniff"
    });

    if (installer) headers.set("Content-Disposition", 'attachment; filename="InfinityTube-Setup.exe"');
    return new Response(request.method === "HEAD" ? null : object.body, {headers});
  }
};
