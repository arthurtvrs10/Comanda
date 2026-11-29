# Comanda · por Varthex

### VComanda Windows 1.4.12

- A faixa padrão das comandas começa em **100** quando não há preferência salva. A faixa já configurada continua valendo.
- Em **Impressoras → Caixa e cozinha**, selecione as impressoras encontradas pelo Windows e clique em **Salvar**. A cozinha pode usar a impressora do caixa.
- Em Mesas/Comandas, **Atualizar** e **Juntar comandas** têm acesso direto. Ao adicionar um produto, o aplicativo exibe uma confirmação temporária.

A identidade **Comanda · por Varthex** aparece na abertura, área de trabalho, ajuda e rodapé. [Logos e recursos da marca](brand/comanda-varthex/README.md).

Sistema Windows para organizar mesas, comandas e consumo em pequenos estabelecimentos de alimentação. Produtos, atendimento, fechamento e histórico funcionam localmente, sem depender da internet.

**Em desenvolvimento, fora da 1.4.10:** chamadas das mesas e QR Codes, alterações recentes do KDS, complementos/estoque, recuperação por e-mail e transferência de licença por código curto.

**Release 1.4.10 · 30/10/2026 · pré-release em testes.** Centraliza a fonte de publicação e bloqueia pacotes desatualizados, mantendo os campos da comanda, QR/link, OneDrive e impressão já aprovados. Windows x64 com runtime .NET e ativação offline.

## Baixar para Windows

O repositório é privado: o download pelo GitHub exige uma conta com acesso.

