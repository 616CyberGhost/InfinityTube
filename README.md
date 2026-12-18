# InfinityTube

Cliente independente para Windows x64 desenvolvido em C# e WPF como projeto de estudo. A interface oferece português, inglês e espanhol. O aplicativo reúne busca, reprodução, playlists, favoritos, histórico, inscrições, envio de vídeos, legendas, comandos de voz e assistente opcional.

**Versão de referência 4.0.2** · [Mudanças](CHANGELOG.md) · [Registro de releases](docs/RELEASE-HISTORY.md) · [Auditoria](docs/AUDIT-4.0.2.md) · [Guia do usuário](LEIA-ME.md)

## Comece aqui

O código público gera cópias independentes. Elas recebem atualizações por recompilação ou por um [serviço próprio](update-worker/README.md). O atualizador do projeto atende apenas à edição oficial.

Escolha como pretende usar o código. Abra o PowerShell 7.4 ou mais recente na raiz do projeto em um computador Windows x64.

| Objetivo | Comando | Instruções |
| --- | --- | --- |
| Compilar a cópia local | `./compilar.ps1 -Testar` | [Guia](docs/PROJETO.md) · [PDF](docs/compilar-projeto.pdf) |
| Modificar o programa e manter a própria versão | `./compilar.ps1 -Independente -Testar` | [Guia](docs/INDEPENDENTE.md) · [PDF](docs/compilar-independente.pdf) |

Abra com `./abrir.ps1`. A pesquisa pública e as funções locais dispensam login. Para usar uma conta Google sem incorporar credenciais à compilação, abra a cópia com seu registro de desktop conforme o [guia de configuração](docs/INDEPENDENTE.md). Consulte os [pré-requisitos](docs/BUILD.md) antes de compilar.

## Onde encontrar cada parte

| Objetivo | Documento |
| --- | --- |
| Aprender a usar o aplicativo | [Cartilha ilustrada em PDF](docs/cartilha-infinitytube.pdf) · [Manual completo](docs/MANUAL.md) |
| Conferir permissões de conta e preparar a análise do Google | [Markdown](docs/GOOGLE-CLOUD.md) · [PDF](docs/google-cloud.pdf) |
| Entender o cliente e os serviços | [Arquitetura](docs/ARCHITECTURE.md) |
| Configurar atualizações da sua versão | [Atualizações](update-worker/README.md) |
| Enviar uma contribuição ou comunicar um problema | [Contribuição](CONTRIBUTING.md) · [Segurança](SECURITY.md) |
| Entender o uso de dados | [Privacidade](PRIVACY.md) · [Condições de uso](TERMS.md) |
| Avaliar direitos e obrigações de distribuição | [Revisão de políticas](docs/POLICIES.md) · [Componentes](THIRD-PARTY.md) |

## Licença e independência

O código original está disponível sob a [licença MIT](LICENSE.txt). Recursos de terceiros têm condições próprias. InfinityTube é um projeto independente. Os serviços externos são identificados nas condições de uso. A licença do código não autoriza o uso de serviços, conteúdo ou marcas de terceiros. Existem restrições relevantes para recursos de mídia e interfaces internas. As [políticas de uso e distribuição](docs/POLICIES.md) detalham essas condições.
