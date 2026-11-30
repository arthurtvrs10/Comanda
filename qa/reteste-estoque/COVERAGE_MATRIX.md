# Matriz de cobertura

| ID | Funcionalidade e risco | Perfil ou ambiente | Obrigatório | Execução | Estado | Defeito ou limitação |
|---|---|---|---|---|---|---|
| W1 | Build Release do Windows e inicialização | Gestor de teste | Sim | R01, R02 | APROVADO | Aplicativo compilado e aberto em base isolada |
| W2 | Alinhamento, borda e cabeçalhos do estoque | Gestor de teste | Sim | R02 | APROVADO | Smoke do ordenamento, sem validar ordem numérica em uma tabela populada |
| W3 | Formulário, entrada numérica e cálculo | Gestor e eventos WPF | Sim | R03 | APROVADO | Acessibilidade do exemplo verificada pela automação |
| W4 | Barra, papéis e troca de sessão | Fixtures WPF | Sim | R01 | REPROVADO | QA-EST-01 |
| W5 | Migração, ficha, compra, atomicidade e autorização | SQLite descartável | Sim | R01, R04 | REPROVADO | QA-EST-02. Os três casos específicos passaram |
| W6 | Regras de comandas e servidor local | Domínio, aplicação e API em loopback | Sim | R01 | APROVADO | Sem terminal remoto real |
| S1 | Lint, tipos e build do site | Instalação limpa | Sim | R05 | APROVADO | Reteste limpo resolveu divergência de dependências locais |
| S2 | Dependências de execução web | Registro npm | Sim | R06 | APROVADO | Confere os dois lockfiles Node, fora de NuGet e Maven |
| S3 | Recuperação e transferência de licença | Workers, dados sintéticos | Sim | R07 | APROVADO | Sem implantação ou mensagens reais |
| M1 | Licenças e interoperabilidade | Java e .NET locais | Sim | R08 | APROVADO | Sem dispositivo físico |
| P1 | Piloto web | Build e testes Java locais | Sim | R09 | APROVADO | Sem jornada integrada em implantação |
| O1 | Instalador e operação de campo | Equipamentos e ambiente dedicados | Sim para release | — | NÃO EXECUTADO | Sem validação física ou empacotamento nesta rodada |

Cobertura agregada de cenários: 11/12. Nove aprovados, dois reprovados e um não executado. Cada linha representa uma superfície com uma decisão de reteste. A matriz não mede a cobertura de código nem esgota as jornadas de cada superfície.
