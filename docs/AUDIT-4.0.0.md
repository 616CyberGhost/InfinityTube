# Revisão 4.0.0

[Versões](RELEASE-HISTORY.md) · [Mudanças](../CHANGELOG.md) · [Compilação](BUILD.md) · [Políticas](POLICIES.md) · [Segurança](../SECURITY.md)

## Observações desta revisão

18 de dezembro de 2026 · [Revisão anterior](AUDIT-3.10.40.md)

- A inicialização abre o início. A janela de login aparece ao solicitar operações de conta. O histórico local permanece disponível. A alteração em AccountHistory.cs encaminha a tentativa sem sessão para esse painel, sem alterar a gravação.

Não houve validação de login em contas de terceiros, aprovação de escopos pelo Google, revisão jurídica conclusiva, teste de invasão ou garantia de ausência de falhas. [Políticas de distribuição](POLICIES.md).
