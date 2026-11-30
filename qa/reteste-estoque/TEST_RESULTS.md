# Resultados executados em 29/11/2026

Base `main` em `0151c06`, com a árvore local descrita no plano. Formulários verificados em base descartável no Windows. Consultas npm usaram o registro público. Os IDs correspondem à [matriz de cobertura](COVERAGE_MATRIX.md).

| Execução | Cenários | Comando ou passos | Resultado |
|---|---|---|---|
| R01 | W1, W4, W5, W6 | Na cópia Windows, `dotnet test VarthexComanda.slnx -c Release --no-restore -m:1 -v minimal` | Exit 1. 1.057/1.060 aprovados. 2 falhas Desktop e 1 de esquema SQLite, com expectativas antigas. |
| R02 | W2 | Abrir Estoque em Release, acionar Saldo e comparar os limites dos controles | Exit 0. Tabela e busca começaram em x=13 na tela verificada. Borda de 1 DIP configurada com a cor do tema. |
| R03 | W3 | Abrir Adicionar novo produto e medir os campos. `dotnet test -c Release --no-build --filter 'FullyQualifiedName~CampoNumericoTests\|FullyQualifiedName~CalculadoraFichaTecnicaTests'` no projeto Desktop.Tests | Quantidade à esquerda, unidade à direita e exemplo acessível. 11/11 testes de digitação, colagem e custo aprovados. |
| R04 | W5 | `dotnet test -c Release --no-build --filter 'FullyQualifiedName~EstoqueInsumosIntegracaoTests'` no projeto Infrastructure.Tests | 3/3 aprovados. Instalação, atualização e recusa de acesso ao estoque. Os testes já entram no total de R01. |
| R05 | S1 | `npm run lint`, `npm run typecheck -- --incremental false`; nova cópia com `npm ci --ignore-scripts --no-audit --no-fund` e `npm run build` | Exit 0 nos três resultados finais. Build limpo em Next.js 16.4.6. |
| R06 | S2 | `npm audit --omit=dev --json` no site e piloto | Exit 0 nas duas consultas finais, zero alertas no conjunto consultado. |
| R07 | S3 | `npm test` em recuperação e transferência de licença | Exit 0. 16/16 e 9/9. |
| R08 | M1 | `pwsh -NoProfile -File mobile/licencas/test.ps1` na cópia isolada | Exit 0. Java e .NET interoperaram com chaves sintéticas. A saída não fornece total de casos. |
| R09 | P1 | `npm ci` e `npm run build` no front-end limpo. `mvn -o -B test` no backend isolado | Front-end compilado em Next.js 16.4.6, backend 2/2. Execução integrada de ponta a ponta ficou fora deste reteste. |

Tentativas anteriores preservadas localmente: conexão do executor .NET bloqueada no modo restrito, executável local em uso, build do site com `EPERM` e dependência instalada do site em 16.4.3. O build limpo usa o lockfile e passou. A tentativa de tecla sintética pela automação da janela não entregou as teclas; os eventos WPF de digitação e colagem foram retestados em R03.

Veja o [sumário de evidências](evidence/sumario.md) para os arquivos e reconciliação.
