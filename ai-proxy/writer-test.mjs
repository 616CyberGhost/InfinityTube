import assert from "node:assert/strict";
import w from "./src/index.js";
const invoked=[];
global.fetch=async (url,opts)=>{
 const b=JSON.parse(opts.body);
 invoked.push([String(url),b]);
 const data=b.generationConfig?.responseMimeType?JSON.stringify({summary:"Resumo",description:"Descrição"}):"Oi";
 return Response.json({candidates:[{content:{parts:[{text:data}]}}]});
};
for(const s of [{question:"Oi!"},{question:"Como usar o menu no InfinityTube?"},{question:"Quantos comentários?",publicMetrics:true,context:"Public statistics for the open video.\nComments: 5"},{mode:"summary",videoId:"abcdefghijk",evidence:"teste"},{mode:"description",videoId:"abcdefghijk",evidence:"teste"}]){
 const req=new Request("https://example.org/",{method:"POST",body:JSON.stringify({mode:"chat",language:"pt",...s})});
 const d=await(await w.fetch(req,{GEMINI_API_KEY:"mock"})).json();
 assert.equal(d.answerModel,undefined); // provider identity stays server-side
 assert(d.reply);
 if(s.mode)assert.equal(d[s.mode],d.reply);
}
assert.equal(invoked.length,5);
assert(invoked.every(([url,b])=>url.includes("gemini-3.8-flash:generateContent")&&!b.tools));
console.log("5 targets OK");
