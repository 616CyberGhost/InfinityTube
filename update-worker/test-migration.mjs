import assert from "node:assert/strict";
import worker from "./index.mjs";
const base="https://updates.example.org", name="3.10.34/InfinityTube-Setup.exe";
const Payload=JSON.stringify({Version:"3.10.34",DownloadUrl:base+"/api/download/"+name});
const get=async key=>key==="latest.json"?new Response(JSON.stringify({Payload})):key===name?{body:"test",size:4}:null;
const env={TICKET_KEY:crypto.randomUUID(),RELEASES:{get,head:async k=>k===name?{size:4}:null}};
for(const v of ["3.10.30","3.10.31","3.10.32","3.10.33","3.10.34"]){
 const res=await worker.fetch(new Request(base+"/api/update",{headers:{"User-Agent":"InfinityTube/"+v}}),env);
 assert.equal(res.status,200);assert.equal((await res.json()).Payload,Payload);
 assert.equal(res.headers.get("cache-control"),"no-store");
}
const path=base+"/api/download/"+name;
const pair=await crypto.subtle.generateKey({name:"RSASSA-PKCS1-v1_5",modulusLength:2048,publicExponent:new Uint8Array([1,0,1]),hash:"SHA-256"},true,["sign","verify"]);
const pub=await crypto.subtle.exportKey("jwk",pair.publicKey);
const id=Buffer.from(await crypto.subtle.digest("SHA-256",Buffer.from(pub.n))).toString("hex");
const build="a".repeat(64);
env.CHANNEL_PUBLIC=pub.n;
const grant=build+":"+Buffer.from(await crypto.subtle.sign("RSASSA-PKCS1-v1_5",pair.privateKey,Buffer.from("InfinityTube:v4:"+build))).toString("base64");
let record=null,etag=1;
env.RELEASES.get=async k=>k==="access/"+id&&record?{json:async()=>record,etag}:get(k);
env.RELEASES.put=async(k,v,options)=>{
 assert.equal(k,"access/"+id);
 if(record?options.onlyIf.etagMatches!==etag:options.onlyIf.etagDoesNotMatch!=="*")return null;
 record=JSON.parse(v);return {etag:++etag};
};
async function signed(url,ticket){
 const time=Math.floor(Date.now()/1000),nonce=crypto.randomUUID().replaceAll("-","");
 const proof=await crypto.subtle.sign("RSASSA-PKCS1-v1_5",pair.privateKey,Buffer.from([base,"GET",new URL(url).pathname,id,time,nonce,grant].join("|")));
 return new Request(url,{headers:{"X-Channel":grant,"X-Device":id,"X-Key":pub.n,"X-Time":String(time),"X-Nonce":nonce,"X-Proof":Buffer.from(proof).toString("base64"),"X-InfinityTube-Update-Format":"ticket-v1","X-InfinityTube-Ticket":ticket||""}});
}
const feed=base+"/api/update";
const status=async req=>(await worker.fetch(req,env)).status;
assert.equal(await status(new Request(feed,{headers:{"X-InfinityTube-Update-Format":"ticket-v1"}})),403);
const req=await signed(feed);
const res=await worker.fetch(req,env);
assert.equal(res.status,200);
assert.equal(await status(req),403);
const pass=res.headers.get("X-InfinityTube-Ticket");
assert.equal(await status(new Request(path)),403);
assert.equal(await status(await signed(path,pass)),200);
assert.equal(await status(await signed(path.replace("34","35"),pass)),403);
const wrong=await signed(path,pass);wrong.headers.set("X-Key","b".repeat(342));
assert.equal(await status(wrong),403);
const clock=Date.now;
try{Date.now=()=>clock()+95000;assert.equal(await status(await signed(path,pass)),403);}finally{Date.now=clock;}
record={revoked:true};
assert.equal(await status(await signed(path,pass)),403);
assert.equal(await status(new Request(feed,{method:"POST"})),405);
assert.equal((await worker.fetch(new Request(feed),{RELEASES:{get,head:async()=>null}})).status,503);
console.log("PASS signed downloads, replay, binding, expiration, revocation, read boundaries");
