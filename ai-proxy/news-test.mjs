import assert from "node:assert/strict";
import worker,{informal,newsTopic} from "./src/index.js";
for (const [q,language] of [["vc pode pesquisar as últimas notícias da NASA pfv?", "pt"],["can u search the latest NASA news pls?", "en"],["busca las últimas noticias de la NASA xfa", "es"]]) {
 const {text,lang}=informal(q,"pt");
 assert.equal(lang,language);assert.equal(newsTopic(text),"NASA");
}
let count=0;
global.fetch=async(url,init)=>{
 if(String(url).includes("generativelanguage")){
  const payload=JSON.parse(init.body);
  if(payload.tools)return new Response("",{status:429});
  const prompt=payload.contents[0].parts[0].text;
  assert(prompt.includes("Fresh item"));assert(!prompt.includes("Stale item"));count++;
  return Response.json({candidates:[{content:{parts:[{text:"Fresh item"}]}}]});
 }
 if(String(url).includes("wikipedia"))throw Error("wiki not for news");
 return new Response("<rss>"+[[0,"Fresh item"],[30,"Stale item"]].map(([days,title])=>"<item><title>"+title+"</title><pubDate>"+new Date(Date.now()-days*86400000).toUTCString()+"</pubDate><link>https://www.nasa.gov/news/</link></item>").join("")+"</rss>");
};
const data=await (await worker.fetch(new Request("https://example.org",{method:"POST",body:JSON.stringify({mode:"chat",question:"Pesquise no Google as últimas notícias sobre a NASA"})}),{GEMINI_API_KEY:"mock"})).json();
assert.equal(data.webProvider,"news");assert.equal(count,0);assert.match(data.reply,/Fresh item/);assert.doesNotMatch(data.reply,/Stale/);assert.equal(data.sources.length,1);
console.log("news OK");
