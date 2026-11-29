# Matriz de cobertura

Unidade: cenário agregado por objetivo, não cada teste automatizado. A coluna de evidência liga à execução. P = aprovado, R = reprovado, B = bloqueado, N = não executado.

| Funcionalidade | ID | Risco / perfil | Nível | Obrigatório | Estado | Execução / evidência | Achado ou limite |
|---|---|---|---|---|---|---|---|
| Build Windows | W1 | Alto / manutenção | Solução limpa | Sim | R | [E01](evidence/windows-exec.log) | QA-01 |
| Build Windows | W2 | Alto / manutenção | Publish local | Sim | P | [E06](evidence/windows-publish.log) | Binário, sem instalador |
| Regras de negócio | W3 | Alto / caixa | Domínio | Sim | P | [E01](evidence/windows-exec.log) | 4 testes |
| Regras de negócio | W4 | Alto / caixa, gestor | Aplicação | Sim | P | [E01](evidence/windows-exec.log) | 160 testes, inclui valores e backup |
| SQLite e recuperação | W5 | Alto / gestor | Infraestrutura | Sim | R | [E01](evidence/windows-exec.log) | QA-02, QA-04 |
| API local | W6 | Alto / salão | HTTP e SQLite | Sim | R | [E01](evidence/windows-exec.log), [E07](evidence/api-reteste.log) | QA-03 |
| Operação Desktop | W7 | Alto / gestor, caixa e cozinha | WPF, integração e homologação | Sim | R | [E08](evidence/desktop-fixtures.log), [E11](evidence/desktop-reteste.log) | QA-01, QA-03, QA-06 |
| Recuperação | S1 | Alto / titular | Worker local | Sim | P | [E02](evidence/recuperacao-exec.log) | 16 testes |
| Transferência | S2 | Alto / titular | Worker local | Sim | P | [E03](evidence/transferencia-exec.log) | 9 testes |
| Site | F1 | Médio / público | Lint e tipos | Sim | P | [E05](evidence/site-lint.log), [E05](evidence/site-typecheck.log) | Verificação estática |
| Site | F2 | Alto / público | Build produção local | Sim | R | [E05](evidence/site-build.log) | QA-05 |
| Dependências | F3 | Alto / público | Auditoria de runtime | Sim | R | [E09](evidence/site-audit.log) | SEC-01 |
| Licenças Android | M1 | Alto / emissor | Java e .NET | Sim | P | [E04](evidence/mobile-exec.log) | Assinatura e interoperabilidade sintéticas |
| Piloto Web | P1 | Alto / equipe | Build de frontend | Sim | R | [E10](evidence/web-frontend.log) | QA-05; código local fora do HEAD |
| Piloto Web | P2 | Alto / gestor, caixa, garçom | Spring/H2 e papéis | Sim | B | [Plano](TEST_PLAN.md) | Maven fora do PATH e sem wrapper; Compose isolado ainda não exercitado |
| Distribuição oficial | O1 | Alto / cliente | Instalador, update e manifesto | Sim | N | [Plano](TEST_PLAN.md) | Revisão oficial não homologada nesta rodada |
| Impressão física | O2 | Médio / caixa, cozinha | USB e rede em bancada | Sim | B | [Plano](TEST_PLAN.md) | Sem filas físicas de QA disponibilizadas |
| Nuvem e entrega | O3 | Alto / titular | E-mail, Cloudflare, backup remoto | Sim | B | [Plano](TEST_PLAN.md) | Sem ambiente ou contas de homologação |
| Acessibilidade e campo | O4 | Médio / usuários | Navegador, leitor de tela e dispositivo Android | Sim | N | [Plano](TEST_PLAN.md) | Testes WPF existentes não equivalem a validação de campo |
| Estabilidade | O5 | Médio / operação | Turno prolongado e carga controlada | Não | N | [Plano](TEST_PLAN.md) | Sem carga adicional nesta rodada |

20 cenários aplicáveis, 14 executados (70%), 7 aprovados, 7 reprovados, 3 bloqueados e 3 não executados. 11 de 16 funcionalidades tiveram execução (68,75%); quatro tiveram todos os cenários obrigatórios aprovados nesta matriz: Regras de negócio, Recuperação, Transferência e Licenças Android. O nível agregado não prova cobertura integral. Transações financeiras reais são não aplicáveis ao ambiente de auditoria.
