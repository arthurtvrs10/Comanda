# Resultados e reprodução

29/11/2026, America/Sao_Paulo. Os logs registram UTC (horário local = UTC −03), comando, tempo e código de saída. Todos os testes versionados partem de main `4d3266896f053d1aeaa575b342c589ce026950d6`. Piloto Web identificado como código local fora do HEAD.

| Execução | Cenário | Comando / preparação | Esperado → observado |
|---|---|---|---|
| E01 | W1, W3–W6 | Em windows/: `dotnet test VarthexComanda.slnx -c Release -p:NuGetAudit=false -p:RestoreIgnoreFailedSources=true --blame-hang-timeout 45s` | Suíte limpa → exit 1 (64 s). Domínio 4/4, Aplicação 160/160, Infra 311/335, Servidor 31/33; Desktop não compilou os testes por MSB3030. [Log](evidence/windows-exec.log) |
| E02 | S1 | Em services/recuperacao/: `node --test test/worker.test.mjs` | Suíte local → 16/16, exit 0. [Log](evidence/recuperacao-exec.log) |
| E03 | S2 | Em services/licencas-transferencia/: `node --test test/transfer.test.mjs` | Suíte local → 9/9, exit 0. [Log](evidence/transferencia-exec.log) |
| E04 | M1 | Em mobile/licencas/: `pwsh -NoProfile -File ./test.ps1` | Interoperabilidade → Java e .NET aprovados, exit 0 (20 s), QR, períodos e assinaturas sintéticas. [Log](evidence/mobile-exec.log) |
| E05 | F1, F2 | Em site/: `npm ci --offline --ignore-scripts --no-audit --no-fund`, `npm run lint`, `npm run build`, `npm run typecheck`. URL local e telemetria desativada | Instalação, lint e tipos passaram. Build ficou em exit 1 após gerar páginas. [Instalação](evidence/site-exec.log), [lint](evidence/site-lint.log), [build](evidence/site-build.log), [tipos](evidence/site-typecheck.log) |
| E06 | W2 | Em windows/: `dotnet publish src/VarthexComanda.Desktop/VarthexComanda.Desktop.csproj -c Release --no-restore --self-contained false -o ../qa-publish` | Saída local Release → exit 0 (2,4 s). Tentativa prévia por diretório foi ambígua e não entrou na contagem. [Log](evidence/windows-publish.log) |
| E07 | W6 | Filtro dos dois testes originais HTTP, sem novo build | Esperado 201 → 409 em 2/2; sem validar asserções seguintes. [Filtro e log](evidence/api-reteste.log) |
| E08 | W7 | Copiar as duas demos de windows/ para a raiz exclusivamente da cópia isolada. `dotnet test tests/VarthexComanda.Desktop.Tests -c Release --no-restore --blame-hang-timeout 45s` | Suíte depois de contornar caminhos → 512/514, 2 falhas; exit 1 (106 s). [Log](evidence/desktop-fixtures.log) |
| E09 | F3 | Em site/: `npm audit --json --omit=dev` | Nenhum alerta → 2 entradas altas e 1 moderada, exit 1 (3,8 s). [Log](evidence/site-audit.log) |
| E10 | P1 | Copiar somente app/, public/, package*.json e next.config.mjs do piloto. npm ci offline e npm run build, telemetria desligada | Build local → material compilado, exit 1 com alerta Next.js (31 s), sem conexão a serviço do piloto. [Log](evidence/web-frontend.log) |
| E11 | W7 | Mesmo build de E08, filtrar os dois testes reprovados | 2/2 falham de novo, uma seleção ambígua de elemento e um HTTP 409. [Filtro e log](evidence/desktop-reteste.log) |

Tentativas de preparação: houve uma leitura incorreta do caminho no primeiro lote, uma pasta temporária inacessível entre contextos de execução e uma tentativa de build por pasta. A execução válida usou um diretório novo sob windows/outputs/, ignorado por Git. Esses erros de preparação não são defeitos do produto nem aumentam a contagem de casos. Logs iniciais têm nomes sem o sufixo `-exec`; os logs de execução válidos estão vinculados acima. Retestes não duplicam casos.
