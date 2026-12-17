# Auditoria técnica da versão 3.10.34

Revisão de 17 de dezembro de 2026. Escopo de código, configuração, empacotamento e distribuição. A inspeção reuniu inventário das fontes, exame dos componentes sensíveis, compilação Windows e testes automatizados. Não é uma certificação de todos os fluxos de conta, nem revisão linha a linha.

## Resultados

| Prioridade | Observação | Tratamento |
| --- | --- | --- |
| Alta | O servidor devolvia versões antigas para determinados clientes. | Canal único sem cache. Consultas reais identificadas como 3.10.30 a 3.10.34 retornaram o manifesto assinado 3.10.34. |
| Alta | O estado do instalador podia ser confundido com a versão em execução. | Comparação com a versão do processo, verificação de hash em cache e confirmação explícita. Testados pacote alterado, restauração e rejeição de retrocesso. |
| Alta | O checkout de distribuição usa configurações específicas do operador. | Nova árvore pública sem histórico privado. Identificação OAuth por ambiente e endereços opcionais. Revisão dos arquivos preparados para o Git e comparação com os valores privados conhecidos. |
| Alta, pendente | Interfaces internas, mídia, direitos e dados de terceiros. | [Revisão necessária](POLICIES.md). Autorizações e cumprimento integral das obrigações de fontes correspondentes não comprovados. |
| Alta, pendente | Distribuição de software desktop e servidor de IA. | O instalador de referência não tem Authenticode. Não tratar dados embutidos em desktop como segredos. Revisar acesso e custos no Worker de IA antes de abrir o serviço a terceiros. |
| Média, pendente | 12 avisos CS4014 de tarefas sem espera explícita em App, AppAlerts, AutomaticPaging, CardRemoval, ChannelView, NotificationsView e UploadDialog. | Verificar propagação de exceções e cancelamento ao navegar. Não alterar a ordem de execução desses fluxos sem teste funcional. |
| Baixa, pendente | CS0414 e CS0649 em WatchLayout. | Revisar campos sem uso ou atribuição em manutenção do layout. |

## Evidências reproduzíveis

- Compilação limpa da cópia pública com dependências obtidas pelos scripts. Zero erros e 14 avisos.
- 33 verificações internas, 11 do pacote, 49 de interface do atualizador e 5 de troca de instalação com arquivos simulados. Incluem dois temas, três idiomas, pacote inválido e botão Dispensar.
- Worker testado com requisições simuladas para versões diferentes, método de escrita, binário ausente e download. Doze scripts do assistente concluídos com serviços simulados. Execute [test.ps1](../test.ps1) após a [compilação](BUILD.md).
- Canal do mantenedor conferido separadamente. Pacote de 427408384 bytes. SHA-256 `c6bba7269ddac968cdb31c53a6bbf97b391264a032e186a9b0e4b7a843a01182`. O manifesto adulterado foi recusado. Esse hash identifica apenas o instalador de distribuição.

## Limites

Além da simulação pelo identificador do cliente, um processo isolado carregou cada assembly de 3.10.30 a 3.10.34 e executou os métodos de validação da assinatura e rota sobre o manifesto público. Os cinco aceitaram a versão 3.10.34. Não houve instalação em cada máquina antiga. Não foram repetidas ações reais de conta, publicação de vídeo, sincronização do histórico, testes de mídia em todos os dispositivos nem consultas pagas ao Gemini. Manter o teste de uma conta dedicada separado da validação do instalador.
