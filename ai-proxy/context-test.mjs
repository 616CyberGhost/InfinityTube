import assert from "node:assert/strict";
import worker,{focusFor} from "./src/index.js";
const question="ok qual o apresentador? pesquise";
const history=[{user:"Sobre o que fala o Canal Nostalgia?",assistant:"O canal Nostalgia é conhecido por vídeos de ciência."}];
const input={mode:"chat",language:"pt",question,history};
const currentVideo={id:"12345678901",title:"Astronomia",channel:"Canal Nostalgia",summary:"Resumo específico",captions:"Legenda específica"};
assert.equal(focusFor(input,question,"").channel,"Canal Nostalgia");
assert.equal(focusFor({...input,history:[],currentVideo},question,"").channel,"Canal Nostalgia");
assert.equal(focusFor({...input,history:[{...history[0],videoId:"ABCDEFGHIJK"}],currentVideo:{...currentVideo,channel:"Canal Novo"}},question,"").channel,"Canal Novo");
assert.equal(focusFor({...input,currentVideo},"qual o apresentador do canal Outro?","").channel,"Canal Outro");
assert.equal(focusFor({},"qual o apresentador?","Current video title: Astronomia. Channel: Canal Nostalgia.").channel,"Canal Nostalgia");
let valid=true,parts="";
global.fetch=async(url,options)=>{
 if(String(url).includes("wikipedia")){
   const q=new URL(url).searchParams.get("gsrsearch");
   assert.equal(q,'"Canal Nostalgia"');
   const pages=[{pageid:1,index:0,title:"Eleição",extract:"Tornado e funk carioca"}];
   if(valid)pages.push({pageid:2,index:1,title:"Felipe Castanhari",extract:"Felipe Mendes Castanhari é conhecido por apresentar o Canal Nostalgia, no YouTube."});
   return Response.json({query:{pages}});
 }
 if(String(url).includes("generativelanguage")){parts+=options.body;return new Response("",{status:503});}
 return new Response("<item><title>Funk carioca</title><link>https://example.org/</link></item>");
};
const send=async opt=>(await worker.fetch(new Request("https://example.org",{method:"POST",body:JSON.stringify(opt)}),{GEMINI_API_KEY:"mock"})).json();
let result=await send({...input,currentVideo});
assert.equal(result.reply,"Felipe Castanhari apresenta o Canal Nostalgia.");
assert.equal(result.sources.length,1);
await send({...input,currentVideo,question:"Qual o apresentador nesse episódio? pesquise no google"});
assert(parts.includes("Resumo específico") && parts.includes("Legenda específica"));
valid=false;parts="";
result=await send(input);assert(result.partial);assert(!/Tornado|Funk|Trechos/.test(result.reply+parts));
console.log("context OK");
