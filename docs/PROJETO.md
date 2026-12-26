# Compilar a cópia local

[Site oficial do InfinityTube](https://infinitytube.online/)

**1.0.0** · Windows x64

[PDF](compilar-projeto.pdf) · [Versão independente](INDEPENDENTE.md) · [Manual](MANUAL.md)

## 01. Preparar o computador

Esta opção compila o código público. Esta cópia não tem acesso às atualizações oficiais. Para personalizar o código, siga o guia da versão independente.

### Requisitos

- Windows x64 com .NET Framework 4.8, compilador Framework64 e WebView2 Runtime.
- PowerShell 7.4 ou posterior e acesso à internet para baixar as dependências. Para a suíte completa, instale uma versão atual do Node.js com fetch e Web Crypto.
- Reserve alguns GB numa pasta em que você tenha permissão de escrita.

### Obter os fontes

No [GitHub](https://github.com/616CyberGhost/InfinityTube), use main para obter as correções mais recentes ou a tag v1.0.0 para reproduzir o lançamento original. Escolha Code → Download ZIP. Extraia todo o conteúdo. Abra o PowerShell na pasta que contém compilar.ps1.

Com Git instalado, você também pode usar estes comandos.

~~~powershell
git clone https://github.com/616CyberGhost/InfinityTube.git
cd InfinityTube
git rev-parse HEAD
~~~

Para reproduzir o lançamento original, use git switch --detach v1.0.0 antes de compilar. A documentação da prévia 1.0.0 não altera a edição compilada.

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

Na primeira abertura, confira os documentos locais. Se concordar com os termos e a política, marque a caixa e prossiga. Abra o Início, pesquise um vídeo público e confira os controles no player. Um clique ou um duplo clique alterna a reprodução uma vez. No miniplayer, o gesto mantém a janela compacta.

### Acesso à conta

A compilação local padrão não inclui registro OAuth de desktop. Para iniciar com um registro de desktop próprio, use ./abrir.ps1 -OAuth "C:/privado/desktop.json". O [guia independente](INDEPENDENTE.md) explica como criar o registro e como incorporá-lo a outra distribuição. Se o login já estiver configurado na edição instalada, use a própria conta no navegador.

### Atualizações

Baixe os fontes da versão escolhida e compile em outra pasta. O instalador cria um pacote de recursos vinculado ao perfil do Windows. Em outro computador, execute o instalador novamente.

### Se houver erro

Confira se a pasta foi extraída por inteiro, se os arquivos pertencem à mesma revisão e se a saída está vazia. Para relatar um problema, informe a versão do Windows e a etapa que falhou. Remova dados pessoais e credenciais do relatório.
