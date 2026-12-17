# Manual do InfinityTube

Guia da versão 3.10.37 para Windows x64. A [cartilha ilustrada](cartilha-infinitytube.pdf) cobre a abertura, o uso cotidiano e as atualizações. O [guia de compilação](BUILD.md) é para quem constrói sua própria versão.

## Abrir e entrar

Abra a build oficial fornecida pelo mantenedor. A interface oferece português, inglês e espanhol. Use **Configurações** para ajustar idioma, aparência, atalhos e pastas. O controle de tema no cabeçalho alterna claro e escuro. As setas do cabeçalho voltam e avançam na navegação.

Para usar funções da conta, abra o menu do perfil, selecione **Entrar** e autorize o InfinityTube no navegador com sua conta Google. Na build oficial, o mantenedor já configurou o registro OAuth. Busca pública, reprodução disponível e biblioteca local podem ser usadas sem entrar. Sair da conta e revogar a autorização no Google são ações distintas. Consulte a [política de privacidade](../PRIVACY.md).

## Encontrar vídeos

| Seção | O que fazer |
| --- | --- |
| Início | Veja sugestões baseadas no consumo local, como histórico deste PC, favoritos, downloads e buscas. O histórico da conta pode continuar pausado. |
| Pesquisa | Digite no campo superior para ver buscas recentes locais e sugestões. Use o relógio para reconhecer uma busca recente e a lupa para reconhecer uma sugestão. Remova um termo com o X da linha ou use **Limpar tudo**. |
| Resultados | Use o botão de filtros para restringir por tipo, duração, data, características ou prioridade, conforme as opções disponíveis. |
| Shorts, canais e inscrições | Abra a seção correspondente na barra lateral ou no resultado de pesquisa. Em **Inscrições**, navegue pelos canais acompanhados e pelos vídeos recentes. |
| Notificações | Use o sino para abrir avisos de inscrições, respostas identificadas e downloads. Filtre por categoria, marque como lido ou recarregue. |

## Reproduzir

Abra um cartão para chegar ao player. Os controles incluem reprodução, pausa, progresso, volume, velocidade, legendas, tela cheia e janela compacta. Qualidade, legendas e capítulos dependem do vídeo. Clique num capítulo da barra ou na lista para avançar até ele. O botão de transmissão procura dispositivos compatíveis na rede. No modo de janela compacta, os controles aparecem sobre o vídeo.

O painel **Próximos vídeos** sugere conteúdo a partir do uso local. Ao abrir um vídeo de uma playlist, o painel usa a sequência daquela playlist. A descrição, os comentários disponíveis, as reações e as opções de compartilhamento ficam abaixo do player. A contagem de deslikes pode ser uma estimativa. Use as opções dos comentários para ordenar ou traduzir quando disponíveis.

## Organizar e salvar

- **Favoritar** guarda o vídeo na biblioteca deste PC. O submenu de playlists permite pesquisar as listas da conta, adicionar ou tirar o vídeo e usar **Assistir mais tarde**. A marca ao lado de uma entrada indica que o vídeo já está nela. Criar ou excluir uma playlist da conta exige login. Confira a confirmação antes de excluir.
- **Salvar neste PC** oferece formatos de vídeo e áudio quando disponíveis e permitidos. O botão indica quando apenas o vídeo, apenas o áudio ou ambos já estão no PC. Use a seção de downloads para acompanhar o andamento ou localizar os arquivos. Uma opção desabilitada pode indicar que o arquivo já existe.
- **Histórico** tem áreas separadas para conta e itens assistidos neste PC. Os controles da conta ficam nessa página. Quando ativo e disponível, o histórico da conta pode receber os vídeos assistidos no app. Pausar essa área preserva a gravação local. Ao limpar uma lista, confira qual área está aberta.
- **Playlists**, **Favoritos**, **Seus vídeos** e **Seu canal** ficam no menu de perfil ou na seção **Você**. As listas de conta podem exigir conexão. A disponibilidade da área de gerenciamento depende do canal ativo.

## Enviar um vídeo

1. Selecione **Criar** e clique na área da janela para escolher o arquivo ou arraste um vídeo compatível.
2. Confira o título, a descrição, o público e as opções disponíveis no formulário. É possível indicar a visibilidade, escolher playlists e anexar uma miniatura válida. Sem arquivo próprio, o serviço pode gerar uma miniatura a partir do vídeo.
3. Confirme o envio e acompanhe a barra. O envio termina antes do processamento remoto. A reprodução da prévia e o link dependem do estado do vídeo no serviço.
4. Confira o resultado em **Seus vídeos** ou em **Seu canal**, conforme a visibilidade. A exclusão de vídeos e playlists pode afetar a própria conta.

## Usar o assistente

Abra o ícone do assistente. Com rede, é possível pedir ajuda sobre o app, pesquisar assuntos, consultar informações públicas de um vídeo, resumir ou gerar uma descrição. Peça **fontes** para conferir as referências quando elas existirem. Para retomar um tema, continue na mesma conversa. Ao mudar de vídeo ou em conversas longas, cite o assunto se precisar recuperar algo antigo. A disponibilidade de resumo depende das informações, legendas e análise possíveis. Datas e horários usam o relógio e o fuso fornecidos pelo app. Offline, as respostas locais cobrem instruções e funções básicas. Evite enviar dados sensíveis.

## Atualizar com segurança

![Aviso de atualização do InfinityTube](img/atualizacao-pronta.png)

A versão 3.10.37 verifica na abertura e a cada seis horas. Use o botão **Verificar atualizações** para consultar imediatamente. O ponto vermelho indica uma versão nova, e o aviso identifica se o pacote está disponível ou pronto. Abra o ícone de atualização para ver a versão, a data e as notas. Clique em **Instalar** para autorizar a troca e a reabertura do aplicativo. O download automático segue a preferência salva. Quem desativou a verificação em uma build antiga pode usar o botão manual uma primeira vez para chegar à 3.10.37.

![Janela de confirmação do instalador](img/confirmar-instalacao.png)

## Se algo falhar

| Situação | Ação |
| --- | --- |
| Falha de conexão ou atualização | Verifique sua rede e use **Verificar atualizações**. O app repete verificações silenciosas após falhas temporárias. |
| Login indisponível em build própria | Abra a compilação com o cliente OAuth conforme o [guia de compilação](BUILD.md). |
| Reprodução indisponível | Confira se o vídeo está acessível, se a sessão está ativa quando exigida e se a rede funciona. Experimente outro vídeo para identificar se o erro é geral. |
| Assistente não recuperou uma referência | Reenvie a pergunta com o assunto ou título. |
| Relatar um erro | Informe versão, idioma, página e passos. Consulte a [política de segurança](../SECURITY.md) para problemas sensíveis. |

Consulte as [condições de uso](../TERMS.md), [privacidade](../PRIVACY.md), [licenças](../THIRD-PARTY.md) e [mudanças por versão](../CHANGELOG.md).
