using System.Globalization;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using VarthexComanda.Application.Estoque;
using VarthexComanda.Desktop.Configuracao;
using VarthexComanda.Domain;

namespace VarthexComanda.Desktop.Catalogo;

internal sealed class JanelaFichaTecnica : Window
{
    private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("pt-BR");
    private readonly StackPanel _ingredientes = new();
    private readonly IEstoqueInsumos? _estoque;
    private readonly FichaTecnicaProduto? _fichaOriginal;
    private IReadOnlyList<InsumoEstoque> _insumos = [];
    private bool _estoqueCarregado;
    private bool _atualizandoSeletores;
    private readonly TextBlock _estadoEstoque = new() { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 8) };
    private readonly List<LinhaIngrediente> _linhas = [];
    private readonly Button _adicionar = new() { Content = "+ Ingrediente", MinHeight = 34, VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(0, 0, 12, 8) };
    private LinhaIngrediente? _emEdicao;
    private readonly TextBox _porcoes = new() { Text = "1" };
    private readonly TextBox _preco = new();
    private readonly TextBox _tributos = new();
    private readonly TextBox _taxas = new();
    private readonly TextBox _margem = new() { Text = "30" };
    private readonly TextBox _embalagem = new();
    private readonly TextBox _maoDeObra = new();
    private readonly TextBox _despesas = new();
    private readonly TextBlock _resumo = new() { TextWrapping = TextWrapping.Wrap, FontSize = 19, FontWeight = FontWeights.SemiBold };
    private readonly TextBlock _resumoPreco = new() { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 4, 0, 8) };
    private readonly TextBlock _aviso = new() { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 8, 0, 0) };
    private readonly Button _usar = new() { Content = "Usar custo", IsDefault = true, MinHeight = 36, FontWeight = FontWeights.SemiBold };
    private decimal? _custo;

    public decimal? CustoAplicado { get; private set; }
    public FichaTecnicaProduto? FichaAplicada { get; private set; }

    public JanelaFichaTecnica(string produto, string precoAtual, IEstoqueInsumos? estoque = null, FichaTecnicaProduto? ficha = null)
    {
        _estoque = estoque;
        _fichaOriginal = ficha;
        Title = "Calcular custo por porção";
        Width = Math.Min(820, SystemParameters.WorkArea.Width);
        Height = Math.Min(620, SystemParameters.WorkArea.Height);
        MinWidth = 460;
        MinHeight = 350;
        DialogoCompacto.Aplicar(this);
        _preco.Text = precoAtual;

        var raiz = new DockPanel { Margin = new Thickness(20, 14, 20, 14) };
        var rodape = new StackPanel { Margin = new Thickness(0, 10, 0, 0) };
        rodape.Children.Add(Divisoria());
        rodape.Children.Add(_resumo);
        rodape.Children.Add(_aviso);
        AutomationProperties.SetLiveSetting(_aviso, AutomationLiveSetting.Polite);
        var acoes = new WrapPanel { HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 10, 0, 0) };
        acoes.Children.Add(new Button { Content = "Voltar", IsCancel = true, MinHeight = 34, Margin = new Thickness(0, 0, 8, 0) });
        acoes.Children.Add(_usar);
        _usar.Click += (_, _) =>
        {
            if (!_usar.IsEnabled) return;
            if (_estoque is not null)
            {
                if (PodeRemoverFicha()) { DialogResult = true; return; }
                if (CriarFicha() is not { } proposta) return;
                try
                {
                    var resultado = _estoque.CalcularCustoPorPorcao(proposta);
                    if (!resultado.Sucesso) { _aviso.Text = string.Join(" ", resultado.Erros); return; }
                    FichaAplicada = proposta;
                    CustoAplicado = decimal.Round(resultado.Valor!.Centavos / 100m, 2, MidpointRounding.AwayFromZero);
                    DialogResult = true;
                }
                catch (UnauthorizedAccessException) { _aviso.Text = "Você não tem permissão para usar o estoque."; }
                catch (Exception) { _aviso.Text = "Não foi possível conferir o custo no estoque. Tente novamente."; }
                return;
            }
            if (_custo is not decimal custo) return;
            CustoAplicado = custo;
            DialogResult = true;
        };
        rodape.Children.Add(acoes);
        DockPanel.SetDock(rodape, Dock.Bottom);
        raiz.Children.Add(rodape);

        var corpo = new StackPanel { Margin = new Thickness(0, 0, 10, 8) };
        raiz.Children.Add(new ScrollViewer
        {
            Content = corpo,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
        });
        Content = raiz;
        corpo.Children.Add(new TextBlock { Text = string.IsNullOrWhiteSpace(produto) ? "Ingredientes" : produto, FontSize = 20, FontWeight = FontWeights.SemiBold, TextWrapping = TextWrapping.Wrap });
        corpo.Children.Add(Texto(_estoque is null
            ? "Exemplo: 1 kg por R$ 20,00, com 300 g usados na receita, custa R$ 6,00."
            : "Escolha um insumo do estoque e informe quanto usou. O custo da compra já vem preenchido."));
        if (_estoque is not null)
        {
            AutomationProperties.SetLiveSetting(_estadoEstoque, AutomationLiveSetting.Polite);
            corpo.Children.Add(_estadoEstoque);
        }
        corpo.Children.Add(_ingredientes);
        corpo.Children.Add(Divisoria());
        var linhaAcoes = new WrapPanel { Margin = new Thickness(0, 0, 0, 4) };
        AutomationProperties.SetName(_adicionar, "Adicionar ingrediente");
        _adicionar.ToolTip = "Conclua o ingrediente atual e abra uma nova linha.";
        _adicionar.Click += (_, _) =>
        {
            if (_emEdicao is not null && LinhaVazia(_emEdicao)) CampoInicial(_emEdicao).Focus();
            else if (ConcluirEdicao())
            {
                var campo = AdicionarIngrediente();
                campo.Focus();
                campo.BringIntoView();
            }
        };
        linhaAcoes.Children.Add(_adicionar);
        linhaAcoes.Children.Add(Campo("Porções prontas", _porcoes, "Quantos pratos ou copos a receita inteira rende? Se ela rende quatro pratos, digite 4.", 132, exemplo: "Ex.: 4", inteiro: true));
        corpo.Children.Add(linhaAcoes);

        corpo.Children.Add(Divisoria());
        corpo.Children.Add(TituloSecao("Simular preço de venda (opcional)"));
        corpo.Children.Add(Texto("Preencha só os valores que se aplicam. A sugestão não altera o preço do produto."));
        var opcoes = new WrapPanel();
        opcoes.Children.Add(Campo("Preço atual (R$)", _preco, "Preço que você já cobra por uma porção. Serve para comparar a margem atual com a desejada.", exemplo: "Ex.: 29,90"));
        opcoes.Children.Add(Campo("Tributos estimados (%)", _tributos, "Percentual estimado sobre a venda, conforme orientação da contabilidade. Digite 12 para 12%, por exemplo.", exemplo: "Ex.: 12"));
        opcoes.Children.Add(Campo("Taxas de venda (%)", _taxas, "Percentual cobrado pela plataforma de delivery ou pelo meio de pagamento. Deixe em branco se não se aplicar.", exemplo: "Ex.: 18"));
        opcoes.Children.Add(Campo("Margem desejada (%)", _margem, "Parcela do preço que você quer que sobre após os custos informados. Digite 30 para 30%.", exemplo: "Ex.: 30"));
        opcoes.Children.Add(Campo("Embalagem ou taxa fixa (R$)", _embalagem, "Valor em reais por porção. Exemplo: caixa de delivery de R$ 2,00. Não inclua taxas que já informou em percentual.", exemplo: "Ex.: 2,00"));
        opcoes.Children.Add(Campo("Mão de obra por porção (R$)", _maoDeObra, "Parcela do custo de trabalho atribuída a uma porção. Preencha só se já souber o valor.", exemplo: "Ex.: 2,50"));
        opcoes.Children.Add(Campo("Despesas fixas por porção (R$)", _despesas, "Parcela de despesas como aluguel e energia atribuída a uma porção. Preencha só se já tiver feito o rateio.", exemplo: "Ex.: 5,00"));
        corpo.Children.Add(opcoes);
        corpo.Children.Add(_resumoPreco);
        foreach (var campo in new[] { _porcoes, _preco, _tributos, _taxas, _margem, _embalagem, _maoDeObra, _despesas })
            campo.TextChanged += (_, _) => Atualizar();
        if (_estoque is not null) CarregarEstoque();
        if (_estoque is not null && _fichaOriginal is { } anterior)
        {
            _porcoes.Text = anterior.Porcoes.ToString(Cultura);
            foreach (var ingrediente in anterior.Ingredientes) AdicionarIngrediente(ingrediente);
            _emEdicao = null;
            AtualizarLinhas();
            Atualizar();
            Loaded += (_, _) => _adicionar.Focus();
        }
        else
        {
            var primeiro = AdicionarIngrediente();
            Loaded += (_, _) => primeiro.Focus();
        }
    }

    private Control AdicionarIngrediente(IngredienteFichaTecnica? ingrediente = null)
    {
        var painel = new StackPanel { Margin = new Thickness(0, 0, 0, 8) };
        var compra = new WrapPanel();
        var uso = new WrapPanel();
        if (_estoque is null)
        {
            painel.Children.Add(TituloSecao("Compra"));
            painel.Children.Add(compra);
        }
        painel.Children.Add(TituloSecao("Uso na receita"));
        painel.Children.Add(uso);
        var linha = new LinhaIngrediente();
        linha.Container.Children.Add(linha.Resumo);
        linha.Container.Children.Add(painel);
        linha.Resumo.Click += (_, _) =>
        {
            if (!ConcluirEdicao()) return;
            _emEdicao = linha;
            AtualizarLinhas();
            CampoInicial(linha).Focus();
        };
        linha.UnidadeCompra.ItemsSource = new[] { "kg", "g", "L", "ml", "un" };
        linha.UnidadeCompra.SelectedIndex = 0;
        linha.Unidade.ItemsSource = new[] { "g", "kg" };
        linha.Unidade.SelectedIndex = 0;
        compra.Children.Add(Campo("Ingrediente", linha.Nome, "Nome do que entrou na receita. Exemplo: filé de frango.", 192, exemplo: "Ex.: Filé de frango", numerico: false));
        compra.Children.Add(Campo("Qtd. comprada", linha.QuantidadeCompra, "Quantidade total que veio pelo preço pago. Para um pacote de 1 kg, digite 1.", 106, exemplo: "Ex.: 1"));
        compra.Children.Add(Campo("Unidade da compra", linha.UnidadeCompra, "Escolha a medida da embalagem ou da nota. Exemplo: kg para um pacote de 1 kg.", 128));
        compra.Children.Add(Campo("Total pago (R$)", linha.Preco, "Valor pago pela quantidade comprada inteira. Exemplo: R$ 20,00 pelo pacote de 1 kg.", 115, exemplo: "Ex.: 20,00"));
        if (_estoque is not null)
        {
            linha.InsumoId = ingrediente?.InsumoId;
            linha.Insumo.DisplayMemberPath = nameof(InsumoEstoque.Nome);
            linha.Insumo.SelectedValuePath = nameof(InsumoEstoque.Id);
            TextSearch.SetTextPath(linha.Insumo, nameof(InsumoEstoque.Nome));
            uso.Children.Add(Campo("Insumo do estoque", linha.Insumo, "Abra a lista ou digite o início do nome para localizar. O custo vem das compras registradas.", 190));
            AtualizarSeletor(linha, ingrediente?.Unidade);
            if (ingrediente is not null)
            {
                linha.Quantidade.Text = ingrediente.Quantidade.ToString(Cultura);
                linha.Rendimento.Text = ingrediente.Aproveitamento.ToString(Cultura);
            }
            linha.Insumo.SelectionChanged += (_, _) =>
            {
                if (_atualizandoSeletores || linha.Insumo.SelectedItem is not InsumoEstoque insumo) return;
                linha.InsumoId = insumo.Id;
                ConfigurarUnidade(linha, linha.Unidade.SelectedValue as UnidadeInsumo?);
                Atualizar();
            };
        }
        uso.Children.Add(Campo("Qtd. usada", linha.Quantidade, "Só a parte do ingrediente usada na receita inteira. Exemplo: digite 300 se usou 300 g.", 100, exemplo: "Ex.: 300"));
        uso.Children.Add(Campo("Unidade usada", linha.Unidade, "Escolha a medida da quantidade que entrou na receita. Pode usar g mesmo que a compra tenha sido em kg.", 106));
        uso.Children.Add(Campo("Aproveitamento (%)", linha.Rendimento, "Mantenha 100% se aproveitou tudo. Se descartou um quinto no preparo, use 80%.", 133, exemplo: "Ex.: 80"));
        var acoes = new WrapPanel { Margin = new Thickness(0, 2, 0, 0) };
        acoes.Children.Add(linha.Total);
        painel.Children.Add(acoes);
        if (_estoque is not null) painel.Children.Insert(painel.Children.Count - 1, linha.FonteCusto);
        var remover = new Button { Content = "Remover", VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(0, 0, 0, 8) };
        remover.ToolTip = "Retira este ingrediente da receita e recalcula o custo.";
        remover.Click += (_, _) =>
        {
            _linhas.Remove(linha);
            _ingredientes.Children.Remove(linha.Container);
            _emEdicao = null;
            AtualizarLinhas();
            Atualizar();
            _adicionar.Focus();
        };
        acoes.Children.Add(remover);
        var feito = new Button { Content = "Concluir ingrediente", VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(0, 0, 8, 8) };
        feito.ToolTip = "Fecha esta edição e mostra o ingrediente na lista. Você também pode pressionar Enter.";
        feito.Click += (_, _) => { if (ConcluirEdicao()) _adicionar.Focus(); };
        acoes.Children.Add(feito);
        foreach (var campo in new[] { linha.Nome, linha.QuantidadeCompra, linha.Quantidade, linha.Preco, linha.Rendimento })
        {
            campo.TextChanged += (_, _) => Atualizar();
            campo.PreviewKeyDown += (_, e) =>
            {
                if (e.Key != Key.Enter || e.KeyboardDevice.Modifiers != ModifierKeys.None) return;
                e.Handled = true;
                if (ConcluirEdicao()) _adicionar.Focus();
            };
        }
        linha.Unidade.SelectionChanged += (_, _) => Atualizar();
        linha.UnidadeCompra.SelectionChanged += (_, _) =>
        {
            var anterior = linha.Unidade.SelectedItem as string;
            var medidas = (linha.UnidadeCompra.SelectedItem as string) switch
            {
                "L" or "ml" => new[] { "ml", "L" },
                "un" => new[] { "un" },
                _ => new[] { "g", "kg" }
            };
            linha.Unidade.ItemsSource = medidas;
            linha.Unidade.SelectedItem = medidas.Contains(anterior) ? anterior : medidas[0];
            Atualizar();
        };
        _linhas.Add(linha);
        _ingredientes.Children.Add(linha.Container);
        _emEdicao = linha;
        AtualizarLinhas();
        Atualizar();
        return CampoInicial(linha);
    }

    private bool ConcluirEdicao()
    {
        if (_emEdicao is not LinhaIngrediente linha) return true;
        if (LinhaVazia(linha))
        {
            _linhas.Remove(linha);
            _ingredientes.Children.Remove(linha.Container);
        }
        else if (CampoPendente(linha) is Control pendente)
        {
            pendente.Focus();
            if (pendente is TextBox texto) texto.SelectAll();
            return false;
        }
        _emEdicao = null;
        AtualizarLinhas();
        Atualizar();
        return true;
    }

    private void AtualizarLinhas()
    {
        foreach (var linha in _linhas)
        {
            var editando = ReferenceEquals(linha, _emEdicao);
            linha.Resumo.Visibility = editando ? Visibility.Collapsed : Visibility.Visible;
            linha.Container.Children[1].Visibility = editando ? Visibility.Visible : Visibility.Collapsed;
        }
    }

    private static bool LinhaVazia(LinhaIngrediente linha) =>
        linha.InsumoId is null && string.IsNullOrWhiteSpace(linha.Nome.Text) && string.IsNullOrWhiteSpace(linha.Quantidade.Text) &&
        string.IsNullOrWhiteSpace(linha.QuantidadeCompra.Text) && string.IsNullOrWhiteSpace(linha.Preco.Text) && linha.Rendimento.Text == "100";

    private Control CampoInicial(LinhaIngrediente linha) => _estoque is null ? linha.Nome : linha.Insumo;

    private void CarregarEstoque()
    {
        try
        {
            _insumos = _estoque!.Listar();
            _estoqueCarregado = true;
            _estadoEstoque.Text = _insumos.Count == 0 ? "Ainda não há insumos. Use Registrar compra para adicionar o primeiro." : "";
        }
        catch (UnauthorizedAccessException)
        {
            _estoqueCarregado = false;
            _estadoEstoque.Text = "Você não tem permissão para consultar o estoque.";
        }
        catch (Exception)
        {
            _estoqueCarregado = false;
            _estadoEstoque.Text = "Não foi possível consultar o estoque.";
        }
        foreach (var linha in _linhas)
            AtualizarSeletor(linha, linha.Unidade.SelectedValue as UnidadeInsumo?);
    }

    private void AtualizarSeletor(LinhaIngrediente linha, UnidadeInsumo? medida)
    {
        _atualizandoSeletores = true;
        try
        {
            linha.Insumo.ItemsSource = _estoqueCarregado ? _insumos : [];
            linha.Insumo.SelectedValue = linha.InsumoId;
            ConfigurarUnidade(linha, medida);
        }
        finally { _atualizandoSeletores = false; }
    }

    private static void ConfigurarUnidade(LinhaIngrediente linha, UnidadeInsumo? medida)
    {
        var insumo = linha.Insumo.SelectedItem as InsumoEstoque;
        var unidades = insumo is null ? [] : MedidaInsumo.Para(insumo.UnidadeBase);
        linha.Unidade.DisplayMemberPath = nameof(MedidaInsumo.Rotulo);
        linha.Unidade.SelectedValuePath = nameof(MedidaInsumo.Valor);
        linha.Unidade.ItemsSource = unidades;
        linha.Unidade.SelectedValue = unidades.Any(u => u.Valor == medida) ? medida : unidades.FirstOrDefault()?.Valor;
        if (insumo is null)
            linha.FonteCusto.Text = linha.InsumoId.HasValue ? "Insumo da ficha indisponível. Escolha outro ou remova a linha." : "";
        else
        {
            var (multiplicador, unidade) = insumo.UnidadeBase switch
            {
                UnidadeInsumo.Grama => (1000m, "kg"),
                UnidadeInsumo.Mililitro => (1000m, "L"),
                _ => (1m, "un")
            };
            linha.FonteCusto.Text = $"Custo médio no estoque: {Moeda(insumo.CustoMedioCentavos * multiplicador / 100m)}/{unidade}";
        }
    }

    private bool PodeRemoverFicha() => _estoqueCarregado && _fichaOriginal is not null && _linhas.All(LinhaVazia);

    private FichaTecnicaProduto? CriarFicha()
    {
        if (!_estoqueCarregado || !int.TryParse(_porcoes.Text, NumberStyles.None, Cultura, out var porcoes)) return null;
        var itens = new List<IngredienteFichaTecnica>();
        foreach (var linha in _linhas.Where(l => !LinhaVazia(l)))
        {
            if (CampoPendente(linha) is not null || linha.Insumo.SelectedItem is not InsumoEstoque insumo ||
                linha.Unidade.SelectedValue is not UnidadeInsumo medida) return null;
            Ler(linha.Quantidade, out var quantidade);
            Ler(linha.Rendimento, out var rendimento);
            itens.Add(new(insumo.Id, quantidade, medida, rendimento));
        }
        var ficha = new FichaTecnicaProduto(porcoes, itens);
        return ficha.Validar() is null ? ficha : null;
    }

    private void Atualizar()
    {
        _custo = null;
        _usar.IsEnabled = false;
        _usar.Content = "Usar custo";
        _resumo.Text = "Custo por porção: —";
        _resumoPreco.Text = "Preencha os ingredientes para simular o preço.";
        try
        {
            decimal lote = 0;
            var completo = true;
            var ingredientesCalculados = 0;
            foreach (var linha in _linhas)
            {
                if (LinhaVazia(linha))
                {
                    linha.Total.Text = "Custo: —";
                    continue;
                }
                string? nome = null;
                decimal custo = 0;
                if (_estoque is not null && CampoPendente(linha) is null && linha.Insumo.SelectedItem is InsumoEstoque insumo &&
                    linha.Unidade.SelectedValue is UnidadeInsumo medida)
                {
                    Ler(linha.Quantidade, out var qtd);
                    Ler(linha.Rendimento, out var rendimento);
                    custo = UnidadeInsumoConversao.ParaBase(qtd, medida) / (rendimento / 100m) * insumo.CustoMedioCentavos / 100m;
                    nome = insumo.Nome;
                }
                else if (_estoque is null && CampoPendente(linha) is null && linha.Unidade.SelectedItem is string unidade &&
                    linha.UnidadeCompra.SelectedItem is string unidadeCompra)
                {
                    Ler(linha.Quantidade, out var qtd);
                    Ler(linha.QuantidadeCompra, out var compra);
                    Ler(linha.Preco, out var preco);
                    Ler(linha.Rendimento, out var rendimento);
                    custo = CalculadoraFichaTecnica.CustoDaCompra(qtd, unidade, compra, unidadeCompra, preco, rendimento);
                    nome = linha.Nome.Text.Trim();
                }
                if (nome is not null)
                {
                    lote += custo;
                    ingredientesCalculados++;
                    linha.Total.Text = $"Custo: {Moeda(custo)}";
                    var titulo = $"{nome} · {Moeda(custo)}";
                    linha.Resumo.Content = new TextBlock { Text = titulo, TextWrapping = TextWrapping.Wrap };
                    AutomationProperties.SetName(linha.Resumo, $"Editar ingrediente: {titulo}");
                }
                else
                {
                    completo = false;
                    linha.Total.Text = "Custo: —";
                }
            }
            if (PodeRemoverFicha())
            {
                _usar.Content = "Remover ficha";
                _usar.IsEnabled = true;
                _aviso.Text = "Ao salvar o produto, a ficha será removida. Você poderá informar o custo manualmente.";
                return;
            }
            if (!completo || ingredientesCalculados == 0)
            {
                _aviso.Text = completo ? "Preencha o primeiro ingrediente para calcular." : "Complete os ingredientes iniciados ou remova a linha.";
                return;
            }
            if (!int.TryParse(_porcoes.Text, NumberStyles.None, Cultura, out var porcoes) || porcoes < 1)
            {
                _aviso.Text = "Informe pelo menos uma porção.";
                return;
            }
            var porcao = lote / porcoes;
            if (_estoque is not null && CriarFicha() is null)
            {
                _aviso.Text = "Confira os insumos. Use até 100 ingredientes, de 1 a 100.000 porções e até seis casas decimais na quantidade.";
                return;
            }
            _custo = decimal.Round(porcao, 2, MidpointRounding.AwayFromZero);
            _usar.IsEnabled = _custo <= long.MaxValue / 100m;
            _resumo.Text = $"Custo por porção: {Moeda(porcao)}";
            _aviso.Text = _usar.IsEnabled ? "Inclui apenas os ingredientes." : "O custo é maior que o limite do cadastro.";
            if (!LerOpcional(_embalagem, out var embalagem) || !LerOpcional(_maoDeObra, out var maoDeObra) || !LerOpcional(_despesas, out var despesas) ||
                !LerOpcional(_taxas, out var taxas) || !LerOpcional(_tributos, out var tributos) || !Ler(_margem, out var margem))
            {
                _resumoPreco.Text = "Confira os valores usados na simulação de preço.";
                return;
            }
            var custoBase = porcao + embalagem + maoDeObra + despesas;
            var sugerido = CalculadoraFichaTecnica.PrecoSugerido(custoBase, taxas, tributos, margem);
            _resumoPreco.Text = $"Base para precificar: {Moeda(custoBase)} · Preço sugerido: {(sugerido is decimal valor ? Moeda(valor) : "—")}";
            if (sugerido is null) _resumoPreco.Text += "\nTaxas, tributos e margem precisam somar menos de 100%.";
            else if (Ler(_preco, out var atual) && atual > 0)
            {
                var resultado = atual * (1 - (taxas + tributos) / 100) - custoBase;
                _resumoPreco.Text += $"\nNo preço atual: {Moeda(resultado)} por porção · margem estimada de {(resultado / atual).ToString("P1", Cultura)}.";
            }
            else _resumoPreco.Text += "\nInforme o preço atual para comparar a margem.";
        }
        catch (OverflowException)
        {
            _aviso.Text = "Os valores informados são grandes demais para o cálculo.";
        }
    }

    private Control? CampoPendente(LinhaIngrediente linha)
    {
        if (_estoque is not null)
        {
            if (linha.Insumo.SelectedItem is not InsumoEstoque) return linha.Insumo;
            if (linha.Unidade.SelectedValue is not UnidadeInsumo) return linha.Unidade;
        }
        else
        {
            if (string.IsNullOrWhiteSpace(linha.Nome.Text)) return linha.Nome;
            if (!Ler(linha.QuantidadeCompra, out var compra) || compra <= 0) return linha.QuantidadeCompra;
            if (!Ler(linha.Preco, out _)) return linha.Preco;
        }
        if (!Ler(linha.Quantidade, out var quantidade) || quantidade <= 0) return linha.Quantidade;
        if (!Ler(linha.Rendimento, out var rendimento) || rendimento is <= 0 or > 100) return linha.Rendimento;
        return null;
    }

    private static bool LerOpcional(TextBox campo, out decimal valor)
    {
        valor = 0;
        return string.IsNullOrWhiteSpace(campo.Text) || Ler(campo, out valor);
    }

    private static bool Ler(TextBox campo, out decimal valor) =>
        decimal.TryParse(campo.Text, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite, Cultura, out valor) && valor >= 0;

    private static string Moeda(decimal valor) => valor.ToString("C2", Cultura);

    private static TextBlock Texto(string texto) => new() { Text = texto, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 6, 0, 8) };

    private static TextBlock TituloSecao(string texto) => new()
    {
        Text = texto, FontSize = 14, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 2, 0, 6)
    };

    private static Border Divisoria()
    {
        var linha = new Border { BorderThickness = new Thickness(0, 1, 0, 0), Margin = new Thickness(0, 6, 0, 12) };
        linha.SetResourceReference(Border.BorderBrushProperty, "Line");
        return linha;
    }

    private static StackPanel Campo(string rotulo, Control controle, string explicacao, double largura = 174, string? exemplo = null, bool numerico = true, bool inteiro = false)
    {
        var painel = new StackPanel { Width = largura, Margin = new Thickness(0, 0, 8, 8) };
        var faixa = new DockPanel { Margin = new Thickness(0, 0, 0, 3) };
        var simbolo = new TextBlock { Text = "?", FontWeight = FontWeights.SemiBold, FontSize = 11,
            HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        simbolo.SetResourceReference(TextBlock.ForegroundProperty, "Ink");
        var ajuda = new Border
        {
            Width = 16, Height = 16, CornerRadius = new CornerRadius(8), BorderThickness = new Thickness(1),
            Margin = new Thickness(4, 0, 2, 0), VerticalAlignment = VerticalAlignment.Center,
            Background = System.Windows.Media.Brushes.Transparent, Child = simbolo,
            ToolTip = new TextBlock { Text = explicacao, TextWrapping = TextWrapping.Wrap, MaxWidth = 290 }
        };
        ajuda.SetResourceReference(Border.BorderBrushProperty, "TextMuted");
        ToolTipService.SetInitialShowDelay(ajuda, 150);
        ToolTipService.SetShowDuration(ajuda, 15000);
        DockPanel.SetDock(ajuda, Dock.Right);
        faixa.Children.Add(ajuda);
        faixa.Children.Add(new Label { Target = controle, Padding = new Thickness(0),
            Content = new TextBlock { Text = rotulo, TextWrapping = TextWrapping.Wrap } });
        painel.Children.Add(faixa);
        AutomationProperties.SetName(controle, rotulo);
        AutomationProperties.SetHelpText(controle, explicacao);
        if (controle is TextBox campoNumerico && exemplo is not null && numerico)
            CampoNumerico.Aplicar(campoNumerico, exemplo, permiteDecimal: !inteiro);
        if (controle is TextBox entrada && exemplo is not null && !numerico)
        {
            var area = new Grid();
            area.Children.Add(entrada);
            var amostra = new TextBlock { Text = exemplo, Margin = new Thickness(7, 0, 5, 0),
                VerticalAlignment = VerticalAlignment.Center, IsHitTestVisible = false, TextTrimming = TextTrimming.CharacterEllipsis };
            amostra.SetResourceReference(TextBlock.ForegroundProperty, "TextMuted");
            var estilo = new Style(typeof(TextBlock));
            estilo.Setters.Add(new Setter(VisibilityProperty, Visibility.Collapsed));
            var quandoVazio = new DataTrigger { Binding = new Binding(nameof(TextBox.Text)) { Source = entrada }, Value = "" };
            quandoVazio.Setters.Add(new Setter(VisibilityProperty, Visibility.Visible));
            estilo.Triggers.Add(quandoVazio);
            amostra.Style = estilo;
            area.Children.Add(amostra);
            painel.Children.Add(area);
        }
        else painel.Children.Add(controle);
        return painel;
    }

    private sealed class LinhaIngrediente
    {
        public StackPanel Container { get; } = new();
        public Button Resumo { get; } = new() { HorizontalContentAlignment = HorizontalAlignment.Left, MinHeight = 34, Margin = new Thickness(0, 0, 0, 5), ToolTip = "Editar ingrediente" };
        public TextBox Nome { get; } = new() { MaxLength = 100 };
        public TextBox QuantidadeCompra { get; } = new();
        public ComboBox UnidadeCompra { get; } = new();
        public ComboBox Insumo { get; } = new() { IsTextSearchEnabled = true };
        public int? InsumoId { get; set; }
        public TextBlock FonteCusto { get; } = new() { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 6) };
        public TextBox Quantidade { get; } = new();
        public ComboBox Unidade { get; } = new();
        public TextBox Preco { get; } = new();
        public TextBox Rendimento { get; } = new() { Text = "100" };
        public TextBlock Total { get; } = new() { VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(0, 0, 8, 10) };
    }
}

internal static class CalculadoraFichaTecnica
{
    public static decimal CustoDaCompra(decimal usada, string unidadeUsada, decimal comprada, string unidadeCompra, decimal totalPago, decimal rendimento)
        => (usada / Fator(unidadeUsada) * Fator(unidadeCompra) * totalPago) / comprada / (rendimento / 100m);

    private static decimal Fator(string unidade) => unidade is "g" or "ml" ? 1000m : 1m;

    public static decimal CustoIngrediente(decimal quantidadeUtil, string unidade, decimal precoCompra, decimal rendimento)
        => quantidadeUtil / Fator(unidade) * precoCompra / (rendimento / 100m);

    public static decimal? PrecoSugerido(decimal custoBase, decimal taxas, decimal tributos, decimal margem)
    {
        var restante = 1 - (taxas + tributos + margem) / 100m;
        return restante <= 0 ? null : decimal.Ceiling(custoBase / restante * 100) / 100m;
    }
}
