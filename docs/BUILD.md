# Compilar o InfinityTube no Windows

**1.0.0** · [Manual do aplicativo](MANUAL.md) · [Cartilha ilustrada](cartilha-infinitytube.pdf)

Os dois guias usam a mesma compilação pública. O segundo explica como personalizar a configuração. Use PowerShell 7.4 ou superior no Windows x64.

- [Compilação local](PROJETO.md) · [PDF](compilar-projeto.pdf). Use **./compilar.ps1 -Testar** para compilar os fontes públicos.
- [Versão independente](INDEPENDENTE.md) · [PDF](compilar-independente.pdf). Configure seu registro de conta, assistente e serviço de atualização.
- [Conta Google](GOOGLE-CLOUD.md) · [PDF](google-cloud.pdf). Configure o login da sua distribuição.

Para abrir o resultado padrão, execute **./abrir.ps1**. Se a pasta de saída já contiver uma cópia, especifique uma pasta nova com **-Saida ./dist/revisao**. O instalador é gerado no diretório de saída escolhido.

## Atualizar os documentos

O manual da [edição de teste](README.md) usa as imagens compartilhadas de docs/img e gera uma cartilha separada. Edite os capítulos numerados de MANUAL.md, PROJETO.md, INDEPENDENTE.md e GOOGLE-CLOUD.md. O script gera os seis PDFs na pasta docs. Para manter o sumário do manual atualizado, revise também seus links em Markdown. Rode na raiz dos fontes.

~~~powershell
python -m pip install reportlab Pillow
python docs/gerar-cartilha.py
~~~

Confira o índice, a legibilidade das imagens e os links antes de compilar. O instalador inclui o manual, a cartilha e as imagens. Os dois guias de desenvolvimento e o roteiro de verificação acompanham os fontes.
