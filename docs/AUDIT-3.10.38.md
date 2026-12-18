# Revisão 3.10.38

[Versões](RELEASE-HISTORY.md) · [Mudanças](../CHANGELOG.md) · [Compilação](BUILD.md) · [Políticas](POLICIES.md) · [Segurança](../SECURITY.md)

## Observações desta revisão

17 de dezembro de 2026 · Windows x64 · [Histórico da revisão anterior](AUDIT-3.10.35.md)

- O teste de interface cobre a consulta automática com preferências antigas desligadas. Simula um novo início com pacote em cache, espera a animação terminar e verifica o aviso **Atualização pronta**, a duração de oito segundos e a supressão da repetição. A suíte verifica o ponto vermelho, o descarte e a recusa de arquivo alterado.

- O pacote inclui o manual, a cartilha e imagens de demonstração. O [guia de compilação](BUILD.md) aponta para as instruções dos dois perfis em Markdown e PDF.
