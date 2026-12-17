# Arquitetura

| Área | Arquivos de entrada | Responsabilidade |
| --- | --- | --- |
| Janela | Main.xaml, App.cs, Navigation.cs, Localization.cs | Estrutura WPF, navegação, tema, idioma e preferências |
| Descoberta | HomeDiscovery.cs, SearchSuggestions.cs, SearchFilters.cs | Recomendações, pesquisas locais, sugestões e filtros |
| Conta | OAuthClient.cs, AccountService.cs, AccountActions.cs | Login, renovação e ações autorizadas |
| Histórico | AccountHistory.cs, AccountPlaybackHistory.cs, PlaybackMemory.cs | Separação entre reprodução local e estado da conta |
| Reprodução | NativeBackend.cs, NativePlayer.cs, PlayerOverlay.cs, MiniPlayer.cs | Processo de mídia, controles e janela compacta |
| Biblioteca e canal | PlaylistPicker.cs, ChannelView.cs, SubscriptionViews.cs, UploadDialog.cs | Listas, canal, inscrições, criação e envio |
| Interação | CommentsView.cs, NotificationsView.cs, VoteTotals.cs | Comentários, avisos e métricas estimadas |
| Assistente | LocalAssistant.cs, AssistantProxy.cs, ai-proxy/src/index.js | Ajuda local, conversa, pesquisa e síntese online |
| Distribuição | ApplicationUpdates.cs, Setup.cs, update-worker/ | Manifesto, download, verificação, troca e retorno após falha |

O cliente executa no perfil do Windows. Os serviços do assistente e de atualizações são Workers separados. Uma indisponibilidade no servidor de versões não exige novo login do usuário. O perfil do mantenedor configura ambos os endereços. O comando compilar.ps1 usa o mesmo canal por padrão. A opção -Independente usa o assistente e deixa o canal de atualização vazio por padrão. Uma substituição local vazia desativa o respectivo serviço.

## Perfis de compilação

Os dois perfis compilam a mesma árvore. O script compilar.ps1 aceita um registro de desktop opcional. O script compilar-projeto.ps1 exige o registro local previamente protegido pelo Windows e os endereços de referência. Sem registro integrado, abrir.ps1 pode fornecer a configuração ao processo. Veja os [guias de compilação](BUILD.md). A versão do produto em AssemblyInfo.cs alimenta o cliente e o instalador.

## Limites de alteração

Teste mudanças de interface com os dois temas e três idiomas. Faça alterações de reprodução, conta e implantação em revisões independentes. A atividade local não comprova sincronização remota. Testes de conta devem usar perfil autorizado e conferência independente, sem armazenar identificadores reais em arquivos de teste. Para o fluxo de dados, consulte [privacidade](../PRIVACY.md).
