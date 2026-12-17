# InfinityTube

Cliente independente para Windows x64 desenvolvido em C# e WPF como projeto de estudo. A interface oferece português, inglês e espanhol. O aplicativo reúne busca, reprodução, playlists, favoritos, histórico, inscrições, envio de vídeos, legendas, comandos de voz e assistente opcional.

**Versão de referência 3.10.36** · [Mudanças](CHANGELOG.md) · [Registro de releases](docs/RELEASE-HISTORY.md) · [Auditoria](docs/AUDIT-3.10.35.md) · [Guia do usuário](LEIA-ME.md)

## Como começar

Em um checkout novo, abra o PowerShell 7 na raiz. Use Windows x64 com .NET Framework 4.8 e WebView2 Runtime. É preciso acesso à internet para obter as dependências.

~~~powershell
./prepare-deps.ps1
./build.ps1
./test.ps1
~~~

Execute `dist/InfinityTube/InfinityTube.exe` para experimentar a compilação local. As integrações de conta, IA e distribuição precisam de configuração própria. Os artefatos compilados ficam fora deste repositório. Consulte o [guia de compilação](docs/BUILD.md) antes de distribuir uma cópia.

## Onde encontrar cada parte

| Objetivo | Documento |
| --- | --- |
| Entender o cliente e os serviços | [Arquitetura](docs/ARCHITECTURE.md) |
| Configurar o assistente | [Servidor de IA](ai-proxy/README.md) |
| Publicar instalador e manifesto no Cloudflare R2 | [Atualizações](update-worker/README.md) |
| Enviar uma contribuição ou comunicar um problema | [Contribuição](CONTRIBUTING.md) · [Segurança](SECURITY.md) |
| Entender o uso de dados | [Privacidade](PRIVACY.md) · [Condições de uso](TERMS.md) |
| Avaliar direitos e obrigações de distribuição | [Revisão de políticas](docs/POLICIES.md) · [Componentes](THIRD-PARTY.md) |

## Licença e independência

O código original está disponível sob a [licença MIT](LICENSE.txt). Recursos de terceiros têm condições próprias. InfinityTube é um projeto independente. Os serviços externos são identificados nas condições de uso. A licença do código não autoriza o uso de serviços, conteúdo ou marcas de terceiros. Existem restrições relevantes para recursos de mídia e interfaces internas. Leia a revisão de políticas antes de ativar integrações ou distribuir binários.
