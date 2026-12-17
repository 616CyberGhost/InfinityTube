# Validação da 3.10.38

17 de dezembro de 2026 · Windows x64 · [Histórico da revisão anterior](AUDIT-3.10.35.md)

## O que foi conferido

- A distribuição com o registro de desktop e a compilação independente sem registro integrado usam os mesmos fontes. Os dois processos de compilação e teste terminaram com sucesso. Cada relatório registrou 133 linhas PASS e 14 avisos do compilador. O teste do cliente e o verificador do instalador informaram zero falhas.
- O teste de interface cobre a consulta automática com preferências antigas desligadas. Simula um novo início com pacote em cache, espera a animação terminar e verifica o aviso **Atualização pronta**, a duração de oito segundos e a supressão da repetição. A suíte verifica o ponto vermelho, o descarte e a recusa de arquivo alterado.
- O pacote inclui o manual, a cartilha e imagens de demonstração. O [guia de compilação](BUILD.md) aponta para as instruções dos dois perfis em Markdown e PDF.
- O registro do aplicativo é carregado durante a compilação autorizada ou na execução da cópia independente. O código de sincronização, os controles do histórico, o player e o servidor de IA permanecem fora das alterações funcionais desta versão.

## Antes de ampliar a distribuição

1. No Console do projeto usado na distribuição, confira **Público**, **Marca** e **Acesso a dados** separadamente. A publicação em produção e a verificação de marca podem coexistir com permissões não aprovadas. A [verificação de escopos sensíveis](https://developers.google.com/identity/protocols/oauth2/production-readiness/sensitive-scope-verification) exige documentar o que o app utiliza.
2. Compare o pedido de **LoginActionsAsync** em AccountService.cs com a lista do Console. Ele solicita youtube.readonly, youtube.force-ssl, youtube.upload e youtube. Um fluxo adicional de autorização com o parâmetro advanced ainda referencia o escopo legado http://gdata.youtube.com. Confira os fluxos em CommentsView.cs e PlaybackSession.cs, a disponibilidade de métodos documentados e o menor conjunto de permissões necessário. Uma retirada sem testes pode afetar o histórico.
3. Verifique as autorizações de mídia e obrigações das dependências na [revisão de políticas](POLICIES.md). A licença do código original e o acesso privado ao repositório de instaladores não resolvem essas pendências.
4. O instalador testado não tem assinatura Authenticode. A assinatura do manifesto fica separada. Um Worker com rota de leitura pública dá acesso ao arquivo a quem conhece o endereço, ainda que o bucket seja privado.

## Limites da validação

Os testes dos Workers usam simulações. Eles não certificam todos os fluxos de rede, logins de terceiros, aceitação de permissões ou sincronização em contas reais. Esta revisão não alterou o consentimento do projeto nem enviou uma solicitação de verificação.
