import assert from "node:assert/strict";
import {randomBytes, createHash} from "node:crypto";
import publisher from "./publish.mjs";
import reader from "./index.mjs";

const version="3.10.39", base="https://updates.example.org";
const token=randomBytes(32).toString("hex");
const store=new Map([["latest.json","active"]]);
const env={
  STAGE_ONLY:"1", RELEASE_VERSION:version,
  PUBLISH_DIGEST:createHash("sha256").update(token).digest("hex"),
  RELEASES:{
    get:async key=>store.has(key)?{body:store.get(key)}:null,
    head:async key=>store.has(key)?{size:store.get(key).length}:null,
    put:async(key,value)=>store.set(key,value),
    createMultipartUpload:async key=>{store.set(key,"sample");return {uploadId:"fake"}}
  }
};
const post=(path,body,auth=true)=>publisher.fetch(new Request(base+path,{
  method:"POST",body,headers:auth?{Authorization:"Bearer "+token}:{}
}),env);
assert.equal((await post("/manifest?action=put","no",false)).status,404);
assert.equal((await post("/installer?action=init")).status,200);
assert.equal((await post("/manifest?action=put","candidate")).status,200);
assert.equal(await (await post("/installer?action=check")).text(),"sample");
assert.equal(await (await post("/manifest?action=check")).text(),"candidate");
assert.equal(store.get("latest.json"),"active");
assert.equal(store.has(version+"/InfinityTube-Setup.exe"),false);
for(const key of ["latest.json","InfinityTube-Setup.exe"]){
  const staged="staging/"+version+"/"+key;
  assert(store.has(staged));
  for(const path of ["/"+staged,"/api/download/"+staged]){
    for(const method of ["GET","HEAD"])
      assert.equal((await reader.fetch(new Request(base+path,{method}),env)).status,404);
  }
}
delete env.STAGE_ONLY;
assert.equal((await post("/manifest?action=put","no")).status,404);
env.STAGE_ONLY="0";
assert.equal((await post("/manifest?action=put","next")).status,200);
assert.equal(store.get("latest.json"),"next");
assert.equal(store.get("staging/"+version+"/latest.json"),"candidate");
console.log("PASS isolated staging, active manifest, read boundaries and explicit publish mode");
