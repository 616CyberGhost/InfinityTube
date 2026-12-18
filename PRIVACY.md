# Privacidade e dados

Revisão de 18 de dezembro de 2026. Este arquivo descreve o código da versão 4.0.1. Cada operador precisa identificar o responsável, canal de atendimento, finalidade, base legal, prazos e fornecedores de sua implantação antes de oferecê-la a terceiros.

## Neste computador

- Preferências, buscas recentes, favoritos, histórico local, recomendações e caches ficam no perfil do Windows. A pesquisa recente do app é local. Consultas de pesquisa e sugestões podem ir ao serviço para obter resultados.
- O login usa OAuth no navegador do sistema. Há proteção pelo Windows para dados de sessão. Ela não abrange todos os arquivos do aplicativo. Componentes de reprodução podem usar arquivos temporários de sessão e subprocessos. Páginas integradas podem manter armazenamento próprio.
- Histórico local e histórico da conta são controles distintos. A reprodução pode registrar atividade na conta quando habilitada. Limpar dados locais não apaga informações no Google.
- Arquivos que você salva permanecem na pasta escolhida. A desinstalação preserva dados pessoais. Com o app fechado, o diretório de dados principal é %LOCALAPPDATA%\YouTubePersonal\Data. Faça backup antes de remover dados. Também verifique arquivos salvos, caches do navegador integrado e %LOCALAPPDATA%\InfinityTube\Updates.

Novas autorizações solicitam os escopos youtube e youtube.force-ssl para a gestão da conta, do canal e das interações. O operador deve revisar o uso de interfaces internas antes de publicar o serviço.

O arquivo desktop.dpapi na pasta de compilação do mantenedor representa o registro da aplicação. Os dados de login de usuários não fazem parte desse arquivo nem dos guias do programa.

## Serviços externos

A navegação, autenticação, mídia, legendas e ações da conta podem enviar consultas, identificadores e conteúdo selecionado aos serviços do Google e do YouTube. Uploads podem enviar vídeo, título, miniatura e outros dados informados. O app usa serviços da API do YouTube. Consulte os [termos](https://www.youtube.com/t/terms) e a [privacidade do Google](https://policies.google.com/privacy).

O assistente online pode enviar ao servidor da implantação e ao Gemini o texto do chat, contexto anterior, idioma, data, fuso, vídeo, métricas, descrição e legendas. Consultas públicas podem chegar a outros motores de busca e sites de notícias. Evite informações sensíveis. O processamento local de voz usa componentes de reconhecimento no computador. No canal oficial, o atualizador consulta o Cloudflare e pode baixar o instalador completo. Na cópia independente sem canal configurado essa consulta fica desativada. Serviços externos recebem dados de rede, como o IP, e podem manter registros segundo suas próprias políticas. Consulte a [Cloudflare](https://www.cloudflare.com/privacypolicy/) e os [termos do Gemini](https://ai.google.dev/gemini-api/terms).

Ao traduzir comentários, o texto pode chegar ao Google Tradutor. A consulta de estimativas de votos envia o identificador do vídeo ao [Return YouTube Dislike](https://returnyoutubedislike.com/). As estimativas podem divergir dos números do canal.

O servidor do assistente pode guardar em cache por até 24 horas resumos e descrições de vídeos públicos gerados sem evidências adicionais. Há também cache temporário de consultas públicas. O prazo do cache não determina a retenção de registros de infraestrutura ou do provedor de IA.

## Controles

Use os controles locais de histórico e pesquisa, saia da conta e, quando necessário, [revogue o acesso no Google](https://myaccount.google.com/permissions). Consulte a [Minha Atividade](https://myactivity.google.com/product/youtube) para dados da conta. Para solicitações sobre servidores de terceiros, procure o operador da instalação. Não publique dados pessoais, cookies, históricos ou tokens em issues. Uma cópia deste aviso por si só não comprova exclusão automática, cumprimento de prazos ou adequação à LGPD.

## Bases e direitos no Brasil

Quando a LGPD se aplicar, o operador deve documentar a hipótese legal para cada finalidade. A execução de um serviço solicitado pode fundamentar o tratamento estritamente necessário quando atender ao art. 7º, V. Quando a base escolhida for consentimento, ele deve ser específico, demonstrável e revogável. Autorizar uma conta via OAuth é uma permissão técnica. A base legal depende da finalidade e da implantação. O operador também deve informar o contato, viabilizar os direitos do art. 18, avaliar transferências internacionais e adotar as medidas de segurança do art. 46. [Lei 13.709/2018](https://planalto.gov.br/ccivil_03/_ato2015-2018/2018/lei/l13709compilado.htm).


## Canal de atualização

O Windows gera uma chave RSA local por usuário e servidor. O serviço recebe chave pública, identificador pseudônimo derivado dela, assinatura da edição, IP, horário e identificador aleatório de requisição. O serviço conserva o último estado de prevenção de repetição por chave no R2. Entradas antigas perdem validade em até 180 segundos e são substituídas no próximo acesso. O último registro pode permanecer até exclusão administrativa. O protocolo não usa login, cookies, e-mail nem histórico de vídeos. Contas Google diferentes no mesmo perfil do Windows podem compartilhar dados locais. Para separar usuários do computador, use perfis do Windows distintos.
