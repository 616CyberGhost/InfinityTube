# Compilar uma versão independente

**3.10.38** · Windows x64 · Perfil independente

[Guia em PDF](compilar-independente.pdf) · [Versão do mantenedor](PROJETO.md) · [Manual](MANUAL.md)

## 01. Primeira compilação

Comece por uma cópia limpa dos [fontes do InfinityTube](https://github.com/616CyberGhost/InfinityTube). Para reproduzir uma versão, selecione a revisão correspondente. Quem recebeu o instalador do mantenedor pode ir direto ao [manual](MANUAL.md).

### Preparar o Windows
1. Use Windows x64, PowerShell 7, .NET Framework 4.8 com o compilador Framework64 e WebView2 Runtime. Reserve alguns GB e conecte o computador à internet.
2. Para os testes dos serviços, instale Node.js com fetch e Web Crypto. Na validação do projeto foi usado o Node.js 26.15.0.
3. Abra o PowerShell 7 na pasta que contém compilar.ps1. Revise os scripts e os avisos de [componentes externos](../THIRD-PARTY.md).

~~~powershell
./compilar.ps1 -Testar
./abrir.ps1
~~~

### Conferir o resultado
O script obtém e verifica dependências, compila o programa e produz o instalador. Para só compilar, omita **-Testar**. Confira o aplicativo em **dist/InfinityTube/InfinityTube.exe** e o instalador em **dist/InfinityTube-Setup.exe**. Preserve a pasta completa ao mover uma cópia portátil.

### Repetir em outra pasta
~~~powershell
./compilar.ps1 -Saida ./dist/revisao -Testar
./abrir.ps1 -Pasta ./dist/revisao/InfinityTube
~~~

> **Sem login.** A compilação básica permite experimentar as funções locais e o conteúdo público disponível. Para testar as funções de conta, configure o registro de computador a seguir.

## 02. Criar o registro de computador

Esta etapa se aplica a quem mantém uma distribuição própria com login Google. Cada usuário entra com sua conta pessoal quando abre o programa.

### Preparar o projeto
1. No [Google Cloud](https://console.cloud.google.com/), crie ou selecione o projeto dessa distribuição. Em APIs e serviços, abra Biblioteca e ative **YouTube Data API v3**.
2. Abra **Google Auth Platform**. Configure a identidade do aplicativo, endereço de suporte e contato do desenvolvedor. Para uma distribuição pública, prepare a página inicial, a política de privacidade e os domínios autorizados.
3. Em **Público**, escolha o público apropriado. Para testes externos, adicione as contas autorizadas. Nesse modo, com as permissões de vídeo, a autorização expira após sete dias.
4. Em **Acesso a dados**, confira os escopos usados em AccountService.cs. O fluxo de ações solicita **youtube.readonly**, **youtube.force-ssl**, **youtube.upload** e **youtube** com o prefixo https://www.googleapis.com/auth/. Justifique cada permissão necessária. O fluxo avançado também referencia http://gdata.youtube.com. Confira com o provedor a compatibilidade e a necessidade desse escopo legado antes de distribuir.
5. Em **Clientes**, crie um ID OAuth do tipo **App para computador**. Baixe o JSON do cliente, com a seção installed, e guarde-o fora dos fontes. Use, por exemplo, C:/privado/desktop.json.

### Antes de receber usuários externos
Confira o público e a Central de verificação. Publicar em produção amplia o público, mas permissões sensíveis podem exigir verificação adicional. Prepare uma demonstração das permissões e preencha as informações que o Console solicitar. Leia as [regras de público](https://support.google.com/cloud/answer/15549945?hl=pt-BR) e a [verificação de escopos](https://developers.google.com/identity/protocols/oauth2/production-readiness/sensitive-scope-verification).

> **Proteja o registro.** Mantenha o JSON fora do Git. Uma conta pessoal aprovada para testes não confere acesso de desenvolvedor ao projeto.

## 03. Habilitar a conta

Escolha entre fornecer o registro na execução ou integrá-lo quando montar o pacote. Feche outras instâncias antes de testar o login.

### Durante o desenvolvimento
Para uma cópia compilada sem registro integrado, execute o comando abaixo a cada abertura. O script passa as configurações ao processo iniciado. Uma autorização válida já salva pode ser reutilizada.

~~~powershell
./abrir.ps1 -OAuth "C:/privado/desktop.json"
~~~

### Para um pacote com o seu registro
~~~powershell
./compilar.ps1 -Saida ./dist/propria -OAuth "C:/privado/desktop.json" -Testar
./abrir.ps1 -Pasta ./dist/propria/InfinityTube
~~~

O instalador fica em **dist/propria/InfinityTube-Setup.exe**. Um cliente desktop distribuído pode ser inspecionado. Nunca inclua tokens pessoais, uma chave de conta de serviço ou chaves do servidor no executável.

### Validar o login
1. Escolha **Fazer login com o Google**. No navegador do sistema, confira o aplicativo e a conta de teste. Aprove só as permissões desejadas. O fluxo usa PKCE e retorno para um endereço local.
2. Confira o canal em Configurações, feche o aplicativo e abra a mesma cópia no mesmo perfil do Windows. Verifique se a conta continua conectada.
3. Se o acesso falhar, confira o tipo do cliente, o público de teste, a API habilitada, o consentimento e o retorno ao aplicativo. Consulte a [documentação de OAuth para desktop](https://developers.google.com/identity/protocols/oauth2/native-app).

> **Conta e serviço.** O registro identifica a aplicação. O consentimento identifica o que cada usuário autorizou. A renovação depende da validade dessa autorização.

## 04. Configurar serviços e distribuir

A compilação padrão consulta os endereços do InfinityTube para o assistente e o atualizador. A disponibilidade depende do operador, das cotas e da conexão. Decida quais serviços deseja usar antes da compilação.

### Isolar uma versão modificada
O canal padrão pode oferecer uma versão do mantenedor que substituirá suas alterações se você confirmar a instalação. Para desligar os dois serviços, crie arquivos vazios na raiz dos fontes com os comandos abaixo. Se algum arquivo já existir, revise-o antes de alterá-lo.

~~~powershell
New-Item -ItemType File -Path Tools/update-feed-url.local.txt
New-Item -ItemType File -Path Tools/assistant-proxy-url.local.txt
~~~

### Usar seus próprios endereços
- **Assistente.** Siga o [guia do Worker](../ai-proxy/README.md). Configure GEMINI_API_KEY apenas como segredo do servidor. Grave a URL HTTPS do serviço em Tools/assistant-proxy-url.local.txt e teste o chat e os resumos com conteúdo autorizado.
- **Atualizações.** Siga o [guia de publicação](../update-worker/README.md). Defina a URL HTTPS do manifesto em Tools/update-feed-url.local.txt. Use seu próprio par de assinatura e inclua só a chave pública correspondente no cliente. Faça isso antes da primeira distribuição.
- **Recompile** em uma saída vazia. Confira os endereços em Tools dentro do pacote, abra a cópia correta e valide o menu Configurações, o assistente e o canal escolhido.

### Antes da entrega
Confira os avisos de licença, fontes correspondentes, privacidade e [políticas dos serviços](POLICIES.md). Atualize a identificação da sua distribuição, o contato e os documentos. Guarde os hashes e os resultados de teste.

> **Origem das atualizações.** A assinatura protege o manifesto e o hash do pacote. Ela não equivale à assinatura de código do Windows nem à aprovação do Google.
