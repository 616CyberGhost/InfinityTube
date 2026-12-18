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

O cliente executa no perfil do Windows. Os serviços do assistente e de atualizações são Workers separados. Uma indisponibilidade no servidor de versões não exige novo login do usuário. As compilações públicas usam um serviço de atualização próprio quando configurado. Caso contrário, a atualização é feita por recompilação.

## Perfis de compilação

Os dois perfis compilam a mesma árvore. O script compilar.ps1 aceita um registro de desktop opcional. Sem registro integrado, abrir.ps1 pode fornecer a configuração ao processo. A versão do produto em AssemblyInfo.cs alimenta o cliente e o instalador.

[Guias de compilação](BUILD.md) · [Privacidade](../PRIVACY.md)
