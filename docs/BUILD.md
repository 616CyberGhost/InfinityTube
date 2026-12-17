# Compilação para Windows

Use Windows x64, PowerShell 7, .NET Framework 4.8 com WPF e compilador Framework64, WebView2 Runtime e Node.js recente com suporte a módulos ES, fetch e Web Crypto. A verificação de referência usou Node 26.15.0. Reserve alguns GB para os componentes nativos, modelos de voz e pacote temporário.

1. Na raiz, rode `./prepare-deps.ps1`. Os scripts obtêm os componentes externos e verificam os hashes previstos. Em caso de divergência, examine a procedência antes de substituir qualquer valor.
2. Para testar com o seu próprio serviço, configure os endereços opcionais antes de compilar. Deixe os arquivos padrão de Tools vazios para trabalhar sem os servidores.
3. Rode `./build.ps1` e depois `./test.ps1`. O primeiro gera o aplicativo e o instalador. O segundo usa um instalador simulado em pasta temporária para verificar a troca, sem substituir sua instalação.
4. Para recompilar, prefira uma saída vazia, por exemplo `./build.ps1 -BuildRoot ./dist/segunda` e `./test.ps1 -BuildRoot ./dist/segunda`. Use `-SkipPackage` no build apenas se não for executar a suíte completa.

## Configuração por implantação

- **Conta**. Use um projeto próprio do [Google Cloud para aplicativos instalados](https://developers.google.com/identity/protocols/oauth2/native-app), habilite as APIs autorizadas e configure consentimento, usuários de teste e escopos. A cópia pública lê `INFINITYTUBE_OAUTH_CLIENT_ID` e `INFINITYTUBE_OAUTH_CLIENT_SECRET` do ambiente do processo **em execução**. Não envie valores para o Git. Clientes desktop são públicos por natureza. Revise os escopos e os métodos permitidos antes de ativar recursos.
- **Assistente**. Informe a URL HTTPS do seu Worker em `Tools/assistant-proxy-url.local.txt`. Consulte [IA](../ai-proxy/README.md).
- **Atualizador**. Informe a URL HTTPS terminada em `/api/update` em `Tools/update-feed-url.local.txt`. Configure a chave pública do seu canal antes de compilar a primeira versão. Consulte [publicação](../update-worker/README.md).

As cópias locais de configuração têm precedência na compilação. Só os endereços públicos dos serviços devem ir para Tools. Nunca inclua chaves de servidor, arquivos de sessão ou chaves privadas. Uma compilação a partir deste repositório tem configurações diferentes da distribuição do mantenedor e não deve ser identificada pelo mesmo hash.
