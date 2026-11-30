# Comanda — Estoque, ficha técnica e produto

Proposta de MVP para uma loja piloto. Complementa o [planejamento financeiro e fiscal](PRD-financeiro-fiscal-restaurantes.md). A hipótese é que o gestor ou a cozinha registra as compras e o cadastro de receitas, enquanto a equipe de atendimento segue lançando produtos na comanda. O piloto precisa validar essa divisão de responsabilidades.

## Problema e resultado esperado

Hoje, a calculadora pede quantidade comprada, valor pago e quantidade usada a cada simulação. O produto pode guardar o custo calculado em centavos, mas a ficha e os dados da compra não são reaproveitados. A árvore de desenvolvimento já tem controle de estoque para complementos. Insumo de receita, produto vendido e complemento são papéis diferentes: não duplicar saldos nem reaproveitar o controle de complementos como se fosse um estoque de ingredientes.

Objetivo: registrar uma compra uma vez, usar seu custo em todas as receitas que usam aquele insumo e reabrir a ficha no produto. Associar o consumo à venda só depois de validar ingredientes, unidades e saldos, sem trabalho extra no caixa.

## Fluxo principal

| Onde | O que a pessoa faz | O que o Comanda reaproveita |
|---|---|---|
| **Estoque → Registrar compra** | Seleciona ou cria o insumo e informa quanto comprou, unidade e total pago. Comprar de novo só exige uma nova entrada. | Nome, unidade-base, saldo e custo médio. A compra fica vinculada ao movimento. |
| **Produtos → Adicionar produto → Calcular custo** | Busca e seleciona um insumo do estoque, informa quanto usou e confirma. Escolhe quantas porções a receita rende, se forem mais de uma. | Nome, medidas compatíveis e custo médio. Aproveitamento começa em 100%. A pessoa não redigita quantidade comprada nem preço pago. |
| **Produtos → Salvar** | Salva normalmente. | Grava o produto e a ficha juntos. Ao reabrir, os ingredientes e quantidades já estão presentes. |
| **Atendimento → Adicionar produtos** | Seleciona o produto como faz hoje. | Quando o controle por receita estiver ativo, o Comanda usa a ficha do produto para registrar consumo, sem pedir os ingredientes no caixa. |

**Exemplo fictício:** entram 2 kg de frango por R$ 40. Uma receita usa 300 g e rende uma porção. O Comanda calcula R$ 6. Se ainda houver os 2 kg no estoque e chegarem mais 3 kg por R$ 75, o custo médio passa a R$ 23/kg. Os mesmos 300 g passam a custar R$ 6,90 nas novas simulações. O preço do cardápio e o custo registrado em pedidos anteriores ficam como estavam. Com rendimento de 80%, 300 g úteis representam 375 g consumidos; o custo muda junto com a quantidade.

## O que fica visível

- **Estoque:** busca, saldo em unidade legível, custo médio e botão **Registrar compra**. O cadastro rápido pede nome, unidade, quantidade e valor total. Fornecedor e referência/documento são opcionais. Inventário, perda, devolução e ajuste têm fluxo próprio com motivo.
- **Calcular custo:** busca por ingrediente e campo **Quanto usou?** como ações principais. Exibir o custo encontrado como leitura, por exemplo “Estoque · R$ 23/kg”. Se a busca não encontrar o item, oferecer **Cadastrar insumo** dentro do fluxo e voltar ao ponto onde estava. Porções prontas ficam preenchidas com 1; aproveitamento fica em 100% até ser alterado. Custo por porção permanece visível.
- **Produto:** mantém um botão **Calcular custo** e mostra o estado da ficha junto do preço de custo. Produto sem receita pode continuar com custo manual. Uma receita incompleta fica sinalizada, sem preencher o custo com zero ou habilitar baixa por receita.
- **Simulação de preço:** usa o custo por porção, mas embalagem, taxas, tributos estimados e rateios permanecem separados. Simular não muda automaticamente o preço de venda.

## Regras propostas

