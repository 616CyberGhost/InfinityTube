import assert from "node:assert/strict";
import worker from "./src/index.js";

let classifications = 0;
let writes = 0;
global.fetch = async (url, options) => {
  assert.match(String(url), /^https:\/\/generativelanguage\.googleapis\.com\//);
  const body = JSON.parse(options.body);
  if (body.generationConfig.responseSchema) {
    classifications++;
    return new Response("", {status: 503});
  }
  writes++;
  assert.equal(body.tools, undefined);
  assert.match(body.systemInstruction.parts[0].text, /using the supplied conversation/);
  assert.match(body.contents[0].parts[0].text, /caderno.{0,30}turquesa/i);
  return Response.json({candidates:[{content:{parts:[{text:"Seu caderno era turquesa."}]}}]});
};

const response = await worker.fetch(new Request("https://example.org", {
  method: "POST",
  body: JSON.stringify({
    mode: "chat", language: "pt", replyLanguage: "pt",
    question: "Qual era a cor do caderno que mencionei no início?",
    history: [
      {user:"O caderno é turquesa.", assistant:"Certo."},
      {user:"A pasta é amarela.", assistant:"Entendido."}
    ]
  })
}), {GEMINI_API_KEY:"mock"});

assert.equal(response.status, 200);
const result = await response.json();
assert.equal(result.reply, "Seu caderno era turquesa.");
assert.equal(result.webSearchUsed, false);
assert.equal(classifications, 2);
assert.equal(writes, 1);
console.log("Context survives classification failure");
