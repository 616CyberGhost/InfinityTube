# Manual do InfinityTube

**4.0.1** · Windows x64 · 18 de dezembro de 2026

Este manual acompanha a [cartilha ilustrada em PDF](cartilha-infinitytube.pdf). Os dois guias usam os nomes da interface em português. As imagens mostram os controles do aplicativo em ambiente de demonstração, com exemplos fictícios e sem conta conectada. A aparência varia conforme o tema, o tamanho da janela e o conteúdo.

## Sumário

- [01. Instalar e começar](#01-instalar-e-começar)
- [02. Conta, acesso e perfil](#02-conta-acesso-e-perfil)
- [03. Menu e navegação](#03-menu-e-navegação)
- [04. Início e recomendações](#04-início-e-recomendações)
- [05. Pesquisa e sugestões](#05-pesquisa-e-sugestões)
- [06. Pesquisar por voz](#06-pesquisar-por-voz)
- [07. Resultados e filtros](#07-resultados-e-filtros)
- [08. Player e fila de reprodução](#08-player-e-fila-de-reprodução)
- [09. Imagem, som e legendas](#09-imagem-som-e-legendas)
- [10. Miniplayer, tela cheia e TV](#10-miniplayer-tela-cheia-e-tv)
- [11. Descrição, reações e links](#11-descrição-reações-e-links)
- [12. Comentários e respostas](#12-comentários-e-respostas)
- [13. Favoritos, Gostei e playlists](#13-favoritos-gostei-e-playlists)
- [14. Criar e administrar playlists](#14-criar-e-administrar-playlists)
- [15. Histórico local e da conta](#15-histórico-local-e-da-conta)
- [16. Downloads e modo offline](#16-downloads-e-modo-offline)
- [17. Canais, inscrições e avisos](#17-canais-inscrições-e-avisos)
- [18. Seu canal e Seus vídeos](#18-seu-canal-e-seus-vídeos)
- [19. Selecionar um vídeo para envio](#19-selecionar-um-vídeo-para-envio)
- [20. Detalhes e miniatura](#20-detalhes-e-miniatura)
- [21. Público e visibilidade](#21-público-e-visibilidade)
- [22. Acompanhar o envio e a prévia](#22-acompanhar-o-envio-e-a-prévia)
- [23. Conversar com o assistente](#23-conversar-com-o-assistente)
- [24. Resumos, pesquisa e modo local](#24-resumos-pesquisa-e-modo-local)
- [25. Configurar o aplicativo](#25-configurar-o-aplicativo)
- [26. Atualizar e instalar](#26-atualizar-e-instalar)
- [27. Verificar a atualização](#27-verificar-a-atualização)
- [28. Dados, limpeza e privacidade](#28-dados-limpeza-e-privacidade)
- [29. Atalhos do teclado](#29-atalhos-do-teclado)
- [30. Resolver problemas](#30-resolver-problemas)

## 01. Instalar e começar

O instalador do mantenedor inclui o aplicativo, os componentes de reprodução, os recursos de voz e os guias. O acesso à conta depende da autorização do Google.

![Login em Configurações antes de conectar uma conta](img/conta.png)

### Primeira abertura
1. No Windows x64, feche outras cópias do InfinityTube. Execute o instalador recebido do mantenedor. Confira o destino e escolha se deseja criar um atalho na área de trabalho.
2. Clique em **Instalar** e aguarde a conclusão. Deixe **Abrir InfinityTube ao concluir** marcado para iniciar imediatamente e clique em **Concluir**.
3. A abertura leva ao **Início**. A busca pública, a reprodução disponível, os favoritos locais e os downloads permitidos funcionam sem login. Ações de conta abrem um convite que pode ser fechado.

### O que precisa estar instalado
Use o .NET Framework 4.8. As páginas integradas também precisam do WebView2 Runtime. Disponha de espaço para o programa, os arquivos temporários e os vídeos que pretende salvar.

### Onde encontrar os guias
Na pasta do programa, abra **docs**. O PDF funciona sem internet. O manual em Markdown também pode ser lido em um editor de texto. Mantenha a pasta de imagens ao lado dele.

> **Veio do GitHub?** O repositório contém código para compilar localmente. Para criar uma cópia pelo código, consulte o [guia de compilação](https://github.com/616CyberGhost/InfinityTube/blob/main/docs/BUILD.md).

## 02. Conta, acesso e perfil

Você pode pesquisar, assistir a conteúdo público disponível e organizar a biblioteca do computador sem conectar uma conta.

### Conectar o canal correto
1. Use **Fazer login** na lateral ou **Configurações → Conta → Fazer login com o Google**.
2. No navegador, escolha a conta, confira as permissões e conclua a autorização. Volte ao InfinityTube e confira o nome exibido em **Conta**.
3. Abra o perfil e use **Ver seu canal**. Se gerenciar mais de um canal, verifique a identidade antes de comentar, alterar playlists ou enviar vídeos.

### Trocar de conta ou sair
**Alternar conta** inicia a escolha de outra conta. **Sair** encerra a sessão do aplicativo neste perfil do Windows. Confira a conta ativa também nas páginas abertas no navegador. Elas podem manter uma sessão separada.

### Se o app pedir autorização novamente
A sessão é guardada no computador. Uma permissão ausente, expirada ou revogada pode exigir novo consentimento. Use a opção de autorização exibida pela função e escolha o mesmo canal. Se o navegador não concluir, confira a conexão e retorne ao convite do aplicativo.

> **Permissões da conta.** O aplicativo solicita acesso para gerenciar a conta e realizar ações como publicar comentários. Se o Google indicar que o acesso não foi verificado, interrompa o login e consulte o responsável pela distribuição. Você pode continuar sem conta.

## 03. Menu e navegação

O cabeçalho permanece acessível nas páginas principais. Use as setas no alto à esquerda para voltar e avançar. Clique no logotipo para ir ao Início.

![Cabeçalho com navegação, pesquisa, ações e perfil](img/topo.png)

### Abra uma área
- **Menu** expande ou recolhe a lateral. **Você** reúne Seu canal, Histórico, Playlists, Assistir mais tarde, Vídeos com Gostei, Favoritos, Seus vídeos e Downloads.
- **Shorts** abre vídeos curtos. Em **Explorar**, procure Hype, Shopping, Música, Filmes, Ao vivo, Jogos, Notícias, Esportes, Cursos e Podcasts. Algumas opções iniciam uma consulta ou abrem um serviço externo.
- **Mais do YouTube** dá acesso a Premium, Studio, Music e Kids. Os serviços têm seus próprios requisitos de conta e acesso.
- **Ajuda** inclui histórico de denúncias, suporte, envio de feedback, termos e privacidade.

![Menu lateral de navegação no tema escuro](img/lateral.png)

### Reconheça os ícones
A lupa pesquisa e o microfone inicia a busca por voz. À direita estão **Criar**, transmissão, downloads, assistente, notificações, configurações e perfil. Passe o mouse sobre o botão para ver a dica. Nas cópias com canal de atualização, as setas circulares no topo permitem verificar novidades.

> **Janelas flutuantes.** Use o X ou Esc para fechar uma janela de consulta. Em um formulário, confira o que já foi salvo antes de sair.

## 04. Início e recomendações

A página inicial usa os interesses registrados no computador. Você pode continuar recebendo sugestões com o histórico da conta pausado.

### Como orientar a seleção
- Pesquise um assunto e assista aos vídeos que interessam. O app considera pesquisas recentes, vídeos assistidos localmente, favoritos e downloads.
- Ao encontrar uma sugestão indesejada, use o **X** do cartão quando disponível. Essa escolha ajuda a reduzir recomendações semelhantes. Ela não remove o vídeo do canal.
- A seleção procura variar os resultados e evitar itens já consumidos. Vídeos republicados com outros identificadores ou pouca oferta para o tema podem levar a sugestões parecidas.

### Por que a página parece igual
O app reaproveita uma seleção em cache enquanto as fontes locais permanecem iguais. Voltar ao Início várias vezes pode mostrar a mesma grade. Ao buscar, assistir, favoritar ou salvar novos itens, você altera os sinais usados na próxima seleção.

### Próximos vídeos
Ao abrir um vídeo avulso, confira o painel à direita. Use a rolagem própria ou o botão de menu para recolher e reabrir o painel. Se entrou por uma playlist, a sequência segue essa lista. Abra o vídeo por uma busca comum para sair desse contexto.

> **Primeiro uso.** Se a página tiver poucos itens, comece pela barra de pesquisa ou por Explorar. Os controles do histórico da conta ficam em Você → Histórico.

## 05. Pesquisa e sugestões

Pressione **Ctrl + L** para levar o cursor à pesquisa. Digite o termo e use Enter ou a lupa. Também é possível colar um link de vídeo reconhecido.

![O relógio identifica buscas anteriores e a lupa indica sugestões](img/busca.png)

### Escolher e corrigir
Use as setas para cima e para baixo para destacar uma linha. Enter confirma a escolha. Esc fecha as sugestões. Ao editar o texto, o aplicativo procura termos locais que contêm o trecho digitado e pode consultar novas sugestões pela rede.

### O que fica neste computador
O relógio identifica uma pesquisa recente. O app guarda até 30 termos distintos e exibe até oito correspondências recentes por vez. Uma pesquisa repetida volta ao topo. A lupa identifica sugestões de busca.

- **X** remove só aquele termo da lista local.
- **Limpar tudo** apaga a lista inteira de buscas locais, inclusive os termos ocultos pelo texto atual. O histórico de vídeos permanece separado.

> **Privacidade.** O app guarda a lista de pesquisas no PC. Obter sugestões e resultados envolve enviar a consulta ao serviço. Para conferir a atividade registrada pelo Google, use [Minha Atividade](https://myactivity.google.com/product/youtube).

## 06. Pesquisar por voz

O reconhecimento de fala ocorre no computador. Para buscar os vídeos do texto reconhecido, conecte-se à internet.

![Pesquisa por voz com seletor de idioma, campo de revisão e microfone](img/voz.png)

### Ditar e confirmar
1. Abra o **microfone** do cabeçalho. Escolha Português (Brasil), English (United States) ou Español conforme a língua que vai falar.
2. Clique em **Iniciar microfone**. Espere a indicação de escuta e fale uma consulta curta. Na primeira utilização, a preparação do reconhecimento pode levar alguns instantes.
3. Use **Parar e reconhecer**. Revise o texto. Corrija nomes, números e termos técnicos antes de pesquisar.
4. Clique em **Pesquisar** ou pressione Enter. A consulta segue para o campo principal.

> **Se não ouvir sua voz.** Confira a entrada de áudio escolhida no Windows e a permissão de microfone para aplicativos de desktop. Se a transcrição estiver errada, teste o idioma da fala antes de trocar o idioma dos menus.

## 07. Resultados e filtros

Os atalhos **Tudo**, **Shorts**, **Vídeos**, **Enviados recentemente** e **Ao vivo** mudam a pesquisa com um clique. Para ver todas as opções, abra **Filtros**.

![Painel de filtros com as cinco colunas disponíveis](img/filtros.png)

### Um critério por vez
Cada escolha substitui o filtro anterior e fecha a janela. Para recomeçar, clique em **Tudo**. Clicar novamente em uma opção ativa também remove a seleção. Uma consulta diferente começa sem o filtro anterior.

- **Tipo** mostra vídeos, Shorts, canais, playlists ou filmes.
- **Duração** separa menos de 3 minutos, de 3 a 20 minutos e mais de 20 minutos.
- **Data do upload** permite hoje, esta semana, este mês ou este ano.
- **Características** inclui ao vivo, 4K, alta definição, legendas/CC, Creative Commons, 360°, VR180, 3D ou HDR.
- **Prioridade** alterna relevância e popularidade.

> **Exemplo.** Para achar um curso longo com legendas, escolha duração acima de 20 minutos e confira o CC no vídeo. Escolher depois Legendas/CC substituiria a duração.

## 08. Player e fila de reprodução

Abra a miniatura ou o título de um vídeo. Mova o ponteiro sobre a imagem para exibir os controles. Eles se recolhem durante a reprodução.

![Barra do player em repouso, com tempo, som e ferramentas](img/player.png)

### Controlar a reprodução
- **Clique simples ou duplo** na imagem para pausar ou continuar uma vez. Funciona também no miniplayer, sem sair dele. Use **F** para tela cheia.
- **K ou Espaço** pausa e continua. Os botões centrais permitem voltar ou avançar 10 segundos e trocar de vídeo.
- Arraste o indicador na barra para escolher um ponto. Os números de **0 a 9** levam de 0% a 90% da duração. Use Home para voltar ao começo.
- Passe o ponteiro sobre o **alto-falante** para ajustar o volume. Clique nele para silenciar ou restaurar o som.
- O app guarda periodicamente a posição de vídeos com duração conhecida. Quando há posição salva, pode retomar de onde parou. Ao chegar ao fim, o ponto salvo retorna ao início.

### Decidir o que vem depois
Ative **Reprodução automática** na engrenagem para seguir a fila. Use **Shift + N** e **Shift + P** para avançar ou voltar na sequência. O botão de repetição alterna entre desligado, repetir uma vez e avançar, ou repetir continuamente.

### Estreias, transmissões e cartões
Confira o horário local de uma estreia enquanto aguarda. Em uma transmissão ao vivo, a duração e a navegação podem ser limitadas. Cartões de outros vídeos aparecem no intervalo definido quando o player recebe esses dados. Clique para abrir o destino.

> **Fila de playlist.** Para ouvir um álbum em ordem, abra a playlist antes de escolher a faixa e confira o painel Próximos na playlist.

## 09. Imagem, som e legendas

A engrenagem do player ou a tecla **S** abre os ajustes do vídeo em reprodução. A engrenagem do cabeçalho configura o aplicativo.

### Qualidade e velocidade
Escolha uma resolução em **Qualidade**. A lista depende do vídeo e do dispositivo. Se a imagem engasgar, teste uma resolução menor. Para definir a preferência dos próximos vídeos, use Configurações → Reprodução.

Em **Velocidade da reprodução**, escolha de 0,25× até 4× em passos de 0,25. **Normal** equivale a 1×. A tecla V avança pela sequência. Em velocidades altas, teste primeiro com a qualidade reduzida.

### Áudio e temporizador
**Volume estável** suaviza mudanças de intensidade. Experimente **Intensificador de vozes** em falas baixas. Desligue os efeitos se preferir o áudio original. Em **Timer de suspensão**, escolha 15, 30, 45 ou 60 minutos para pausar o vídeo. Use **Desativado** para cancelar.

### Legendas e capítulos
1. Use **CC** ou **C** para alternar as legendas. Passe o ponteiro em CC ou abra **Legendas/CC** na engrenagem para escolher uma faixa disponível. O app prioriza o idioma da interface e faixas oficiais quando possível.
2. Passe o mouse sobre a barra para identificar capítulos. As divisões e o preenchimento roxo mostram o andamento em vídeos segmentados.
3. Pressione **B** e escolha um título. Use **[** e **]** para o capítulo anterior ou seguinte. A lista também pode aparecer na descrição.

> **Controle ausente.** Cada vídeo oferece faixas, qualidades e capítulos diferentes. Em uma página integrada, os controles podem ser os do próprio serviço.

## 10. Miniplayer, tela cheia e TV

Escolha o modo conforme o lugar onde quer continuar assistindo. A tecla **F10** muda a janela do aplicativo e **F** ou **F11** amplia o vídeo.

### Janela compacta
- Com o vídeo tocando, use **I** ou o ícone do miniplayer. Mova a janela pela área livre e arraste uma borda para redimensioná-la.
- Passe o mouse sobre a imagem para mostrar os controles. Pause, avance, recue, ajuste volume e velocidade ou mude a repetição.
- Para voltar à página do vídeo, use o botão de restaurar, clique duas vezes na área livre ou pressione Esc. Fechar o miniplayer com **Shift + I** também devolve a reprodução ao app.

### Enviar à televisão
1. Ligue a TV e conecte-a à mesma rede do computador. Abra o aplicativo de vídeo compatível na TV.
2. Comece a reproduzir um vídeo online no InfinityTube. Clique em **Transmitir** ou pressione **T**. Sem vídeo ativo os dispositivos podem ficar desabilitados.
3. Escolha a TV e aguarde a confirmação. Continue pelo controle remoto da televisão.

### Se a conexão pedir um código
Abra o YouTube na TV, entre em **Configurações → Vincular com código da TV** e consulte o código. No InfinityTube, escolha **Conectar com código da TV**, digite os números e clique em **Conectar e reproduzir**. O vínculo pode ser lembrado neste PC.

> **Privacidade.** Confira o nome da TV antes de transmitir. Redes de convidados podem impedir que um dispositivo descubra o outro.

## 11. Descrição, reações e links

A faixa abaixo do vídeo dá acesso ao canal, à inscrição, aos votos, às listas, aos arquivos e aos detalhes do conteúdo.

![Ações disponíveis abaixo do vídeo](img/acoes.png)

### Ler e interagir
Clique no canal para visitar sua página. **Inscrever-se** passa a acompanhar o canal conectado. Os polegares registram sua avaliação quando o serviço autoriza. Abra **Descrição** para ler o texto e navegar pelos capítulos disponíveis. Se faltar texto, **Gerar descrição** pode produzir uma versão para leitura. Ela não edita a publicação do autor.

### Compartilhar
![Janela de compartilhamento com link de demonstração](img/compartilhar.png)

Use **Copiar** para colar o endereço em outra conversa. As setas revelam mais destinos, como e-mail, WhatsApp, Facebook, X, Reddit, Pinterest e LinkedIn. Confira o destinatário no serviço aberto. **Incorporar → Copiar código** fornece o trecho para um site que aceite o player.

> **Métricas.** Visualizações e inscritos podem estar arredondados. Deslikes podem ser estimativas. Uma contagem ausente ou em atualização não comprova que o vídeo não recebeu votos.

## 12. Comentários e respostas

Abra **Comentários** abaixo do player. A lista depende da permissão do canal e da disponibilidade da conversa para aquele vídeo.

### Ler uma conversa
1. O botão de ordenação indica a próxima ação. Clique em **Mais recentes** para ver primeiro os novos comentários. Depois, **Mais relevantes** volta à ordem por relevância.
2. Clique em **Ver respostas** para expandir uma conversa. Use **Carregar mais respostas** quando houver outra página e **Ocultar respostas** para recolher. Ao fim da lista, peça mais comentários quando a opção estiver disponível.
3. Clique no nome do autor para abrir o canal. Use **Copiar comentário** para levar o texto à área de transferência.

### Traduzir e responder
- **Traduzir comentário** consulta um serviço externo. Clique em **Mostrar comentário original** para desfazer a troca na tela. Se houver um limite temporário, tente novamente mais tarde.
- Entre na conta correta. Para publicar, digite no campo geral ou clique em **Responder** abaixo da mensagem. Use o seletor de emojis se quiser.
- **Enter** envia e **Shift + Enter** quebra a linha. Use **Cancelar** para fechar o rascunho de resposta. Revise o texto antes de enviar.
- Quando a lixeira aparecer em um comentário seu, ela permite excluir o comentário da conta. Os polegares avaliam a mensagem. A estimativa de deslikes em comentários usa a proporção do vídeo.

> **Sem comentários.** Se a seção estiver desativada, tente outro vídeo para distinguir uma restrição da publicação de uma falha de conexão.

## 13. Favoritos, Gostei e playlists

Escolha onde quer encontrar o vídeo depois. O texto roxo no player indica um vínculo já identificado pelo app.

![Menu Favoritar com opção local e submenu da conta](img/favoritar.png)

### Salvar neste perfil do Windows
Abra **Favoritar → Favoritos locais**. Confira em **Você → Favoritos**. Para retirar o vídeo, escolha **Remover dos Favoritos** ou use o X do cartão. **Limpar favoritos** esvazia a lista local imediatamente.

### Adicionar a uma lista da conta
Passe o ponteiro sobre **Adicionar a playlist**. No submenu, escolha **Assistir mais tarde** ou pesquise pelo nome de uma playlist. Role a lista para ver mais. Clique em uma opção para marcá-la. Clique de novo para tirar o vídeo daquela lista. O menu permite fazer várias escolhas.

### Entender o rótulo do botão
- **Favoritar** indica que o app ainda não identificou um vínculo.
- **Em playlist** inclui Assistir mais tarde e listas comuns quando o vídeo não é favorito local.
- **Favoritado** tem prioridade sempre que houver um favorito local, mesmo com outras listas marcadas.

> **Vídeos com Gostei** reúne avaliações positivas da conta. Favoritar, avaliar e salvar um arquivo no computador são ações independentes.

## 14. Criar e administrar playlists

Em **Você → Playlists**, confira a quantidade de listas e os cartões com título, número de vídeos e capa quando disponível. Uma lista vazia pode mostrar só o ícone.

### Criar sem sair do vídeo
1. Abra **Favoritar → Adicionar a playlist → Criar playlist**. Digite um nome de até 150 caracteres no campo do submenu.
2. Escolha **Privada**, **Não listada** ou **Pública**. A primeira restringe o acesso, a segunda permite acesso por link e a terceira torna a lista pública.
3. Use a marca de confirmação para criar e incluir o vídeo. O X ao lado do campo cancela a edição. Aguarde a confirmação da conta e confira se o vídeo ficou marcado.

### Ver, pesquisar e reproduzir
No submenu, digite parte do nome para filtrar. Esc limpa uma pesquisa preenchida. Na página Playlists, clique em **Ver playlist** e abra um item. O painel de próximos vídeos acompanha a sequência da lista. Mixes automáticos podem depender da disponibilidade de uma faixa inicial.

### Retirar um vídeo ou excluir a lista
Desmarque uma playlist no menu do player para retirar apenas o vídeo. O **X ao lado do nome da playlist** solicita a exclusão da própria lista. No submenu, confirme ali mesmo ou cancele. Na grade, confira o nome na janela de confirmação.

> **Limpar playlists** exclui permanentemente as playlists próprias elegíveis da página após confirmação. Confira a quantidade. Os vídeos originais dos canais continuam publicados. Listas especiais ou de terceiros podem não oferecer exclusão.

## 15. Histórico local e da conta

Abra **Você → Histórico**. Confira qual aba está selecionada antes de remover qualquer registro. A pesquisa recente tem controles próprios no campo de busca.

![Histórico com a aba deste computador selecionada e a lista vazia](img/historico.png)

### Assistidos neste PC
A lista local reúne vídeos assistidos neste perfil do Windows. Use o X para remover uma entrada. **Limpar histórico** nessa aba esvazia a lista local de imediato. A conta e os arquivos baixados ficam preservados. A posição de reprodução é guardada separadamente.

### Histórico da conta
1. Conecte-se e selecione **Histórico da conta**. Se aparecer **Autorizar histórico** ou **Reconectar conta**, conclua a autorização do mesmo canal no navegador.
2. Confira a ação indicada. **Pausar histórico da conta** aparece quando o registro está ativo. **Retomar histórico da conta** volta a permitir o registro. Aguarde o retorno do serviço antes de clicar de novo.
3. Com o histórico ativo, a reprodução online pode ser registrada localmente e na conta. Abra essa aba para conferir o registro remoto. A sincronização pode levar tempo ou falhar.
4. Use o X da entrada para removê-la da conta. **Limpar histórico da conta** pede confirmação e só fica disponível com o histórico ativo e itens carregados.

> **Quando a conta está pausada**, o histórico local continua funcionando. Uma entrada em Assistidos neste PC, sozinha, não confirma o registro em outros dispositivos.

## 16. Downloads e modo offline

Use **Salvar neste PC** para guardar uma cópia quando tiver autorização para isso. Favoritos e playlists guardam referências ao vídeo.

![Downloads com abas de arquivos e histórico, seletor de qualidade e pasta](img/downloads.png)

### Baixar e acompanhar
1. No player, escolha **Vídeo (MP4)** ou **Somente áudio (MP3)**. Para baixar por link, abra **Downloads**, cole o endereço de um vídeo, escolha a qualidade máxima e clique em **Baixar vídeo**.
2. Acompanhe a fila, a barra e a finalização. **Cancelar** interrompe uma tarefa ativa. Se a transferência falhar, confira a rede, a pasta e o espaço antes de tentar novamente.
3. Em **Arquivos neste PC**, escolha **Reproduzir arquivo**. Quando houver dois formatos, selecione áudio ou vídeo. Use **Abrir pasta** para localizar os arquivos no Windows.

### Interpretar o botão
**Vídeo salvo** indica só o MP4. **Áudio salvo** indica só o MP3. **Salvo** destacado indica os dois. Uma opção já baixada fica apagada. Procure a cópia existente antes de excluí-la para baixar outra.

### Trocar de pasta e limpar
Em **Configurações → Neste computador**, clique em **Escolher pasta**, selecione o destino e clique em **Salvar**. Confira os arquivos anteriores na pasta antiga. O histórico permite localizar registros e tentar baixar novamente.

> **Excluir arquivo** move a cópia para a Lixeira e mantém o registro. **Limpar histórico** em Downloads remove os registros e preserva os arquivos. Teste a reprodução local antes de ficar sem rede.

## 17. Canais, inscrições e avisos

Clique no nome de um canal para abrir sua página. Conforme o conteúdo, navegue por **Vídeos**, **Shorts**, **Ao vivo**, **Playlists** e **Sobre**.

### Acompanhar um canal
- Use **Inscrever-se** no canal ou no player. Abra o menu de **Inscrito** para alterar os avisos daquele canal no aplicativo ou cancelar a inscrição. Desligar o aviso mantém a inscrição.
- Em **Inscrições → Todas as inscrições**, ordene por **Mais relevantes**, **Nova atividade** ou **A–Z**. **Vídeos recentes** reúne publicações dos canais acompanhados.
- No canal, alterne entre **Mais recentes** e **Populares** quando o filtro estiver disponível. Um canal vazio pode ocultar o filtro.

![Cabeçalho das notificações com categorias e botão de atualização](img/sino.png)

### Conferir as notificações
Abra o **sino**. O contador sinaliza os avisos pendentes. Escolha **Todas**, **Vídeos**, **Respostas** ou **Downloads**. A lista mostra avisos identificados pelo app e pode não incluir todas as respostas do serviço.

Clique em um aviso para abri-lo. **Marcar como lido** atua sobre a categoria selecionada. Use a seta circular do painel para buscar novidades. Em Downloads, **Limpar** remove os avisos de download.

> **Dois ícones parecidos.** A seta circular dentro do sino atualiza avisos. As setas circulares no cabeçalho principal verificam a versão do aplicativo.

## 18. Seu canal e Seus vídeos

Use **Você → Seu canal** para ver a página do canal conectado. Use **Você → Seus vídeos** para gerenciar os envios da conta.

### Conferir uma publicação
1. Verifique o nome do canal e a conta no perfil. Se tiver mais de uma, confirme que abriu a mesma usada no envio.
2. Confira o título, a miniatura e o estado do vídeo em **Seus vídeos**. Se aparecer **Processando**, aguarde antes de enviar o arquivo outra vez.
3. Em Seu canal, escolha a aba adequada ao conteúdo. Uma publicação privada ou não listada pode não aparecer na grade pública. A contagem pública pode diferir da sua lista de envios.
4. Use o **Studio** pelo menu de serviços ou perfil para conferir a publicação e opções de gerenciamento que o formulário do InfinityTube não oferece.

### Excluir com cuidado
- No cartão de um vídeo próprio, use **X**. Confira o título, o canal e a ação antes de confirmar **Excluir vídeo**.
- **Limpar vídeos** trata os vídeos próprios listados. Verifique o conjunto antes de escolher **Excluir todos**. Se não houver vídeos, a opção pode ficar oculta.
- Se uma operação em lote terminar com erro, atualize a lista e confira quantos itens ainda aparecem. Parte das exclusões pode ter sido concluída.

> **A exclusão do canal é permanente.** Para só remover uma cópia local, use Downloads. Para só retirar o vídeo de uma lista, desmarque essa playlist. Criar abre o envio de vídeo. O app não oferece postagens de comunidade nem mensagens privadas entre canais.

## 19. Selecionar um vídeo para envio

Entre na conta que administra o canal e clique em **+ Criar**. Prepare o vídeo em uma pasta acessível e confira se pode publicá-lo.

![Área clicável para escolher o vídeo ou soltar o arquivo](img/upload.png)

### Escolher o arquivo
Clique no centro da janela para abrir o seletor do Windows ou arraste um arquivo do Explorador e solte na área indicada. Confira o nome que aparece no editor. Trabalhe com um vídeo por envio.

### Extensões reconhecidas
O seletor aceita MP4, MKV, WebM, MOV, AVI, M4V, MPEG, MPG, MPEG4, WMV, FLV, 3GP, 3GPP, MTS e M2TS. O serviço precisa conseguir decodificar as faixas dentro do arquivo. A extensão por si só não garante o processamento.

> **Se a seleção falhar**, confira se o arquivo está disponível localmente e tem conteúdo. Para uma imagem de capa, avance ao formulário e use Anexar miniatura.

## 20. Detalhes e miniatura

Revise o título sugerido a partir do nome do arquivo e role o formulário para ver as opções abaixo das caixas de texto.

![Primeira etapa do envio com dados fictícios e espaço para prévia](img/detalhes.png)

### Editar os dados
- **Título** é obrigatório e aceita até 100 caracteres. A **Descrição** aceita até 5.000. Separe as **Tags** por vírgulas.
- Em **Playlist**, selecione uma lista da conta ou deixe **Nenhuma**. Use a seta de recarga se a lista mudou. **Criar playlist** abre o formulário de nome e visibilidade. A nova lista fica selecionada após a confirmação.
- Em **Miniatura**, use **Anexar miniatura** para indicar um JPG ou PNG de até 2 MB. Sem imagem, o app tenta extrair um quadro do vídeo e enviá-lo como capa.

> **A capa pode mudar.** O serviço pode recusar uma miniatura personalizada conforme a elegibilidade do canal. Confira o resultado depois do processamento. Se apenas a capa falhar, verifique o envio antes de repetir a operação.

## 21. Público e visibilidade

Em **Detalhes**, responda se o vídeo é conteúdo para crianças. Selecione categoria, idioma do vídeo e, se desejar, a data de gravação. Clique em **Próximo**.

![Etapa Visibilidade com Privado selecionado](img/visibilidade.png)

### Escolher quem pode assistir
- **Privado** é a seleção inicial. O acesso fica restrito às pessoas autorizadas.
- **Não listado** permite assistir com o link. Alguém que o receber pode repassá-lo.
- **Público** permite acesso geral e descoberta do vídeo pelo serviço.

### Revisar antes de publicar
Use **Voltar** para ajustar os detalhes. Confira a visibilidade do vídeo mesmo se já escolheu a de uma playlist. Para iniciar a transferência, clique em **Enviar vídeo** e conclua a autorização solicitada, se houver.

> **Público infantil e visibilidade** são escolhas diferentes. Uma define a classificação do conteúdo. A outra controla o acesso.

## 22. Acompanhar o envio e a prévia

A porcentagem da transferência e o processamento indicam etapas diferentes. Aguarde a confirmação do serviço antes de decidir se precisa tentar de novo.

### Enquanto o arquivo é enviado
A barra roxa indica o progresso da transferência. O valor final de 100% depende da confirmação de recebimento. Mantenha o app aberto. Fechar a janela durante a transferência pode cancelar o envio.

### Depois do recebimento
1. Quando o serviço devolver o identificador do vídeo, confira **Link do vídeo** e use **Copiar**. O endereço pode existir antes de ser possível assistir.
2. Durante **Processando**, o serviço prepara a reprodução. A porcentagem dessa etapa só aparece quando há dados disponíveis. Se o estado ficar indisponível, confira **Seus vídeos** antes de repetir o envio.
3. Ao concluir, use a prévia e a barra para conferir a mídia. A janela reproduz o arquivo local. Abra o link com o acesso adequado para verificar a cópia publicada.
4. Confira a visibilidade informada pelo serviço. Se for diferente da pedida ou não puder ser confirmada, revise no Studio antes de compartilhar.

### Quando parte do envio falhar
Se houver um aviso sobre a playlist ou a miniatura, confira separadamente o vídeo, a lista e a capa. Se o serviço informar falha de processamento, verifique se o arquivo original toca até o fim e revise o formato.

> **Evite duplicatas.** Depois de receber um link, fechar a janela não exclui o vídeo do canal. Guarde o endereço até conferir o resultado.

## 23. Conversar com o assistente

Clique na estrela do cabeçalho ou use **A** no player. Escolha um atalho ou escreva uma pergunta de até 1.500 caracteres. Envie pela seta ou com Enter.

![Assistente com atalhos de ajuda, campo de mensagem e Limpar conversa](img/ia.png)

### Manter o assunto
Pergunte “Como crio uma playlist?” e depois “Como deixo essa lista privada?”. Continue na mesma conversa. Se a pergunta depender de uma resposta específica, espere que ela chegue. Outra mensagem pode ser enviada enquanto há uma consulta em andamento.

### Começar de novo
Fechar a janela permite voltar à conversa na mesma execução. **Limpar conversa** apaga os turnos usados no chat atual. Em conversas extensas, partes antigas podem ser resumidas. Repita o nome do vídeo ou o tema quando mudar de assunto.

> **Idioma e hora.** O assistente usa o idioma da interface e aceita pedidos como “Responda em espanhol”. Para data e hora, confira o relógio e o fuso configurados no Windows.

## 24. Resumos, pesquisa e modo local

A resposta depende do que o aplicativo conseguiu ler e dos serviços disponíveis. Use estas perguntas como ponto de partida.

### Sobre o vídeo aberto
- **“Resuma o vídeo atual em cinco pontos.”** O botão **Resumo do vídeo atual** também inicia a análise. A ajuda pode usar título, descrição, capítulos, trechos da transcrição e informações públicas. A cobertura varia se o vídeo não tiver legendas ou não estiver acessível.
- **“Qual é a faixa e quem canta?”** Em músicas geradas a partir de um catálogo, os dados de artista e faixa podem ser mais úteis que a transcrição. Confira o título e o canal antes de aceitar uma identificação.
- **“Quantas visualizações, comentários e deslikes há?”** O assistente pode usar métricas disponíveis no app, inclusive estimativas. Os números podem mudar.
- **Gerar descrição** aparece na descrição de vídeos sem texto quando a função está disponível. Confira a resposta antes de usá-la.

### Sobre a web
Experimente “Pesquise notícias desta semana sobre ciência no Brasil” e depois “Quais foram as fontes?”. Quando houver referências recuperadas, confira os links e a data da publicação. Um resultado incompleto pode exigir uma pergunta com lugar, pessoa ou período mais específicos.

### Com e sem conexão
O assistente online pode enviar ao servidor e ao Gemini a pergunta, contexto, idioma, fuso e dados do vídeo. Sem internet, tente instruções simples como “Como ativo legendas?” ou “Onde ficam os downloads?”. A pesquisa pública e a análise nova de um vídeo dependem da rede.

> **Cuide dos dados.** Evite enviar senhas, códigos de acesso, arquivos de conta e informações privadas. Revise as respostas antes de tomar decisões.

## 25. Configurar o aplicativo

Clique na engrenagem do cabeçalho. Role a página para acessar as seções de idioma, armazenamento, pastas, atalhos e atualizações.

![Preferências de reprodução, aparência e idioma da interface](img/preferencias.png)

### Ajustar a experiência
- **Reprodução** define a qualidade preferida dos próximos vídeos. A referência inicial é 720p quando disponível. A escolha efetiva depende das opções da mídia.
- **Aparência** alterna a janela e o tema. O controle com sol e lua no topo também alterna claro e escuro.
- **Idioma da interface** altera menus e controles entre português, inglês e espanhol. Para mudar a região dos resultados, abra o perfil e escolha **Idioma e localização**, depois **Salvar**.

> **Três escolhas independentes.** Idioma dos menus, região da pesquisa e idioma falado ao microfone podem ser diferentes. As legendas dependem das faixas oferecidas.

## 26. Atualizar e instalar

Desde a 4.0.0, compile uma vez com ./compilar.ps1 para migrar de uma versão antiga. Sem convites ou conta Google, a edição oficial recebe atualizações. Na compilação padrão e na do mantenedor, o InfinityTube verifica o canal ao abrir e a cada seis horas. A instalação exige um clique em **Instalar**. Nas cópias independentes sem canal, atualize recompilando os fontes do GitHub.

![Aviso de pacote validado exibido junto ao ícone de atualização](img/atualizacao-pronta.png)

### Como ler o aviso
- **Atualização disponível** indica uma versão mais nova que ainda precisa ser baixada ou verificada. Clique em **Baixar** se necessário. A preferência antiga de download automático continua valendo.
- **Atualização pronta** aparece quando o pacote foi validado. Se o instalador já estiver no PC, o app confere o manifesto online e o arquivo antes de mostrar esse aviso na abertura.
- O aviso dura **8 segundos** e aparece no máximo uma vez por execução. Pode surgir mais tarde se a primeira detecção ocorrer depois da abertura. Se estiver visível ao fim do download, muda no mesmo lugar. Depois de fechado, fica o ponto vermelho.

### Ver as notas e instalar
Abra as setas circulares ou **Novidades**. Confira a versão, a data e as mudanças. **Dispensar** fecha a janela. **Instalar** valida de novo o arquivo. Finalize os downloads ativos antes de instalar. Na cópia instalada, o app fecha, atualiza e reabre. Uma cópia portátil abre o instalador interativo.

> **Verificação manual.** Em Configurações → Atualizações, use **Verificar agora**. Em uma versão anterior à 3.10.37 com verificação desligada, faça essa consulta uma vez para iniciar a migração.

## 27. Verificar a atualização

Em **Configurações → Atualizações**, confira a versão em execução. Nas cópias com canal configurado, abra as novidades para comparar as versões.

![Exemplo das notas da versão e dos botões Dispensar e Instalar](img/confirmar-instalacao.png)

### O que fazer em cada situação
- **Já baixei e fechei o aviso.** Clique nas setas circulares com o ponto vermelho. Se desligar e abrir o aplicativo novamente, ele poderá avisar uma vez nessa nova execução.
- **Abri o instalador e cancelei.** O pacote pode permanecer no PC. Compare a versão em execução com a oferecida. Só abrir o instalador não atualiza o programa.
- **O aviso não apareceu.** Verifique sua conexão. Uma falha silenciosa pode antecipar a próxima consulta para 15 minutos. Se já estiver na mesma versão, a consulta automática não exibe um aviso de novidade.
- **O arquivo não passou na verificação.** Use o ícone para consultar e baixar novamente. O app compara a assinatura do manifesto e o SHA-256 do arquivo. Evite executar um pacote rejeitado.

> **Depois da troca.** Confira a versão em Configurações. Se continuar antiga, confira se o atalho que você abriu aponta para a pasta instalada ou para outra cópia.

## 28. Dados, limpeza e privacidade

Escolha primeiro o que pretende apagar. Um vídeo pode aparecer no histórico, numa playlist e em Downloads ao mesmo tempo.

### Limpar somente o necessário
- **Pesquisas recentes → Limpar tudo** remove os termos locais. **Assistidos neste PC → Limpar histórico** remove o histórico de reprodução local.
- **Limpar favoritos** remove os marcadores deste perfil. Desmarcar uma playlist retira o vídeo dela. **Limpar playlists** pode apagar as próprias listas da conta.
- **Downloads → Limpar histórico** mantém os arquivos. **Excluir arquivo** move uma cópia para a Lixeira. **Limpar vídeos** no canal trata publicações da conta.
- **Configurações → Armazenamento → Limpar cache** remove dados temporários. A conta e os arquivos baixados ficam preservados. O cache é renovado durante o uso.

### Conta e cópias de segurança
O perfil do Windows guarda preferências, dados locais e informações de sessão. O app protege dados da sessão com recursos do Windows. Não compartilhe a pasta inteira. Para retirar o acesso concedido, consulte as [conexões da conta Google](https://myaccount.google.com/permissions).

### Desinstalar
Feche o app e use a área de aplicativos instalados do Windows. A desinstalação preserva dados pessoais. Antes de removê-los manualmente, faça uma cópia dos arquivos que deseja manter. Confira o destino de downloads e os caminhos na [política de privacidade](../PRIVACY.md).

> **Computador compartilhado.** Prefira perfis separados no Windows. Sair da conta não limpa as buscas, os favoritos ou os downloads locais.

## 29. Atalhos do teclado

Para controlar a reprodução, clique fora dos campos de texto. Se uma janela estiver aberta, feche-a antes de usar um atalho do player. Os atalhos abaixo são do player nativo.

### Navegar e assistir
- **Ctrl + L** leva à busca. **Enter** confirma e **Esc** fecha as sugestões.
- **Clique simples ou duplo** na imagem para pausar ou continuar uma vez. Funciona também no miniplayer, sem sair dele. Use **F** para tela cheia.
- **K ou Espaço** reproduz ou pausa. **J / L** voltam ou avançam 10 segundos. **Seta esquerda / direita** desloca 5 segundos.
- **Shift + P / Shift + N** seleciona o vídeo anterior ou o próximo.
- **Home / End** vai ao começo ou fim. **0 a 9** salta para décimos da duração. Por exemplo, 5 leva à metade.
- **B** abre os capítulos. **[ / ]** seleciona o anterior ou o próximo.

### Ajustar o player
- **Seta para cima / baixo** ajusta o volume em passos de 5%. **M** silencia ou restaura o som.
- **C** alterna legendas. **V** passa à próxima velocidade. **R** alterna repetição. **S** abre as configurações de reprodução.
- **A** abre o assistente. **T** abre a transmissão para TV.

### Controlar janelas
- **I** alterna o miniplayer. **Shift + I** ou **Esc** retorna ao vídeo.
- **F / F11** alterna tela cheia do vídeo. **Esc** sai desse modo. **F10** alterna o modo da janela do aplicativo.
- **Enter** envia no chat ou no comentário. **Shift + Enter** insere uma nova linha.

> **Consulta rápida.** A lista também aparece em Configurações e em Atalhos do teclado na engrenagem do player. Páginas integradas podem tratar o teclado de outra maneira.

## 30. Resolver problemas

Antes de repetir uma operação que publica ou exclui conteúdo, consulte o estado da conta. Isso evita envios duplicados e exclusões indevidas.

### Vídeo ou áudio
Se o player ficar vazio, teste outro vídeo público. Confira a conexão, a disponibilidade do conteúdo e o canal conectado. Para travamentos, volte à velocidade normal e reduza a qualidade. Se faltar som, confira o alto-falante do app e o dispositivo de saída do Windows.

### Rede, permissões e sincronização
- **O vídeo só está no PC.** Confira a aba da conta, o estado da pausa e a autorização. Reabra a aba após a reprodução. O serviço pode demorar para atualizar.
- **Uma playlist não aparece.** Verifique o canal, apague o texto do filtro e recarregue as listas. Em um mix, tente abrir a partir da faixa inicial.
- **O arquivo não aparece.** Na aba Arquivos neste PC, abra a pasta escolhida e verifique se o arquivo foi movido ou renomeado.
- **O assistente perdeu o assunto.** Cite o nome e o período novamente. Para outro tema, limpe a conversa. Para uma notícia, peça fontes.
- **Uma página integrada não abre.** Verifique o WebView2 Runtime e tente acessar o serviço pelo navegador.

### Relatar uma falha
Anote a versão, o idioma, o nome da tela e a sequência que levou ao problema. Informe o resultado esperado e o observado. Oculte nomes, endereços, dados de sessão e links privados das capturas. Consulte o [canal de segurança](https://github.com/616CyberGhost/InfinityTube/blob/main/SECURITY.md) para falhas sensíveis.

> **Outras referências.** Consulte os [termos de uso](../TERMS.md), a [privacidade](../PRIVACY.md), os [componentes](../THIRD-PARTY.md) e as [mudanças por versão](https://github.com/616CyberGhost/InfinityTube/blob/main/CHANGELOG.md).
