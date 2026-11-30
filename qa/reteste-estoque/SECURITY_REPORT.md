# Revisão de segurança

Revisão passiva do código e do material versionado, complementada pelos testes defensivos existentes com dados sintéticos. Nenhum tráfego de ataque ou interação com produção. Sem teste de exploração.

| Fronteira | Controle observado | Risco residual e ação |
|---|---|---|
| WPF e SQLite | A interface exige a permissão de produtos. `EfEstoqueInsumos` revalida consulta, histórico, registro e cálculo. A gravação de saldo e compra está na mesma transação e usa uma identificação reaproveitável no retry. | Conferir revogação com a janela aberta e acessos a custo por função. O estoque herda a permissão de produtos. |
| Rede local | O servidor tem variante loopback, limite de corpo e checagem de origem. | **SEC-R01, risco de configuração**. O acesso via LAN passa por HTTP na configuração revisada. Quando habilitado, a confidencialidade depende do isolamento da rede. Validar transporte protegido ou manter loopback/segmentação conforme o cenário. Não foi testado em rede externa. |
| Recuperação e licença | Suítes Node exercitam assinatura, expiração, entrada malformada e respostas de erro. | Configuração de nuvem, privacidade de logs, armazenamento e rotação de segredos não foram conferidos. |
| Material versionado | Busca por marcadores conhecidos de chaves e tokens com saída apenas de nomes de arquivos. Referências a PEM no emissor são esperadas em código que recebe e processa chaves. | Inspeção parcial. Scanner dedicado, histórico e segredos de implantação não foram avaliados. |
| Dependências | Consulta npm ao registro para runtime do site e do piloto. As duas respostas para os lockfiles atuais registraram zero alertas. | Ver resultados e triagem. NuGet e Gradle/Maven não receberam varredura abrangente. A árvore local do site ainda continha Next.js 16.4.3 e o build sinalizou risco. Uma cópia limpa com o lockfile e 16.4.6 compilou com sucesso. O registro auditado e a instalação antiga representam versões diferentes. |

Não houve confirmação de vulnerabilidade explorável. A revisão não certifica a configuração de produção ou o ambiente de rede do usuário.
