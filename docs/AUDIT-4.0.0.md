# Auditoria da versão 4.0.0

18 de dezembro de 2026 · [Revisão anterior](AUDIT-3.10.40.md)

## Acesso e privacidade

- A inicialização abre o início. A janela de login aparece ao solicitar operações de conta. O histórico local permanece disponível. A alteração em AccountHistory.cs encaminha a tentativa sem sessão para esse painel, sem alterar a gravação.
- O aplicativo do mantenedor inclui o registro OAuth do cliente de computador. Quem recebe esse pacote usa a própria conta. Quem compila os fontes sem registro recebe o canal oficial, mas não recebe as credenciais de desktop. Consulte [Google Cloud](GOOGLE-CLOUD.md).
- As três saídas foram criadas em pastas vazias. A revisão dos nomes dos arquivos dos pacotes e a checagem de marcadores em arquivos pequenos não identificaram sessões pessoais. O instalador não importa o perfil do mantenedor. Dados locais podem ser compartilhados entre usuários de um mesmo perfil Windows.
- O instalador do mantenedor tem SHA-256 **dca0743d57ff7a762247f612c95c38ec3b4cf4b32e06f5a36f049eb7ec7cc8c2**. A assinatura do manifesto não equivale a Authenticode.

## Canal de distribuição

O app gera a chave do perfil localmente. Nenhuma aprovação ou convite é necessário. O manifesto é público. A emissão do passe exige a declaração assinada da edição e prova por chave de instalação. O Worker verifica a assinatura do pedido, a versão, o IP, o prazo e o identificador aleatório. O servidor não comprova que o processo é o binário original. Um cliente capaz de copiar a declaração pública e reproduzir o protocolo ainda pode se cadastrar. A autorização para publicar versões é separada.

A primeira migração do protocolo 3.x exige instalar ou compilar a 4.0.0. Depois disso, a verificação ocorre no app e a instalação depende de clique. Uma edição independente precisa do próprio canal ou de recompilação. Consulte o [guia de publicação](../update-worker/README.md).

## Evidências e limites

A compilação do mantenedor, a padrão pública e a independente registraram 139 linhas PASS cada. As duas primeiras abriram o fluxo de download pelo método compilado. O Worker bloqueou o link simples e a solicitação antiga sem assinatura. A independente saiu com endereço de atualização vazio e sem declaração de canal. Os testes locais incluem repetição, revogação, expiração, troca de chave e de versão.

Não houve validação de login em contas de terceiros, aprovação de escopos pelo Google, revisão jurídica conclusiva, teste de invasão ou garantia de ausência de falhas. Leia as [pendências de distribuição](POLICIES.md).
