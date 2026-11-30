using System.Globalization;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;

using VarthexComanda.Application.Configuracao;

namespace VarthexComanda.Desktop.Configuracao;

public sealed class JanelaNumeracaoPedidos : Window
{
    private const int QuantidadePadrao = 20;
    private const int MaiorNumero = 999_999_999;
    private readonly NumeracaoComandasService _service;
    private readonly ConfiguracaoNumeracaoComandas _configuracao;
    private readonly Func<int> _maiorComanda;
    private readonly string _inicioOriginal, _quantidadeOriginal;
    private readonly TextBox _inicio, _quantidade;
    private readonly CheckBox _senha;
    private readonly TextBlock _mensagem, _previa;
    private bool _salvou;

    public bool TemAlteracoes => !_salvou && (_inicio.Text != _inicioOriginal ||
        _quantidade.Text != _quantidadeOriginal || _senha.IsChecked != _configuracao.UsarComoSenhaAtendimento);

    public JanelaNumeracaoPedidos(NumeracaoComandasService service, Func<int>? maiorComanda = null)
    {
        _service = service;
        _configuracao = service.Carregar();
        _maiorComanda = maiorComanda ?? (() => 0);
        _inicioOriginal = _configuracao.PrimeiroNumero.ToString(CultureInfo.InvariantCulture);
        _quantidadeOriginal = service.Quantidade?.ToString(CultureInfo.InvariantCulture) ?? "";
        Title = "Numeração das comandas";
        Width = 520;
        Height = 350;
        MinWidth = 420;
        MinHeight = 300;
        DialogoCompacto.Aplicar(this);

        var raiz = new DockPanel { Margin = new Thickness(20, 16, 20, 12) };
        raiz.SetResourceReference(Panel.BackgroundProperty, "Canvas");
        Content = raiz;
        var rodape = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 12, 0, 0) };
        var voltar = new Button { Content = "Voltar", IsCancel = true, MinWidth = 94, Margin = new Thickness(0, 0, 10, 0), TabIndex = 4 };
        var salvar = new Button { Content = "Salvar", IsDefault = true, MinWidth = 100, TabIndex = 3 };
        salvar.Click += (_, _) => Salvar();
        rodape.Children.Add(voltar);
        rodape.Children.Add(salvar);
        DockPanel.SetDock(rodape, Dock.Bottom);
        raiz.Children.Add(rodape);

        var conteudo = new StackPanel();
        raiz.Children.Add(new ScrollViewer { Content = conteudo, VerticalScrollBarVisibility = ScrollBarVisibility.Auto });
        var campos = new Grid { Margin = new Thickness(0, 0, 0, 12) };
        campos.ColumnDefinitions.Add(new ColumnDefinition());
        campos.ColumnDefinitions.Add(new ColumnDefinition());
        conteudo.Children.Add(campos);
        _inicio = AdicionarCampo(campos, 0, "Número inicial", _inicioOriginal, 9, 0);
        _quantidade = AdicionarCampo(campos, 1, "Quantidade de comandas", _quantidadeOriginal, 3, 1);
        AutomationProperties.SetHelpText(_quantidade, "Deixe em branco para exibir 20 comandas na grade.");
        var ajuda = new TextBlock { Text = "Quantidade em branco mostra 20 na grade.", TextWrapping = TextWrapping.Wrap };
        ajuda.SetResourceReference(TextBlock.ForegroundProperty, "Text59665E");
        conteudo.Children.Add(ajuda);

        _previa = new TextBlock { FontSize = 18, FontWeight = FontWeights.SemiBold, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 12, 0, 14) };
        conteudo.Children.Add(_previa);
        _senha = new CheckBox
        {
            Content = new TextBlock { Text = "Imprimir o número da comanda como senha no comprovante", TextWrapping = TextWrapping.Wrap },
            IsChecked = _configuracao.UsarComoSenhaAtendimento,
            TabIndex = 2
        };
        conteudo.Children.Add(_senha);
        _mensagem = new TextBlock { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 8, 0, 0) };
        _mensagem.SetResourceReference(TextBlock.ForegroundProperty, "TextA12822");
        AutomationProperties.SetLiveSetting(_mensagem, AutomationLiveSetting.Polite);
        conteudo.Children.Add(_mensagem);

        _inicio.TextChanged += (_, _) => AtualizarPrevia();
        _quantidade.TextChanged += (_, _) => AtualizarPrevia();
        AtualizarPrevia();
        Loaded += (_, _) => { _inicio.Focus(); _inicio.SelectAll(); };
        Closing += (_, e) =>
        {
            if (TemAlteracoes && !new Atendimento.JanelaConfirmador().Confirmar("Descartar alterações?", "Há alterações de numeração não salvas. Deseja descartá-las e fechar?"))
                e.Cancel = true;
        };
    }

    private static TextBox AdicionarCampo(Grid campos, int coluna, string rotulo, string valor, int maxLength, int tabIndex)
    {
        var painel = new StackPanel { Margin = new Thickness(coluna == 0 ? 0 : 8, 0, coluna == 0 ? 8 : 0, 0) };
        Grid.SetColumn(painel, coluna);
        campos.Children.Add(painel);
        var campo = new TextBox { Text = valor, MaxLength = maxLength, TabIndex = tabIndex, MinHeight = 34 };
        CampoNumerico.Aplicar(campo, coluna == 0 ? "Ex.: 100" : "Ex.: 30");
        AutomationProperties.SetName(campo, rotulo);
        painel.Children.Add(new Label { Content = rotulo, Target = campo, Padding = new Thickness(0, 0, 0, 4) });
        painel.Children.Add(campo);
        return campo;
    }

    private bool LerInicio(out int inicio) =>
        int.TryParse(_inicio.Text, NumberStyles.None, CultureInfo.InvariantCulture, out inicio) && inicio is >= 1 and <= MaiorNumero;

    private bool LerQuantidade(out int? quantidade)
    {
        quantidade = null;
        if (string.IsNullOrWhiteSpace(_quantidade.Text)) return true;
        if (!int.TryParse(_quantidade.Text, NumberStyles.None, CultureInfo.InvariantCulture, out var valor) ||
            valor is < 1 or > NumeracaoComandasService.LimiteQuantidade) return false;
        quantidade = valor;
        return true;
    }

    private void AtualizarPrevia()
    {
        _mensagem.Text = "";
        if (!LerInicio(out var inicio) || !LerQuantidade(out var quantidade))
        {
            _previa.Text = "Confira o número inicial e a quantidade.";
            return;
        }

        var total = quantidade ?? QuantidadePadrao;
        var ultimo = (long)inicio + total - 1;
        _previa.Text = ultimo > MaiorNumero
            ? "Reduza o número inicial ou a quantidade."
            : total == 1 ? $"1 comanda · {inicio}" : $"{total} comandas · {inicio} a {ultimo}";
    }

    private void Salvar()
    {
        if (!LerInicio(out var inicio))
        {
            _mensagem.Text = "Informe um número inicial de 1 a 999.999.999.";
            _inicio.Focus();
            return;
        }
        if (!LerQuantidade(out var quantidade))
        {
            _mensagem.Text = "Informe de 1 a 500 comandas ou deixe a quantidade em branco.";
            _quantidade.Focus();
            return;
        }

        try
        {
            NumeracaoComandasService.ValidarFaixa(inicio, quantidade ?? QuantidadePadrao);
            if (quantidade is int limite && _maiorComanda() > (long)inicio + limite - 1)
                throw new ArgumentException("Há comandas abertas acima desse limite. Encerre ou transfira antes de reduzir.");

            // Uma instalação que já usa a faixa legada continua assim até o início ser editado.
            var ativa = _configuracao.Ativa || inicio != _configuracao.PrimeiroNumero;
            var nova = new ConfiguracaoNumeracaoComandas
            {
                Ativa = ativa,
                Inicio = ativa ? inicio : _configuracao.Inicio,
                UsarComoSenhaAtendimento = _senha.IsChecked == true
            };
            _service.Salvar(nova, DateTime.UtcNow, quantidade);
            _salvou = true;
            if (IsVisible) DialogResult = true;
        }
        catch (Exception ex)
        {
            _mensagem.Text = ex is ArgumentException or InvalidOperationException
                ? ex.Message
                : "Não foi possível salvar a numeração. Tente novamente.";
        }
    }
}
