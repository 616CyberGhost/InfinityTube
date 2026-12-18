# Revisão 3.10.39

[Versões](RELEASE-HISTORY.md) · [Mudanças](../CHANGELOG.md) · [Compilação](BUILD.md) · [Políticas](POLICIES.md) · [Segurança](../SECURITY.md)

## Observações desta revisão

17 de dezembro de 2026 · Windows x64 · [Auditoria anterior](AUDIT-3.10.38.md)

Os testes carregaram três sessões **fictícias** protegidas pelo Windows em pastas temporárias. O formato novo, o anterior e o legado foram lidos sem abrir login, usar rede ou regravar o arquivo. Os testes não verificaram renovação real, uma conta nova, consentimento externo ou gravação de atividade no serviço.

A verificação da marca e a aprovação do acesso aos dados são etapas diferentes. A revisão do código não submete nem aprova o projeto no Google Cloud. [Permissões e roteiro da demonstração](GOOGLE-CLOUD.md) e [políticas de distribuição](POLICIES.md).