- Insumo é cadastrado por loja. Guarda unidade-base g, ml ou un. Compra em kg ou litro converte automaticamente; pacotes e caixas precisam de equivalência quando escolhidos. Não converter massa em volume sem regra específica. Estoque usa quantidade decimal e custo com precisão suficiente para gramas e mililitros; arredondar apenas no valor monetário exibido/gravado, segundo a política definida.
- Cada entrada registra ID, loja, insumo, data, quantidade original e equivalente, valor total, origem e usuário. Custo médio ponderado = (valor do estoque anterior + valor da entrada) ÷ quantidade em estoque após a entrada. Compras, consumo, perdas e ajustes são movimentos rastreáveis. Ajuste de inventário não pode inventar um custo ou alterar a compra original.
- Ficha salva contém insumos vinculados, quantidades úteis, rendimento de cada insumo quando alterado, rendimento em porções e versão vigente. Usar quantidade útil ÷ aproveitamento para obter quantidade de estoque; dividir pelo número de porções da receita e multiplicar pelo total vendido. Perdas fora do rendimento padrão entram como movimento separado para evitar dupla contagem.
- Alterar compra ou receita atualiza a próxima simulação. Registrar no lançamento a versão da receita e os custos usados; a tela deve distinguir **custo calculado hoje** de custo histórico. Produto antigo não é ligado por semelhança de nome, e ficha manual não é convertida automaticamente.
- Fase de consumo: proposta é que o lançamento válido reserve ou comprometa os insumos e o envio/início de preparo confirme o consumo, conforme o fluxo disponível. Antes do preparo, cancelar libera a reserva. Com preparo iniciado, não devolver automaticamente insumo já usado; o responsável registra perda ou devolução com motivo. Validar esse marco com o piloto antes de ativar. A abertura da comanda, a escolha no catálogo e o pagamento isolado não são gatilhos de baixa.
- Venda com quantidade alterada, repetição da mesma ação, complementos e estornos não podem gerar consumo duplicado. A transação que faz a baixa precisa garantir consistência de saldo e pedido. No piloto, iniciar com o controle automático desligado por padrão; combinar política para falta de insumo (aviso ou bloqueio), permissões e contingência antes de ligar. Não gravar uma baixa parcial como se estivesse completa.

## Ordem de entrega

1. **P0 — Estoque de insumos e compra rápida:** valor pago vira custo reutilizável, sem depender de XML ou integração externa. Pronto quando duas compras do mesmo insumo mantêm saldo e custo médio verificáveis no histórico.
2. **P0 — Ficha vinculada ao produto:** seleção direta a partir do estoque e salvamento da ficha com o cadastro. Pronto quando reabrir o produto recupera os ingredientes e a próxima compra atualiza a simulação sem alterar o passado.
3. **P1 — Lançamento integrado e consumo controlado:** piloto opcional por loja, com cancelamentos e alterações de quantidade exercitados. Depende de definir o gatilho de preparo, falta de estoque e complementaridade com a baixa existente. Antes da ativação, comparar saldo teórico e inventário real.
4. **Depois do piloto:** importação de XML, estoque mínimo, lote/validade, transferência entre lojas e CMV real. Cada item depende da rotina e dos dados que o piloto mostrar serem necessários.

Papéis: gestor cadastra insumos/receitas e aprova ajustes; equipe de estoque registra entradas e perdas conforme permissão; atendimento vê a disponibilidade necessária, sem acesso obrigatório aos custos. Alterações precisam indicar quem fez e quando. Mudanças de estoque e complementos continuam sujeitas ao escopo aprovado da release oficial.

## Critérios de aceite

- Com 1 kg a R$ 20 cadastrado e sem perdas, selecionar o frango e usar 300 g devolve R$ 6 por porção; não pede o preço novamente. Uma embalagem sem equivalência não pode ser usada para um cálculo com outra unidade.
- Registrar R$ 40 por 2 kg e R$ 75 por 3 kg num estoque inicialmente vazio resulta em 5 kg a R$ 23/kg. O custo do próximo cálculo usa esse valor. Uma tentativa repetida com o mesmo ID não duplica a entrada.
- Salvar produto e ficha deve ser atômico: se uma parte falhar, o usuário permanece na edição, sem ficha órfã nem alteração parcial. Cancelar o editor não grava ficha. Se o usuário cadastrou uma compra separadamente, essa entrada segue no estoque.
- Ao reabrir o produto salvo, a ficha recupera os ingredientes e quantidades. Inativar um ingrediente ou faltar custo gera pendência e indica como resolver. O sistema nunca trata pendência como custo zero.
- Com baixa ativa, lançar duas porções reserva/consome duas vezes a quantidade da ficha uma única vez. Retry, aumento/redução e cancelamento antes/depois do preparo mantêm um histórico explicável. O cenário inclui venda normal, balcão e celular quando suportados; cada canal passa pela mesma regra.

## Piloto e medição

Usar uma loja e começar pelos pratos de maior venda com fichas simples. Antes do piloto, medir campos redigitados ao cadastrar a receita, tempo mediano do cadastro, cobertura de fichas e diferença de estoque por insumo. Depois, medir em cada fechamento: % de receitas cadastradas usando insumos existentes, tempo mediano até salvar a ficha, % de receita com custo rastreável e diferença inventário real × teórico (quantidade e R$). Meta de uso proposta: zero redigitação de compra ao selecionar insumo já cadastrado. Definir metas de tempo e qualidade depois da linha de base.

Pontos que precisam de validação no piloto: estoque de insumos ou também produtos prontos; quando considerar preparo iniciado em cada canal; aviso ou bloqueio quando faltar saldo. Essas decisões afetam a baixa automática, mas não impedem criar o estoque e reaproveitar insumos no cálculo.
