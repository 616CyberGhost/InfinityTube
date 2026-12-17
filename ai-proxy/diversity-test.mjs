import assert from "node:assert/strict";
import worker from "./src/index.js";
let n=0,subject="",writes=0;
global.fetch=async(url,opts)=>{
 if(String(url).includes("generativelanguage")){
  const body=JSON.parse(opts.body);
  if(body.tools)throw Error("unnecessary grounding");
  writes++;
  return Response.json({candidates:[{content:{parts:[{text:"OK"}]}}]});
 }
 if(String(url).includes("wikipedia.org"))return Response.json({query:{pages:[]}});
 if(!String(url).includes("bing.com/search"))return new Response("<rss/>");
 const term=new URL(url).searchParams.get("q");
 assert.ok(term.toLowerCase().includes(subject.toLowerCase()),term);
 return new Response("<rss><item><title>Completely unrelated</title><description>Random</description><link>https://example.org/irrelevant</link></item><item><title>"+subject+"</title><description>Detailed public overview of "+subject+"</description><link>https://example.org/topic/"+n+"</link></item></rss>");
};
for(const [lang,q,term] of [
 ["pt","Pesquise sobre energia solar","energia solar"],
 ["en","Search the web for quantum computing","quantum computing"],
 ["es","Busca en internet sobre volcanes activos","volcanes activos"],
 ["pt","Procure na web sobre história da fotografia","história da fotografia"],
 ["es","Investiga la historia del tango","historia del tango"],
 ["en","Look up Python programming","Python programming"],
 ["pt","Pesquise no Bing sobre agricultura urbana","agricultura urbana"],
 ["pt","Verifique sobre futebol feminino","futebol feminino"],
 ["en","Research bridge engineering","bridge engineering"],
 ["pt","Busque na internet dicas de culinária vegetariana","culinária vegetariana"],
 ["pt","Pesquise sobre MPB","MPB"],
 ["es","Busca en Bing sobre arquitectura moderna","arquitectura moderna"]
]){
 n++;subject=term;
 const request=new Request("https://example.org",{method:"POST",body:JSON.stringify({mode:"chat",language:lang,replyLanguage:lang,question:q,history:[{user:"Pesquise sobre Marte",assistant:"...",topic:"Marte"}]})});
 const data=await (await worker.fetch(request,{GEMINI_API_KEY:"mock"})).json();
 assert.deepEqual(data.sources,["https://example.org/topic/"+n],q);
 assert.equal(writes,n,q);console.log("PASS",q);
}
