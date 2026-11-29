# Achados de QA

| ID | Estado | Severidade / prioridade | Fato, impacto e evidência |
|---|---|---|---|
| QA-01 | Confirmado | Alta / P1 | A solução Release em clone limpo não prepara os testes Desktop: MSB3030 ao copiar demos que foram movidas para windows/. Prejudica o gate automático. [W1](evidence/windows-exec.log). |
| QA-02 | Confirmado | Média / P1 | O gerador Massa Mínima falha no setup com “O número da comanda deve ser no mínimo 100”. A classe de testes reporta múltiplas falhas com a mesma causa de setup, sem exercitar seus asserts. Prejudica a homologação de integridade e recuperação com essa massa. [W1](evidence/windows-exec.log). |
| QA-03 | Confirmado | Média / P1 | Dois testes HTTP e a jornada integrada Desktop esperam 201 e recebem 409 ao criar comandas com números antigos, antes de verificar concorrência, fila, KDS e pagamento da jornada. Repetido duas vezes. Isso demonstra a quebra desses cenários, não duplicação real de pedidos. [API](evidence/api-reteste.log), [Desktop](evidence/desktop-reteste.log). |
| QA-04 | Confirmado | Média / P2 | Um teste de infraestrutura exige ausência de complementos, mas encontra migrações desse módulo em main. Trata-se de divergência de expectativas entre desenvolvimento e release; a auditoria não afirma vazamento desse módulo para o instalador oficial. [W1](evidence/windows-exec.log). |
| QA-05 | Confirmado | Alta / P1 | O comando padrão de build do site compilou e gerou páginas, mas encerrou em erro de segurança da dependência. O piloto Web retornou a mesma classe de erro. Bloqueia a aprovação dos builds nesta execução. [Site](evidence/site-build.log), [Piloto](evidence/web-frontend.log), [triagem](SECURITY_REPORT.md). |
| QA-06 | Confirmado | Média / P2 | O teste WPF de ativação de licença falha repetidamente com “Sequence contains more than one matching element”. O seletor ambíguo impede o teste de validar o diálogo até o fechamento. Não foi observada recusa de uma licença válida. [Reprodução](evidence/desktop-reteste.log). |

## Como reproduzir e retestar

- **QA-01:** executar W1 na exportação limpa. Os itens Content do csproj Desktop referenciam a raiz antiga. Esperado: fixtures resolvidas pelo checkout. Repetir W1 sem copiar diretórios para o local legado.
- **QA-02:** filtrar `FullyQualifiedName~MassaMinimaTests` na suíte Infrastructure, com diretório novo. Hipótese: a ferramenta gera números abaixo da faixa padrão de 100. Retestar geração, chaves estrangeiras, backups e recusa de caminhos.
- **QA-03:** servidor de teste e SQLite descartável; executar o filtro registrado no log. Hipótese: os testes usam 10/11 sem configurar a faixa antiga. Confirmar a diferença entre requisição inválida e abertura válida, depois verificar 201, concorrência, idempotência, valor persistido e eventos.
- **QA-04:** executar `ModeloDaReleaseNaoTemMigracoesPendentesNemComplementos` separadamente em main e na fonte oficial. Hipótese: teste de contrato da release executado na variante de desenvolvimento. Definir critérios explícitos por branch e revalidar a lista real de migrações distribuídas.
- **QA-05:** executar F1 após npm ci isolado. Conferir o conjunto de dependências e aplicabilidade dos alertas, então repetir audit e build sem supressão.
- **QA-06:** executar `DialogoAtivaChaveEFechaComSucesso` em STA e em base sintética. Investigar quais elementos correspondem ao seletor; depois verificar interação por teclado, persistência da ativação e resultado do fechamento.

Nenhum achado foi corrigido nesta etapa. Severidade aqui mede impacto demonstrado, inclusive no processo de entrega. Não foram constatadas perdas de dados reais.
