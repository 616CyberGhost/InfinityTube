import worker from "./src/index.js";
import assert from "node:assert/strict";
const previous= [{user:"Quem é Ada Lovelace?",assistant:"Uma matemática."}];
const all=[];
async function check(question,fail,history=previous){
 let qs=[];
 global.fetch=async (url,init)=>{
 if(!String(url).includes("generativelanguage")){qs.push(decodeURIComponent(String(url)));all.push(...qs);if(String(url).includes("bing.com/search"))return new Response("<rss><item><title>Ada Lovelace</title><description>Ada Lovelace foi matemática</description><link>https://example.org/ada</link></item></rss>");return Response.json({});}
 if(!init.body)return Response.json({models:[{name:"models/gemini-2.5-flash-lite",supportedGenerationMethods:["generateContent"]}]}); const body=JSON.parse(init.body);
 if(fail && body.tools)return new Response("",{status:503});
 const item={content:{parts:[{text:"Ada foi matemática.\n\nFontes:\nhttps://example.org"}]}};
 if(body.tools?.[0]?.url_context)item.urlContextMetadata={urlMetadata:[{retrievedUrl:"https://example.org",urlRetrievalStatus:"URL_RETRIEVAL_STATUS_SUCCESS"}]};
 else if(body.tools)item.groundingMetadata={groundingChunks:[{web:{uri:"https://example.org"}}]};
 return Response.json({candidates:[item]});
 };
 const res=await worker.fetch(new Request("https://example.org",{method:"POST",body:JSON.stringify({mode:"chat",language:"pt",question,history})}),{GEMINI_API_KEY:"mock"});
 const data=await res.json();
 if(!question.startsWith("Leia")){
  assert(all.some(q=>q.includes("bing.com/search")&&q.includes("Ada")&&!q.includes("google+")));
  assert(!qs.some(q=>q.includes("google.com")));
  assert(!data.googleQuery);
  assert.equal(data.sources[0],"https://example.org/ada");
 }else assert.equal(data.sources.length,1);
 assert.equal(data.reply.includes("https:"),question.includes("cite as fontes"));
 console.log(question,data.webProvider,data.reply.slice(0,40));
}
await check("Pesquise no google",true);await check("Pesquise isso no Google.",true);await check("Pesquise no Google!",true);
await check("Pesquise no google sobre Ada");
await check("Pesquise no google e cite as fontes");
await check("Leia https://example.org");


