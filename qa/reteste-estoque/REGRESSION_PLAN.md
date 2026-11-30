# Plano de regressão

| Prioridade | Caso | Critério para revalidação |
|---|---|---|
| P1 | Barra superior | Os dois testes preservam a ordem esperada, abrem Estoque e continuam verificando configurações e cozinha |
| P1 | Permissões do estoque | Gestor autorizado consulta e grava. Colaborador sem permissão recebe recusa de leitura e gravação, inclusive após troca de sessão |
| P1 | Migração e recuperação | Uma base nova e uma cópia da release aplicam a migração. Receitas, compras e dados anteriores persistem após reiniciar e restaurar a cópia |
| P1 | Entrada e custo | Entrada válida registra uma compra. Tentativa duplicada preserva o saldo. Custo médio e ficha usam unidades compatíveis |
| P1 | Comandas e valores | Repetir testes de abertura, edição, transferência, fechamento e recebimentos com dados sintéticos |
| P2 | Layout e acessibilidade | Bordas alinhadas com a busca, cabeçalho em cor única, ordenação visível, foco por teclado e exemplos nos campos vazios em tema claro e escuro |
| P2 | Distribuição | Revalidar instalador, canais de atualização, periféricos e catálogo exclusivamente na fonte oficial após autorização |
