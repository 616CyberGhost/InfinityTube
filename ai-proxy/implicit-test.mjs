import worker,{searchPlan} from "./src/index.js";
import assert from "node:assert/strict";
const urls=[],tools=[];
const now=new Date();
const clock={local:now.toISOString().slice(0,19)+"+00:00",locale:"pt-BR"};
global.fetch=async (url,opts)=>{
 urls.push(String(url));
 if(String(url).includes("generativelanguage")){
  const b=JSON.parse(opts.body);tools.push(b.tools);
  return Response.json({candidates:[{content:{parts:[{text:"síntese"}]}}]});
 }
 if(String(url).includes("bing.com/news/")){
  const title=new URL(url).searchParams.get("q");
  return new Response("<rss>"+[0,2].map(d=>"<item><title>"+title+" evento "+(d?"antigo":"recente")+"</title><link>https://example.org/"+d+"</link><pubDate>"+new Date(+now-d*86400000).toUTCString()+"</pubDate></item>").join("")+"</rss>");
 }
 return new Response("<rss/>");
};
const send=async (question,history=[],language="pt")=>(await worker.fetch(new Request("https://example.org",{method:"POST",body:JSON.stringify({mode:"chat",question,language,replyLanguage:language,history,clock})}),{GEMINI_API_KEY:"mock"})).json();
for(const [q,l] of [["notícias de Osório RS para hoje","pt"],["latest news about Madrid today","en"],["noticias de Buenos Aires para hoy","es"]]){
 const r=await send(q,[],l);
 assert.equal(r.webProvider,"news",q);assert.match(r.reply,/recente/);assert.doesNotMatch(r.reply,/antigo/);
 assert(!r.searchTopic.endsWith(" para"));
 const turns=[{news:true,topic:r.searchTopic,user:q,assistant:r.reply}];
 const again=await send("pesquise novamente",turns,l);
 assert.equal(again.searchTopic,r.searchTopic);assert.equal(again.reply,r.reply);
}
const first="noticias de osorio rs para hoje";
assert.equal(searchPlan("pesquise no bing "+first).query,searchPlan(first).query);
await send("pesquise no Google sobre café");
assert(urls.some(u=>u.includes("bing.com/news/")));
assert(urls.some(u=>u.includes("bing.com/search")));
assert(!urls.some(u=>u.includes("google.com/")));
assert(tools.length>0&&tools.every(t=>!t));
console.log("Implicit queries, retries, calendar, no Google Search OK");