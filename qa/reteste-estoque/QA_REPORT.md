# Parecer de prontidão — reteste de Estoque

**REPROVADO para publicação.** Avaliação de `main` em `0151c06` com as mudanças locais. O Comanda compilou e abriu em base de teste. O build limpo do site e do piloto também passou. O Windows terminou com três falhas de suíte, agrupadas em dois achados de QA. A referência local `codex/release-atual` (`5711762`) não era ancestral da base avaliada no momento da verificação.

| Indicador | Resultado |
|---|---|
| Cobertura agregada | 11 de 12 cenários executados. 9 aprovados, 2 reprovados e 1 não executado |
| Casos de teste contáveis | 1.087 executados, 1.084 aprovados e 3 reprovados. Windows 1.060, Node 25, Maven 2. Interoperabilidade Android aprovada sem contagem publicada. Retestes filtrados estão contidos no Windows e não entram novamente |
| Defeitos de QA | 2 médios, ambos P1. Barra superior e inventário de tabelas desatualizados nos testes |
| Segurança | 0 vulnerabilidades exploráveis confirmadas. 1 risco de configuração de rede. 0 alertas nas consultas npm de runtime dos lockfiles atuais |
| Cobertura de código | Não medida |
| Independência | Revalidação pelo mesmo auditor |

| Gate | Resultado |
|---|---|
| Build em ambiente de teste | Aprovado para Windows, site e front-end piloto |
| Suíte obrigatória | Reprovada. Atualizar as expectativas da navegação e da migração e executar novamente |
| Integridade e autorização | Os três casos de estoque passaram. Migração global tem uma asserção antiga, e recuperação em massa de campo permanece pendente |
| Fonte de release | Reprovada na validação de ancestralidade de `main`. Integrar somente mudanças prontas e autorizadas à fonte oficial |
| Instalador e campo | Pendente. Sem teste com impressora física, dispositivo ou instalação da distribuição |
| Escopo de publicação | Estoque e demais módulos retidos continuam sem autorização de publicação nesta tarefa |

[Resultados](TEST_RESULTS.md) · [Matriz](COVERAGE_MATRIX.md) · [Defeitos](BUG_REPORT.md) · [Segurança](SECURITY_REPORT.md) · [Regressão](REGRESSION_PLAN.md) · [Commits sugeridos](COMMITS.md)
