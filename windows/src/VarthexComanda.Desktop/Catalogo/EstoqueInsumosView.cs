using System.Globalization;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using IconePath = System.Windows.Shapes.Path;
using VarthexComanda.Desktop.Configuracao;
using VarthexComanda.Application.Estoque;
using VarthexComanda.Domain;

namespace VarthexComanda.Desktop.Catalogo;

internal sealed class EstoqueInsumosView : UserControl
{
    private static readonly Thickness RecuoLateral = new(12, 0, 12, 0);
    private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("pt-BR");
    private readonly IEstoqueInsumos _estoque;
    private readonly TextBox _busca = new() { MaxLength = 100 };
    private readonly TextBox _nome = new() { MaxLength = 100 };
    private readonly TextBox _quantidade = new() { MaxLength = 18 };
    private readonly TextBox _total = new() { MaxLength = 18 };
    private readonly ComboBox _unidade = new() { DisplayMemberPath = nameof(MedidaInsumo.Rotulo), SelectedValuePath = nameof(MedidaInsumo.Valor) };
    private readonly Button _novo = new();
    private readonly Button _entrada = new() { Content = "Registrar compra", IsEnabled = false };
    private Window? _dialogoCompra;
    private TextBlock? _erroCompra;
    private readonly DataGrid _tabela = Tabela();
    private readonly DataGrid _compras = Tabela();
    private readonly TextBlock _estado = new() { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 6, 0, 0) };
    private readonly TextBlock _mensagem = new() { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 8, 0, 0) };
    private readonly Button _registrar = new() { Content = "Registrar compra", MinHeight = 34, IsDefault = true };
    private IReadOnlyList<InsumoEstoque> _dados = [];
    private InsumoEstoque? _insumo;
    private Guid _entradaId = Guid.NewGuid();
    private bool _registrando;

    public EstoqueInsumosView(IEstoqueInsumos estoque)
    {
        _estoque = estoque;
        if (TryFindResource("BotaoPrimario") is Style primario) _registrar.Style = primario;
        AutomationProperties.SetLiveSetting(_mensagem, AutomationLiveSetting.Polite);
        AutomationProperties.SetName(_tabela, "Insumos em estoque");
        AutomationProperties.SetName(_compras, "Histórico de compras");
        _tabela.SetResourceReference(DataGrid.ColumnHeaderStyleProperty, "CabecalhoTabelaEstoque");
        _compras.SetResourceReference(DataGrid.ColumnHeaderStyleProperty, "CabecalhoTabelaEstoque");

        var raiz = new DockPanel();
        DockPanel.SetDock(_mensagem, Dock.Bottom);
        raiz.Children.Add(_mensagem);

        var abas = new TabControl { BorderThickness = new Thickness(0), Padding = new Thickness(0) };
        raiz.Children.Add(abas);
        var principal = new DockPanel { Margin = RecuoLateral };
        var cabecalho = new StackPanel { Margin = new Thickness(0, 8, 0, 8) };
        var barra = new Grid();
        barra.ColumnDefinitions.Add(new ColumnDefinition());
        barra.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var acoes = new WrapPanel();
        _novo.SetResourceReference(StyleProperty, "BotaoAdicionarProdutos");
        AutomationProperties.SetName(_novo, "Adicionar novo produto");
        var rotulo = new StackPanel { Orientation = Orientation.Horizontal };
        rotulo.Children.Add(new IconePath
        {
            Data = Geometry.Parse("M12 3V21 M3 12H21"), Stroke = Brushes.White, StrokeThickness = 1.5,
            Width = 16, Height = 16, Stretch = Stretch.Uniform, Margin = new Thickness(0, 0, 8, 0)
        });
        rotulo.Children.Add(new TextBlock { Text = "Adicionar novo produto", VerticalAlignment = VerticalAlignment.Center });
        _novo.Content = rotulo;
        _novo.Click += (_, _) => AbrirCompra(null);
        _entrada.MinHeight = 36;
        _entrada.Height = 36;
        _entrada.Margin = new Thickness(0, 0, 0, 4);
        _entrada.Click += (_, _) =>
        {
            if (_tabela.SelectedItem is LinhaEstoque linha) AbrirCompra(linha.Insumo);
        };
        var busca = new Grid { Width = 200, Height = 36, Margin = new Thickness(0, 0, 12, 4) };
        AutomationProperties.SetName(_busca, "Buscar insumo");
        _busca.ToolTip = "Buscar insumo";
        _busca.MinHeight = 36;
        _busca.FontSize = 13;
        _busca.Padding = new Thickness(34, 0, 8, 0);
        _busca.VerticalContentAlignment = VerticalAlignment.Center;
        busca.Children.Add(_busca);
        var lupa = new IconePath
        {
            Data = Geometry.Parse("M14,8 A6,6 0 1 1 2,8 A6,6 0 1 1 14,8 M13,13 L19,19"),
            Width = 16, Height = 16, Stretch = Stretch.Uniform, StrokeThickness = 1.5,
            HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(10, 0, 0, 0), IsHitTestVisible = false
        };
        lupa.SetResourceReference(IconePath.StrokeProperty, "RibbonSubtitle");
        busca.Children.Add(lupa);
        acoes.Children.Add(busca);
        acoes.Children.Add(_entrada);
        barra.Children.Add(acoes);
        _novo.Height = 36;
        _novo.Margin = new Thickness(8, 0, 0, 4);
        _novo.VerticalAlignment = VerticalAlignment.Top;
        Grid.SetColumn(_novo, 1);
        barra.Children.Add(_novo);
        cabecalho.Children.Add(barra);
        cabecalho.Children.Add(_estado);
        DockPanel.SetDock(cabecalho, Dock.Top);
        principal.Children.Add(cabecalho);

        Coluna(_tabela, "Insumo", nameof(LinhaEstoque.Nome), new DataGridLength(1, DataGridLengthUnitType.Star));
        Coluna(_tabela, "Saldo", nameof(LinhaEstoque.Saldo), new DataGridLength(0.65, DataGridLengthUnitType.Star));
        Coluna(_tabela, "Custo médio", nameof(LinhaEstoque.Custo), new DataGridLength(0.85, DataGridLengthUnitType.Star));
        principal.Children.Add(_tabela);
        abas.Items.Add(new TabItem { Header = "Insumos", Content = principal });

        Coluna(_compras, "Data", nameof(LinhaCompra.Data), new DataGridLength(0.8, DataGridLengthUnitType.Star));
        Coluna(_compras, "Insumo", nameof(LinhaCompra.Nome), new DataGridLength(1, DataGridLengthUnitType.Star));
        Coluna(_compras, "Quantidade", nameof(LinhaCompra.Quantidade), new DataGridLength(0.75, DataGridLengthUnitType.Star));
        Coluna(_compras, "Total pago", nameof(LinhaCompra.Total), new DataGridLength(0.65, DataGridLengthUnitType.Star));
        _compras.Margin = RecuoLateral;
        var historico = new TabItem { Header = "Histórico de compras", Content = _compras };
        abas.Items.Add(historico);
        abas.SelectionChanged += (origem, e) =>
        {
            if (e.Source == abas && ReferenceEquals(abas.SelectedItem, historico)) CarregarCompras();
        };
        Content = raiz;

        _busca.TextChanged += (_, _) => Filtrar();
        _tabela.SelectionChanged += (_, _) => _entrada.IsEnabled = _tabela.IsEnabled && _tabela.SelectedItem is LinhaEstoque;
        foreach (var campo in new[] { _nome, _quantidade, _total })
            campo.TextChanged += (_, _) => _entradaId = Guid.NewGuid();
        _unidade.SelectionChanged += (_, _) => _entradaId = Guid.NewGuid();
        _registrar.Click += (_, _) => RegistrarCompra();
        Selecionar(null);
    }

    internal void Atualizar()
    {
        AtualizarEstoque();
        CarregarCompras();
    }

    private void AbrirCompra(InsumoEstoque? insumo)
    {
        Selecionar(insumo);
        var janela = new Window
        {
            Title = insumo is null ? "Adicionar novo produto" : "Registrar compra",
            Owner = Window.GetWindow(this), Width = 420,
            SizeToContent = SizeToContent.Height, ResizeMode = ResizeMode.NoResize
        };
        DialogoCompacto.Aplicar(janela);
        var painel = new StackPanel { Margin = new Thickness(20) };
        janela.Content = painel;
        painel.Children.Add(Campo("Nome do insumo", _nome));
        CampoNumerico.Aplicar(_quantidade, "Ex.: 2,5", permiteDecimal: true);
        CampoNumerico.Aplicar(_total, "Ex.: 24,90", permiteDecimal: true);
        var medidaCompra = new Grid();
        medidaCompra.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(2, GridUnitType.Star) });
        medidaCompra.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        var quantidade = Campo("Quantidade comprada", _quantidade);
        quantidade.Margin = new Thickness(0, 0, 8, 0);
        medidaCompra.Children.Add(quantidade);
        var unidade = Campo("Unidade", _unidade);
        Grid.SetColumn(unidade, 1);
        medidaCompra.Children.Add(unidade);
        painel.Children.Add(medidaCompra);
        painel.Children.Add(Campo("Total pago (R$)", _total));
        var erro = new TextBlock { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 8, 0, 12) };
        AutomationProperties.SetLiveSetting(erro, AutomationLiveSetting.Polite);
        painel.Children.Add(erro);
        var acoes = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        acoes.Children.Add(new Button { Content = "Cancelar", IsCancel = true, Margin = new Thickness(0, 0, 8, 0) });
        _registrar.Content = insumo is null ? "Adicionar produto" : "Registrar compra";
        _registrar.SetResourceReference(StyleProperty, "BotaoAdicionarProdutos");
        acoes.Children.Add(_registrar);
        painel.Children.Add(acoes);
        janela.Loaded += (_, _) => (insumo is null ? _nome : _quantidade).Focus();

        _dialogoCompra = janela;
        _erroCompra = erro;
        try { janela.ShowDialog(); }
        finally
        {
            foreach (var campo in new Control[] { _nome, _quantidade, _unidade, _total })
                if (campo.Parent is Panel pai) pai.Children.Remove(campo);
            acoes.Children.Remove(_registrar);
            _dialogoCompra = null;
            _erroCompra = null;
        }
    }

    private void Selecionar(InsumoEstoque? insumo)
    {
        _insumo = insumo;
        _nome.Text = insumo?.Nome ?? "";
        _nome.IsReadOnly = insumo is not null;
        _quantidade.Clear();
        _total.Clear();
        _unidade.ItemsSource = insumo is null ? MedidaInsumo.Todas : MedidaInsumo.Para(insumo.UnidadeBase);
        _unidade.SelectedValue = insumo?.UnidadeBase switch
        {
            UnidadeInsumo.Grama => UnidadeInsumo.Quilograma,
            UnidadeInsumo.Mililitro => UnidadeInsumo.Litro,
            UnidadeInsumo.Unidade => UnidadeInsumo.Unidade,
            _ => UnidadeInsumo.Quilograma
        };
        _entradaId = Guid.NewGuid();
    }

    private void Filtrar()
    {
        var termo = _busca.Text.Trim();
        var visiveis = _dados.Where(x => Cultura.CompareInfo.IndexOf(x.Nome, termo, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0)
            .Select(x => new LinhaEstoque(x)).ToArray();
        _tabela.ItemsSource = visiveis;
        _estado.Text = visiveis.Length > 0 ? "" : _dados.Count == 0
            ? "Nenhum insumo cadastrado. Clique em Adicionar novo produto para começar."
            : "Nenhum insumo corresponde à busca.";
    }

    private void AtualizarEstoque()
    {
        try { _dados = _estoque.Listar(); _tabela.IsEnabled = _novo.IsEnabled = true; Filtrar(); }
        catch (UnauthorizedAccessException) { Bloquear(); }
        catch (Exception) { Mensagem("Não foi possível carregar o estoque. Feche a janela e tente novamente.", true); }
    }

    private void CarregarCompras()
    {
        try
        {
            _compras.ItemsSource = _estoque.ListarCompras().Select(c => new LinhaCompra(
                c.RegistradaEm.ToLocalTime().ToString("dd/MM/yyyy HH:mm", Cultura), c.Nome,
                FormatarQuantidade(c.Quantidade, c.Unidade), (c.TotalCentavos / 100m).ToString("C2", Cultura))).ToArray();
        }
        catch (UnauthorizedAccessException) { Bloquear(); }
        catch (Exception) { Mensagem("Não foi possível carregar as compras.", true); }
    }

    private void RegistrarCompra()
    {
        if (_registrando) return;
        if (string.IsNullOrWhiteSpace(_nome.Text)) { Mensagem("Informe o nome do insumo.", true); _nome.Focus(); return; }
        if (!decimal.TryParse(_quantidade.Text, NumberStyles.AllowDecimalPoint, Cultura, out var quantidade) || quantidade <= 0)
        { Mensagem("Informe uma quantidade maior que zero.", true); _quantidade.Focus(); return; }
        if (_unidade.SelectedValue is not UnidadeInsumo unidade) { Mensagem("Selecione a unidade da compra.", true); _unidade.Focus(); return; }
        if (!decimal.TryParse(_total.Text, NumberStyles.AllowDecimalPoint, Cultura, out var valor) || valor < 0 ||
            valor > long.MaxValue / 100m || decimal.Round(valor, 2) != valor)
        { Mensagem("Informe o valor total pago com até duas casas decimais.", true); _total.Focus(); return; }

        _registrando = true;
        _registrar.IsEnabled = false;
        try
        {
            var resultado = _estoque.RegistrarCompra(new(_entradaId, _insumo?.Id, _nome.Text.Trim(), quantidade, unidade, (long)(valor * 100)));
            if (!resultado.Sucesso) { Mensagem(string.Join(" ", resultado.Erros), true); return; }
            _dialogoCompra!.DialogResult = true;
            _quantidade.Clear();
            _total.Clear();
            Mensagem(_insumo is null ? "Produto adicionado ao estoque." : "Compra registrada.", false);
            if (_insumo is null) _busca.Clear();
            AtualizarEstoque();
        }
        catch (UnauthorizedAccessException) { Bloquear(); }
        catch (Exception) { Mensagem("Não foi possível confirmar a compra. Tente novamente sem alterar os dados digitados.", true); }
        finally { _registrando = false; _registrar.IsEnabled = _tabela.IsEnabled; }
    }

    private void Bloquear()
    {
        _dados = [];
        Filtrar();
        _compras.ItemsSource = null;
        _tabela.IsEnabled = _novo.IsEnabled = _entrada.IsEnabled = false;
        if (_dialogoCompra?.IsVisible == true) _dialogoCompra.DialogResult = false;
        _registrar.IsEnabled = false;
        Mensagem("Você não tem permissão para acessar o estoque.", true);
    }

    private void Mensagem(string texto, bool erro)
    {
        var mensagem = erro && _dialogoCompra?.IsVisible == true ? _erroCompra! : _mensagem;
        mensagem.Text = texto;
        mensagem.SetResourceReference(TextBlock.ForegroundProperty, erro ? "TextB23B32" : "Ink");
    }

    private static DataGrid Tabela()
    {
        var tabela = new DataGrid
        {
            IsReadOnly = true, AutoGenerateColumns = false, CanUserAddRows = false, CanUserDeleteRows = false,
            BorderThickness = new Thickness(1), GridLinesVisibility = DataGridGridLinesVisibility.None,
            SelectionMode = DataGridSelectionMode.Single, MinRowHeight = 30, HeadersVisibility = DataGridHeadersVisibility.Column
        };
        tabela.SetResourceReference(DataGrid.BorderBrushProperty, "Line");
        return tabela;
    }

    private static void Coluna(DataGrid tabela, string rotulo, string propriedade, DataGridLength largura) =>
        tabela.Columns.Add(new DataGridTextColumn { Header = rotulo, Binding = new Binding(propriedade), Width = largura });

    private static StackPanel Campo(string rotulo, Control controle)
    {
        AutomationProperties.SetName(controle, rotulo);
        var painel = new StackPanel();
        painel.Children.Add(new Label { Content = rotulo, Target = controle, Padding = new Thickness(0, 0, 0, 4) });
        painel.Children.Add(controle);
        return painel;
    }

    internal static string FormatarQuantidade(decimal quantidade, UnidadeInsumo unidade)
    {
        if (unidade == UnidadeInsumo.Grama && quantidade >= 1000) { quantidade /= 1000; unidade = UnidadeInsumo.Quilograma; }
        if (unidade == UnidadeInsumo.Mililitro && quantidade >= 1000) { quantidade /= 1000; unidade = UnidadeInsumo.Litro; }
        return $"{quantidade.ToString("0.######", Cultura)} {MedidaInsumo.Sigla(unidade)}";
    }

    internal static string FormatarCusto(InsumoEstoque item)
    {
        var unidadeExibida = item.UnidadeBase switch
        {
            UnidadeInsumo.Grama => UnidadeInsumo.Quilograma,
            UnidadeInsumo.Mililitro => UnidadeInsumo.Litro,
            _ => item.UnidadeBase
        };
        var custo = item.CustoMedioCentavos * UnidadeInsumoConversao.ParaBase(1, unidadeExibida) / 100m;
        return $"{custo.ToString("C2", Cultura)}/{MedidaInsumo.Sigla(unidadeExibida)}";
    }

    private sealed record LinhaEstoque(InsumoEstoque Insumo)
    {
        public string Nome => Insumo.Nome;
        public string Saldo => FormatarQuantidade(Insumo.Saldo, Insumo.UnidadeBase);
        public string Custo => FormatarCusto(Insumo);
    }
    private sealed record LinhaCompra(string Data, string Nome, string Quantidade, string Total);
}

internal sealed record MedidaInsumo(UnidadeInsumo Valor, string Rotulo)
{
    public static IReadOnlyList<MedidaInsumo> Todas { get; } = new[]
    {
        new MedidaInsumo(UnidadeInsumo.Grama, "g"),
        new MedidaInsumo(UnidadeInsumo.Quilograma, "kg"),
        new MedidaInsumo(UnidadeInsumo.Mililitro, "ml"),
        new MedidaInsumo(UnidadeInsumo.Litro, "L"),
        new MedidaInsumo(UnidadeInsumo.Unidade, "un")
    };

    public static IReadOnlyList<MedidaInsumo> Para(UnidadeInsumo unidadeBase) =>
        Todas.Where(x => UnidadeInsumoConversao.Base(x.Valor) == unidadeBase).ToArray();

    public static string Sigla(UnidadeInsumo unidade) => Todas.Single(x => x.Valor == unidade).Rotulo;
}
