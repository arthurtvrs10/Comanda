# Commits sugeridos para executar no terminal do VS Code

Base analisada: `main` em `0151c06`. O staging estava vazio na inspeção. Rode os blocos em ordem a partir da raiz, revise `git diff --cached --stat` e `git diff --cached` antes de cada commit. Se houver itens staged de outro trabalho, pause e preserve-os. O bloco de Estoque descreve a composição, mas a suíte obrigatória ainda tem falhas; valide antes de promover para a branch oficial de publicação. A publicação de estoque depende de autorização explícita.

## Commit 01 — Number inputs

Adiciona a regra compartilhada e aplica a campos de atendimento, recebimento, configurações e rede. Os campos que mudam no mesmo trecho que outra funcionalidade entram com ela.

```powershell
$arquivos = @(
    "windows/src/VarthexComanda.Desktop/CampoNumerico.cs",
    "windows/tests/VarthexComanda.Desktop.Tests/Xaml/CampoNumericoTests.cs",
    "windows/DESIGN.md",
    "windows/src/VarthexComanda.Desktop/Atendimento/CozinhaView.xaml.cs",
    "windows/src/VarthexComanda.Desktop/Atendimento/EditarDadosComandaView.cs",
    "windows/src/VarthexComanda.Desktop/Atendimento/EncerramentoView.xaml",
    "windows/src/VarthexComanda.Desktop/Atendimento/HistoricoView.xaml",
    "windows/src/VarthexComanda.Desktop/Atendimento/PersonalizarItemView.xaml",
    "windows/src/VarthexComanda.Desktop/Atendimento/PersonalizarItemViewModel.cs",
    "windows/src/VarthexComanda.Desktop/Atendimento/RecebimentoView.xaml",
    "windows/src/VarthexComanda.Desktop/Atendimento/Prototipos/PagamentoFluxoPrototipoView.xaml",
    "windows/src/VarthexComanda.Desktop/Atendimento/Prototipos/PagamentoGuiadoPrototipoView.xaml",
    "windows/src/VarthexComanda.Desktop/Configuracao/JanelaChamadorSenhas.cs",
    "windows/src/VarthexComanda.Desktop/Configuracao/JanelaEditarColaborador.cs",
    "windows/src/VarthexComanda.Desktop/Configuracao/PrimeiraConfiguracao/JanelaConfiguracao.cs",
    "windows/src/VarthexComanda.Desktop/Rede/JanelaQrMesas.cs",
    "windows/src/VarthexComanda.Desktop/Rede/JanelaServidor.xaml"
)
git add -- $arquivos
git diff --cached --stat
git diff --cached
# Depois de revisar a seleção
git commit -m "feat(desktop): standardize numeric input"
```

## Commit 02 — Order numbering

Simplifica configuração de faixa e atualiza seu rótulo. No staging interativo da barra, inclua somente as duas substituições de Numeração. Use e para separar as linhas de Numeração quando o trecho também contiver Estoque.

Arquivo com seleção parcial: `windows/src/VarthexComanda.Desktop/MainWindow.Ribbon.cs`. Os demais caminhos estão no comando de staging.

```powershell
git add -p -- "windows/src/VarthexComanda.Desktop/MainWindow.Ribbon.cs"
$arquivos = @(
    "windows/src/VarthexComanda.Desktop/Configuracao/JanelaNumeracaoPedidos.cs",
    "windows/tests/VarthexComanda.Desktop.Tests/Configuracao/JanelaNumeracaoPedidosTests.cs",
    "windows/tests/VarthexComanda.Desktop.Tests/Xaml/CarregamentoDeXamlTests.cs"
)
git add -- $arquivos
git diff --cached --stat
git diff --cached
# Depois de revisar a seleção
git commit -m "feat(desktop): streamline order numbering setup"
```

## Commit 03 — Add-on editor

Simplifica o editor de grupos de complementos e mantém os campos numéricos de limites e preços no mesmo fluxo.

```powershell
$arquivos = @(
    "windows/src/VarthexComanda.Desktop/Catalogo/JanelaComplementosProduto.cs",
    "windows/tests/VarthexComanda.Desktop.Tests/Xaml/ComplementosXamlTests.cs"
)
git add -- $arquivos
git diff --cached --stat
git diff --cached
# Depois de revisar a seleção
git commit -m "feat(catalog): streamline add-on group editing"
```

## Commit 04 — Ingredient inventory and recipe costing

Implementa o serviço de estoque, migração, ficha e editor integrado de produtos. Inclui a categoria, a moldura da tabela e a mudança do estilo compartilhado do botão de adicionar. Nesta etapa adicione os trechos restantes da barra. As três expectativas pendentes do QA precisam de correção antes da promoção.

