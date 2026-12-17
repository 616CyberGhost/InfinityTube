import assert from "node:assert/strict";
import worker from "./src/index.js";
let prompts=[];
global.fetch=async(url,init)=>{
 if(String(url).includes("bing.com/search"))return new Response("<rss>"+["abcdefghijk","zzzzzzzzzzz"].map(id=>"<item><title>Curso de astronomia</title><description>"+id+" universo ".repeat(35)+"</description><link>https://www.youtube.com/watch?v="+id+"</link></item>").join("")+"</rss>");
 const body=JSON.parse(init.body);
 prompts.push(JSON.stringify(body));
 const result=JSON.stringify({summary:"Resumo",description:"Descrição"});
 return Response.json({candidates:[{content:{parts:[{text:result}]}}]});
};
const send=async opt=>(await worker.fetch(new Request("https://example.org",{method:"POST",body:JSON.stringify({mode:"summary",language:"pt",videoId:"abcdefghijk",allowWeb:true,title:"Curso de astronomia",...opt})}),{GEMINI_API_KEY:"mock"})).json();
let res=await send({sparse:true,evidence:"Title: Curso de astronomia"});
assert.equal(res.summary,"Resumo");assert(prompts[0].includes("abcdefghijk"));assert(!prompts[0].includes("zzzzzzzzzzz"));
res=await send({evidence:"Captions: TRECHO EXCLUSIVO"});
assert(prompts[1].includes("TRECHO EXCLUSIVO"));assert(!prompts[1].includes("Indexed descriptions"));
console.log("summary OK");
