import assert from "node:assert/strict";
import worker from "./src/index.js";
global.fetch=async(url,init)=>{
 if(String(url).includes("generativelanguage")){
 const body=JSON.parse(init.body);
 if(body.tools)return new Response("",{status:429});
 assert(body.contents[0].parts[0].text.includes("Orbit details"));
 return Response.json({candidates:[{content:{parts:[{text:"Orbit details"}]}}]});
 }
 if(String(url).includes("bing.com/search"))return new Response("<rss><item><title>Apollo 11</title><description>Orbit details</description><link>https://example.org/space</link></item></rss>");
 return Response.json({});
};
const data=await (await worker.fetch(new Request("https://example.org",{method:"POST",body:JSON.stringify({mode:"chat",question:"vc pode pesquisar no google Apollo 11 pfv?"})}),{GEMINI_API_KEY:"mock"})).json();
assert.equal(data.webProvider,"web");assert.equal(data.reply,"Orbit details");assert.equal(data.sources[0],"https://example.org/space");
console.log("web OK");
