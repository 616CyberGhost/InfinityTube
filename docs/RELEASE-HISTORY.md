# Registro de versões publicadas

Data de referência 18 de dezembro de 2026. A tabela cobre a linha de distribuição com código publicado. Consulte [CHANGELOG.md](../CHANGELOG.md) para as mudanças por versão e [notas do atualizador](../update-worker/notes) para os textos apresentados no aplicativo em português, inglês e espanhol.

| Versão | Alteração principal | Distribuição |
| --- | --- | --- |
| 4.0.1 | Clique duplo no player e PiP. | Atualização pelo app a partir da 4.0.0. |
| 4.0.0 | Acesso local sem login, convites de login por ação e canal assinado por edição e instalação. | Migração única dos clientes 3.x. |
| 3.10.40 | Canal padrão pelo app, download temporário e publicação separada. | Fontes públicos e instalador no canal do projeto. |
| [3.10.39](https://github.com/616CyberGhost/InfinityTube/tree/v3.10.39) | Autorizações unificadas, guia Google Cloud e atualização separada por perfil. | Fontes e guias. Instalador de teste em arquivo privado. |
| [3.10.38](https://github.com/616CyberGhost/InfinityTube/tree/v3.10.38) | Manual, dois perfis de compilação e teste do aviso de pacote pronto. | Fontes e guias públicos. Instalador arquivado em privado. |
| 3.10.37 | Verificação automática mesmo com a preferência antiga desativada. | Canal de atualização e release privada. |
| 3.10.36 | Recuperação do contexto do assistente quando a etapa de interpretação falha. | Instalador arquivado no repositório privado. |
| 3.10.35 | Configurações com um botão de atualização e componentes no pacote completo. | Instalador arquivado no repositório privado. |
| 3.10.34 | Canal unificado, manifesto assinado e instalação por confirmação. | Primeira referência do código público. Instalador arquivado no repositório privado. |

## Manutenção

Use o [guia do canal](../update-worker/README.md) para incrementar a versão, escrever notas, assinar o manifesto e enviar o pacote. Confirme o SHA-256 do download e o manifesto servido antes de retirar a versão anterior. Guarde os instaladores anteriores no arquivo privado. Se precisar voltar ao código de uma versão anterior, compile uma nova versão com número superior.

As notas do servidor devem corresponder à versão do binário. O proxy do assistente é implantado separadamente do instalador. Registre também mudanças que passam a valer para builds anteriores conectadas ao mesmo proxy.
