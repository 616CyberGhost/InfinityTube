# Privacidade no InfinityTube

Versão 4.0.2 · 18 de dezembro de 2026

## 1. Dados no computador

O perfil do Windows guarda preferências, pesquisas recentes, favoritos, histórico local, recomendações e caches. A lista de buscas recentes é local. A consulta digitada pode ser transmitida para obter sugestões e resultados. O histórico de reprodução da conta é separado e pode registrar atividade quando habilitado.

O diretório principal é `%LOCALAPPDATA%\YouTubePersonal\Data`. Pacotes de atualização ficam em `%LOCALAPPDATA%\InfinityTube\Updates`. Arquivos salvos ficam na pasta escolhida. A desinstalação preserva dados pessoais. O navegador integrado pode ter armazenamento próprio.

## 2. Dados enviados aos serviços

| Recurso | Dados e finalidade | Destino |
| --- | --- | --- |
| Login e conta | Permissões de acesso, identificadores, inscrições, playlists, comentários e atividade de reprodução para executar ações na conta | [Google](https://policies.google.com/privacy) e [YouTube](https://www.youtube.com/t/terms) |
| Pesquisa, reprodução e envio | Termos de pesquisa, identificadores, pedidos de mídia e legendas. Um upload inclui o vídeo, metadados e miniatura selecionada | Google e YouTube |
| Assistente conectado | Mensagens, contexto anterior, idioma, data, fuso, informações do vídeo, métricas, descrição e legendas para respostas e resumos | Serviço do assistente, [Gemini](https://ai.google.dev/gemini-api/terms) e, para consultas públicas, buscadores e sites de notícias |
| Tradução e estimativas | Texto de comentários para tradução e identificador de vídeo para estimativas de votos | Google Tradutor e [Return YouTube Dislike](https://returnyoutubedislike.com/) |
| Atualizações oficiais | Identificadores pseudônimos de instalação e edição, dados de validação, horário e IP para verificar e entregar versões | [Cloudflare](https://www.cloudflare.com/privacypolicy/) |

A conexão com serviços externos expõe dados de rede, como o IP. O reconhecimento de voz local é executado no computador. A compilação pública padrão não consulta o serviço oficial de atualização.

## 3. Autorização e retenção

O login usa OAuth no navegador do sistema. Cada pessoa autoriza sua conta. Os escopos solicitados em novas autorizações são `youtube` e `youtube.force-ssl`. A proteção de sessão do Windows não se estende a todos os arquivos do aplicativo. Componentes de reprodução podem utilizar arquivos temporários e subprocessos.

O serviço do assistente pode manter resumos e descrições de vídeos públicos por até 24 horas quando gerados sem dados adicionais. Há cache temporário de consultas públicas. Os prazos dos provedores são independentes. Na modalidade gratuita do Gemini, conversas podem passar por revisão humana e contribuir para o aprimoramento do serviço, conforme a região e os termos aplicáveis.

A atualização dispensa conta Google. O último registro de validação pode permanecer até exclusão administrativa. A expiração de uma solicitação não apaga automaticamente esse registro.

## 4. Controles e direitos

Os controles locais apagam dados do computador. A [Minha Atividade](https://myactivity.google.com/product/youtube) reúne os controles de atividade da conta. A [revogação do acesso](https://myaccount.google.com/permissions) interrompe a autorização e não apaga arquivos locais nem mensagens já enviadas.

A [LGPD](https://www.planalto.gov.br/ccivil_03/_ato2015-2018/lei/l13709.htm) prevê finalidade, necessidade e transparência. A execução de contrato pode fundamentar operações estritamente necessárias nas condições do art. 7º, V. Quando o fundamento é consentimento, aplicam-se os requisitos do art. 8º. A autorização OAuth não define o fundamento jurídico de todas as operações.

O art. 18 prevê confirmação, acesso, correção, informações sobre compartilhamento, revogação e eliminação nas hipóteses legais. Transferências internacionais seguem o art. 33 e as [regras da ANPD](https://www.gov.br/anpd/pt-br/assuntos/assuntos-internacionais/transferencia-internacional-de-dados). Os arts. 46 e 48 tratam da segurança e da comunicação de incidentes relevantes.

A identificação civil do controlador, o canal privativo para titulares e a tabela completa de bases e prazos por finalidade não constam desta edição. O espaço público de relatos do GitHub não é um canal confidencial.

[Condições de uso](TERMS.md) · [Políticas de distribuição](docs/POLICIES.md)
