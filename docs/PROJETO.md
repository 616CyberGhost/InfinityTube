# Compilar a versão do projeto

**4.0.1** · Windows x64 · Perfil do mantenedor

[Guia em PDF](compilar-projeto.pdf) · [Versão independente](INDEPENDENTE.md) · [Manual](MANUAL.md)

## 01. Preparar o ambiente

Use este caminho quando você é responsável pelo InfinityTube e tem autorização para usar o registro de computador do projeto existente. Quem apenas instala o programa pode ir direto ao [manual](MANUAL.md).

### Antes de começar
1. Use Windows x64, PowerShell 7, .NET Framework 4.8 com o compilador Framework64 e WebView2 Runtime. Para rodar os testes dos serviços, instale Node.js com fetch e Web Crypto. A versão usada na validação foi 26.15.0.
2. Reserve alguns GB. Conecte-se à internet para obter as dependências. Abra o PowerShell na raiz dos fontes revisados da versão desejada.
3. Verifique o número em **AssemblyInfo.cs**. No GitHub, use a revisão indicada no [registro de versões](RELEASE-HISTORY.md). Evite executar código de terceiros em um perfil que tenha acesso ao registro do projeto.

### Registro existente
No computador do mantenedor já preparado, pule para a compilação. Em outra máquina autorizada, obtenha o JSON do cliente de computador existente por canal privado. Salve-o fora do repositório. Execute uma vez no mesmo perfil do Windows que fará a compilação.

~~~powershell
./registrar-projeto.ps1 -OAuth "C:/privado/desktop.json"
~~~

O script substitui o registro local do compilador e usa a proteção DPAPI do Windows em **%LOCALAPPDATA%/InfinityTube/Build/desktop.dpapi**. O arquivo protegido não é portátil. Preserve a origem privada para recuperação.

> **Acesso ao projeto.** O GitHub público não contém o registro OAuth. Uma conta cadastrada como testadora pode autorizar o app, mas essa permissão não fornece as credenciais para compilá-lo.

## 02. Compilar e conferir

Use a mesma base de código do perfil independente. O comando abaixo exige o registro já preparado e recusa substituições locais dos endereços de serviço.

~~~powershell
./compilar-projeto.ps1 -Testar
~~~

### Resultados esperados
- **dist/projeto/InfinityTube/InfinityTube.exe** é o cliente. Abra-o dentro da pasta completa, com as bibliotecas, imagens, fontes e ferramentas.
- **dist/projeto/InfinityTube-Setup.exe** é o instalador completo. O aplicativo contém o registro de computador na compilação. O usuário final entra com a própria conta pelo navegador.
- Os testes verificam o cliente, o instalador, a interface de atualização e os serviços simulados. Consulte os relatórios em dist/projeto. Se houver falha, interrompa a publicação.

### Repetir sem misturar pacotes
O script exige uma saída vazia. Escolha outra pasta em uma segunda compilação. O segundo comando mostra o hash local do arquivo.

~~~powershell
./compilar-projeto.ps1 -Saida ./dist/revisao -Testar
Get-FileHash ./dist/revisao/InfinityTube-Setup.exe
~~~

### Conferência funcional
Inicie uma única cópia. Verifique a versão em Configurações, consulte atualizações, abra o manual em docs e teste uma busca pública. Com uma conta de teste autorizada, confira o perfil antes e depois de fechar e reabrir. Uma sessão expirada pode exigir autorização novamente.

> **Equivalência.** A origem, os recursos, o registro e as dependências podem coincidir. O compilador e o empacotamento podem gerar bytes diferentes. Use o hash do arquivo efetivamente distribuído.

## 03. Publicar e manter

Compilar é uma operação local. O script de compilação não cria releases nem envia instaladores. Revise as permissões de uso de componentes e do serviço antes da distribuição.

### O que vai para cada destino
- **GitHub público** recebe o código revisado, os recursos necessários, scripts, licenças e documentação. Exclua credenciais, sessões, arquivos temporários, dependências compiladas e pacotes de distribuição.
- **Arquivo privado** guarda o instalador, o hash, a revisão dos fontes e os relatórios. Restrinja o acesso. Um registro de desktop incorporado pode ser recuperado por quem recebe o binário.
- **Canal oficial de atualização** serve um instalador completo por HTTPS. Desde a 4.0.0 o servidor exige um passe de 90 segundos para iniciar o download. O protocolo é aberto e não comprova a identidade do programa.

### Assinatura da edição
Defina INFINITYTUBE_SIGNING_KEY com o caminho privado da chave do canal na sessão do mantenedor antes de compilar. O script sign-client.mjs gera Tools/client.sig. A edição compilada dos fontes sem registro privado confere a assinatura do canal incorporada ao cliente.

### Preparar uma versão nova
1. Atualize a versão em AssemblyInfo.cs, a documentação e o histórico. Gere de novo os PDFs. Escreva notas datadas em português, inglês e espanhol no arquivo da versão em update-worker/notes.
2. Compile em saída limpa e valide. Consulte o [guia do canal](../update-worker/README.md) para assinar o manifesto em ambiente privado. Nunca coloque a chave de assinatura no cliente.
3. Suba primeiro o instalador, valide o SHA-256 e só depois atualize o manifesto. Teste a detecção em uma versão anterior. Um manifesto com número ou hash incorreto precisa ser gerado e assinado de novo.

### Consentimento
Consulte o [guia do Google Cloud](GOOGLE-CLOUD.md). Confira youtube e youtube.force-ssl, as versões antigas ainda em uso, a finalidade de cada permissão e o acesso à demonstração. O aplicativo consulta o canal do mantenedor. A compilação independente se atualiza pela recompilação dos fontes.

> **Se faltar o registro**, recupere a configuração na máquina autorizada. Para desenvolver de forma independente, use o [outro perfil](INDEPENDENTE.md).