```powershell
$arquivos = @(
    "windows/src/VarthexComanda.Application/Catalogo/AlterarProduto.cs",
    "windows/src/VarthexComanda.Application/Catalogo/CadastrarProduto.cs",
    "windows/src/VarthexComanda.Application/Catalogo/DetalhesProduto.cs",
    "windows/src/VarthexComanda.Application/Estoque/IEstoqueInsumos.cs",
    "windows/src/VarthexComanda.Domain/Produto.cs",
    "windows/src/VarthexComanda.Domain/FichaTecnicaProduto.cs",
    "windows/src/VarthexComanda.Infrastructure/Persistence/Catalogo/EfProdutoRepository.cs",
    "windows/src/VarthexComanda.Infrastructure/Persistence/Configurations/ProdutoConfiguration.cs",
    "windows/src/VarthexComanda.Infrastructure/Persistence/Configurations/EstoqueInsumosConfiguration.cs",
    "windows/src/VarthexComanda.Infrastructure/Persistence/Estoque/EfEstoqueInsumos.cs",
    "windows/src/VarthexComanda.Infrastructure/Persistence/Migrations/20261129211202_AddEstoqueInsumosEFicha.cs",
    "windows/src/VarthexComanda.Infrastructure/Persistence/Migrations/20261129211202_AddEstoqueInsumosEFicha.Designer.cs",
    "windows/src/VarthexComanda.Infrastructure/Persistence/Migrations/VarthexComandaDbContextModelSnapshot.cs",
    "windows/src/VarthexComanda.Desktop/App.xaml",
    "windows/src/VarthexComanda.Desktop/App.xaml.cs",
    "windows/src/VarthexComanda.Desktop/Atendimento/AtendimentoView.xaml",
    "windows/src/VarthexComanda.Desktop/MainWindow.Permissoes.cs",
    "windows/src/VarthexComanda.Desktop/MainWindow.Ribbon.cs",
    "windows/src/VarthexComanda.Desktop/MainWindow.xaml.cs",
    "windows/src/VarthexComanda.Desktop/Catalogo/EstoqueInsumosView.cs",
    "windows/src/VarthexComanda.Desktop/Catalogo/JanelaFichaTecnica.cs",
    "windows/src/VarthexComanda.Desktop/Catalogo/ProdutosView.xaml",
    "windows/src/VarthexComanda.Desktop/Catalogo/ProdutosView.xaml.cs",
    "windows/src/VarthexComanda.Desktop/Catalogo/ProdutosViewModel.cs",
    "windows/tests/VarthexComanda.Desktop.Tests/Catalogo/CalculadoraFichaTecnicaTests.cs",
    "windows/tests/VarthexComanda.Infrastructure.Tests/EstoqueInsumosIntegracaoTests.cs",
    "windows/docs/docs/adr/0005-estoque-de-insumos-e-ficha-tecnica.md"
)
git add -- $arquivos
git diff --cached --stat
git diff --cached
# Depois de revisar a seleção
git commit -m "feat(stock): integrate inventory and recipe costing"
```

## Commit 05 — Restaurant finances and inventory requirements

Registra as especificações de produto, separadas do código.

```powershell
$arquivos = @(
    "compartilhado/planejamento-financeiro/PRD-estoque-ficha-tecnica.md",
    "compartilhado/planejamento-financeiro/PRD-financeiro-fiscal-restaurantes.md"
)
git add -- $arquivos
git diff --cached --stat
git diff --cached
# Depois de revisar a seleção
git commit -m "docs(product): specify restaurant finance and inventory"
```

## Commit 06 — Financial prototype

Isola os protótipos de fechamento e ficha técnica.

```powershell
$arquivos = @(
    "windows/prototypes/fechamento-financeiro/README.md",
    "windows/prototypes/fechamento-financeiro/ficha-tecnica.html",
    "windows/prototypes/fechamento-financeiro/index.html"
)
git add -- $arquivos
git diff --cached --stat
git diff --cached
# Depois de revisar a seleção
git commit -m "docs(prototype): add restaurant finance walkthroughs"
```

## Commit 07 — Service design asset

Adiciona a imagem vetorial da documentação do atendimento web.

```powershell
$arquivos = @(
    "compartilhado/planejamento-web/doc_springweb/04-ux/VComanda-atendimento.svg"
)
git add -- $arquivos
git diff --cached --stat
git diff --cached
# Depois de revisar a seleção
git commit -m "docs(web): add service workflow design asset"
```

## Commit 08 — QA and security evidence

Mantém o reteste separado do código. Revise os artefatos locais de evidência antes de incluí-los no histórico, pois as saídas brutas contêm caminhos da máquina.

```powershell
$arquivos = @(
    "qa/reteste-estoque/TEST_PLAN.md",
    "qa/reteste-estoque/TEST_RESULTS.md",
    "qa/reteste-estoque/COVERAGE_MATRIX.md",
    "qa/reteste-estoque/BUG_REPORT.md",
    "qa/reteste-estoque/SECURITY_REPORT.md",
    "qa/reteste-estoque/REGRESSION_PLAN.md",
    "qa/reteste-estoque/QA_REPORT.md",
    "qa/reteste-estoque/COMMITS.md",
    "qa/reteste-estoque/evidence/sumario.md"
)
git add -- $arquivos
git diff --cached --stat
git diff --cached
# Depois de revisar a seleção
git commit -m "docs(qa): record inventory and security retest"
```

## Verificação final

```powershell
git status
git log -10 --oneline
```

Arquivos mistos: `MainWindow.Ribbon.cs` divide numeração e estoque. `ProdutosView.xaml`, `ProdutosView.xaml.cs` e `ProdutosViewModel.cs` concentram o editor integrado, ficha e campos numéricos. `JanelaNumeracaoPedidos.cs` e `JanelaComplementosProduto.cs` também consomem a entrada numérica adicionada no primeiro bloco. Logs brutos, binários, bancos e saídas geradas ficam fora dos comandos.
