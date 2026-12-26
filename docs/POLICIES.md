# Políticas de uso e distribuição

InfinityTube 1.0.0 a 1.0.0 · Windows x64

O InfinityTube é um projeto independente de estudo e portfólio. O código original tem licença MIT. A edição oficial e as compilações locais têm canais de distribuição separados. O acesso ao código não inclui credenciais, infraestrutura ou autorização dos serviços integrados.

**Situação das edições 1.0.0 a 1.0.0.** A licença permite compilar o código original. A documentação disponível não comprova o cumprimento de todas as condições para oferecer o aplicativo completo ao público. As principais pendências são as permissões de mídia, o uso de interfaces internas, a proteção de dados e as obrigações de redistribuição.

## 1. Código, obras e identidade visual

| Objeto | Regime aplicável | Alcance |
| --- | --- | --- |
| Código original | [Lei 9.609/1998, arts. 2º e 9º](https://www.planalto.gov.br/ccivil_03/leis/l9609.htm) e [licença MIT](../LICENSE.txt) | A licença permite uso, modificação e distribuição. Cópias e partes substanciais conservam os avisos de autoria e permissão. |
| Vídeos, faixas, imagens e legendas | [Lei 9.610/1998, arts. 29, 31 e 46](https://www.planalto.gov.br/ccivil_03/leis/l9610.htm) | Reprodução, adaptação e distribuição são modalidades distintas. O acesso público a uma obra ou a finalidade acadêmica não concede licença geral para copiá-la. As limitações legais dependem das condições de cada hipótese. |
| Nome, logotipo e sinais de terceiros | [Lei 9.279/1996, arts. 124, XIX, e 129](https://www.planalto.gov.br/ccivil_03/leis/l9279.htm) e [diretrizes de marca](https://developers.google.com/youtube/terms/branding-guidelines) | O risco de confusão ou associação depende do conjunto e do contexto de uso. A identificação de um serviço externo indica a origem da integração. Não há declaração de registro, exclusividade ou endosso da marca InfinityTube. |

As diretrizes de marca do serviço restringem a incorporação do nome, de variantes e de elementos gráficos do provedor à identidade do aplicativo. A referência a uma integração nos créditos e no aviso de privacidade tem função informativa. A análise do conjunto visual e da disponibilidade do nome é independente do licenciamento do código.

## 2. Serviços de vídeo e conta

O uso dos serviços externos está sujeito aos [termos da plataforma](https://www.youtube.com/t/terms), aos [termos dos serviços de API](https://developers.google.com/youtube/terms/api-services-terms-of-service) e às [políticas para desenvolvedores](https://developers.google.com/youtube/terms/developer-policies). A permissão do titular de uma obra e a autorização contratual do serviço têm alcances diferentes.

| Função do aplicativo | Condição aplicável |
| --- | --- |
| Downloads e arquivos offline | A seção III.E restringe cópias de conteúdo audiovisual e exige aprovação prévia por escrito para download ou armazenamento nos casos previstos. Não há comprovação dessa aprovação nas versões analisadas. |
| Áudio e reprodução | A seção III.I restringe a separação de componentes audiovisuais e a reprodução por um player oculto. Uma janela compacta visível é diferente de um player oculto. A disponibilidade técnica desses modos não comprova permissão de uso. |
| Conta e sincronização | O OAuth limita o acesso às permissões concedidas. As [regras de dados do Google](https://developers.google.com/terms/api-services-user-data-policy) exigem autorização expressa para interfaces não documentadas. O projeto não apresenta essa autorização nem aprovação irrestrita de escopos. |
| Contagens e estimativas | A seção III.E restringe a substituição de dados oficiais e a criação de métricas derivadas deles. As exceções da seção III.L dependem de aprovação específica. Uma estimativa externa de votos não é uma contagem oficial. |
| Retenção | A seção III.E estabelece prazos por categoria de dado, inclusive ciclos de 30 dias para determinadas atualizações, exclusões e verificações de autorização. Os prazos de cache do aplicativo não comprovam, por si, o cumprimento dessas regras. |

### Privacidade e revogação

As seções III.A, III.D e III.E das [políticas do YouTube](https://developers.google.com/youtube/terms/developer-policies) estabelecem requisitos distintos.

| Evento | Obrigação contratual |
| --- | --- |
| Primeiro uso | A política exige aceite prévio do aviso de privacidade e acesso destacado e permanente a ele. |
| Revogação pelo cliente | A revogação do token deve ser imediata. O prazo máximo de exclusão dos dados autorizados abrangidos é de sete dias corridos. |
| Revogação nas configurações do Google | A exclusão dos dados de API abrangidos deve ocorrer assim que possível, em até 30 dias corridos. |
| Pedido de exclusão pelo titular | A política exige um meio de solicitar a exclusão dos dados armazenados. O prazo máximo aplicável ao pedido é de sete dias corridos. |

Esses prazos descrevem obrigações do serviço. A [revisão técnica](AUDIT-1.0.0.md) não demonstrou o cumprimento integral desses fluxos. A remoção de um item de uma lista local tem alcance limitado ao controle usado.

### Interface, identidade e publicação

A seção III.I restringe serviços substitutos e a reprodução de fluxos centrais sem valor independente significativo. O acervo local, os comandos de voz e a acessibilidade são funções avaliáveis. A presença delas não constitui aprovação do conjunto. A origem dos dados de vídeo deve ser identificável. A marca do provedor não pode integrar o nome ou a identidade própria do cliente.

A seção 9.1 dos [termos de API](https://developers.google.com/youtube/terms/api-services-terms-of-service) exige um aviso na própria tela de envio, nos idiomas disponíveis e com o endereço aplicável ao dispositivo. O manual não substitui esse aviso. Os [requisitos mínimos](https://developers.google.com/youtube/terms/required-minimum-functionality) abrangem título, descrição e visibilidade, além de regras de exibição e interação.

A verificação da identidade visual OAuth, a aprovação de escopos, a autorização para usos específicos de dados e a auditoria de serviços de vídeo são avaliações distintas. A [política de OAuth](https://developers.google.com/identity/protocols/oauth2/production-readiness/policy-compliance) prevê suspensão ou revogação de acesso em hipóteses de declaração enganosa. O estado de um cadastro não certifica todas as funções.

## 3. Assistente e dados pessoais

O assistente conectado pode enviar mensagens, contexto e dados de vídeos ao provedor. Os [termos da API Gemini](https://ai.google.dev/gemini-api/terms) estabelecem condições de finalidade profissional ou empresarial, idade, região e modalidade do serviço. O uso das APIs exige idade mínima de 18 anos e há restrições para aplicações dirigidas a menores ou com acesso provável por esse público. No Espaço Econômico Europeu, na Suíça e no Reino Unido, os termos exigem serviços pagos para a oferta de clientes aos usuários. Na modalidade gratuita, entradas e saídas podem ser usadas para aprimoramento e passar por revisão humana, conforme a região. A distribuição para consumidores em geral não está demonstrada como compatível com essas condições.

O [aviso de privacidade](../PRIVACY.md) descreve os fluxos locais e externos, os controles disponíveis e os limites de retenção conhecidos. A autorização técnica de conta não constitui uma base jurídica geral para outras finalidades.

A [LGPD](https://www.planalto.gov.br/ccivil_03/_ato2015-2018/2018/lei/l13709.htm) distingue atividades exclusivamente acadêmicas de outros usos. O art. 4º, II, b, preserva os arts. 7º e 11 mesmo nessa hipótese. A descrição do projeto como portfólio não estabelece, por si, finalidade exclusivamente acadêmica. O art. 9º trata da identificação do responsável, do contato, da finalidade, da duração, do compartilhamento e dos direitos. O aviso identifica o controlador e o contato. A [Resolução CD/ANPD 2/2022](https://www.gov.br/anpd/pt-br/acesso-a-informacao/institucional/atos-normativos/regulamentacoes_anpd/resolucao-cd-anpd-no-2-de-27-de-janeiro-de-2022) prevê tratamento diferenciado sob condições. A eventual dispensa de encarregado mantém a obrigação de canal de atendimento. O projeto não presume esse enquadramento.

A [Lei 15.211/2025](https://www.planalto.gov.br/ccivil_03/_ato2023-2026/2025/lei/l15211.htm) trata de serviços direcionados a crianças e adolescentes ou de acesso provável por eles. O catálogo, a recomendação, o acesso a conteúdo infantil e o assistente exigem avaliação conjunta. A classificação de um vídeo pelo autor não afere a idade do espectador. A proteção do melhor interesse segue também o art. 14 da LGPD.

O [registro de controles](CONTROLES.md) distingue os requisitos aplicáveis, a evidência disponível e as lacunas da versão. Os [procedimentos de atendimento e incidentes](ATENDIMENTO.md) reúnem os critérios de resposta.

## 4. Distribuição do aplicativo

O [inventário de componentes](../THIRD-PARTY.md) identifica as bibliotecas e os programas externos. A distribuição de executáveis pode gerar obrigações de entrega de avisos, código correspondente e informações de compilação, inclusive em canais privados. A licença MIT do projeto não substitui as licenças desses componentes.

A publicação do código não constitui certificação jurídica nem aprovação das integrações. A distribuição da versão completa permanece sujeita às restrições acima.

[Condições de uso](../TERMS.md) · [Privacidade](../PRIVACY.md) · [Segurança](../SECURITY.md) · [Guias de compilação](BUILD.md)
