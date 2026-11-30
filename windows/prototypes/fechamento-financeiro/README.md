# Fechamento financeiro e fiscal · protótipo

Abra `index.html` em um navegador. Tudo é simulado e local. Nenhum arquivo real é solicitado, os dados reiniciam ao recarregar, e o CSV é gerado a partir da amostra. O protótipo não implementa integração, autenticação ou cálculo de tributos. A base de escopo é o [PRD de Financeiro e Fiscal](../../../compartilhado/planejamento-financeiro/PRD-financeiro-fiscal-restaurantes.md).

## Roteiro

1. Em **Resumo**, selecione outubro e veja vendas, recebimentos liquidados, CMV e contribuição. As pendências têm contexto e ação direta.
2. Abra **Conferir repasse de cartão**, importe o extrato de exemplo e confirme. A importação sozinha não aumenta o total conciliado. Reimportar o mesmo arquivo retorna erro e conserva o total.
3. Repita com o XML de compras e o XML de vendas. Ao conferir as compras, o custo parcial ganha um valor completo e a contribuição aparece. Cobertura de ficha técnica continua explícita no detalhamento.
4. Em **Contador**, exporte uma prévia a qualquer momento. Somente após as três conferências, a ação de aprovar habilita. A aprovação é gerencial e a guia fiscal continua pendente. Exporte o CSV aprovado.
5. Troque para novembro para ver o estado vazio. Volte a outubro e confira se as revisões foram preservadas na mesma sessão.

## Custo do prato ou bebida

Em **Custos → Calcular custo por porção**, abra a ficha de frango ou suco. Edite quantidade útil, unidade, preço de compra, rendimento e número de porções para ver os valores recalculados. Alterne salão/delivery para testar taxas e embalagem, ou abra o rateio de mão de obra e despesas fixas. A ficha usa dados de exemplo e não afeta o CMV fechado na tela anterior. Trocar de item recarrega a ficha de exemplo; a edição é uma simulação.

Para o frango, os ingredientes somam R$ 10,00 com temperos discriminados, o rateio de mão de obra é R$ 2,00 e o de despesas é R$ 5,00. A base de R$ 17,00, com tributos estimados de 12% e margem de 30% sobre a venda, resulta em R$ 29,32, arredondados para cima ao centavo. No delivery de exemplo, soma-se R$ 2,00 de embalagem e 18% de taxa sobre a venda, dando R$ 47,50. Percentuais são hipóteses para o cálculo, sem enquadramento fiscal automático.

## Decisões para implementação

| Estado | Comportamento esperado |
|---|---|
| Inicial | Gestor escolhe loja e competência. Pendências acionáveis aparecem no resumo, sem acrescentar campos no caixa. |
| Carregando | Importação real exibe progresso e impede nova submissão enquanto processa. A operação do caixa continua. |
| Vazio | Informa competência e loja, oferece importar a primeira fonte. A amostra aponta para o mês com dados. |
| Erro | Duplicado é informado sem lançar valor novamente. Em erro parcial, discriminar linhas rejeitadas e permitir reenvio das linhas corrigidas. |
| Sucesso | Atualizar apenas resumo e linhas afetadas, anunciar ação, conservar a fonte e a data da conferência; exportar com status e competência. |
| Bloqueio | Com divergência, a aprovação fica desabilitada com o motivo visível. Prévia continua disponível com pendências identificadas. |
| Permissão insuficiente | Em produção, caixa não acessa o fechamento; gestor importa e concilia; contador autorizado pode aprovar. Bloquear também na API. A amostra permite simular ambos os papéis. |

Desktop é o ambiente prioritário para importação e revisão. Em largura pequena, indicadores ficam em duas colunas e as ações das listas vão para baixo do conteúdo. As áreas usam botões com indicação da seleção, ações nativas e modais com rótulo e Escape. Para QA da implementação, validar ordem de teclado, retorno de foco, leitor de tela, zoom, nomes extensos, totais de grande magnitude, conflito de concorrência e restauração de uma competência em revisão.
