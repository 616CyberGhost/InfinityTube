# Auditoria de publicação e código do InfinityTube

17 de dezembro de 2026. Revisão do conteúdo publicado na linha 3.10.34 e das mudanças para a 3.10.35. A [auditoria anterior](AUDIT.md) registra a referência usada na migração do canal de atualização.

## Contexto do assistente

O cliente reserva uma posição para cada pergunta, guarda os turnos na janela de conversa e envia o idioma, os turnos elegíveis e o vídeo ativo. Respostas ainda pendentes chegam como perguntas sem resposta. O servidor filtra turnos associados a outro vídeo, exceto quando identifica uma referência explícita ao passado. Conversas longas são compactadas. Esses limites explicam por que a memória varia com a pergunta e a navegação.

| Teste real com dados fictícios | Resultado na 3.10.34 |
| --- | --- |
| “pesquise na net” após perguntar sobre Átila | Resolveu a referência a Átila e fez busca pública. |
| Recuperar a cor de uma pasta em português, inglês e espanhol | Recuperou amarelo nos três idiomas. |
| Recuperar a cor de um caderno citado no início, depois de falar da pasta | O servidor pediu detalhes, embora a informação estivesse na requisição. Registrou clarification-fallback. |

Em `ai-proxy/src/index.js`, a interpretação de referências curtas usa uma etapa de classificação estruturada. Se ela falhar e a heurística de busca não identificar um tema, o código devolve uma pergunta genérica antes de tentar a resposta normal com o histórico. Isso explica a saída observada. A causa específica da falha do classificador no provedor não foi registrada. Os testes simulados cobrem referências a 17 e 43 turnos quando a classificação funciona. Inclua também um caso de falha do classificador ao corrigir o fluxo. A 3.10.35 altera o atualizador e a documentação. O servidor do assistente mantém a versão testada.

## Revisão técnica

| Área | Verificação e achados |
| --- | --- |
| Git e pacote | Comparação dos blobs remotos com os arquivos rastreados. A árvore pública da 3.10.34 tinha 306 arquivos, sem instaladores ou binários distribuíveis. A release privada tem o binário. Fontes originais sob MIT e dependências sob suas licenças. |
| Interface e estados assíncronos | Compilação com 14 avisos, entre eles 12 tarefas iniciadas sem espera em código de navegação, alertas, paginação, notificações, canal e upload. A varredura encontrou 30 arquivos com métodos async void e 40 com ao menos um catch vazio. Eventos podem usar async void corretamente. Os números orientam a revisão de exceções e cancelamento e não representam uma contagem de bugs. |
| Persistência, conta e mídia | Revisados os pontos de gravação, proteção da sessão, subprocessos, navegação e integrações HTTP por busca estática e leitura dos fluxos principais. A pasta legada de perfil e a chave de desinstalação permanecem para compatibilidade. A troca de conta, a reprodução e o histórico real em vários dispositivos ficam fora dos testes executados. |
| Atualizador | Retirada a consulta independente aos repositórios dos componentes. Configurações oferece um único botão. O cabeçalho conserva download, notas e confirmação. A compilação continua empacotando as dependências. |
| Assistente online | As requisições do proxy consomem a cota do operador. A autorização de acesso, a retenção efetiva no provedor e os custos exigem revisão por implantação. O teste real usou somente texto fictício. |
| Distribuição | A assinatura do manifesto e o SHA-256 protegem o canal de atualização. O instalador não tem assinatura Authenticode. As fontes correspondentes das dependências GPL e as permissões dos recursos de mídia continuam como itens em aberto. Consulte [políticas](POLICIES.md) e [avisos](../THIRD-PARTY.md). |

A auditoria combina varredura do repositório, leitura de fluxos críticos, testes automatizados e requisições reais do assistente. Ela não confirma todos os caminhos do aplicativo nem conformidade jurídica integral.

## Correção na 3.10.36

Se o classificador ficar indisponível e houver contexto elegível, o fluxo de chat consulta o modelo principal com os turnos já enviados. Uma falha técnica deixa de virar automaticamente um pedido de detalhes. A busca explícita segue o caminho de pesquisa e uma decisão explícita de pedir esclarecimento continua válida. O teste reproduz falha dos dois classificadores e verifica a resposta, o uso do contexto e a ausência de chamada ao buscador.

No novo servidor, quatro pedidos com dados fictícios passaram. A pergunta do caderno retornou turquesa em 1,02 s sem busca. O seguimento sobre Átila manteve o assunto na pesquisa. O assistente respondeu sobre a pasta em espanhol e inglês. Os tempos variaram de 1,02 s a 8,71 s. A falha dos dois classificadores foi forçada no teste automatizado.

### Pendências verificadas

- O limite de contexto e o filtro por vídeo ainda descartam ou encurtam turnos em certas conversas. Os pedidos enviados enquanto a resposta anterior está pendente recebem o assunto da pergunta anterior, mas ainda não têm o texto da resposta.
- **Corrigido na 3.10.37.** A verificação automática ocorre mesmo que as duas preferências antigas estejam desabilitadas. Um teste exercita o carregamento da janela, um disparo periódico e a parada do temporizador no fechamento. A preferência de download permanece separada da verificação.
- As tarefas sem espera e os blocos catch vazios registrados acima ainda exigem testes de navegação, notificação e upload. Os avisos por si só não demonstram uma falha em produção.
- A documentação identifica as obrigações pendentes de redistribuição de dependências, permissões da plataforma, identificação do controlador e retenção. Os textos descrevem o estado e as responsabilidades. A aprovação e a comprovação documental dessas obrigações permanecem pendentes.
