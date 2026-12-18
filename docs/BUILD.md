# Compilar o InfinityTube no Windows

**4.0.0** · [Manual do aplicativo](MANUAL.md) · [Cartilha ilustrada](cartilha-infinitytube.pdf)

Quem recebeu o aplicativo do mantenedor já tem o registro de computador configurado. Use o login pelo navegador. Os passos abaixo são para quem vai compilar o programa.

## Qual guia seguir?

| Situação | Instruções |
| --- | --- |
| Quero criar uma cópia local, experimentar o código ou configurar um novo projeto no Google Cloud. | [Versão independente em Markdown](INDEPENDENTE.md) · [PDF](compilar-independente.pdf) |
| Mantenho o InfinityTube e tenho o registro autorizado do projeto. | [Perfil do mantenedor em Markdown](PROJETO.md) · [PDF](compilar-projeto.pdf) |

Os perfis usam o mesmo código-fonte. O registro de computador, as chaves de servidor e a chave de assinatura ficam fora do Git. Uma conta autorizada a usar o app não dá acesso a esses arquivos.

## Início rápido

Use Windows x64, PowerShell 7, .NET Framework 4.8 com o compilador Framework64 e WebView2 Runtime. Reserve alguns GB. A primeira preparação obtém dependências pela internet. Para executar os testes de servidores, instale também Node.js com fetch e Web Crypto. O projeto foi testado com a versão 26.15.0.

Na raiz de uma cópia nova, execute os comandos abaixo para entrar no canal de atualizações do projeto. Use **-Independente** para ficar fora dele.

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
- O pacote do mantenedor consulta o canal de atualização. O comando padrão também ativa esse canal. O perfil -Independente ou um registro OAuth próprio exige recompilação por padrão. Para revisar os escopos no catálogo público, use **./verificar-escopos.ps1**. Veja [Google Cloud](GOOGLE-CLOUD.md) e [PDF](google-cloud.pdf).
- Antes de distribuir, leia os [avisos de componentes](../THIRD-PARTY.md), a [revisão de políticas](POLICIES.md) e o [guia de publicação](../update-worker/README.md).

## Atualizar os documentos

Edite os capítulos numerados de MANUAL.md, PROJETO.md, INDEPENDENTE.md e GOOGLE-CLOUD.md. O script gera os quatro PDFs na pasta docs. Para manter o sumário do manual atualizado, revise também seus links em Markdown. Rode na raiz dos fontes.

~~~powershell
python -m pip install reportlab Pillow
python docs/gerar-cartilha.py
~~~

Confira o índice, a legibilidade das imagens e os links antes de compilar. O instalador inclui o manual, a cartilha e as imagens. Os dois guias de desenvolvimento e o roteiro de verificação acompanham os fontes.

## Assinatura opcional no Windows

Para assinar uma distribuição, instale o SignTool do Windows SDK x64. Configure INFINITYTUBE_SIGN_THUMBPRINT com a impressão digital de um certificado de assinatura de código válido do repositório pessoal do Windows, com chave privada disponível. Defina INFINITYTUBE_TIMESTAMP_URL com o endereço HTTPS RFC 3161 da autoridade de carimbo de tempo. Compile uma nova saída. O script assina o cliente, o desinstalador e o pacote final e exige validação das assinaturas. Sem impressão digital configurada, o pacote é gerado sem Authenticode. Confira o resultado com Get-AuthenticodeSignature antes de assinar o manifesto. [Documentação do SignTool](https://learn.microsoft.com/en-us/windows/win32/seccrypto/signtool).


## Canal da edição 4.0.0

A compilação padrão exige os fontes originais da mesma tag, incluindo Tools/channel.txt. Não edite os arquivos antes de compilar. A primeira atualização gera uma chave no perfil do Windows, sem convite. A verificação automática começa na abertura. Para um fork, use -Independente e [configure sua distribuição](../update-worker/README.md). A migração dos clientes 3.x requer uma instalação inicial da 4.0.0.