| Edição | Catálogo em uma base nova | Download |
| --- | --- | --- |
| Normal | Vazio, para produtos reais | [Instalador](https://github.com/arthurtvrs10/Comanda/releases/download/v1.4.10/VarthexComanda-1.4.10-Setup-win-x64.exe) · [SHA-256](downloads/windows/VarthexComanda-1.4.10-Setup-win-x64.exe.sha256) |
| Demonstração Lanchonete | 12 produtos fictícios com fotos | [Instalador](https://github.com/arthurtvrs10/Comanda/releases/download/v1.4.10/VarthexComanda-Demo-1.4.10-Setup-win-x64.exe) · [SHA-256](downloads/demo/VarthexComanda-Demo-1.4.10-Setup-win-x64.exe.sha256) |
| Demonstração Restaurante | 16 produtos, com marmitas UN/KG e fotos reais de referência | [Instalador](https://github.com/arthurtvrs10/Comanda/releases/download/v1.4.10/VarthexComanda-Demo-Restaurante-1.4.10-Setup-win-x64.exe) · [SHA-256](downloads/demo-restaurante/VarthexComanda-Demo-Restaurante-1.4.10-Setup-win-x64.exe.sha256) |

As três edições usam instalações e bases separadas. Atualizar preserva os dados; os catálogos não são repostos em bases existentes. Sem vendas/comandas de exemplo. Preços de demonstração ilustrativos. Faça backup e feche o sistema antes de atualizar.

**Validação:** migração de dados antigos, persistência dos cinco tipos, salvamento dos campos e operador automático testados. [Notas, resultados e limites da 1.4.10](downloads/RELEASE-1.4.10.md).

## Novidades da 1.4.10

- Fonte de publicação única: **codex/release-atual**, sempre descendente da última release publicada.
- Preparação em uma única pasta gerada: **artifacts/release-atual**. Cópias antigas de fonte ou executáveis não são fontes de publicação.
- Os scripts bloqueiam fonte sem identificação, commit desatualizado, arquivos alterados após a preparação, metadados divergentes e reaproveitamento de binários de outro pacote.
- Cada aplicativo distribuído inclui **publicacao.json**, com versão, commit e hashes dos binários, para rastrear exatamente o que foi instalado. É rastreabilidade local, não uma assinatura de código.
- Limpeza das cópias antigas com inventário e preservação de dados/credenciais. Fontes antigas elegíveis são arquivadas em ZIP antes da remoção das pastas.

## Novidades da 1.4.9

- Removidos o seletor **Responsável** e o botão **Vincular cliente**. O operador continua identificado pela conta conectada.
- **Cliente (opcional)** no próprio formulário, com indicação “Nome do cliente”.
- **Tipo de pedido** obrigatório: Local (Mesa), Salão, Balcão, Para levar e Delivery.
- **Observações (opcional)** em campo multilinha, com indicação “Ponto da carne, alergias...”, seguido de **Em fechamento**.
- Cliente, tipo e observações salvos juntos; mudar o tipo, sair ou abrir produtos preserva o preenchimento válido. Comandas bloqueadas não permitem alterações.
- Nova migração apenas de tipo de pedido: comandas antigas mantêm os dados e recebem Local (Mesa) quando vinculadas a mesa, ou Balcão nos demais casos. Faça backup antes de atualizar.

![Comanda com os campos restaurados](docs/design/release-1.4.9/comanda-formulario-claro.png)

Captura WPF real com base e operador de teste. As mudanças recentes do KDS e complementos/estoque continuam fora do instalador.

## Novidades da 1.4.8

- QR Code e link de acesso priorizam redes reais com gateway, em vez dos adaptadores de Hyper-V, WSL, VirtualBox e VPN.
- Link completo visível abaixo do QR Code em **Configurações → Servidor / acesso pelo celular**. O campo, o QR e o botão **Copiar link de acesso** usam a mesma chave de sessão.
- Sem uma rede local adequada, aparece somente `127.0.0.1`, que funciona apenas no próprio PC. Conecte à rede e clique em **Atualizar informações**.
- Não há IP fixo universal: o endereço é detectado em cada instalação. Nunca copie links ou chaves de capturas/documentação para operação.

## Novidades da 1.4.7

- Demonstração Restaurante: marmitas por unidade e por quilo, refrigerantes 2 L e 1,5 L, Fanta, Monster, Coca KS, sucos feitos na hora, balinhas, paçoca, batata e pudim. [Catálogo e fontes das fotos](demo-restaurante/README.md).
- OneDrive como opção padrão de backup, com confirmação da pasta e cópia local preservada. O aplicativo OneDrive realiza a sincronização. [Fluxo e validação](specs/2026-10-30-backup-onedrive-padrao.md).
- Corrigidos o corte da prévia nas impressoras e a presença do atalho Alterar senha no menu.
- Chamadas/QR Codes, KDS recente, complementos/estoque, tipo de pedido e recuperação por e-mail permanecem fora dos instaladores.

![Catálogo de demonstração Restaurante](docs/design/release-1.4.7/catalogo-restaurante.png)

## Recursos mantidos da 1.4.6


- Dados de primeiros passos e Geral sincronizados, com preservação dos rascunhos.
- Mesmo editor de ticket nas configurações e impressoras, com salvamento compartilhado.
- Balão de ajuda do mascote disponível em cada abertura.

- Faixa de primeiros passos com 52 px, progresso real das sete etapas e opção de ocultar na sessão.
- Pagamento sem o controle “Conferir e rachar a conta”, com resumo adaptado a janelas menores e rodapé sem sobreposição.
- Imagem do estabelecimento cadastrada em **Configurações → Configurações do sistema → Geral**, compartilhada com o ticket. Nome obrigatório identificado por asterisco vermelho; CPF/CNPJ, telefone e CEP formatados.
- Layout em **Configurações → Impressoras → Layout do ticket**, com prévia da conta de mesa e opções de conteúdo. O botão “Selecionar logo” foi retirado; a imagem é cadastrada em Geral.
- Abertura maximizada e retirada de controles redundantes do atendimento. Complementos, estoque e recuperação por e-mail permanecem em desenvolvimento.

<img src="docs/design/atual-2026-10-30/primeiros-passos.png" alt="Faixa compacta Primeiros passos com progresso ilustrativo de duas das sete etapas e botão Configurar agora" width="1000">

A faixa acima foi renderizada pelo controle WPF real; a contagem 2 de 7 é apenas o cenário de teste. Em operação, o progresso vem das etapas validadas do rascunho.

## Novidades da 1.4.5

- **KDS em Kanban:** cinco raias, contadores, títulos editáveis, abertura maximizada e cartões separados por etapa. Novos lançamentos da mesma comanda aparecem em Pendente sem alterar os itens em preparo ou prontos.
- **Movimentação:** arraste pelas áreas não clicáveis, cursor de mão, prévia inteira e animação, ou botão de seta para avançar. Cancelamento com confirmação e impressão com prévia no cartão.
- **Painel simplificado:** Chamadas mais estreita, ícones de áudio e limpeza, indicador de última atualização no topo e rolagem independente por raia. Limpar entregues oculta apenas a visualização, preservando pedidos, estados e vendas.
- **Alertas:** campainha dupla para novos itens e marimba para pedido pronto; Preparando e Entregue sem som. Aviso de volume abaixo de 80% ou mudo, com opção de não repetir. O sistema não altera o volume do Windows.
- **Primeiros passos:** assistente Windows de sete etapas, rascunho, validação sequencial, CPF/CNPJ e telefone formatados, dados do estabelecimento, prévia do cupom, comandas, produtos, pagamentos e equipe. Na release, acesso pelo botão Primeiros passos em Geral; no código atual, pela faixa compacta abaixo da barra de comandos.
- Formas de pagamento selecionadas no assistente são respeitadas no fechamento. Os protótipos de pagamento permanecem ferramentas de desenvolvimento, sem substituir o fluxo operacional.

**Complementos, estoque e as quatro migrações em desenvolvimento não fazem parte desta versão.** A coluna Chamadas não tem envio pelas mesas conectado. Fluidez do arraste/rolagem, áudio no equipamento e impressão física continuam sujeitos à homologação manual. Consulte as [notas da 1.4.5](downloads/RELEASE-1.4.5.md).
## Novidades da 1.4.3

- **Colaboradores:** e-mail, percentual de comissão cadastrado, múltiplas funções, login opcional, acesso liberado, administrador e habilitação de senha mestra. O percentual é um dado cadastral; esta versão não apura nem paga comissões.
- **Permissões:** controle por área e operação, cópia entre colaboradores e autorização pontual com login e senha de uma pessoa habilitada.
- **Lista de colaboradores:** indicadores verdes/vermelhos acompanhados de texto e paginação adaptada ao espaço da janela.
- **Acesso sem senha:** concluir ou fechar um atendimento respeita a configuração de segurança desativada, preservando a sessão individual e suas permissões. O bloqueio manual continua disponível.
- **Servidor:** guia em Ajuda → Como habilitar o servidor e na janela do servidor, com orientação para quem cancelou o aviso de rede do Windows. O aplicativo não desativa nem altera automaticamente o firewall.
- **Site:** mascote, apresentação do atendimento pelo celular e ajustes visuais.

Produtos, complementos, estoque de complementos e novas regras de personalização continuam em desenvolvimento e não integram esta release, inclusive no navegador. Não há mudança no banco de dados nesta publicação.

[Notas e arquivos da 1.4.3](downloads/RELEASE-1.4.3.md).

## Principal, Balcão, Cozinha e atendimento pelo celular

Principal reúne Mesas / comandas, Produtos, os dois históricos e Painel de senhas. COZINHA (KDS) é uma categoria própria; Configurações e Ajuda permanecem. As antigas categorias Produtos, Marketing, Financeiro, Relatórios e Apps foram removidas da navegação.

O primeiro servidor local permite ao garçom abrir comandas e lançar produtos pelo navegador na mesma rede. O servidor inicia ao abrir o desktop. Em **Configurações → Servidor / acesso pelo celular**, selecione o IP da rede e leia o QR Code no celular. Informe seu nome antes de lançar itens; quantidade e observação seguem as regras de UN/KG/L. Cobrança e fechamento ficam no computador. Pare o servidor antes de restaurar backups.

**Servidor automático na 1.4.1:** o servidor inicia automaticamente ao abrir o Comanda. O painel **Informações do Servidor**, acessível pelo mesmo comando em Configurações, reúne nome do computador, IPs, porta, QR Code e acessos autenticados desta sessão. Permite desativar o início automático, testar o serviço neste PC e iniciar/parar manualmente. Porta ocupada ou falha de inicialização não impedem o uso do desktop; restauração mantém o servidor parado. Essa atualização está incluída nos dois instaladores da 1.4.1. [Fluxo e validação](specs/2026-10-24-servidor-automatico-informacoes.md).

**Atendimento na 1.4.1:** Configurações → **Logs e fila de eventos** acompanha o servidor e o desktop com busca, filtros e detalhes. Quantidade de comandas configurável até 500 posições; pedidos anteriores preservados. No catálogo de fotos, UN adiciona uma unidade no clique, KG/L abrem personalização e … permite personalizar qualquer medida. O KDS destaca itens prontos com texto verde e riscado. [Contrato e validação](specs/2026-10-24-registros-kds-limite-catalogo.md). Os botões + e … ficam dentro do cartão, abaixo do preço.


No celular, abrir uma comanda mostra seus itens, observações e total. **+ Produtos** abre uma tela separada com busca, categorias e cartões com as mesmas fotos cadastradas no desktop. Toque no cartão para ajustar quantidade/observações e confirmar; o sistema retorna à comanda atualizada. Produtos sem imagem mostram um substituto neutro. [Fluxo e validação](specs/2026-10-23-web-comanda-catalogo-fotos.md).

**Cozinha (KDS) no desktop:** cartões por comanda/mesa, observações, estados Pendente → Em preparo → Pronto → Entregue, ações por item e pelo conjunto exibido e aviso sonoro opcional. Os antigos filtros de local/situação foram retirados do painel atual. Atualiza a cada três segundos; atenção após 10 minutos e atraso após 20. Entrega e cobrança são independentes. [Fluxo, migração e validação](specs/2026-10-23-cozinha-kds-desktop.md).

A release 1.4.1 integra esses recursos aos dois instaladores. HTTP local verificado; homologação em celular físico e outras redes permanece pendente. [Contrato e limites](specs/2026-10-23-principal-servidor-local.md) · [Decisão arquitetural](docs/docs/adr/0006-servidor-local-atendimento-movel.md).

## Celular e firewall

O servidor inicia automaticamente no desktop, na porta padrão **3001**. Confira em **Configurações → Servidor / acesso pelo celular**; se o início automático estiver desativado, clique em **Iniciar servidor**. Selecione o IP da rede e leia o QR Code atualizado no celular conectado ao mesmo Wi-Fi. O link completo aparece abaixo do QR Code e pode ser copiado. Ele contém a chave da sessão; abrir apenas o endereço não autoriza operações. Wi-Fi e Ethernet com gateway têm prioridade; redes virtuais não são anunciadas. Não use o IP de Hyper-V/WSL nem o localhost no celular. Fechar o aplicativo ou parar o servidor encerra o acesso; reiniciar exige um novo link.

O instalador não altera o firewall. Se houver bloqueio, permita o executável instalado no perfil da rede, somente entrada TCP na porta escolhida e sub-rede local. Regras de bloqueio prevalecem sobre permissões. Não desligue o firewall nem encaminhe portas no roteador. A permissão de um executável em artifacts não cobre necessariamente o caminho instalado. A demonstração oferece o mesmo servidor com base separada.

## Landing page

A apresentação está em `site/`, em Next.js e TypeScript, separada do servidor de atendimento. Execute `npm ci` nessa pasta e `npm run dev -- --port 3010`. Para produção local: `npm run build` e `npx next start --port 3010`. A porta 3010 evita conflito com o acesso móvel em 3001.

## Novidades da 1.4.2

- **Arraste das nove janelas internas:** Mesas / comandas, Balcão, Produtos, históricos de pedidos e vendas, Cozinha, Configurações, Backup e Logs compartilham a mesma correção. O movimento usa a posição do mouse em uma referência fixa e aplica apenas o destino mais recente por quadro, sem acumular posições intermediárias.
- **Cronômetros durante o gesto:** a atualização visual dos tempos das comandas pausa durante o arraste e retoma no próximo segundo, calculando o tempo real.
- **Validação:** 869 testes aprovados em Release, incluindo 17 testes de janelas e movimento. Rajadas de 2.002 movimentos nas nove telas preservam conteúdo, posição final e medição. A fluidez com mouse físico ainda precisa ser confirmada no uso real.

[Notas, arquivos e limites da 1.4.2](downloads/RELEASE-1.4.2.md).

### Recursos da 1.4.1 mantidos

- **Servidor automático:** preferência e porta salvas, informações de rede, QR Code, teste local e acessos autenticados da sessão. Falhas de inicialização não bloqueiam o desktop.
- **Logs e fila de eventos:** em Configurações, consulte registros com detalhes, busca e filtros. Acompanhe abertura de comandas, inclusão de itens e preparo no desktop e no servidor, com estados reais de espera, processamento e conclusão. A fila não reenvia pedidos.
- **Até 500 comandas:** configure de 1 a 500 posições em Numeração de pedidos. A faixa respeita o número inicial; pedidos existentes e históricos são preservados.
- **Catálogo por medida:** clique no cartão ou em + para adicionar uma unidade de UN. KG/L abrem a personalização para informar a medida. … sempre personaliza. As ações ficam dentro do cartão, abaixo do preço.
- **KDS mais claro:** itens prontos ficam com texto verde e riscado; observações permanecem legíveis.

[Notas, verificação e limites da 1.4.1](downloads/RELEASE-1.4.1.md).

## Recursos mantidos

- **Pagamento por etapas:** selecione dinheiro, Pix, débito ou crédito, informe o valor na janela de lançamento e confirme o recebimento. Registros parciais e mistos ficam salvos; resumo com valor pago, recebido, troco em dinheiro, saldo e progresso. Finalize ou finalize e imprima após quitar a conta.
- **Pagamento atual:** o controle “Conferir e rachar a conta” foi removido do código de desenvolvimento. O recebimento parcial por valor e com formas diferentes permanece disponível; o resumo mostra total pago e saldo.
- **Drive após o login:** convite uma vez por abertura quando não conectado. Adiar mantém a conexão manual em Backup → Google Drive; bloquear/desbloquear não repete o convite.
- **Renovação por WhatsApp:** aviso nos últimos sete dias da licença, com destaque vermelho e botão verde. A renovação é combinada com o suporte, e a nova chave é inserida na ativação.
- **Demonstração pronta para começar:** catálogo de exemplo sem pedidos, comandas ou vendas pré-abertas. Os dados reais ficam separados.

- **Configurações redesenhadas:** navegação com ícones, toggles com estado visível, campos agrupados e aviso de alterações reais. A quantidade de comandas fica em Numeração de pedidos.
- **Acesso opcional:** instalações novas abrem na área inicial, sem senha e sem abrir comandas automaticamente. Sem login individual, o acesso segue a preferência de segurança. Após login individual, as permissões do colaborador controlam o acesso.
- **Proteção por senha:** ao ligar o toggle em Segurança, crie e confirme a senha de acesso e uma senha de recuperação diferente (mínimo de 4 caracteres). Salve as alterações para aplicar. Login inicial: `gestor`.
- **Bloqueio e recuperação:** com proteção ativa, o login aparece ao iniciar e bloquear. Campos centralizados, placeholders, toggle Mostrar senha e sistema desfocado ao fundo. Esqueci minha senha permite definir uma nova senha de acesso usando a senha de recuperação, sem internet.
- **Impressos térmicos:** conta, cozinha, reimpressão, fichas e teste de impressora com papel de 58 ou 80 mm, conforme a impressora configurada.

- **Área de trabalho com janelas internas:** abra, mova, redimensione, maximize e organize os módulos abaixo da Ribbon. A antiga tela de seleção de perfis foi removida.
- **Abertura com a marca:** arte abstrata, logo central, versão e indicação de carregamento. Permanece por pelo menos 5 segundos antes de apresentar a tela principal.
- **Modo escuro por toggle:** ative ou desative no cabeçalho; a preferência fica salva neste computador. Fundo padrão com logo central: cinza no claro e azul profundo no escuro, preservando imagens e cores personalizadas. Controles com superfícies neutras nos dois temas.
- **Mesas e comandas:** observações, identificação do operador conectado, prioridades por cor, transferência/cópia de itens e indicação amarela de **Em fechamento**. Numeração inicial configurável.
- **Catálogo e lançamento:** produtos com fotos ou em lista, filtro por categoria, ordenação visível e personalização de quantidade e observações. Venda por **UN, KG ou L**, com até três casas decimais para KG/L.
- **Backup com progresso:** janela própria, barra e mensagens da execução, restauração de dados e fotos, Google Drive por OAuth preparado e OneDrive por pasta sincronizada.
- **Ajuda:** painel compacto ao lado do atalho, WhatsApp, RustDesk, sugestões e tutorial guiado. A central de ajuda está em preparação.
- **Relatórios:** Histórico de pedidos e Histórico de vendas reunidos em Principal. Pesquisa, colunas, ordenação, exportação Excel e prévia de impressão; detalhes preservam os registros originais.

## Recursos

| Área | O que oferece |
| --- | --- |
| Produtos | Categorias, preço de custo e venda, fotos, unidades de venda e ativação/desativação |
| Atendimento | Mesas opcionais, comandas numeradas, cliente opcional, itens, quantidades, observações e total |
| Fechamento | Recebimentos manuais parciais/mistos por valor, saldo, troco em dinheiro e finalização com impressão |
| Relatórios | Históricos de pedidos e vendas, filtros, colunas, detalhes, Excel, impressão e resumo diário |
| Continuidade | Backup automático/manual local, checksum, restauração, recuperação de comandas e logs |
| Acesso | Senha opcional, login de gestor/colaboradores, senha de recuperação offline e licença vinculada ao computador |

A cobrança é realizada fora do sistema; não há integração com maquininha, emissão fiscal ou estoque completo. O atendimento pelo celular depende do servidor e da mesma rede. A Cozinha (KDS) é local, sem KDS web. Pedidos independentes e evolução do atendimento continuam no [plano](docs/docs/21-evolucao-atendimento.md).

## Instalar e começar

1. Escolha a edição normal ou demonstração e execute o instalador.
2. Ative o aplicativo com a licença fornecida pelo responsável.
3. A instalação nova abre sem senha. Na edição normal, cadastre categorias e produtos; a demonstração já traz o catálogo fictício. Se a proteção estiver ativada, entre com seu login e senha.
4. Abra **Principal → Mesas / comandas**, selecione o número e lance os produtos.
5. Confira o total e realize a cobrança externamente. Em Pagamento, selecione a forma, registre cada recebimento e finalize quando o saldo estiver quitado.

A edição normal usa `%LOCALAPPDATA%\VarthexComanda` e a demonstração usa `%LOCALAPPDATA%\VarthexComandaDemo`. Os atalhos e instalações são separados; a demonstração abre pelo atalho **Comanda Demonstração**. O catálogo fictício é carregado somente na primeira base vazia e não substitui alterações posteriores.

Para ativar a senha: **Configurações → Configurações do sistema → Segurança → Ativar proteção por senha**. O toggle abre o cadastro; cancelar mantém a proteção desativada. Guarde a senha de recuperação separadamente. Quem já tem credenciais pode configurar ou alterar a recuperação em **Segurança → Senha de recuperação**, confirmando a senha de acesso atual. Não há senha mestra universal. A recuperação por e-mail não está ativa nos instaladores publicados; a implementação em desenvolvimento aguarda domínio e configuração do Resend.

A proteção é local e não substitui o controle de acesso do Windows. Atualizações preservam a preferência existente; desative o toggle e salve caso queira acesso livre. Enquanto houver alterações pendentes, salve antes de gerenciar as senhas.

Em **Configurações → Backup e restauração**, escolha a pasta local e faça uma cópia. O Google Drive exige cadastrar/importar um cliente OAuth de aplicativo para computador; nenhuma credencial acompanha o instalador. O convite aparece uma vez por abertura, depois do login, e pode ser adiado após cinco segundos; para conectar mais tarde, abra Backup → Google Drive. O OneDrive usa a pasta sincronizada pelo aplicativo instalado no Windows. O backup local continua disponível sem conexão.

[Operação e recuperação](docs/docs/12-operacao-implantacao.md) · [Licenciamento](docs/docs/20-licenciamento-offline.md) · [Configurar Google Drive](docs/docs/22-configuracao-google-drive.md)

## Pagamento e renovação

<img src="docs/design/atual-2026-10-30/pagamento.png" alt="Pagamento com formas à esquerda, resumo dos recebimentos e saldo restante" width="1000">

<img src="docs/design/atual-2026-10-30/aviso-renovacao.png" alt="Aviso de vencimento em vermelho e botão verde de renovação pelo WhatsApp" width="540">

Recebimentos são registros manuais da cobrança externa, sem integração bancária. Remover um lançamento não faz estorno. Enquanto houver recebimentos ativos, alterações dos itens e cancelamento da comanda ficam bloqueados. Não há fiado, taxas/descontos ou dados de maquininha nesta entrega.

A atualização adiciona a migração de recebimentos à comanda e à venda. Mantenha o backup antes de atualizar; o sistema preserva uma cópia antes de migrar.

## Dados do estabelecimento e acesso

<img src="docs/design/atual-2026-10-30/estabelecimento.png" alt="Configurações gerais com imagem do estabelecimento, ajuda nos campos e CPF/CNPJ formatado" width="1000">

<img src="docs/design/atual-2026-10-30/bloqueio.png" alt="Login e senha com toggle Mostrar senha e sistema desfocado ao fundo" width="1000">

## Telas do código atual

Capturas reais da interface WPF geradas em **30/10/2026**, com dados fictícios, a partir do código de desenvolvimento. Não representam uma nova release nem contêm registros de clientes. Algumas imagens do shell mostram o atalho Complementos, que continua fora dos instaladores publicados. [Galeria, origem e limites das capturas](docs/design/atual-2026-10-30/README.md).

**Janelas organizadas na área de trabalho**

<img src="docs/design/atual-2026-10-30/janelas-claro.png" alt="Mesas e produtos em janelas internas independentes na área de trabalho, com dados fictícios" width="1000">

**Balcão**

<img src="docs/design/atual-2026-10-30/balcao.png" alt="Balcão atual com pedidos fictícios e ações de atendimento" width="1000">

**Tela de abertura**

<img src="docs/design/atual-2026-10-30/abertura.png" alt="Abertura Comanda por Varthex com arte abstrata, logo branco, carregamento e versão 1.4.5" width="760">

**Modo escuro e toggle ativado**

<img src="docs/design/atual-2026-10-30/principal-escuro.png" alt="Tema escuro com alternância ativada, fundo azul profundo e marca Comanda centralizada" width="1000">

**Grade de comandas**

<img src="docs/design/atual-2026-10-30/atendimento-grade.png" alt="Grade atual de comandas livres e ocupadas, com barra de rolagem" width="1000">

**Consumo e fechamento**

<img src="docs/design/atual-2026-10-30/atendimento-comanda.png" alt="Comanda com cliente opcional, tipo de pedido, observações, prioridade e pagamento" width="1000">

**Produtos em janela interna**

<img src="docs/design/atual-2026-10-30/produtos.png" alt="Janela interna de produtos com busca, ordenação e ações de cadastro" width="1000">

**Histórico de vendas**

<img src="docs/design/atual-2026-10-30/historico.png" alt="Histórico com filtro de data, vendas e detalhes dos itens" width="1000">

**Histórico de pedidos**

<img src="docs/design/atual-2026-10-30/historico-pedidos.png" alt="Histórico de pedidos com pesquisa por período, colunas, situação, totais e exportação" width="1000">

**Catálogo com fotos e ações abaixo do preço**

<img src="docs/design/atual-2026-10-30/catalogo-fotos.png" alt="Produtos com fotos, preço e botões de adicionar e personalizar dentro do cartão" width="1000">

**Logs e fila de eventos**

<img src="docs/design/atual-2026-10-30/logs-eventos.png" alt="Fila de eventos do servidor e desktop com origem, operação, estado e filtros" width="1000">

**Cozinha (KDS)**

<img src="docs/design/atual-2026-10-30/cozinha-kds.png" alt="Cozinha com observações destacadas e itens prontos em verde e riscados" width="1000">

**Layout do ticket da conta**

<img src="docs/design/atual-2026-10-30/layout-ticket.png" alt="Layout do ticket com opções de conteúdo e prévia da conta com faixa preta no número da comanda" width="1000">

A opção de logo depende da imagem salva em Geral. A largura configurada para a impressora prevalece na impressão física.

**Servidor e acesso pelo celular**

<img src="docs/design/atual-2026-10-30/servidor.png" alt="Painel do servidor com dados fictícios de rede, serviço e QR Code de teste para acesso pelo celular" width="1000">

O QR Code da imagem pertence ao cenário de teste; use o código exibido no seu computador.

## Android — gerador de licenças

O aplicativo Android é exclusivo do responsável pela emissão de licenças; não é um aplicativo de atendimento. A chave privada do emissor não acompanha os pacotes e não deve ser compartilhada com clientes.

[Downloads e instruções do emissor](mobile/licencas/README.md) · [Arquivos Android](downloads/android/README.md)

## Desenvolvimento

Stack atual: **C# e .NET 10 LTS, WPF/MVVM, SQLite e Entity Framework Core**, com camadas Domain, Application, Infrastructure e Desktop.

No Windows, com SDK .NET 10:

```powershell
dotnet build backend/VarthexComanda.slnx
dotnet test backend/VarthexComanda.slnx --configuration Release
dotnet run --project backend/src/VarthexComanda.Desktop
```

Publicação oficial: `pwsh -File scripts/Preparar-Publicacao.ps1`. Use a branch local `codex/release-atual`, atualizada a partir de `origin/codex/release-atual`, e integre nela somente os commits aprovados. O comando exporta esse commit, verifica os recursos já publicados e gera as três edições em `artifacts/release-atual/pacotes`. `-SomentePreparar` prepara a fonte sem compilar. Depois de preparar, não edite a cópia: altere o código no Git, commite na fonte de publicação e prepare novamente.

Os geradores individuais e `publicar.ps1` agora exigem a fonte preparada. `gerar-demo.ps1 -PublicacaoExistente` também confere commit, versão e hashes. Não use mais scripts temporários de `artifacts` para montar uma release. A pasta gerada não deve ser usada como projeto de desenvolvimento.

Validação das proteções: `pwsh -File scripts/Testar-Publicacao.ps1 -PastaPublicacaoValida artifacts/release-atual/pacotes/publish/win-x64`. Limpeza com prévia: `pwsh -File scripts/Limpar-CopiasAntigas.ps1`; aplique com `-Aplicar` após conferir o inventário em `artifacts/limpeza-publicacao`. O código atual, dados, segredos, ferramentas e diretórios em uso são preservados.

Distribua somente os pacotes preparados. A pasta `artifacts` pode conter material privado do emissor e não deve ser publicada inteira. JSON OAuth, tokens Google e chaves privadas ficam fora do Git e dos instaladores.

## Documentação e validação

As imagens deste README foram atualizadas em 30/10/2026. Os instaladores 1.4.10 incluem os ajustes de configuração, impressão, início e pagamento. Chamadas/QR Codes e alterações recentes do KDS continuam fora desta publicação. Os arquivos e as evidências das versões anteriores permanecem disponíveis.

Resultados desta correção e limites de homologação: [notas da 1.4.10](downloads/RELEASE-1.4.10.md). Capturas e testes locais não certificam hardware ou instalação em Windows limpo.

- [Índice completo](docs/README.md)
- [Notas e evidências da 1.4.0](specs/2026-10-22-release-1.4.0.md)
- [Atualização da 1.4.0, capturas e novos pacotes](specs/2026-10-22-atualizacao-release-1.4.0.md)
- [Abertura do sistema](specs/2026-10-22-tela-abertura.md)
- [Histórico de alterações](docs/CHANGELOG.md)
- [Drive, medidas e migração](specs/2026-10-22-drive-oauth-medidas-venda.md)
- [Plano de evolução](docs/docs/21-evolucao-atendimento.md)
- [Homologação](docs/homologacao/README.md)

Testes automatizados e capturas locais não substituem homologação no estabelecimento, instalação em Windows limpo ou ensaio de autorização e backup com conta Google real.

## Licença do código

Nenhuma licença de uso do código foi definida. A licença comercial de ativação do aplicativo é um assunto separado.

### Impressão sincronizada

![Editor do cupom em Configurações](docs/design/release-1.4.6/cupom-integrado-escuro-1180.png)

## Conectar o celular: QR Code e link de acesso

1. Mantenha o Comanda aberto no PC e conecte o celular ao Wi-Fi do mesmo roteador. O PC pode estar no cabo Ethernet.
2. Abra **Configurações → Servidor / acesso pelo celular**. Inicie o servidor se estiver parado.
3. Confira o endereço selecionado e use **Copiar link de acesso**, o campo abaixo do QR ou leia o QR com o celular. Todos representam o mesmo acesso desta sessão.
4. Se não abrir, confira a rede de convidados/isolamento entre aparelhos e a permissão de entrada TCP da porta do servidor no Firewall para o executável instalado. Não é preciso desligar o firewall.
5. Ao reiniciar o servidor ou mudar de rede/IP, volte à tela e obtenha o novo link. Um favorito antigo pode ficar inválido.

Formato ilustrativo: `http://IP_DA_REDE:3001/#chave=CHAVE_DA_SESSAO`. O endereço e a chave são gerados no PC; não há um link único que sirva em todos os estabelecimentos. Compartilhe o link apenas com a equipe autorizada.

![Servidor com QR e link completo](docs/design/release-1.4.8/servidor-ativo-claro.png)

Captura de teste local com porta e chave temporárias; não é um endereço de produção.
