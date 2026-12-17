# Auditoria do atualizador · 3.10.40

17 de dezembro de 2026 · [Revisão anterior](AUDIT-3.10.39.md)

## Migração

As versões antigas fazem um GET simples e recebem 403. Compile a versão atual uma vez com `./compilar.ps1` e use o instalador em dist. O canal dispensa login. A compilação pública não contém o registro OAuth privado do mantenedor. Com `-Independente` você mantém seu próprio canal ou recompila manualmente.

## Fronteiras do serviço

- O manifesto é público. A emissão do passe temporário é aberta. O servidor verifica versão, IP, assinatura e prazo de 90 segundos no início do download. Uma troca de conexão pode exigir nova tentativa.
- O link isolado não funciona. Um programa compatível pode solicitar o passe. Não há atestado de identidade do cliente nem garantia contra redistribuição do pacote.
- A publicação usa acesso administrativo separado e chave privada de assinatura. O leitor não aceita gravações e o cliente confere assinatura, origem e SHA-256.
- O teste local simulou passe expirado, IP diferente, assinatura inválida, versão trocada, ausência de passe e versão em preparação. A compilação padrão e a do mantenedor passaram com 139 linhas PASS cada. O teste de instalação não substituiu o programa em uso.

## Pendências externas

A verificação dos escopos do Google depende do Console e da análise do provedor. Consulte o [roteiro](GOOGLE-CLOUD.md). O instalador desta versão não tem assinatura Authenticode. A assinatura do manifesto é independente. Nenhum teste modificou a conta, o histórico ou o player.
