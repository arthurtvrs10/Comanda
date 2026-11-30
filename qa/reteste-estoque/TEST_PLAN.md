# Plano do reteste de Estoque e do sistema

Revisão de referência: `main` em `0151c06`, com alterações locais de Estoque, ficha técnica, editor, numeração e entrada numérica. O build Windows e os testes usam uma cópia isolada. A interface usa uma base SQLite de teste. Site e serviços são verificados localmente. Execução em 29/11/2026 no Windows.

| ID | Superfície | Dados e papel | Critério |
|---|---|---|---|
| W1 | Comanda Windows | Gestor sintético | Build Release e abertura do Estoque |
| W2 | Estoque e cabeçalhos | Gestor sintético | Busca e tabela alinhadas, moldura fina e ordenação navegável |
| W3 | Entrada numérica e compra | Gestor sintético | Quantidade à esquerda, unidade à direita, formato respeitado na digitação e colagem |
| W4 | Barra superior e permissões | Gestor e colaborador em fixtures | Navegação e permissões cobertas pela suíte |
| W5 | SQLite e ficha técnica | Base descartável | Migração limpa e upgrade, controle de acesso, custo e compra sem duplicação |
| W6 | Servidor local e comandas | Sessões de testes em loopback | Suíte de API e regras operacionais |
| S1 | Site institucional | Configuração local | Tipos, lint e build |
| S2 | Dependências | Lockfile local e serviço público de advisories | Consulta concluída e alertas triados |
| S3 | Serviços de recuperação e transferência | Fixtures e assinaturas sintéticas | Suítes Node aprovadas |
| M1 | Emissor de licenças Android | Chaves sintéticas | Interoperabilidade Java e .NET |
| P1 | Piloto web | Dependências locais | Validação do front-end e do backend |
| O1 | Operação de campo | Instalação, terminal e impressoras de homologação | Instalação e regressão com equipamentos |

Sem tráfego de ataque, carga, alteração de produção ou publicação. O gate exige suíte obrigatória verde, integridade, autorização, recuperação e autorização explícita dos módulos excluídos da distribuição.
