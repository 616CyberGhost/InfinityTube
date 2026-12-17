# Canal de atualizações

O Worker de leitura atende GET e HEAD. O bucket permanece privado, mas as rotas de leitura são públicas. O aplicativo valida o manifesto com RSA e SHA-256 e compara o hash do instalador antes de executá-lo. O canal entrega o **instalador completo**.

## Configurar um canal de distribuição próprio

Estes passos são para operadores de canais. Quem usa a build do mantenedor recebe as atualizações pelo bucket oficial. A partir da 3.10.39, a compilação independente deixa o canal vazio por padrão e é atualizada recompilando os fontes. A configuração de um canal próprio é opcional.

1. Crie um bucket R2 privado. Em `wrangler.jsonc` defina nome do Worker e bucket do binding RELEASES. Publique o Worker de leitura com Wrangler autenticado. Não ative listagem pública.
2. Defina o endereço final em `Tools/update-feed-url.local.txt`, por exemplo `https://updates.example.org/api/update`. O instalador deve vir da mesma origem HTTPS, sem redirecionamento.
3. Use um par RSA próprio para a assinatura. Guarde a chave privada PEM fora da árvore e do bucket. Substitua apenas a chave pública em `PublicKeyXml` em ApplicationUpdates.cs antes da primeira distribuição. O script recusa um par diferente. Trocar a chave pública sem migração interrompe os clientes já instalados.
4. Para publicar automaticamente, dê ao publicador temporário de `wrangler.publish.jsonc` um nome exclusivo e o mesmo bucket. **Nunca reutilize o Worker de leitura**. O script remove ou desativa o Worker temporário após o envio. Defina `INFINITYTUBE_PUBLISH_URL` com a origem HTTPS dele, sem barra final. Não inclua segredos no arquivo de configuração.

## Para cada lançamento

Incremente a versão x.y.z em AssemblyInfo.cs. Compile uma saída limpa. Teste o pacote. Copie [o modelo de notas](notes/3.10.34.json) para `update-worker/notes/x.y.z.json`. Use a data ISO do lançamento e textos de 1 a 3.000 caracteres em pt, en e es. Gere o manifesto da versão na raiz do checkout, por exemplo com estes parâmetros para uma próxima versão hipotética.

~~~powershell
./update-worker/publish-r2-release.ps1 -Version 3.10.38 -Installer ./dist/InfinityTube-Setup.exe -SigningKey $env:INFINITYTUBE_SIGNING_KEY -PrepareOnly
~~~

Este comando precisa consultar o canal para conferir a versão. O arquivo `latest.json` é gerado ao lado do instalador. Se precisar alterar uma nota, gere o arquivo novamente. Editar o JSON final invalida a assinatura.

| Ordem | Objeto no R2 | Conferência |
| --- | --- | --- |
| 1 | `3.10.38/InfinityTube-Setup.exe` | Baixe pela rota /api/download/3.10.38/InfinityTube-Setup.exe e compare SHA-256 |
| 2 | `latest.json` na raiz | GET /api/update deve retornar o manifesto gerado |

Para automatizar os dois envios, substitua `-PrepareOnly` por `-WranglerScript $env:INFINITYTUBE_WRANGLER_JS`, apontando para o arquivo bin/wrangler.js do Wrangler autenticado. O publicador envia partes de 16 MiB, confere o download integral e só então muda o manifesto. Use um publicador por vez. Não reaproveite um número para outro binário. Limpe versões antigas apenas depois da validação. Ao baixar uma versão antiga já removida, confira atualizações outra vez.

## O que o usuário vê

Desde a 3.10.37, o app consulta na abertura e a cada seis horas, inclusive com as configurações antigas desativadas. A preferência salva de download automático continua valendo. Uma falha em segundo plano reduz o intervalo para 15 minutos. O aviso aparece por oito segundos, no máximo uma vez por execução. Um pacote da versão oferecida já em cache e validado pelo hash aparece como **Atualização pronta** na abertura. Se ainda for necessário obter o pacote, aparece **Atualização disponível**. O ponto vermelho continua disponível. Baixar não autoriza instalar. Ao confirmar a instalação, o app instalado é fechado, atualizado e reaberto. A cópia portátil abre o assistente interativo. Em Configurações, use **Atualizações → Verificar agora**. O download e a instalação são acionados pelo aviso ou pelo ícone no cabeçalho.

O Worker retorna 503 se faltar o instalador referenciado ou se o manifesto apontar para outra origem. A assinatura é conferida no cliente. Um canal desativado, bloqueio de rede ou uma versão antiga sem URL configurada exige intervenção local. Não há telemetria de instalações individuais.
