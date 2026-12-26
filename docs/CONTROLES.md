# Controles de privacidade e distribuição

**InfinityTube 1.0.0 a 1.0.0 · Revisão de 19 de dezembro de 2026**

A [documentação da edição de teste](README.md) descreve o aceite no instalador. A matriz abaixo registra evidências e limites da edição analisada. A publicação dos fontes e a operação de um serviço com usuários têm requisitos diferentes. Não há comprovação de conformidade integral da distribuição conectada.

## 1. Dados por operação

| Operação | Evidência e finalidade | Condição ainda necessária |
| --- | --- | --- |
| Perfil local e recomendação | PlaybackMemory.cs, HomeDiscovery.cs e CacheStore.cs mantêm dados e preferências no PC. A posição de reprodução é independente da lista local. | Distinguir tratamento exclusivamente local dos termos enviados a terceiros. Verificar remoção em caches, históricos e cópias por conta. |
| Conta | AccountService.cs solicita youtube e youtube.force-ssl. Logout remove a sessão e o arquivo de recuperação. O registro usa a proteção do Windows. | Demonstrar a necessidade mínima de cada escopo. Distinguir encerramento local de revogação remota. Comprovar exclusão dos dados associados após cada forma de revogação. |
| Site e páginas integradas | O site informativo não contém login do app. EmbeddedServices.cs mantém um perfil local do navegador. | Identificar retenção técnica e responsabilidades de cada provedor. Considerar cookies de terceiros e a limpeza separada do navegador. |
| Assistente e pesquisa | AssistantProxy.cs e ai-proxy/src/index.js processam texto, contexto, dados de vídeo e buscas. O cache de resultados tem validade de um ou três minutos e o de vídeo pode chegar a 24 horas. | Verificar modalidade contratada, finalidade profissional, regiões, público e autorização para transmitir cada categoria. Excluir da integração dados sem permissão de compartilhamento. |
| Distribuição | A cópia pública é atualizada por recompilação. | Cada distribuidor deve informar os serviços e prazos aplicáveis à sua edição. |
| Suporte | O [aviso](../PRIVACY.md) oferece atendimento por e-mail. | Validar entrega e resposta, restringir o acesso à caixa e fixar prazo de retenção dos pedidos conforme finalidade e obrigação. |

O art. 37 da [LGPD](https://www.planalto.gov.br/ccivil_03/_ato2015-2018/2018/lei/l13709.htm) trata do registro das operações. A matriz pública não contém dados de titulares. O registro interno por fluxo precisa vincular finalidade, responsável, dados, fundamento documentado, destinatário, país, contrato, prazo, descarte e evidência de execução. Para transferências, a base de tratamento e o mecanismo do art. 33 são análises separadas, conforme a [Resolução CD/ANPD 19/2024](https://www.gov.br/anpd/pt-br/assuntos/assuntos-internacionais/transferencia-internacional-de-dados).

## 2. Serviços Google

| Ponto | Constatação na revisão | Critério de liberação |
| --- | --- | --- |
| Identidade | O Google exibe InfinityTube. O produto se chama InfinityTube. A marca consta como verificada e o acesso a dados consta como não verificado. | Identidade clara na página, consentimento e cliente. Escopos mínimos aprovados quando exigido. Alterações da marca podem exigir nova análise. |
| Privacidade | Na 1.0.0, Ajuda abre páginas dos provedores. Na 1.0.0, ProjectNotice.cs apresenta os textos locais antes de iniciar o cliente e em Ajuda. O registro por perfil não identifica a pessoa que aceitou. | Aviso acessível antes do uso, aceite prévio e acesso permanente. Mudanças de finalidade exigem informação e autorização aplicável. |
| Reprodução e histórico | Há reprodução nativa, extração de mídia e uso de interfaces internas. | Permissão expressa para interfaces não documentadas ou substituição por fluxos permitidos. O êxito de uma chamada não estabelece autorização. |
| Mídia e métricas | Há salvamento local, áudio separado e estimativas externas. | Restrições específicas para cópia, áudio, player oculto, atribuição e dados derivados. A oferta exige permissão efetiva ou retirada dos fluxos incompatíveis da distribuição. |
| Envio | UploadDialog.cs expõe título, descrição e visibilidade. AccountActions.cs envia público infantil e visibilidade. Na 1.0.0 faltavam aviso e validação em bytes. A 1.0.0 apresenta aviso em três idiomas e bloqueia descrições acima de 5.000 bytes em UTF-8. | Aviso no mesmo diálogo do botão, em português, inglês e espanhol, com link de desktop aplicável. Validação de 5.000 bytes em UTF-8, controle de visibilidade e classificação de público. |
| Público | Há acesso a conteúdo infantil e assistente conectado no mesmo produto. | Avaliar acesso provável por menores, deveres de proteção e regras dos provedores. Uma etiqueta etária ou a opção de vídeo infantil isoladamente não demonstra adequação. |

Fontes oficiais pertinentes incluem os [termos de API, seção 9.1](https://developers.google.com/youtube/terms/api-services-terms-of-service), [requisitos mínimos de interface](https://developers.google.com/youtube/terms/required-minimum-functionality), [políticas do YouTube](https://developers.google.com/youtube/terms/developer-policies), [política de dados Google](https://developers.google.com/terms/api-services-user-data-policy), [requisitos de identidade](https://developers.google.com/identity/protocols/oauth2/production-readiness/brand-verification) e [termos da API Gemini](https://ai.google.dev/gemini-api/terms).

## 3. Evidências de distribuição

A [auditoria 1.0.0](AUDIT-1.0.0.md), a [revisão 1.0.0](AUDIT-1.0.0.md) e a [revisão 1.0.0](AUDIT-1.0.0.md) se aplicam às respectivas edições. A licença do código original não resolve as obrigações das dependências. O [inventário de componentes](../THIRD-PARTY.md) identifica os itens. A disponibilidade dos fontes correspondentes, avisos e scripts exigidos para cada binário precisa ser demonstrada para cada pacote.

[Políticas aplicáveis](POLICIES.md) · [Atendimento e incidentes](ATENDIMENTO.md) · [Configuração de conta](GOOGLE-CLOUD.md)
