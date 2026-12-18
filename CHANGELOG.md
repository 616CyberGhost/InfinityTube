# Histórico de versões

## 4.0.2 · 18/12/2026

A edição oficial usa um canal exclusivo. A transição requer instalação manual. Compilações locais usam somente um serviço próprio ou recompilação.

## 4.0.1 · 18/12/2026

Clique simples e duplo alternam a reprodução uma vez no player e no PiP. O gesto mantém o modo de exibição.

## 4.0.0 · 18/12/2026

- Ações de conta abrem o painel de login. O início continua livre para uso local.
- Atualização sem aprovação manual, com verificação da edição. Versões independentes precisam do próprio canal.

## 3.10.40 · 17/12/2026

Atualizador ativo na compilação padrão. O app solicita autorização temporária antes de baixar. Migração única das versões antigas pelo código-fonte.

## 3.10.39 · 17 de dezembro de 2026

- Os novos logins usam a mesma lista de duas permissões. As sessões de versões anteriores continuam legíveis. [Guia de verificação](docs/GOOGLE-CLOUD.md).
- A compilação independente deixa o atualizador desligado até que o responsável configure um canal. O pacote do projeto conserva a consulta no próprio app.
- Os eventos de interface acompanham as tarefas de atualização e verificam a página antes de reposicionar a rolagem. O monitor do envio libera a inscrição também em caso de falha.
- O processo de compilação aceita assinatura opcional do Windows. O manifesto de atualização continua separado.

## 3.10.38 · 17 de dezembro de 2026

- O manual e a cartilha ilustrada acompanham a instalação. Os guias de compilação separam o perfil autorizado e o independente.
- A compilação pode receber o registro de computador em ambiente privado. A versão do cliente e do teste de atualização usa a informação do assembly.
- Novo teste cobre a reabertura com instalador verificado em cache, o aviso único e o ponto vermelho. O usuário continua decidindo quando instalar.

## 3.10.37 · 17 de dezembro de 2026

- O app volta a verificar atualizações automaticamente ao abrir e a cada seis horas, inclusive se a verificação anterior estava desligada.
- Configurações mantém um botão para verificar manualmente. A preferência antiga de download continua valendo e a instalação exige confirmação.
- O código público ganhou um script de compilação, o guia ilustrado e os endereços padrão do assistente e do atualizador.

## 3.10.36 · 17 de dezembro de 2026

- Quando o serviço de classificação falha, o assistente tenta responder com os turnos da conversa. Se o histórico não resolver a pergunta, pede um esclarecimento específico.
- Esse caminho evita transformar uma referência ao chat em pesquisa pública. Pedidos explícitos de busca continuam usando a pesquisa.
- Teste de regressão com falha simulada de classificação e registro central de releases.

## 3.10.35 · 17 de dezembro de 2026

- Configurações com um único botão para verificar atualizações do InfinityTube.
- Dependências nativas continuam incluídas no instalador completo. Retiradas as consultas de versões individuais na abertura do app.
- Identidade do projeto no aviso MIT e documentação jurídica revisadas.

## 3.10.34 · 17 de dezembro de 2026

- Um único manifesto para o canal de atualização. Removida a resposta antiga que mantinha clientes 3.10.30 e 3.10.31 na versão anterior.
- Aviso de oito segundos uma vez por abertura e ponto vermelho persistente. A ação muda de baixar para instalar quando o pacote é validado.
- Notas da versão em português, inglês e espanhol. Dispensar preserva o acesso pelo ícone e pelas configurações.
- Verificação pela versão em execução, nova tentativa após falha e conferência do arquivo em cache antes de instalar.
- Verificação da versão após a troca e restauração em caso de falha. Atualização de documentação, preparação de dependências e testes reproduzíveis.

A 3.10.34 foi a primeira versão deste repositório público. As notas exibidas no cliente são editadas em [update-worker/notes](update-worker/notes) antes da assinatura.
