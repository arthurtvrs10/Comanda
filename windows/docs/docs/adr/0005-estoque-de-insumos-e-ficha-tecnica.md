# ADR 0005 — Estoque de insumos e ficha técnica

## Contexto

O Comanda Windows já salva o custo do produto e possui controle de estoque de complementos na árvore de desenvolvimento. A calculadora atual não reaproveita compras nem grava ingredientes no produto. Insumos têm quantidades fracionárias e unidade de compra distinta da unidade usada no preparo. O controle de complementos não representa esse consumo.

## Decisão

Manter WPF, serviços de aplicação e SQLite/EF Core. Implementar uma etapa isolada com entradas de insumos, custo médio e ficha de produto persistida. A tela chama o serviço local no mesmo processo. Uma migração aditiva preserva instalações existentes. A ficha segue no mesmo salvamento do produto e uma falha de validação impede a gravação. As receitas consultam custos atuais do estoque; editar compra ou ficha não deve reescrever vendas ou mudar o preço de venda.

O registro de compra tem identificador para retry, unidade de origem, quantidade, valor e data. Convertem-se unidades compatíveis antes do custo médio. O contrato da calculadora retorna o custo em centavos com a precisão intermediária necessária. Cada tela diferencia insumo ainda não cadastrado, entrada inválida e falta de custo. O produto pode seguir com custo manual sem ficha. Não compartilhar nova base com serviços externos.

## Alternativas

- **Adicionar campos ao estoque de complementos:** economiza um cadastro, mas mistura um item vendido em unidades com um insumo de massa ou volume. Isso complica a expansão para receitas.
- **Criar API ou banco separado:** adiciona instalação, autenticação, sincronização e falhas de rede ao uso local. Reavaliar apenas se estoque precisar funcionar entre lojas ou processos de forma independente.

## Execução

- Backend: contrato local, validações, compra idempotente, persistência da ficha e testes SQLite, inclusive instalação com banco vazio e atualização.
- Frontend: acesso ao estoque e compra rápida, escolha do insumo a partir de **Calcular custo**, reabertura da ficha no produto e estados de falta de dado/erro sem custo fictício.
- QA: compra → saldo/custo → calcular → salvar → reabrir. Verificar perda de foco, cancelamento, migração não destrutiva, custo com conversão de unidades e repetição da compra.

## Limites e reversão

Etapa de desenvolvimento. Venda, estoque de complementos e custos históricos seguem com seu comportamento atual. Baixa automática, inventário completo, integração fiscal, múltiplas lojas e política de falta de saldo terão definição própria. Nenhum pacote oficial deve receber o módulo sem autorização. Para reversão em instalação em que a migração já tenha sido usada, preservar a base e o backup anterior; um downgrade que apague compras ou fichas fica fora do fluxo operacional.

Referência funcional: [PRD de estoque e ficha técnica](../../../../compartilhado/planejamento-financeiro/PRD-estoque-ficha-tecnica.md).
