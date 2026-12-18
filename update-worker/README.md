# Atualizações para uma distribuição independente

Para manter uma cópia pessoal, você pode recompilar a cada versão com **./compilar.ps1 -Independente**. Não é necessário contratar hospedagem. Para distribuir suas próprias atualizações, use infraestrutura e chaves de sua responsabilidade.

## Configurar um canal próprio

1. Crie seu armazenamento e configure o exemplo de Worker com nomes e domínio próprios. Use HTTPS. Separe o acesso dos leitores das permissões administrativas.
2. Gere suas chaves de assinatura fora do repositório e configure a chave pública da sua edição em ApplicationUpdates.cs. Não reutilize registros ou chaves de outros projetos.
3. Crie Tools/update-feed-url.local.txt com o endereço do seu serviço. Ajuste a identificação do aplicativo e revise os [termos aplicáveis](../docs/POLICIES.md).
4. Para usar o exemplo incluído, configure TICKET_KEY como segredo do seu serviço. Use Node.js e PowerShell 7.4 ou posterior. No exemplo abaixo, a variável INFINITYTUBE_SIGNING_KEY contém o caminho de sua própria chave RSA em PEM.

~~~powershell
$env:INFINITYTUBE_PRINT_BUILD_HASH = '1'
$hash = ./build.ps1 -CanalDoProjeto -BuildRoot ./dist/identificacao
Remove-Item Env:INFINITYTUBE_PRINT_BUILD_HASH
node update-worker/sign-channel.mjs $hash $env:INFINITYTUBE_SIGNING_KEY Tools/channel.local.txt
./compilar.ps1 -Independente -Saida ./dist/minha-edicao -Testar
~~~

Configure a chave pública retornada como CHANNEL_PUBLIC no seu serviço. Gere de novo a declaração ao modificar os fontes. Escolha uma pasta de saída vazia a cada execução. Para usar outro sistema de distribuição, adapte as rotinas do seu fork.

## Antes de liberar

Teste sua distribuição em ambiente separado. Verifique a recusa de pacotes alterados, o comportamento sem internet e a confirmação de instalação. Documente como o usuário pode obter suporte, revisar permissões e voltar a uma versão estável.

[Guia de compilação independente](../docs/INDEPENDENTE.md) · [Privacidade](../PRIVACY.md)
