# Compilar o InfinityTube no Windows

Use Windows x64, PowerShell 7, .NET Framework 4.8 com WPF e compilador Framework64 e o WebView2 Runtime. Reserve alguns GB para dependências, modelos de voz e instalador. A internet é necessária para obter os arquivos externos.

~~~powershell
./compilar.ps1
./abrir.ps1
~~~

A saída inclui `dist/InfinityTube/InfinityTube.exe` e `dist/InfinityTube-Setup.exe`. Em uma segunda compilação, use uma pasta vazia, por exemplo `./compilar.ps1 -Saida ./dist/minha-copia` e `./abrir.ps1 -Pasta ./dist/minha-copia/InfinityTube`. Para validar o instalador e o código, acrescente `-Testar` ao comando de compilação. Os testes do servidor também exigem Node.js recente, com fetch e Web Crypto. A referência foi verificada com Node 26.15.0.

## Serviços que vêm configurados

- **Assistente.** A compilação usa o endereço do serviço do InfinityTube. A chave fica no Worker do operador. Disponibilidade e cotas são compartilhadas conforme as regras desse serviço.
- **Atualizador.** A compilação aceita o manifesto assinado do canal do mantenedor, servido pelo Cloudflare a partir do bucket oficial. Uma versão oficial mais nova pode substituir a compilação local se você confirmar a instalação. Para manter uma versão modificada isolada, crie um arquivo vazio `Tools/update-feed-url.local.txt` antes de compilar.
- **Instalador.** O código e a documentação ficam no GitHub público. O repositório privado arquiva os instaladores oficiais. O canal de atualização entrega seus pacotes via Cloudflare.

## Ativar login Google na sua compilação

1. No Google Cloud, crie ou selecione um projeto, habilite a YouTube Data API v3 e preencha a tela de consentimento OAuth. Para um projeto em teste, adicione sua conta como usuário de teste conforme o tipo de público.
2. Crie um cliente OAuth do tipo **App para computador** e baixe o JSON. Guarde-o fora do repositório.
3. Abra o aplicativo com o comando abaixo e use o botão de login. Faça a autorização no navegador do sistema.

~~~powershell
./abrir.ps1 -OAuth "C:/caminho/privado/client_secret.json"
~~~

O script repassa as configurações somente ao processo iniciado. Use o mesmo JSON ao abrir essa compilação novamente. Quem prefere iniciar o aplicativo com ferramentas próprias pode fornecer `INFINITYTUBE_OAUTH_CLIENT_ID` e `INFINITYTUBE_OAUTH_CLIENT_SECRET` no ambiente do processo. A disponibilidade das ações de conta depende do consentimento e dos escopos concedidos ao cliente. Projetos destinados a terceiros podem precisar da verificação do Google. [Guia de OAuth para desktop](https://developers.google.com/identity/protocols/oauth2/native-app) · [Políticas OAuth](https://developers.google.com/identity/protocols/oauth2/policies).

## Desenvolver uma integração em separado

Se precisar de um serviço de IA independente, configure seu próprio endpoint em `Tools/assistant-proxy-url.local.txt` e siga o [guia do servidor](../ai-proxy/README.md). As opções locais têm precedência sobre os endereços padrão. O [guia de publicação](../update-worker/README.md) descreve o canal assinado mantido pelo projeto. Guarde chaves privadas, dados de conta e arquivos de sessão fora do Git.

Em caso de divergência no hash de alguma dependência, confira sua procedência antes de atualizar o script. Leia os [avisos de componentes](../THIRD-PARTY.md) e a [revisão de políticas](POLICIES.md) antes de redistribuir o pacote gerado.
