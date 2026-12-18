# Revisão de políticas e distribuição

Referência da versão 4.0.1, 18 de dezembro de 2026. Esta é uma lista de decisões de engenharia e pendências para o operador. A finalidade acadêmica e a licença MIT não substituem as autorizações de serviços e titulares.

| Tema | Decisão antes de distribuir |
| --- | --- |
| Uso do YouTube | Conferir [termos de uso](https://www.youtube.com/t/terms), [termos da API](https://developers.google.com/youtube/terms/api-services-terms-of-service) e [políticas de desenvolvedores](https://developers.google.com/youtube/terms/developer-policies). Registrar as aprovações exigidas para a implantação. |
| Reprodução e armazenamento | Revisar downloads, extração ou separação de áudio, reprodução em segundo plano e integração fora do player oficial. Se faltar autorização, excluir essas operações da distribuição ou usar uma integração permitida, como o [player incorporado](https://developers.google.com/youtube/iframe_api_reference) nos casos compatíveis. |
| Conta e interfaces internas | Métodos internos e clientes não documentados podem ser restritos e deixar de funcionar. Priorizar a [API pública](https://developers.google.com/youtube/v3/docs). Usar escopos mínimos, consentimento e verificação conforme as [políticas OAuth](https://developers.google.com/identity/protocols/oauth2/policies). Não compartilhar projetos nem credenciais de terceiros. |
| Métricas e respostas geradas | Distinguir estimativas, dados da API e conteúdo gerado. Revisar os limites para dados derivados, armazenamento e envio ao provedor do assistente. Garantir transparência e direitos de uso antes de transmitir informações ou legendas. |
| Nome e marca | Preservar autoria e independência. Avaliar o nome e a arte em conjunto conforme as [diretrizes de marca](https://developers.google.com/youtube/terms/branding-guidelines). Não presumir que um aviso ou o uso de um termo isolado resolve o risco de associação. |
| Privacidade | Identificar controlador, canal de contato, finalidade, base legal, retenção, exclusão e transferências. Validar revogação, eliminação e prazos da API. Revisar a [LGPD](https://www.planalto.gov.br/ccivil_03/_ato2015-2018/2018/lei/l13709.htm) e os [termos de dados do Google](https://developers.google.com/terms/api-services-user-data-policy). |
| Binários | Reunir avisos, licenças e fontes correspondentes às versões distribuídas, inclusive componentes transitivos e scripts exigidos pela [GPLv3 seção 6](https://www.gnu.org/licenses/gpl-3.0.html#section6). Ver [inventário](../THIRD-PARTY.md). |

## Bases jurídicas brasileiras

- **Software e licença.** O código original do InfinityTube é publicado pela licença MIT. O regime de proteção dos programas de computador está na Lei 9.609/1998, art. 2º. Preserve os avisos de licença aplicáveis às contribuições e dependências. [Lei do Software](https://www.planalto.gov.br/ccivil_03/leis/l9609.htm).
- **Conteúdo audiovisual e arte.** A distribuição de código e o uso de vídeos, músicas, imagens e legendas têm permissões próprias. Verifique a autorização para a modalidade de uso e as exceções aplicáveis conforme os arts. 29 e 46. [Lei de Direitos Autorais](https://www.planalto.gov.br/ccivil_03/leis/l9610.htm).
- **Marca.** Use InfinityTube como identidade do projeto. Preserve os nomes de provedores quando forem necessários para atribuição, termos ou privacidade. A disponibilidade do nome e o risco de associação dependem do conjunto da marca e do uso, inclusive o art. 124, XIX. [Lei da Propriedade Industrial](https://www.planalto.gov.br/ccivil_03/leis/l9279.htm) · [Diretrizes de atribuição da API](https://developers.google.com/youtube/terms/branding-guidelines).
- **Assistente.** Verifique elegibilidade, público, região, modalidade contratada e tratamento de conteúdo antes de oferecer o serviço a terceiros. Documente o envio de dados e o prazo de retenção. [Termos da API Gemini](https://ai.google.dev/gemini-api/terms).

## Situação

O repositório separa credenciais, dados de usuários e artefatos. Não foi demonstrada autorização especial para métodos internos, extração de mídia ou redistribuição de todo o conjunto nativo. A documentação não atesta conformidade. Antes de ampliar a distribuição, valide os itens acima com os responsáveis por cada serviço e com assessoria especializada.


## Registro de decisões antes de distribuir a 4.0.1

- Para cada finalidade, documente base de tratamento, necessidade, retenção, canal de exercício de direitos e operadores. Inclua identificadores de atualização, conteúdo do chat e transferências internacionais na avaliação dos arts. 6, 7, 9, 18, 33 e 46 da LGPD. A autorização OAuth não cobre automaticamente outros tratamentos.
- Preserve a licença de cada dependência e disponibilize o código correspondente quando exigido, inclusive ao entregar atualizações privadas. Separe os direitos sobre código, marcas e conteúdo. Acesso gratuito e uso acadêmico não regularizam sozinhos a distribuição.
- Registre evidências de consentimento e revisão de escopos antes de anunciar login irrestrito. Reavalie downloads, áudio separado, métricas derivadas e métodos internos antes de distribuir a terceiros. Não há aprovação jurídica ou do provedor implícita nesta versão.

## Como avaliar uma distribuição própria

### Código, componentes e marcas

A [Lei do Software, arts. 2º e 9º](https://www.planalto.gov.br/ccivil_03/leis/l9609.htm) trata da proteção do programa e do licenciamento. Para reutilizar as partes cobertas pela MIT, conserve o aviso de direitos autorais e o texto de permissão nas cópias ou partes substanciais. Consulte a [licença do projeto](../LICENSE.txt). Verifique separadamente a autorização sobre imagens, fontes, ícones, nomes e demais componentes. Identifique claramente versões alteradas e seu responsável.

Antes de entregar um pacote, registre nome, versão, origem, licença, modificações e forma de acesso ao código correspondente de cada dependência. Para componentes GPL, confira as condições concretas da [seção 6 da GPLv3](https://www.gnu.org/licenses/gpl-3.0.html#section6), quando aplicável. Uma referência genérica ao repositório de terceiros pode não identificar as fontes da versão distribuída. Conserve as instruções necessárias para reconstruí-la.

### Conteúdo e contratos de plataforma

Para cada operação, avalie separadamente o direito de usar a obra e a autorização contratual do serviço. A [Lei de Direitos Autorais, arts. 29 e 46](https://www.planalto.gov.br/ccivil_03/leis/l9610.htm) distingue modalidades de uso e limitações legais. A finalidade acadêmica não constitui autorização geral para copiar uma obra integral.

As [políticas dos serviços de API](https://developers.google.com/youtube/terms/developer-policies) estabelecem restrições próprias para armazenamento de conteúdo audiovisual, separação de áudio e reprodução em segundo plano. Obtenha as autorizações exigidas antes de oferecer essas funções. Quando não puder demonstrar a permissão, exclua a função da distribuição ou use uma alternativa autorizada. Uma autorização OAuth concede acesso técnico dentro do escopo aceito, sem substituir direitos autorais ou permissões contratuais.

### Privacidade e atendimento aos titulares

Documente separadamente dados que permanecem no computador e dados tratados nos serviços. Para cada finalidade indique responsável, destinatários, fundamento legal, retenção e forma de exclusão. Garanta um canal de atendimento para os direitos do art. 18 da [LGPD](https://www.planalto.gov.br/ccivil_03/_ato2015-2018/2018/lei/l13709.htm). Revogar uma autorização de conta não remove automaticamente cópias locais nem pedidos enviados a terceiros.

Ao contratar infraestrutura ou serviços de processamento no exterior, verifique se há transferência internacional. Registre o mecanismo aplicável conforme o art. 33 e a [orientação da ANPD sobre transferências internacionais](https://www.gov.br/anpd/pt-br/assuntos/assuntos-internacionais/transferencia-internacional-de-dados). Estabeleça também procedimentos de resposta a incidentes, avaliação de risco e comunicação quando exigida pelo art. 48.

Este roteiro apoia a revisão de cada distribuição. Ele não comprova a regularidade de uma implantação específica.
