# Reteste das correções de QA

29/11/2026. Base `4d3266896f053d1aeaa575b342c589ce026950d6` com correções locais. Rodada em exportação nova de Git, com os arquivos alterados aplicados e sem copiar as demos para a raiz. O frontend do piloto veio de uma cópia apenas de código e lockfile, sem .env ou banco.

| Achado | Correção | Evidência e estado |
|---|---|---|
| QA-01 | Referências dos projetos de teste apontam para as demos sob windows/. | [Solução Release](evidence/correcao-windows.log), **REVALIDADO**. |
| QA-02 | Massa Mínima gera a partir de 100, mantém 20 números e os cinco perfis de comandas. O roteiro acompanha a faixa. | [Infraestrutura, 335/335](evidence/correcao-windows.log), **REVALIDADO**. |
| QA-03 | Os testes de abertura usam números válidos para o padrão atual e continuam verificando idempotência, fila, KDS e pagamento misto sintético. | [API 33/33 e Desktop 514/514](evidence/correcao-windows.log), **REVALIDADO**. |
| QA-04 | Main verifica coerência entre modelo e migrações aplicadas. A regra da variante oficial sobre módulos excluídos permanece distinta. | [Infraestrutura](evidence/correcao-windows.log), **REVALIDADO** para main. |
| QA-05 / SEC-01 | Next.js 16.4.6 no site e piloto, ESLint do Next alinhado no site e SDK MCP transitivo fixado em 2.3.0 no site. | [Site](evidence/correcao-site.log), [HTTP local](evidence/correcao-site-smoke.log) e [piloto](evidence/correcao-piloto-frontend.log), **REVALIDADO**. Builds aprovados e zero alertas em ambos os scans de runtime. [Avisos oficiais do Next.js](https://github.com/vercel/next.js/security/advisories). |
| QA-06 | O teste seleciona a entrada de licença longa pelo campo multilinha editável. | [Desktop 514/514](evidence/correcao-windows.log), **REVALIDADO**. |

Comandos: Windows `dotnet test VarthexComanda.slnx -c Release -p:NuGetAudit=false -p:RestoreIgnoreFailedSources=true --blame-hang-timeout 45s`. Site e piloto: `npm ci --ignore-scripts --no-audit --no-fund`, `npm run build` e `npm audit --omit=dev`. Site também executou `npm run lint`, `npm run typecheck` e smoke HTTP de /, /termos e /privacidade em loopback.

**1.046 testes Windows aprovados de 1.046 executados.** O reteste valida os achados corrigidos. O parecer de prontidão geral para uma nova publicação fica **INCONCLUSIVO** enquanto faltarem validação da fonte oficial e instalador, piloto backend, impressão física e integrações de homologação. Não houve deploy, commit, push ou mudança em produção.
