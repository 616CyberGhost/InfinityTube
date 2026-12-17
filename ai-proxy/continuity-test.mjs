import assert from "node:assert/strict";
import worker,{searchPlan} from "./src/index.js";
const send=async(question,extra={})=>{
 const response=await worker.fetch(new Request("https://example.org",{method:"POST",body:JSON.stringify({mode:"chat",question,language:"pt",replyLanguage:"pt",...extra})}),{GEMINI_API_KEY:"mock"});
 return {status:response.status,...await response.json()};
};
const calls=[],urls=[];
let failure=0;
global.fetch=async(url,opts)=>{
 if(!String(url).includes("generativelanguage")){
   urls.push(String(url));
   if(String(url).includes("wikipedia"))return Response.json({query:{pages:[]}});
   if(String(url).includes("bing.com/search")&&decodeURIComponent(String(url)).includes("Mercúrio"))return new Response("<rss><item><title>Temperatura de Mercúrio</title><description>Mercúrio tem grande variação de temperatura.</description><link>https://example.org/relevant</link></item></rss>");
   if(String(url).includes("bing.com/search")&&String(url).includes("Lovelace"))return new Response("<rss><item><title>Ada Lovelace</title><description>Ada Lovelace wrote an algorithm for a machine.</description><link>https://example.org/ada</link></item></rss>");
   return new Response("<rss/>");
 }
 const body=JSON.parse(opts.body);
 if(body.generationConfig?.responseSchema){
   const intent=JSON.parse(body.contents[0].parts[0].text);
   assert.match(intent.message,/temperatura/);
   return Response.json({candidates:[{content:{parts:[{text:'{"action":"search","text":"Mercúrio temperatura","subject":"Mercúrio"}'}]}}]});
 }
 calls.push({url:String(url),text:body.contents[0].parts[0].text,ground:!!body.tools});
 if(failure===-1){failure=0;throw Error("connection lost");}
 if(failure)return new Response("",{status:failure,headers:{"Retry-After":"120"}});
 const item={content:{parts:[{text:"OK"}]}};
 if(body.tools)item.groundingMetadata={groundingChunks:[{web:{uri:"https://example.org/relevant"}}]};
 return Response.json({candidates:[item]});
};
let history=[{user:"Quanto é 17 vezes 23?",assistant:""}];
assert.equal((await send(history[0].user)).reply,"391");
assert.equal((await send("E o dobro disso?",{history})).reply,"782");
assert.equal((await send("And double that?",{history:[{user:"What is 7 times 13?"}],replyLanguage:"en"})).reply,"182");
assert.equal((await send("¿Y el doble?",{history:[{user:"¿Cuánto es 13 por 8?"}],replyLanguage:"es"})).reply,"208");
assert.equal(calls.length+urls.length,0);
for(const [q,language] of [["Como pesquisar playlists?","pt"],["How do I search playlists?","en"],["¿Cómo buscar playlists?","es"]]){
 const r=await send(q,{replyLanguage:language});
 assert(!r.webSearchUsed&&r.sources.length===0&&calls.at(-1).ground===false);
}
assert.equal(urls.length,0);
history=[{user:"Pesquise no Google sobre Mercúrio",assistant:"",topic:"Mercúrio"}];
const response=await send("E qual é a temperatura dele?",{history,currentVideo:{id:"12345678901",channel:"Música XYZ"}});
assert.equal(response.searchTopic,"Mercúrio");
assert.match(calls.at(-1).text,/Mercúrio.*temperatura/);
assert.match(calls.at(-1).text,/\[no answer yet\]/);
assert(!urls.some(x=>x.includes("XYZ")));
assert.equal(calls.length,4,"no rewrite after grounded search");
assert.equal(response.sources[0],"https://example.org/relevant");
const next=await send("Agora pesquise sobre Ada Lovelace",{history});
assert.equal(next.searchTopic,"Ada Lovelace");
assert.equal(next.webProvider,"web");
assert.equal(calls.length,5);
assert.equal(calls.at(-1).ground,false);
const before=urls.length;
await send("Pesquise sobre Ada Lovelace",{history:[{user:"Qual a minha cor?",assistant:"verde"}]});
assert.equal(urls.length,before,"reuse evidence only");
assert.match(calls.at(-1).text,/verde/);
const other=await send("Minha pergunta",{history:[{user:"old-video",assistant:"private",videoId:"aaaaaaaaaaa"}],currentVideo:{id:"bbbbbbbbbbb"}});
assert(!calls.at(-1).text.includes("old-video"));
failure=-1;
const count=calls.length;
assert.equal((await send("Bom dia!")).reply,"OK");
assert.equal(calls.length,count+2);
assert(calls.at(-1).url.includes("generateContent"));
failure=429;
const n=calls.length;
assert.equal((await send("Olá!")).status,429);
assert.equal(calls.length,n+1);
await send("Olá!");
assert.notEqual(calls[n].url,calls[n+1].url);
await send("Olá!");
assert.equal(calls.length,n+2,"do not retry cooled writers");
assert.equal(searchPlan("pesquise no bing",[{user:"últimas notícias de Osório",topic:"Osório"}]).query,"Osório");
assert.equal(searchPlan("quem é o autor de Hamlet?",history).query,"o autor de Hamlet?");
const fromExcerpt=await send("Pesquise sobre Ada Lovelace");
assert.equal(fromExcerpt.answerModel,"excerpt");
assert.match(fromExcerpt.reply,/wrote an algorithm/);
assert.equal(fromExcerpt.sources.length,1);
assert.equal(calls.length,n+2,"excerpt needs no model");
assert.equal(searchPlan("E em Osório RS?",[{user:"pesquise no Bing",topic:"mundo",news:true}]).query,"Osório RS");
global.fetch=async url=>{
 if(String(url).includes("wikipedia"))return Response.json({query:{pages:[
  {title:"Explorers",pageid:1,extract:"The oldest person to walk on the Moon was Alan Shepard. Neil Armstrong was the first person to walk on the Moon."}
 ]}});
 if(String(url).includes("generativelanguage"))throw Error("writers on cooldown");
 return new Response("<rss/>");
};
const first=await send("Search the web for first person to walk on the Moon",{replyLanguage:"en"});
assert.match(first.reply,/Neil Armstrong/);
assert(!first.reply.includes("Shepard"));
global.fetch=async url=>String(url).includes("wikipedia")?Response.json({query:{pages:[
 {title:"Fundación Amigos del Museo del Prado",extract:"La Fundación Amigos del Museo del Prado es una asociación de Madrid.",pageid:19,index:1},
 {title:"Museo del Prado",extract:"El Museo del Prado es un museo de arte en Madrid.\u200b "+"x".repeat(400),pageid:18,index:2}
]}}):new Response("<rss/>");
const museum=await send("Busca en internet sobre el Museo del Prado",{language:"es",replyLanguage:"es"});
assert.match(museum.reply,/arte en Madrid/);
assert.doesNotMatch(museum.reply,/Fundación/);
const attila=[{user:"Quem foi Átila, o Huno?"}];
for(const prompt of ["pesquise na net","na net","pesquise na rede","ok, pesquisa na web, pfv","search on the web","busca en la web"]){
 const plan=searchPlan(prompt,attila);
 assert.equal(plan.query,"Átila, o Huno",prompt);
 assert.equal(plan.research,true,prompt);
}
assert.equal(searchPlan("morte?",[...attila,{user:"pesquise na net",topic:"net"}]).query,"Átila, o Huno morte?");
assert.equal(searchPlan("data de morte?",[...attila,{user:"ok"}]).query,"Átila, o Huno data de morte?");
assert.equal(searchPlan("pesquise sobre .NET Framework",attila).query,".NET Framework");
assert.equal(searchPlan("pesquise na net",[]).needsSubject,true);
assert.equal(searchPlan("origem?",[]).query,"origem?");
const requests=[];
global.fetch=async url=>{
 requests.push(decodeURIComponent(String(url)));
 if(String(url).includes("wikipedia"))return Response.json({query:{pages:[
  {title:"Átila, o Huno (telessérie)",index:1,pageid:2,extract:"Átila, o Huno é uma série de televisão sobre os hunos."},
  {title:"Átila",index:2,pageid:1,extract:"Átila, o Huno, foi governante dos hunos. O rei dos hunos, Átila, morreu em 453."}
 ]}});
 return new Response("<rss/>");
};
const attilaResult=await send("pesquise na net",{history:attila});
assert.equal(attilaResult.searchTopic,"Átila, o Huno");
assert.match(attilaResult.reply,/Átila.*hunos/);
assert.doesNotMatch(attilaResult.reply,/telessérie/);
const death=await send("morte?",{history:attila});
assert.match(death.reply,/morreu em 453/);
const _mock=global.fetch;
global.fetch=async url=>String(url).includes("wikipedia")?Response.json({query:{pages:[
 {title:"Átila",pageid:1,extract:"Átila (Panônia, c. 400 – março de 453) frequentemente referido como Átila, o Huno, foi rei dos hunos."}
]}}):_mock(url);
assert.match((await send("data de morte?",{history:attila})).reply,/março de 453/);
global.fetch=_mock;
assert(requests.some(url=>url.includes("Átila")));
const countBeforeClarification=requests.length;
const noSubject=await send("na net",{history:[]});
assert.match(noSubject.reply,/qual assunto/i);
assert.equal(requests.length,countBeforeClarification);
const priorFetch=global.fetch;
const interpreted=[];
global.fetch=async (url,options)=>{
 const request=options?.body?JSON.parse(options.body):null;
 if(!request?.generationConfig?.responseSchema)return priorFetch(url,options);
 const input=JSON.parse(request.contents[0].parts[0].text);
 interpreted.push(input);
 const lang=input.language;
 const value=input.message==="Reinado?"
  ?{action:"search",text:"Átila, o Huno reinado"}
  :input.message==="E qual foi a preferência que eu mencionei no começo?"?{action:"answer",text:"Você pediu a opção violeta."}
  :input.message==="E o outro?"?{action:"answer",text:"O segundo nome citado foi Bleda."}
  :input.message==="Fotossíntese"?{action:"search",text:"Fotossíntese"}
  :{action:"clarify",text:lang==="English"?"What would you like to know about spring?":lang==="Spanish"?"¿Qué quieres saber sobre banco?":"O que você quer saber sobre rede?"};
 return Response.json({candidates:[{content:{parts:[{text:JSON.stringify(value)}]}}]});
};
for(const [word,language,wanted] of [["rede","pt",/quer saber/],["spring","en",/like to know/],["banco","es",/quieres saber/]]){
 const response=await send(word,{history:attila,replyLanguage:language});
 assert.match(response.reply,wanted);
 assert.equal(response.webSearchUsed,false);
 assert.match(response.reply,new RegExp(word));
}
assert.equal(requests.length,countBeforeClarification,"clarification does not search the web");
assert.equal(interpreted.length,3);
assert.equal(interpreted[0].turns[0].user,attila[0].user);
assert.equal((await send("Reinado?",{history:attila})).searchTopic,"Átila, o Huno reinado");
assert.equal(interpreted.length,4);
assert.equal((await send("Fotossíntese",{history:attila})).searchTopic,"Fotossíntese");
assert.equal(interpreted.length,5);
assert.equal(searchPlan("pesquise na net",[...attila,{user:"banco",assistant:"O que você quer saber sobre banco?"}]).query,"Átila, o Huno");
assert.equal(searchPlan("pesquise sobre .NET Framework",attila).query,".NET Framework");
const longConversation=[{user:"O assunto inicial foi a sucessão de Átila.",assistant:"O segundo nome citado foi Bleda."},
 ...Array.from({length:16},(_,i)=>({user:"Pergunta intermediária "+i,assistant:"Resposta intermediária "+i}))];
const direct=await send("E o outro?",{history:longConversation});
assert.equal(direct.reply,"O segundo nome citado foi Bleda.");
assert.equal(interpreted.at(-1).turns.length,17,"provide eligible conversation history to Gemini");
assert.match(interpreted.at(-1).turns[0].user,/sucessão de Átila/);
const earlierPreference=[{user:"No início, escolhi a opção violeta.",assistant:"A preferência é violeta."},
 ...Array.from({length:42},(_,i)=>({user:"Pausa "+i,assistant:"Certo."}))];
const remembered=await send("E qual foi a preferência que eu mencionei no começo?",{history:earlierPreference});
assert.equal(remembered.reply,"Você pediu a opção violeta.");
assert.equal(remembered.webSearchUsed,false);
assert.equal(interpreted.at(-1).turns.length,43);
console.log("continuity, quota, follow-up, app help, privacy, recovery OK");
