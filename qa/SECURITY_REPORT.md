# Segurança

Escopo: verificação passiva da árvore versionada, inspeção das superfícies conhecidas, testes existentes de autorização/criptografia e consulta de dependências do site via npm audit (runtime). Não houve exploração, scans ativos, tentativa de intrusão, execução contra terceiros ou acesso a credenciais.

| Ativo | Evidência | Resultado |
|---|---|---|
| Site Next.js 16.4.3 | [Build](evidence/site-build.log) e [npm audit](evidence/site-audit.log) | Alerta acionado pelo build. O npm conta três entradas de dependência vulnerável, duas altas e uma moderada, zero críticas. As entradas podem incluir cadeias transitivas; não equivalem a três vulnerabilidades exploráveis no produto. |
| API local Windows | [Suíte](evidence/windows-exec.log) | Inclui chave de sessão, revogação e recusas de origem/entrada. A cobertura dos dois testes de fluxo com abertura ficou prejudicada pela falha inicial. |
| Workers e Android | [Recuperação](evidence/recuperacao-exec.log), [transferência](evidence/transferencia-exec.log) e [Android](evidence/mobile-exec.log) | Evidência com chaves e dados sintéticos, sem validação de configuração de nuvem ou dispositivo. |

**SEC-01 (triagem P1):** o relatório lista Next.js (moderada), MCP SDK transitivo (alta) e dependência intermediária relacionada (alta). Verifique o caminho instalado e se os transportes MCP, rotas Edge, otimização de imagens ou caches afetados são usados na implantação. Antes da publicação do site, avalie a versão corrigida informada pelo audit, revise o lockfile e repita o build e o scan. Zero vulnerabilidades confirmadas como exploráveis no produto nesta execução; os alertas de dependência permanecem em aberto. A evidência não certifica segurança de produção.

Não foram medidos SAST abrangente, auditoria NuGet/Gradle/Maven, histórico de segredos, hardening, escopo de funções em nuvem ou isolamento entre clientes em implantação real. Não houve revisão independente.
