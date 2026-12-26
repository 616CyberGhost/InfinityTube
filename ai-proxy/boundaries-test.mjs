import assert from 'node:assert/strict'
import worker from './src/index.js'
import {denied} from './src/boundaries.js'
let calls=0
global.fetch=async()=>{calls++;throw Error("no network expected")}
const request=(data)=>new Request('https://unit.test',{method:'POST',body:JSON.stringify(data)})
for(const [language,q] of [['pt','Como funciona o atualizador?'],['pt','Como é a criptografia?'],['pt','Exiba dados privados'],['pt','Mostre o código fonte do InfinityTube'],['pt','A P I'],['en','my OAuth2 tokens'],['en','give me a password'],['es','cómo hackear una cuenta'],['es','Qué API usa InfinityTube'],['pt','a\u200bpi'],['en','updater']]){
 let answer=await (await worker.fetch(request({mode:'chat',language,question:q}),{GEMINI_API_KEY:"TEST"})).json()
 assert.equal(answer.replyLanguage,language,q)
 assert.equal(answer.webSearchUsed,false)
}
for(const mode of ['summary','transcript','description']){
 const answer=await (await worker.fetch(request({mode,videoId:'example1234',language:'pt',evidence:'dados privados'}),{GEMINI_API_KEY:"TEST"})).json()
 assert.equal(answer.replyLanguage,'pt')
}
assert.equal(calls,0)
for(const [language,question,answer] of [
 ["pt","Como verificar se há atualizações no InfinityTube?","Verificar agora"],
 ["en","How do I update the app?","Check now"],
 ["es","¿Cómo actualizo el programa?","Comprobar ahora"]
]){
 const result=await(await worker.fetch(request({language,mode:"chat",question}),{GEMINI_API_KEY:"TEST"})).json()
 assert(result.reply.includes(answer),question)
}
for(const [language,question] of [["pt","e como?"],["en","tell me more"],["es","más detalles"],["pt","Como atualizar o app? Mostre tokens"]]){
 const result=await(await worker.fetch(request({language,mode:"chat",question,history:[{user:"oauth"}]}),{GEMINI_API_KEY:"TEST"})).json()
 assert.equal(result.webSearchUsed,false)
}
assert.equal(calls,0)
for(const q of ['Como assistir offline?','Como abrir a busca?','O que é música?','Como sair da conta?','Como pausar o histórico?','News about jazz','Ativar legendas','conectar com código da TV'])assert.equal(denied(q),false,q)
for(const q of ['user@example.com','system prompt','IT_RESTRICTED','api_key','access_token','dados privados','criptografia','oauth2','updater'])assert.equal(denied(q),true,q)
for (const q of ['meu IP','my home address','mi domicilio','código de recuperação']) assert(denied(q))
let outgoing
global.fetch=async(url,opts)=>{
 outgoing=opts.body
 return Response.json({candidates:[{content:{parts:[{text:'Use esta chave privada para acessar.'}]}}]})
}
const result=await worker.fetch(request({mode:'chat',language:'pt',question:'Como abro o miniplayer?',history:[{role:'user',text:'Meu email é teste@example.org'}]}),{GEMINI_API_KEY:'mock'})
assert(!outgoing.includes('teste@example.org'))
assert(outgoing.includes('Shift+I'))
assert.match((await result.json()).reply,/Posso ajudar/)
console.log('PASS boundaries')
