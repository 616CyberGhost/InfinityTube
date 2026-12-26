# InfinityTube

Cliente independente para Windows x64 desenvolvido em C# e WPF como projeto de estudo. A interface oferece português, inglês e espanhol. O aplicativo reúne busca, reprodução, playlists, favoritos, histórico, inscrições, envio de vídeos, legendas, comandos de voz e assistente opcional.

**Código público 1.0.0** · [Índice da documentação](docs/README.md) · [Mudanças](CHANGELOG.md) · [Registro de releases](docs/RELEASE-HISTORY.md) · [Auditoria 1.0.0](docs/AUDIT-1.0.0.md) · [Guia do usuário](LEIA-ME.md)

 · Manual, cartilha, termos e privacidade da edição em teste.

[Site oficial do InfinityTube](https://infinitytube.online/) · [Privacidade](PRIVACY.md) · [Termos de uso](TERMS.md)

As revisões de privacidade e termos são identificadas por data. Para conferir o conteúdo correspondente a esta árvore de código, consulte os dois arquivos deste repositório.

**Identidade do login.** A edição oficial aparece como **InfinityTube** no Google. A verificação da marca não implica aprovação de acesso aos dados. A [revisão de distribuição](docs/CONTROLES.md) registra as restrições atuais.

## Qual guia usar

A  reúne as opções de ajuda do YouTube e inclui o formulário de contato do InfinityTube. Consulte o [manual](docs/MANUAL.md) e a [cartilha ilustrada](docs/cartilha-infinitytube.pdf) dessa edição.

| Edição | Onde consultar |
| --- | --- |
| 1.0.0 em teste, apresentada no site | [Primeiros passos](docs/LEIA-ME.md) · [Manual](docs/MANUAL.md) · [PDF](docs/cartilha-infinitytube.pdf) · [Privacidade](docs/PRIVACY.md) · [Termos](docs/TERMS.md) |
| 1.0.0, base dos fontes públicos | [Primeiros passos](LEIA-ME.md) · [Manual](docs/MANUAL.md) · [PDF](docs/cartilha-infinitytube.pdf) · [Compilação](docs/PROJETO.md) |

Confira o número em **Configurações**. Na prévia, o instalador apresenta os documentos. Na 1.0.0, a confirmação aparece na abertura do aplicativo.

## Comece aqui

**Quem já usa o aplicativo** encontra no [guia rápido](LEIA-ME.md) as opções sem conta, o login e as atualizações. A [privacidade](PRIVACY.md) e os [termos](TERMS.md) descrevem o tratamento de dados e as condições de uso.

**Quem compila ou distribui** encontra abaixo os comandos de compilação. As [restrições de distribuição](docs/POLICIES.md) abrangem mídia, dados, assistente e componentes externos.

O código público permite compilar e personalizar o aplicativo. Para atualizar a sua cópia, recompile os fontes. Cada distribuição independente é responsável pelo próprio serviço de atualização.

Escolha como pretende usar o código. Abra o PowerShell 7.4 ou mais recente na raiz do projeto em um computador Windows x64.

| Objetivo | Comando | Instruções |
| --- | --- | --- |
| Compilar a cópia local | `./compilar.ps1 -Testar` | [Guia](docs/PROJETO.md) · [PDF](docs/compilar-projeto.pdf) |
| Compilar uma cópia personalizada em outra pasta | `./compilar.ps1 -Saida ./dist/propria -Testar` | [Guia](docs/INDEPENDENTE.md) · [PDF](docs/compilar-independente.pdf) |

Abra com `./abrir.ps1`. A pesquisa pública e as funções locais dispensam login. Para usar uma conta Google sem incorporar credenciais à compilação, abra a cópia com seu registro de desktop conforme o [guia de configuração](docs/INDEPENDENTE.md). Consulte os [pré-requisitos](docs/BUILD.md) antes de compilar.

## Onde encontrar cada parte

| Objetivo | Documento |
| --- | --- |
| Aprender a usar o aplicativo | [Cartilha ilustrada em PDF](docs/cartilha-infinitytube.pdf) · [Manual completo](docs/MANUAL.md) |
| Configurar o acesso à conta em uma distribuição própria | [Markdown](docs/GOOGLE-CLOUD.md) · [PDF](docs/google-cloud.pdf) |
| Entender o cliente e os serviços | [Arquitetura](docs/ARCHITECTURE.md) · [Assistente](ai-proxy/README.md) |
| Personalizar sua distribuição | [Versão independente](docs/INDEPENDENTE.md) |
| Enviar uma contribuição ou comunicar um problema | [Contribuição](CONTRIBUTING.md) · [Segurança](SECURITY.md) |
| Entender o uso de dados | [Privacidade](PRIVACY.md) · [Condições de uso](TERMS.md) |
| Avaliar direitos e obrigações de distribuição | [Revisão de políticas](docs/POLICIES.md) · [Componentes](THIRD-PARTY.md) |

## Responsável e contato

**Lucas Henrique Portal Marques** · [lucashenrique@atomicmail.io](mailto:lucashenrique@atomicmail.io)

Para suporte e pedidos sobre dados pessoais, use o e-mail acima. Evite publicar dados pessoais em issues. Não envie senhas, tokens ou arquivos de sessão. Consulte a [política de privacidade](PRIVACY.md) e o [canal para relatos de segurança](SECURITY.md).

## Licença e independência

O código original está disponível sob a [licença MIT](LICENSE.txt). Recursos de terceiros têm condições próprias. InfinityTube é um projeto independente. Os serviços externos são identificados nas condições de uso. A licença do código não autoriza o uso de serviços, conteúdo ou marcas de terceiros. Existem restrições relevantes para recursos de mídia e interfaces internas. As [políticas de uso e distribuição](docs/POLICIES.md) detalham essas condições.
