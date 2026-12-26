# Créditos e procedência

O código autoral está sob MIT. Marcas e materiais externos mantêm os próprios termos. A distribuição compilada contém avisos em Licenses, inclusive a lista de hashes dos componentes em components.json. O [registro de procedência](https://github.com/616CyberGhost/InfinityTube/blob/main/notices/NativeComponents-Provenance.txt) identifica os componentes nativos. Os avisos de licença estão na [pasta notices](https://github.com/616CyberGhost/InfinityTube/tree/main/notices) e no diretório Licenses da instalação.

| Componente | Origem e condições |
| --- | --- |
| WPF e .NET Framework | [Microsoft](https://dotnet.microsoft.com/en-us/download/dotnet-framework) · plataforma Windows |
| WebView2 SDK 1.0.4258.31 | [Microsoft](https://www.nuget.org/packages/Microsoft.Web.WebView2/1.0.4258.31) · termos Microsoft, WebView2.txt |
| libmpv 0.42.0 | [código](https://github.com/mpv-player/mpv/tree/v0.42.0) · biblioteca dinâmica, variante LGPL, mpv-LGPL.txt |
| yt-dlp 2026.12.12 | [código](https://github.com/yt-dlp/yt-dlp/tree/2026.12.12) · projeto Unlicense, executável PyInstaller GPLv3+ e avisos das dependências |
| QuickJS-ng 0.18.0 | [código](https://github.com/quickjs-ng/quickjs/tree/v0.18.0) · MIT |
| FFmpeg e ffprobe 8.1.2 essentials | [Gyan](https://www.gyan.dev/ffmpeg/builds/) · GPLv3, [revisão de origem](https://github.com/FFmpeg/FFmpeg/commit/38b88335f9), FFmpeg-build.txt |
| Vosk 0.3.45 | [API](https://github.com/alphacep/vosk-api) e [modelos pequenos](https://alphacephei.com/vosk/models) pt 0.3, en-us 0.15 e es 0.42 · Apache 2.0 |
| whisper.cpp b5454 e Whisper base | [runtime](https://github.com/ggml-org/whisper.cpp/tree/b5454) e [modelo](https://github.com/openai/whisper) · MIT |
| Material Icons | [Google](https://github.com/google/material-design-icons) · Apache 2.0 |
| Twemoji | [Twitter e colaboradores](https://github.com/twitter/twemoji) · ícones PNG de Assets/Emojis, [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) |
| Simple Icons | [v11](https://github.com/simple-icons/simple-icons/tree/11.0.0) · CC0, marcas dos titulares |

Os nomes de terceiros servem à identificação. O pacote usa a arte InfinityTube do projeto. A licença do código não concede exclusividade sobre nomes, ícones nem logotipos.

## Condições de redistribuição

A [GPLv3, seção 6](https://www.gnu.org/licenses/gpl-3.0.html#section6) estabelece formas de disponibilizar o código correspondente quando há distribuição de programas em formato executável. Esse código abrange os scripts de compilação e instalação exigidos pela licença. O inventário de hashes identifica arquivos e não substitui o fornecimento dos fontes.

O arquivo mpv-LGPL.txt do pacote contém a [LGPL 2.1](https://www.gnu.org/licenses/old-licenses/lgpl-2.1.html). A seção 6 trata da combinação com outros programas, das condições de modificação e da substituição por biblioteca compatível. O aplicativo carrega libmpv como biblioteca dinâmica.

As referências acima identificam origens e licenças declaradas. O inventário não comprova a disponibilidade de todas as fontes correspondentes nem a cobertura de dependências transitivas.
