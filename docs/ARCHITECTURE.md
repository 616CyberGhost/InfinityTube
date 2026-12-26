# Arquitetura

| Área | Arquivos de entrada | Responsabilidade |
| --- | --- | --- |
| Janela | Main.xaml, App.cs, Navigation.cs, Localization.cs | Estrutura WPF, navegação, tema, idioma e preferências |
| Privacidade e condições | ProjectNotice.cs, PRIVACY.md, TERMS.md | Leitura offline, aceite por revisão no perfil Windows e aviso da etapa de envio |
| Descoberta | HomeDiscovery.cs, SearchSuggestions.cs, SearchFilters.cs | Recomendações, pesquisas locais, sugestões e filtros |
| Conta | OAuthClient.cs, AccountService.cs, AccountActions.cs | Login, renovação e ações autorizadas |
| Histórico | AccountHistory.cs, AccountPlaybackHistory.cs, PlaybackMemory.cs | Separação entre reprodução local e estado da conta |
| Reprodução | NativeBackend.cs, NativePlayer.cs, PlayerOverlay.cs, MiniPlayer.cs | Processo de mídia, controles e janela compacta |
| Biblioteca e canal | PlaylistPicker.cs, ChannelView.cs, SubscriptionViews.cs, UploadDialog.cs | Listas, canal, inscrições, criação e envio |
| Interação | CommentsView.cs, NotificationsView.cs, VoteTotals.cs | Comentários, avisos e métricas estimadas |
| Assistente | LocalAssistant.cs, AssistantProxy.cs, ai-proxy/src/index.js | Ajuda local, conversa, pesquisa e síntese online |
| Instalação | Setup.cs, InstalledResources.cs | Instalação dos componentes e leitura dos recursos locais |

O aplicativo usa o perfil do Windows. A versão pública funciona sem um serviço de atualização. Os recursos da interface são lidos quando necessários.

## Perfis de compilação

A cópia local e a personalizada usam os mesmos fontes públicos. Nenhuma das duas inclui o canal oficial de atualização. Por padrão, o assistente conectado usa o serviço do projeto. O [guia independente](INDEPENDENTE.md) descreve como desativá-lo ou substituí-lo. O script compilar.ps1 aceita um registro de desktop opcional. Sem registro integrado, abrir.ps1 pode fornecer a configuração ao processo. A versão do produto em AssemblyInfo.cs alimenta o cliente e o instalador.

[Guias de compilação](BUILD.md) · [Privacidade](../PRIVACY.md)
