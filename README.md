# InfinityTube

Cliente independente para Windows x64 desenvolvido em C# e WPF como projeto de estudo. A interface oferece português, inglês e espanhol. O aplicativo reúne busca, reprodução, playlists, favoritos, histórico, inscrições, envio de vídeos, legendas, comandos de voz e assistente opcional.

**Versão de referência 4.0.0** · [Mudanças](CHANGELOG.md) · [Registro de releases](docs/RELEASE-HISTORY.md) · [Auditoria](docs/AUDIT-4.0.0.md) · [Guia do usuário](LEIA-ME.md)

## Usar o programa do mantenedor

Quem recebe a distribuição do InfinityTube pode escolher **Fazer login com o Google** e autorizar a própria conta no navegador. O registro do aplicativo já vem configurado. O Google pode restringir contas em teste ou solicitar novo consentimento. O [manual ilustrado](docs/cartilha-infinitytube.pdf) explica o primeiro acesso e o aviso único de atualização na abertura. Para consultar manualmente, escolha **Configurações → Atualizações → Verificar agora**.

## Compilar a partir dos fontes

O GitHub público contém os fontes, recursos, scripts e guias. Os perfis usam o mesmo código. Os instaladores oficiais são arquivados em privado. O manifesto é público. Abrir o link do pacote diretamente retorna 403. O servidor exige uma assinatura do canal e uma prova por instalação. Esses controles não atestam qual processo executou o protocolo.

| Perfil | Como começar | Guia |
| --- | --- | --- |
| Canal do projeto | Rode `./compilar.ps1`. Atualize pelo aplicativo. Para login é preciso configurar OAuth. | [Guia](docs/BUILD.md) |
| Independente | No Windows x64, abra o PowerShell 7 na raiz e rode `./compilar.ps1 -Independente`. Para abrir, use `./abrir.ps1`. O login requer um registro de desktop. | [Markdown](docs/INDEPENDENTE.md) · [PDF](docs/compilar-independente.pdf) |
| Mantenedor autorizado | Na máquina preparada, rode `./compilar-projeto.ps1 -Testar`. O registro do projeto fica fora do Git. | [Markdown](docs/PROJETO.md) · [PDF](docs/compilar-projeto.pdf) |

Os [pré-requisitos e instruções de compilação](docs/BUILD.md) incluem .NET Framework 4.8 e WebView2 Runtime. O assistente vem configurado. A distribuição do mantenedor consulta atualizações pelo app. Desde a 4.0.0, **./compilar.ps1** habilita o atualizador oficial sem exigir registro do Google. Para migrar de versões anteriores, compile e instale a nova versão uma vez. Use **./compilar.ps1 -Independente** para manter alterações próprias fora desse canal.

## Onde encontrar cada parte

| Objetivo | Documento |
| --- | --- |
| Aprender a usar o aplicativo | [Cartilha ilustrada em PDF](docs/cartilha-infinitytube.pdf) · [Manual completo](docs/MANUAL.md) |
| Conferir permissões de conta e preparar a análise do Google | [Markdown](docs/GOOGLE-CLOUD.md) · [PDF](docs/google-cloud.pdf) |
| Entender o cliente e os serviços | [Arquitetura](docs/ARCHITECTURE.md) |
| Configurar o assistente | [Servidor de IA](ai-proxy/README.md) |
| Publicar instalador e manifesto no Cloudflare R2 | [Atualizações](update-worker/README.md) |
| Enviar uma contribuição ou comunicar um problema | [Contribuição](CONTRIBUTING.md) · [Segurança](SECURITY.md) |
| Entender o uso de dados | [Privacidade](PRIVACY.md) · [Condições de uso](TERMS.md) |
| Avaliar direitos e obrigações de distribuição | [Revisão de políticas](docs/POLICIES.md) · [Componentes](THIRD-PARTY.md) |

## Licença e independência

O código original está disponível sob a [licença MIT](LICENSE.txt). Recursos de terceiros têm condições próprias. InfinityTube é um projeto independente. Os serviços externos são identificados nas condições de uso. A licença do código não autoriza o uso de serviços, conteúdo ou marcas de terceiros. Existem restrições relevantes para recursos de mídia e interfaces internas. Leia a revisão de políticas antes de ativar integrações ou distribuir binários.
