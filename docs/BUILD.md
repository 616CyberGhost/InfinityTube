# Compilar o InfinityTube no Windows

**3.10.38** · [Manual do aplicativo](MANUAL.md) · [Cartilha ilustrada](cartilha-infinitytube.pdf)

Quem recebeu o aplicativo do mantenedor já tem o registro de computador configurado. Use o login pelo navegador. Os passos abaixo são para quem vai compilar o programa.

## Qual guia seguir?

| Situação | Instruções |
| --- | --- |
| Quero criar uma cópia local, experimentar o código ou configurar um novo projeto no Google Cloud. | [Versão independente em Markdown](INDEPENDENTE.md) · [PDF](compilar-independente.pdf) |
| Mantenho o InfinityTube e tenho o registro autorizado do projeto. | [Perfil do mantenedor em Markdown](PROJETO.md) · [PDF](compilar-projeto.pdf) |

Os dois perfis usam o mesmo código-fonte. O registro de computador, as chaves de servidor e a chave de assinatura ficam fora do Git. Uma conta autorizada a usar o app não dá acesso a esses arquivos.

## Início rápido

Use Windows x64, PowerShell 7, .NET Framework 4.8 com o compilador Framework64 e WebView2 Runtime. Reserve alguns GB. A primeira preparação obtém dependências pela internet. Para executar os testes de servidores, instale também Node.js com fetch e Web Crypto. O projeto foi testado com a versão 26.15.0.

Na raiz de uma cópia nova, execute os comandos abaixo para a versão independente.

~~~powershell
./compilar.ps1
./abrir.ps1
~~~

A saída contém **dist/InfinityTube/InfinityTube.exe** e **dist/InfinityTube-Setup.exe**. Para repetir sem misturar arquivos e executar a suíte automatizada, use outra saída.

~~~powershell
./compilar.ps1 -Saida ./dist/revisao -Testar
./abrir.ps1 -Pasta ./dist/revisao/InfinityTube
~~~

O login nessa compilação é opcional e requer um registro de desktop. Consulte o capítulo 3 do [guia independente](INDEPENDENTE.md). Na máquina já preparada do mantenedor, use **./compilar-projeto.ps1 -Testar** para gerar a distribuição em **dist/projeto**.

## Validar

- Confira os relatórios dos testes do cliente e do instalador na pasta de saída. Um teste simulado do atualizador ou do assistente não comprova o funcionamento do serviço externo.
- Se a verificação de uma dependência falhar, confira a procedência do arquivo antes de atualizar qualquer hash. Em uma nova tentativa, escolha uma saída vazia.
- O canal padrão e o serviço do assistente apontam para o InfinityTube. Uma instalação confirmada do canal oficial pode substituir uma versão modificada. Os procedimentos para usar endereços próprios estão no [guia independente](INDEPENDENTE.md).
- Antes de distribuir, leia os [avisos de componentes](../THIRD-PARTY.md), a [revisão de políticas](POLICIES.md) e o [guia de publicação](../update-worker/README.md).

## Atualizar os documentos

Edite os capítulos numerados de MANUAL.md, PROJETO.md e INDEPENDENTE.md. O script gera os três PDFs na pasta docs. Para manter o sumário do manual atualizado, revise também seus links em Markdown. Rode na raiz dos fontes.

~~~powershell
python -m pip install reportlab Pillow
python docs/gerar-cartilha.py
~~~

Confira o índice, a legibilidade das imagens e os links antes de compilar. O instalador inclui o manual, a cartilha e as imagens. Os dois guias de desenvolvimento acompanham os fontes.
