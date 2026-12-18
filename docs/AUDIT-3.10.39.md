# Revisão 3.10.39

Consulte o [registro de versões](RELEASE-HISTORY.md), as [mudanças](../CHANGELOG.md), os [testes de compilação](BUILD.md) e as [limitações de distribuição](POLICIES.md). Para comunicar um problema de segurança, use o [canal privado](../SECURITY.md).

## Observações desta revisão

17 de dezembro de 2026 · Windows x64 · [Auditoria anterior](AUDIT-3.10.38.md)

Os testes carregaram três sessões **fictícias** protegidas pelo Windows em pastas temporárias. O formato novo, o anterior e o legado foram lidos sem abrir login, usar rede ou regravar o arquivo. Os testes não verificaram renovação real, uma conta nova, consentimento externo ou gravação de atividade no serviço.

Conferir a declaração do projeto antes de ampliar a distribuição. A verificação da marca e a aprovação do acesso aos dados são etapas diferentes. A revisão do código não submete nem aprova o projeto no Google Cloud. Consulte [permissões e roteiro da demonstração](GOOGLE-CLOUD.md) e [políticas de distribuição](POLICIES.md).
