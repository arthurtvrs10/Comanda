# Evidências sanitizadas

Execução em 29/11/2026, fuso de São Paulo, no Windows. Base `0151c06` com alterações locais, staging vazio na inspeção.

| ID | Saída relevante | Artefato bruto local |
|---|---|---|
| R01 | Aplicação 160/160, Desktop 523/525, Domínio 4/4, Infraestrutura 337/338, Servidor 33/33. Exit 1 | `windows-reteste.log` |
| R02 | Controles com a mesma coordenada inicial x=13. Cabeçalho Saldo recebeu Invoke. Borda de 1 DIP com recurso Line | `estoque-layout.txt` |
| R03 | 11/11 nos testes de entrada numérica e ficha técnica. Posição relativa de Quantidade e Unidade verificada pela árvore da janela | `numericos-ficha.log` |
| R04 | 3/3 em instalação, atualização e regras de acesso do estoque | `estoque-integracao.log` |
| R05 | Site com instalação limpa em 16.4.6, compilação e geração de oito páginas sem falhas | `site-lint.log`, `site-typecheck.log`, `site-build-limpo.log` |
| R06 | Site e piloto, 0 de severidade baixa, moderada, alta e crítica nas respostas do npm | `site-audit-reteste.json`, `piloto-audit.json` |
| R07 | Recuperação 16/16 e transferência 9/9 | `recuperacao.log`, `licencas-transferencia.log` |
| R08 | Java e .NET aprovaram leitura de licenças sintéticas de ambos os emissores | `android.log` |
| R09 | Front-end piloto compilado em 16.4.6. Maven, 2 testes sem falhas ou erros | `piloto-build-limpo.log`, `piloto-backend.log` |

Os artefatos brutos ficam locais. Este sumário evita caminhos da máquina e dados de execução específicos da estação.
