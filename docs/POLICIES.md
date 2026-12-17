# Revisão de políticas e distribuição

Referência da versão 3.10.34, 17 de dezembro de 2026. Esta é uma lista de decisões de engenharia e pendências para o operador. A finalidade acadêmica e a licença MIT não substituem as autorizações de serviços e titulares.

| Tema | Decisão antes de distribuir |
| --- | --- |
| Uso do YouTube | Conferir [termos de uso](https://www.youtube.com/t/terms), [termos da API](https://developers.google.com/youtube/terms/api-services-terms-of-service) e [políticas de desenvolvedores](https://developers.google.com/youtube/terms/developer-policies). Registrar as aprovações exigidas para a implantação. |
| Reprodução e armazenamento | Revisar downloads, extração ou separação de áudio, reprodução em segundo plano e integração fora do player oficial. Se faltar autorização, excluir essas operações da distribuição ou usar uma integração permitida, como o [player incorporado](https://developers.google.com/youtube/iframe_api_reference) nos casos compatíveis. |
| Conta e interfaces internas | Métodos internos e clientes não documentados podem ser restritos e deixar de funcionar. Priorizar a [API pública](https://developers.google.com/youtube/v3/docs). Usar escopos mínimos, consentimento e verificação conforme as [políticas OAuth](https://developers.google.com/identity/protocols/oauth2/policies). Não compartilhar projetos nem credenciais de terceiros. |
| Métricas e IA | Distinguir estimativas, dados da API e conteúdo gerado. Revisar os limites para dados derivados, armazenamento e envio ao provedor de IA. Garantir transparência e direitos de uso antes de transmitir informações ou legendas. |
| Nome e marca | Preservar autoria e independência. Avaliar o nome e a arte em conjunto conforme as [diretrizes de marca](https://developers.google.com/youtube/terms/branding-guidelines). Não presumir que um aviso ou o uso de um termo isolado resolve o risco de associação. |
| Privacidade | Identificar controlador, canal de contato, finalidade, base legal, retenção, exclusão e transferências. Validar revogação, eliminação e prazos da API. Revisar a [LGPD](https://www.planalto.gov.br/ccivil_03/_ato2015-2018/2018/lei/l13709.htm) e os [termos de dados do Google](https://developers.google.com/terms/api-services-user-data-policy). |
| Binários | Reunir avisos, licenças e fontes correspondentes às versões distribuídas, inclusive componentes transitivos e scripts exigidos pela [GPLv3 seção 6](https://www.gnu.org/licenses/gpl-3.0.html#section6). Ver [inventário](../THIRD-PARTY.md). Repositório privado não torna privada a rota pública de download. |

## Situação

O repositório separa credenciais, dados de usuários e artefatos. Não foi demonstrada autorização especial para métodos internos, extração de mídia ou redistribuição de todo o conjunto nativo. A documentação não atesta conformidade. Antes de ampliar a distribuição, valide os itens acima com os responsáveis por cada serviço e com assessoria especializada.
