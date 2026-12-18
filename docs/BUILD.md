# Compilar o InfinityTube no Windows

**4.0.1** · [Manual do aplicativo](MANUAL.md) · [Cartilha ilustrada](cartilha-infinitytube.pdf)

Escolha a edição conforme seu objetivo. Use PowerShell 7.4 ou superior no Windows x64.

- [Edição de referência](PROJETO.md) · [PDF](compilar-projeto.pdf). Use **./compilar.ps1 -Testar** para compilar os fontes públicos.
- [Versão independente](INDEPENDENTE.md) · [PDF](compilar-independente.pdf). Use **./compilar.ps1 -Independente -Testar** para manter alterações próprias.
- [Conta Google](GOOGLE-CLOUD.md) · [PDF](google-cloud.pdf). Configure o login da sua distribuição.

Para abrir o resultado padrão, execute **./abrir.ps1**. Se a pasta de saída já contiver uma cópia, especifique uma pasta nova com **-Saida ./dist/revisao**. O instalador é gerado no diretório de saída escolhido.

## Atualizar os documentos

Edite os capítulos numerados de MANUAL.md, PROJETO.md, INDEPENDENTE.md e GOOGLE-CLOUD.md. O script gera os quatro PDFs na pasta docs. Para manter o sumário do manual atualizado, revise também seus links em Markdown. Rode na raiz dos fontes.

~~~powershell
python -m pip install reportlab Pillow
python docs/gerar-cartilha.py
~~~

Confira o índice, a legibilidade das imagens e os links antes de compilar. O instalador inclui o manual, a cartilha e as imagens. Os dois guias de desenvolvimento e o roteiro de verificação acompanham os fontes.
