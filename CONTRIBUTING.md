# Contribuir

1. Leia o [guia de compilação](docs/BUILD.md), a [arquitetura](docs/ARCHITECTURE.md) e a [revisão de políticas](docs/POLICIES.md).
2. Faça uma alteração por branch. Inclua o caso que falhava, o comportamento esperado e um teste reproduzível. Mantenha os textos de interface nos três idiomas.
3. Rode `./test.ps1` após compilar. Informe ambiente, resultados, avisos novos e limitações. Não faça ações em contas reais durante testes automatizados.
4. Confira `git diff --cached`. Envie apenas fontes, recursos necessários, documentação e testes. Não envie dados do perfil, credenciais, executáveis, históricos ou logs pessoais.
5. Abra um pull request indicando origem e licença de qualquer recurso novo. Contribua apenas com material que possa licenciar sob os termos do projeto.

Para problemas sensíveis, use o [canal de segurança](SECURITY.md).

## Relatos de segurança

Use **Security → Report a vulnerability** no GitHub, quando disponível. Se a opção estiver ausente, solicite um canal privado sem divulgar a falha. Informe versão, ambiente, impacto e reprodução mínima com dados fictícios. Exclua cookies, tokens, arquivos de sessão e dados de contas do relato.

## Testes de interface

Confira os dois temas e os três idiomas. Separe alterações de reprodução, autenticação e distribuição. Para ações de conta, use um perfil de teste autorizado e confirme o resultado no serviço externo.
