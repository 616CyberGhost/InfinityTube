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
const ticket="X-InfinityTube-Ticket";
const res=await worker.fetch(new Request(base+"/api/update",{headers:{"X-InfinityTube-Update-Format":"ticket-v1"}}),env);
const value=res.headers.get(ticket);
for(const [url,headers,status] of [[path,{},403],[path,{[ticket]:value},200],[path,{[ticket]:value,"CF-Connecting-IP":"192.0.2.3"},403],[path.replace("34","35"),{[ticket]:value},403],[path,{[ticket]:value.slice(0,-1)+"z"},403]]){
 assert.equal((await worker.fetch(new Request(url,{headers}),env)).status,status);
}
const clock=Date.now;
try{Date.now=()=>clock()+95000;assert.equal((await worker.fetch(new Request(path,{headers:{[ticket]:value}}),env)).status,403);}finally{Date.now=clock;}
assert.equal((await worker.fetch(new Request(base+"/api/update",{method:"POST"}),env)).status,405);
assert.equal((await worker.fetch(new Request(base+"/api/update"),{RELEASES:{get,head:async()=>null}})).status,503);
console.log("PASS same feed for all versions, download, read only, missing installer");
