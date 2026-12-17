# InfinityTube

Cliente independente para Windows x64 desenvolvido em C# e WPF como projeto de estudo. A interface oferece português, inglês e espanhol. O aplicativo reúne busca, reprodução, playlists, favoritos, histórico, inscrições, envio de vídeos, legendas, comandos de voz e assistente opcional.

**Versão de referência 3.10.37** · [Mudanças](CHANGELOG.md) · [Registro de releases](docs/RELEASE-HISTORY.md) · [Auditoria](docs/AUDIT-3.10.35.md) · [Guia do usuário](LEIA-ME.md)

## Usar a build oficial

Abra a build fornecida pelo mantenedor. Para acessar a conta, clique em **Entrar** e autorize no navegador com sua conta Google. Para atualizar, abra **Configurações → Verificar atualizações** ou use o aviso no cabeçalho. O atualizador também verifica ao abrir. O [guia do usuário](LEIA-ME.md) explica esse fluxo.

## Compilar sua própria versão

Em um checkout novo, abra o PowerShell 7 na raiz. Use Windows x64 com .NET Framework 4.8 e WebView2 Runtime. É preciso acesso à internet para obter as dependências.

~~~powershell
./compilar.ps1
./abrir.ps1
~~~

O script baixa as dependências verificadas e gera o aplicativo e o instalador em dist. Use `./compilar.ps1 -Testar` para rodar a suíte automatizada. A compilação vem com o endereço do assistente e o canal oficial de atualização, que lê o bucket do InfinityTube. Serviços online dependem de acesso à rede.

O login Google é opcional. Para habilitá-lo na sua compilação, use o JSON de um cliente OAuth do tipo **App para computador** e execute `./abrir.ps1 -OAuth "caminho/do/client_secret.json"`. A distribuição do mantenedor já vem registrada. O GitHub hospeda as fontes e os guias. Consulte o [passo a passo](docs/BUILD.md).

## Onde encontrar cada parte

| Objetivo | Documento |
| --- | --- |
| Aprender a usar o aplicativo | [Cartilha ilustrada em PDF](docs/cartilha-infinitytube.pdf) · [Manual completo](docs/MANUAL.md) |
| Entender o cliente e os serviços | [Arquitetura](docs/ARCHITECTURE.md) |
| Configurar o assistente | [Servidor de IA](ai-proxy/README.md) |
| Publicar instalador e manifesto no Cloudflare R2 | [Atualizações](update-worker/README.md) |
| Enviar uma contribuição ou comunicar um problema | [Contribuição](CONTRIBUTING.md) · [Segurança](SECURITY.md) |
| Entender o uso de dados | [Privacidade](PRIVACY.md) · [Condições de uso](TERMS.md) |
| Avaliar direitos e obrigações de distribuição | [Revisão de políticas](docs/POLICIES.md) · [Componentes](THIRD-PARTY.md) |

## Licença e independência

O código original está disponível sob a [licença MIT](LICENSE.txt). Recursos de terceiros têm condições próprias. InfinityTube é um projeto independente. Os serviços externos são identificados nas condições de uso. A licença do código não autoriza o uso de serviços, conteúdo ou marcas de terceiros. Existem restrições relevantes para recursos de mídia e interfaces internas. Leia a revisão de políticas antes de ativar integrações ou distribuir binários.
