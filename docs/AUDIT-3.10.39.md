# Validação técnica da 3.10.39

17 de dezembro de 2026 · Windows x64 · [Auditoria anterior](AUDIT-3.10.38.md)

## Conta e acesso aos dados

O login principal, as ações e o fluxo adicional de autorização usam **DesktopScopes** em AccountService.cs. O pedido contém **youtube** e **youtube.force-ssl**. As referências a concessões antigas na leitura de sessão continuam compatíveis. Os arquivos AccountHistory.cs e AccountPlaybackHistory.cs foram preservados. A aplicação continua exigindo youtube ou a concessão legada reconhecida para a integração de histórico.

O [verificador do catálogo](../verificar-escopos.ps1) consultou o documento público da YouTube Data API v3. Os 21 métodos conferidos aceitam pelo menos um dos dois escopos. Comentários exigem youtube.force-ssl. Não há comprovação pelo catálogo da autorização para métodos internos. O escopo youtube continua necessário para o código atual do histórico e requer justificativa perante o provedor.

Os testes carregaram três sessões **fictícias** protegidas pelo Windows em pastas temporárias. O formato novo, o anterior e o legado foram lidos sem abrir login, usar rede ou regravar o arquivo. Os testes não verificaram renovação real, uma conta nova, consentimento externo ou gravação de atividade no serviço.

### Pendência externa

Conferir a declaração do projeto antes de ampliar a distribuição. A verificação da marca e a aprovação do acesso aos dados são etapas diferentes. A revisão do código não submete nem aprova o projeto no Google Cloud. Consulte [permissões e roteiro da demonstração](GOOGLE-CLOUD.md) e [políticas de distribuição](POLICIES.md).

## Compilação e testes

| Perfil | Linhas PASS no relatório | Falhas | Avisos do compilador | Canal de atualização |
| --- | --- | --- | --- | --- |
| Mantenedor | 138 | 0 | 0 | Configurado |
| Independente | 138 | 0 | 0 | Vazio por padrão |

Os relatórios incluem verificações repetidas por idioma e tema. A suíte executa os testes do cliente, a leitura do conteúdo do instalador, o fluxo local de atualização, a restauração em falha e as simulações dos serviços. Os avisos de tarefas assíncronas foram tratados ao acompanhar a execução e registrar o tipo de falha. Dois campos sem uso foram removidos. Não foram feitas alterações para suprimir avisos do compilador.

## Atualizações e assinatura

- A cópia independente sem canal não liga o temporizador e não exibe os controles de download. Atualize os fontes e recompile em outra saída. A cópia do mantenedor mantém a consulta e o botão de instalação por confirmação.
- Os leitores das versões 3.10.37, 3.10.38 e 3.10.39 aceitaram localmente o manifesto assinado, a rota e os textos traduzidos da 3.10.39. A conferência comparou o hash do pacote e rejeitou a versão adulterada.
- O novo procedimento de assinatura Authenticode é opcional. O teste com certificado ausente interrompeu a compilação quando uma impressão digital foi indicada. Não havia certificado válido disponível para testar o caminho de assinatura com sucesso. O instalador de teste está sem Authenticode.
- O pacote de teste não foi promovido ao canal de produção nesta revisão. O endereço de leitura do Worker continua acessível sem autenticação. Desligar o canal nas cópias independentes evita que sejam substituídas por padrão. O controle de acesso no servidor é uma decisão separada.
