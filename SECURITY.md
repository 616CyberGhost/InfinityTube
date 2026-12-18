# Segurança

A edição do mantenedor verifica Tools/client.sig antes de solicitar pacotes. A edição compilável verifica a declaração de canal incorporada. São verificações locais e não constituem atestação remota. A assinatura do cliente não substitui Authenticode.

A versão atual é a 4.0.1. Relate problemas em privado pela opção **Report a vulnerability** na aba Security do GitHub. Se indisponível, peça um canal privado ao mantenedor sem revelar detalhes sensíveis em público.

Informe versão, plataforma, impacto e reprodução mínima com dados fictícios. Nunca inclua tokens, cookies, dados de contas, arquivos de configuração locais ou credenciais.

O registro do mantenedor fica protegido por DPAPI no perfil de compilação. O cliente de computador incorporado pode ser inspecionado no binário. Não confie nele para autenticar um servidor ou proteger uma chave privada. Consulte as [políticas OAuth](https://developers.google.com/identity/protocols/oauth2/policies).

O canal usa um manifesto assinado e SHA-256. A chave privada deve permanecer fora do Git e do R2. Se perder o controle da chave, suspenda o canal, informe os usuários e distribua a nova âncora de confiança por um meio independente verificado. Não trate a assinatura do manifesto como assinatura Authenticode de um executável avulso.
