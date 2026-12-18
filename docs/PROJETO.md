# Compilar a cópia local

**4.0.2** · Windows x64

[PDF](compilar-projeto.pdf) · [Versão independente](INDEPENDENTE.md) · [Manual](MANUAL.md)

## 01. Preparar o computador

Esta opção compila o código público. Esta cópia não tem acesso às atualizações oficiais. Para personalizar o código, siga o guia da versão independente.

### Requisitos

- Windows x64 com .NET Framework 4.8, compilador Framework64 e WebView2 Runtime.
- PowerShell 7.4 ou posterior e acesso à internet para baixar as dependências. Para a suíte completa, instale uma versão atual do Node.js com fetch e Web Crypto.
- Reserve alguns GB numa pasta em que você tenha permissão de escrita.

### Obter os fontes

No [GitHub](https://github.com/616CyberGhost/InfinityTube), selecione o ramo main e escolha Code → Download ZIP. Extraia todo o conteúdo. Abra o PowerShell na pasta que contém compilar.ps1.

Com Git instalado, você também pode usar estes comandos.

~~~powershell
git clone https://github.com/616CyberGhost/InfinityTube.git
cd InfinityTube
git switch main
~~~

## 02. Compilar e abrir

Execute na raiz do projeto.

~~~powershell
./compilar.ps1 -Testar
./abrir.ps1
~~~

O primeiro comando prepara as dependências, compila o aplicativo e executa os testes. Espere o término sem erros antes de abrir a cópia.

### Escolher a saída

- Para experimentar, abra **dist/InfinityTube/InfinityTube.exe** com os arquivos da pasta ao lado.
- Para instalar no Windows, use **dist/InfinityTube-Setup.exe** gerado no seu computador.
- Para repetir, escolha uma pasta nova. Assim você mantém o resultado anterior.

~~~powershell
./compilar.ps1 -Saida ./dist/revisao -Testar
./abrir.ps1 -Pasta ./dist/revisao/InfinityTube
~~~

## 03. Usar e atualizar

### Primeira abertura

Abra o Início, pesquise um vídeo público e confira os controles no player. Um clique ou um duplo clique alterna a reprodução uma vez. No miniplayer, o gesto mantém a janela compacta.

### Acesso à conta

A compilação de referência não inclui registro OAuth de desktop. Para iniciar com um registro de desktop próprio, use ./abrir.ps1 -OAuth "C:/privado/desktop.json". O [guia independente](INDEPENDENTE.md) explica como criar o registro e como incorporá-lo a outra distribuição. Se o login já estiver configurado na edição instalada, use a própria conta no navegador.

### Atualizações

Atualize sua cópia baixando os fontes mais recentes e compilando em outra pasta. Se quiser entregar atualizações pelo aplicativo, configure um serviço próprio conforme o [guia de distribuição](../update-worker/README.md).

### Se houver erro

Confira se a pasta foi extraída por inteiro, se os arquivos pertencem à mesma revisão e se a saída está vazia. Para relatar um problema, informe a versão do Windows e a etapa que falhou. Remova dados pessoais e credenciais do relatório.
