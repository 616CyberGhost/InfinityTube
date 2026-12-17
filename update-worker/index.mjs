const installerRoute = /^\/api\/download\/(\d+\.\d+\.\d+)\/InfinityTube-Setup\.exe$/;

const encoder=new TextEncoder();
async function proof(env,request,version,time,signature){
  const key=await crypto.subtle.importKey("raw",encoder.encode(env.TICKET_KEY),{name:"HMAC",hash:"SHA-256"},false,["sign","verify"]);
  const data=encoder.encode(JSON.stringify([version,time,request.headers.get("CF-Connecting-IP")||""]));
  if(signature)return crypto.subtle.verify("HMAC",key,Uint8Array.from(signature.match(/../g),x=>parseInt(x,16)),data);
  const bytes=new Uint8Array(await crypto.subtle.sign("HMAC",key,data));
  return time+"."+Array.from(bytes,x=>x.toString(16).padStart(2,"0")).join("");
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
