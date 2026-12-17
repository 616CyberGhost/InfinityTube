import assert from 'node:assert/strict';
import worker,{searchPlan} from './src/index.js';
const history=[];
for(const [user,query] of [
 ['encontre noticias recentes sobre a PGE-RS para osorio rs','PGE-RS para osorio rs'],
 ['alguma noticia recente do mundo','mundo'],
 ['pesquise no bing','mundo'],
 ['pesquise noticias recentes no bing','mundo'],
 ['não sobre o bing, mas notícias sobre osorio rs no bing','osorio rs'],
 ['e a tecnologia?','tecnologia']
]){
 const p=searchPlan(user,history);
 assert.equal(p.query,query);assert.ok(p.news);
 if(user.includes('bing'))assert.equal(p.engine,'bing');
 history.push({user});
}
assert.equal(searchPlan('notícias sobre o Bing').query,'Bing');
assert.equal(searchPlan('search on Bing',[{user:'latest NASA news'}]).query,'NASA');
assert.equal(searchPlan('busca en Bing',[{user:'noticias sobre Perú'}]).query,'Perú');
const seen=[];
global.fetch=async url=>{
 seen.push(String(url));
 if(String(url).includes('generativelanguage'))return new Response('',{status:429});
 const xml=['Pedro Osório recebe verba','Osório realiza feira','Osório realiza feira nesta tarde'].map((x,i)=>'<item><title>'+x+'</title><pubDate>'+new Date().toUTCString()+'</pubDate><link>https://example.org/'+i+'</link></item>').join('');
 return new Response('<rss>'+xml+'</rss>');
};
const payload={mode:'chat',language:'pt',question:history[4].user,history:history.slice(0,4)};
const answer=await (await worker.fetch(new Request('https://example.org',{method:'POST',body:JSON.stringify(payload)}),{GEMINI_API_KEY:'mock'})).json();
assert.ok(seen.some(x=>x.includes('bing.com/news/search')));
assert.ok(answer.reply.includes('realiza feira'));assert.ok(!answer.reply.includes('Pedro'));
assert.equal(answer.sources.length,1);
console.log('intent + offline writer fallback OK');
