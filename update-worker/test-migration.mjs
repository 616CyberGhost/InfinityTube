import assert from "node:assert/strict";
import worker from "./index.mjs";
const base="https://updates.example.org", name="3.10.34/InfinityTube-Setup.exe";
const Payload=JSON.stringify({Version:"3.10.34",DownloadUrl:base+"/api/download/"+name});
const get=async key=>key==="latest.json"?new Response(JSON.stringify({Payload})):key===name?{body:"test",size:4}:null;
const env={RELEASES:{get,head:async k=>k===name?{size:4}:null}};
for(const v of ["3.10.30","3.10.31","3.10.32","3.10.33","3.10.34"]){
 const res=await worker.fetch(new Request(base+"/api/update",{headers:{"User-Agent":"InfinityTube/"+v}}),env);
 assert.equal(res.status,200);assert.equal((await res.json()).Payload,Payload);
 assert.equal(res.headers.get("cache-control"),"no-store");
}
assert.equal((await worker.fetch(new Request(base+"/api/download/"+name),env)).status,200);
assert.equal((await worker.fetch(new Request(base+"/api/update",{method:"POST"}),env)).status,405);
assert.equal((await worker.fetch(new Request(base+"/api/update"),{RELEASES:{get,head:async()=>null}})).status,503);
console.log("PASS same feed for all versions, download, read only, missing installer");
