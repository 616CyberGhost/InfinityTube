# Revisão 4.0.0

Consulte o [registro de versões](RELEASE-HISTORY.md), as [mudanças](../CHANGELOG.md), os [testes de compilação](BUILD.md) e as [limitações de distribuição](POLICIES.md). Para comunicar um problema de segurança, use o [canal privado](../SECURITY.md).

## Observações desta revisão

18 de dezembro de 2026 · [Revisão anterior](AUDIT-3.10.40.md)

- A inicialização abre o início. A janela de login aparece ao solicitar operações de conta. O histórico local permanece disponível. A alteração em AccountHistory.cs encaminha a tentativa sem sessão para esse painel, sem alterar a gravação.

Não houve validação de login em contas de terceiros, aprovação de escopos pelo Google, revisão jurídica conclusiva, teste de invasão ou garantia de ausência de falhas. Leia as [pendências de distribuição](POLICIES.md).
