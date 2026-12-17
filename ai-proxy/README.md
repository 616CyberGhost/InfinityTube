# Assistente opcional

O Worker recebe POST JSON do cliente e usa Gemini para interpretar perguntas, contexto da conversa, dados do vídeo, resumos e descrições. A função de pesquisa consulta fontes públicas conforme a tarefa. O cliente também tem ajuda local. A [política de dados](../PRIVACY.md) descreve os envios.

A compilação padrão aponta para o serviço do InfinityTube. Os passos abaixo são para uma implantação que precisa de um servidor próprio.

## Ambiente próprio

Escolha um nome em wrangler.jsonc. Na pasta ai-proxy, use o Wrangler da sua conta. Forneça o valor somente no prompt protegido da ferramenta.

~~~powershell
wrangler secret put GEMINI_API_KEY
wrangler deploy
~~~

Grave a URL HTTPS final em `Tools/assistant-proxy-url.local.txt` na raiz do projeto antes de compilar. Guarde a chave apenas no serviço. Configure autorização, orçamento, limite de custos, retenção e proteção contra abuso antes de oferecer um endpoint público. O endereço distribuído no desktop não serve de segredo. Verifique disponibilidade dos modelos e [condições da API](https://ai.google.dev/gemini-api/terms).

O serviço pode reutilizar por 24 horas o texto de vídeos públicos sem evidências adicionais. Não envie conteúdo privado ou dados de conta para esse cache. Dados de busca e geração podem ter erros, atrasos e restrições de cota. Os testes em arquivos .mjs usam respostas simuladas e não certificam disponibilidade externa.

~~~powershell
Get-ChildItem -File -Filter *.mjs | ForEach-Object {
  node $_.FullName
  if ($LASTEXITCODE) { throw $_.Name }
}
~~~
