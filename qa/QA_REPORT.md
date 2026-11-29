# Parecer de prontidão — VComanda

**Atualização de 29/11/2026:** os seis achados foram corrigidos e revalidados na cópia isolada com as mudanças locais. Veja o [relatório de reteste](RETESTE_CORRECOES.md). O resultado abaixo preserva a auditoria original.

**REPROVADO para promoção de main `4d3266896f053d1aeaa575b342c589ce026950d6`**, no ambiente Windows de QA em 29/11/2026. O publish local do aplicativo compilou. O checkout limpo não prepara os testes Desktop, e há falhas reproduzidas na jornada operacional e no build do site. O parecer não reavalia a versão 1.4.12 já distribuída. O piloto Web é código local separado e também teve build reprovado.

| Indicador | Resultado |
|---|---|
| Cenários agregados | 20 aplicáveis: 7 aprovados, 7 reprovados, 3 bloqueados, 3 não executados |
| Cobertura | 14/20 cenários (70%); 11/16 funcionalidades com execução (68,75%); 4/16 com todos os obrigatórios aprovados |
| Casos automatizados reportados | 1.071 casos das cinco suítes .NET e duas suítes Node; 1.043 passaram e 28 falharam. Contagem usa E08 para Desktop, inclui falhas compartilhadas de setup, exclui retestes e não converte a saída Java em número de casos |
| Defeitos confirmados | 6: 0 críticos, 2 altos, 4 médios, 0 baixos. Inclui falhas de build, automação e ferramenta de homologação, além de divergências nos cenários integrados |
| Segurança | 0 vulnerabilidades exploráveis confirmadas; 3 entradas de dependência sinalizadas (2 altas, 1 moderada), com aplicabilidade a verificar |
| Cobertura de código | Não medida |

| Critério | Evidência | Gate |
|---|---|---|
| Build Release isolado e reproduzível | E01, E05, E06 | Falha na solução limpa e no build do site; publish Desktop aprovado |
| Fluxos essenciais e regressão obrigatória | E01, E07, E08, E11 | Falha; parte dos fluxos não chega às verificações de persistência e cobrança |
| Integridade, autorização e recuperação | E01–E04, E08 | Parcial; backup e controles automatizados exercitados nas suítes, mas há casos bloqueados por massa e cobertura externa pendente |
| Segurança e dependências | E05 e E09 | Pendente de triagem antes de promover o site; sem exceção aceita |
| Empacotamento e ambiente de campo | O1–O5 e P2 | Evidência insuficiente; sem exceções aceitas |

Ordem recomendada: corrigir os caminhos das demos e alinhar a faixa de 100 entre Desktop, API e gerador; em paralelo, tratar os alertas que interrompem o build do site. Em seguida, separar o teste de migrações por variante e revalidar a ativação WPF. Por último, validar o instalador oficial, as permissões do piloto e as integrações que exigem homologação.

Revalidação pelo mesmo auditor, sem revisão independente. Nenhum código do produto, dado de produção, branch ou configuração de publicação foi alterado. Consulte a [matriz](COVERAGE_MATRIX.md), os [resultados](TEST_RESULTS.md), os [defeitos](BUG_REPORT.md), a [triagem de segurança](SECURITY_REPORT.md) e o [plano de regressão](REGRESSION_PLAN.md).
