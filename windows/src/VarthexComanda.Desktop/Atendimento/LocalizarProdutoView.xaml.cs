using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace VarthexComanda.Desktop.Atendimento;

public partial class LocalizarProdutoView : Window
{
    private readonly System.Windows.Threading.DispatcherTimer _avisoTimer = new() { Interval = TimeSpan.FromSeconds(3) };
    public LocalizarProdutoViewModel ViewModel { get; }
    public LocalizarProdutoView(AtendimentoViewModel pedido)
    {
        InitializeComponent(); ViewModel = new(pedido); DataContext = ViewModel;
        Loaded += (_, _) => BuscaProduto.Focus();
        ViewModel.ProdutoAdicionado += MostrarConfirmacao;
        _avisoTimer.Tick += (_, _) => { _avisoTimer.Stop(); ConfirmacaoAdicao.Visibility = Visibility.Collapsed; };
        Closed += (_, _) => { _avisoTimer.Stop(); ViewModel.ProdutoAdicionado -= MostrarConfirmacao; ViewModel.Dispose(); };
    }
    private void MostrarConfirmacao(string mensagem)
    {
        TextoConfirmacao.Text = mensagem;
        ConfirmacaoAdicao.Visibility = Visibility.Visible;
        _avisoTimer.Stop();
        _avisoTimer.Start();
    }
    private void Adicionar_Click(object sender, RoutedEventArgs e) => AcionarProduto(((Button)sender).Tag as ProdutoLocalizado);
    internal void AcionarProduto(ProdutoLocalizado? produto)
    {
        if (produto is { AdicaoDireta: true }) ViewModel.AdicionarCommand.Execute(produto);
        else Personalizar(produto);
    }
    private void Personalizar_Click(object sender, RoutedEventArgs e) => Personalizar(((Button)sender).Tag as ProdutoLocalizado);
    private void Personalizar(ProdutoLocalizado? produto)
    {
        if (produto is null) { ViewModel.Mensagem = "Selecione um produto."; return; }
        ViewModel.Selecionado = produto;
        new PersonalizarItemView(ViewModel, produto) { Owner = this }.ShowDialog();
    }
    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
        base.OnPreviewKeyDown(e);
        if(e.Key==Key.F && Keyboard.Modifiers==ModifierKeys.Control){BuscaProduto.Focus();BuscaProduto.SelectAll();e.Handled=true;}
        else if(e.Key==Key.F11 && Keyboard.Modifiers==ModifierKeys.None){if(!e.IsRepeat)AcionarProduto(ViewModel.Selecionado);e.Handled=true;}
        else if(e.Key==Key.Enter && e.OriginalSource is not Button && Keyboard.Modifiers==ModifierKeys.None){if(!e.IsRepeat)Personalizar(ViewModel.Selecionado);e.Handled=true;}
    }
}
