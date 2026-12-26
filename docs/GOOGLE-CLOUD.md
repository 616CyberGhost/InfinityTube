# Verificar o acesso à conta Google

[Site oficial do InfinityTube](https://infinitytube.online/)

**1.0.0** · Preparação do responsável pela distribuição

[Guia em PDF](google-cloud.pdf) · [Compilar o projeto](PROJETO.md) · [Cliente independente](INDEPENDENTE.md)

## 01. Conferir a solicitação do app

O usuário final da distribuição do projeto entra com a própria conta. A configuração abaixo cabe ao responsável pelo cliente de computador. Uma cópia independente precisa do registro do seu próprio projeto para oferecer login.

### Permissões da versão 1.0.0
- **https://www.googleapis.com/auth/youtube** permite gerenciar a conta. O InfinityTube verifica esse escopo ao habilitar o histórico da conta. Essa é uma condição do código. A API pública não documenta a inclusão de reproduções no histórico. Confirme a permissão do provedor antes de oferecer essa integração.
- **https://www.googleapis.com/auth/youtube.force-ssl** é usada nas ações autenticadas, inclusive em comentários e respostas. O [método de criação de comentários](https://developers.google.com/youtube/v3/docs/comments/insert) requer essa permissão. Ela também é aceita para [enviar vídeos](https://developers.google.com/youtube/v3/docs/videos/insert) e [definir miniaturas](https://developers.google.com/youtube/v3/docs/thumbnails/set).

### Diferenças em relação à 1.0.0
O login de conta e as solicitações iniciadas no player e nos comentários usam a mesma lista. O app deixou de solicitar separadamente youtube.readonly e youtube.upload. O caminho avançado deixou de solicitar o escopo antigo do GData. Autorizações existentes podem conter permissões antigas. Esta mudança não as revoga.

### Como conferir
Compare DesktopScopes em AccountService.cs e a lista exibida pelo Google no fluxo real de autorização. Para examinar quais métodos da API pública aceitam uma permissão, execute na raiz do repositório com acesso à internet.

~~~powershell
./verificar-escopos.ps1
~~~

> **Limite do teste.** O script consulta o catálogo público da API sem entrar na conta. Ele não verifica o Console, os serviços internos, o consentimento individual ou a aprovação do projeto.

## 02. Alinhar o Google Cloud

Use o mesmo projeto do cliente de computador que gerou o pacote. Antes de retirar permissões declaradas, confira se há outros clientes ou versões em uso no mesmo projeto.

### Revisão do administrador
1. Em [Clientes](https://console.cloud.google.com/auth/clients), confirme o registro de computador. Em [Público](https://console.cloud.google.com/auth/audience), confira a situação da publicação. A tela de público mostra o limite associado a escopos ainda não aprovados.
2. Abra [Acesso a dados](https://console.cloud.google.com/auth/scopes) e escolha **Add or Remove Scopes**. Compare os endereços completos com os da página anterior. Registre somente o que a distribuição usa, com justificativa técnica. A nova versão preserva a exigência de youtube no histórico.
3. Na migração, mantenha o inventário de versões. Versões anteriores podem continuar solicitando youtube.readonly e youtube.upload. Retire-os da declaração apenas quando não forem mais solicitados por nenhum cliente em operação. Não cadastre o endereço antigo do GData para o cliente novo.
4. Confira os contatos, o domínio, a página inicial e o aviso de privacidade da sua edição. Verifique o acesso ao aviso e o aceite antes do uso no aplicativo. Em [Central de verificação](https://console.cloud.google.com/auth/verification), confira **Branding status** e **Data access status** separadamente.

### Páginas de sua distribuição
Mantenha a página inicial pública, com o nome do cliente, a finalidade, o suporte e links diretos para a política e os termos. Hospede a política no mesmo domínio da página inicial. Confirme a propriedade dos domínios e os URLs no Console. Um link para o código não comprova o domínio. Consulte os [requisitos de marca](https://developers.google.com/identity/protocols/oauth2/production-readiness/brand-verification).

### Decisão antes do envio
Se a única justificativa para uma permissão ampla for uma operação em interface interna, obtenha a confirmação de que o uso é permitido ou adapte a integração. Verifique o uso de dados, o acesso à mídia e as licenças. Consulte as [pendências do projeto](POLICIES.md) e as [regras do Google](https://developers.google.com/identity/protocols/oauth2/production-readiness/sensitive-scope-verification).

> **Produção e verificação.** É possível estar em produção com a marca aprovada e o acesso aos dados pendente. Só o Google pode conceder a aprovação. A publicação dos fontes não altera esse estado.

## 03. Demonstrar e validar

Use um canal de teste sob seu controle, um vídeo próprio e uma conta sem informações pessoais expostas. Não revogue a autorização de quem usa o aplicativo para preparar a demonstração.

### Roteiro do vídeo para análise
1. Mostre a versão do aplicativo e o botão de login. Selecione o idioma **English** na tela de consentimento do Google. Mostre os nomes do produto e do cliente de login, as permissões completas e o retorno ao perfil conectado. Proteja senhas, códigos e informações de sessão.
2. Demonstre a leitura do canal, inscrições e playlists. Mostre as ações em um item de teste, incluindo adicionar e retirar um vídeo de uma playlist. Explique o que o usuário acionou e qual dado foi alterado.
3. Demonstre comentários de teste e a seleção de miniatura. Antes de enviar um vídeo próprio privado, confira o aviso obrigatório na tela nos três idiomas e os limites de descrição dos [requisitos de envio](https://developers.google.com/youtube/terms/required-minimum-functionality). Mostre os pontos de acesso adicionais à autorização e as funções que usam o histórico. Distinga o que fica no PC do que depende da conta.
4. Mostre as opções de saída, exclusão de dados locais e [revogação de acesso](https://myaccount.google.com/permissions). Explique os dados que chegam ao serviço do assistente. Confira o [roteiro exigido pelo Google](https://support.google.com/cloud/answer/13804565?hl=en).

### Conferência final
O vídeo promocional do site não mostra a concessão de acesso. Grave a autorização real em inglês e o uso de cada permissão na edição em análise. Abra o link de demonstração em uma janela sem login para verificar o acesso dos revisores. Preencha justificativas verdadeiras, anexe o link e confira as informações antes de enviar a solicitação. Registre a data, a versão e o resultado. Depois da decisão, repita o teste com uma conta autorizada e sem concessão anterior.

> **Validação separada.** A verificação OAuth trata das permissões Google. O Windows avalia a assinatura e a reputação dos executáveis separadamente.
