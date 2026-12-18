# Revisão 3.10.35

[Versões](RELEASE-HISTORY.md) · [Mudanças](../CHANGELOG.md) · [Compilação](BUILD.md) · [Políticas](POLICIES.md) · [Segurança](../SECURITY.md)

## Observações desta revisão

A auditoria combina varredura do repositório, leitura de fluxos críticos, testes automatizados e requisições reais do assistente. Ela não confirma todos os caminhos do aplicativo nem conformidade jurídica integral.

- O limite de contexto e o filtro por vídeo ainda descartam ou encurtam turnos em certas conversas. Os pedidos enviados enquanto a resposta anterior está pendente recebem o assunto da pergunta anterior, mas ainda não têm o texto da resposta.

- **Corrigido na 3.10.37.** A verificação automática ocorre mesmo que as duas preferências antigas estejam desabilitadas. Um teste exercita o carregamento da janela, um disparo periódico e a parada do temporizador no fechamento. A preferência de download permanece separada da verificação.

- As tarefas sem espera e os blocos catch vazios registrados acima ainda exigem testes de navegação, notificação e upload. Os avisos por si só não demonstram uma falha em produção.
