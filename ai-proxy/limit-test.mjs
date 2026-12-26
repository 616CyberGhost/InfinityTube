import worker from "./src/index.js";
import assert from "node:assert/strict";
const calls=[];
global.fetch=async(url,init)=>{
 if(!String(url).includes("generativelanguage"))return Response.json({});
 const body=JSON.parse(init.body);
 if(body.tools)throw Error("unexpected web tool");
  calls.push(String(url).split("/models/")[1].split(":")[0]);
  if(calls.length<=2)return new Response("",{status:calls.length===1?404:429,headers:{"Retry-After":"120"}});
 return Response.json({candidates:[{content:{parts:[{text:"Resposta"}]}}]});
};
const ask=async()=>worker.fetch(new Request("https://example.org",{method:"POST",body:JSON.stringify({mode:"chat",language:"pt",question:"Pesquise no Google sobre o sol"})}),{GEMINI_API_KEY:"mock"});
const first=await (await ask()).json();assert.equal(first.partial,true);assert.equal(first.webSearchUsed,false);
const n=calls.length;
assert.equal(n,2);assert.notEqual(calls[0],calls[1]);
await ask();assert.equal(calls.length,n,"no immediate retries after 404 and 429");
console.log("writer cooldown OK");
