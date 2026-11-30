using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using VarthexComanda.Application.Tests.Catalogo;
using VarthexComanda.Desktop.Catalogo;
using VarthexComanda.Desktop.Tests.Xaml;
using VarthexComanda.Domain;
using VarthexComanda.Infrastructure.Persistence.Estoque;
using VarthexComanda.Infrastructure.Tests.Homologacao;

namespace VarthexComanda.Desktop.Tests.Catalogo;

public class CalculadoraFichaTecnicaTests
{
    [Fact]
    public void UsaCompraDoEstoqueSemPedirPrecoOuQuantidadeCompradaNovamente()
    {
        ThreadingHelper.EmSta(() =>
        {
            CarregamentoDeXamlTests.GarantirApp();
            using var banco = new BancoDeHomologacao();
            var estoque = new EfEstoqueInsumos(banco.Fabrica, new FakeClock(), () => true);
            Assert.True(estoque.RegistrarCompra(new(Guid.NewGuid(), null, "Frango", 2, UnidadeInsumo.Quilograma, 4000)).Sucesso);
            var janela = new JanelaFichaTecnica("Frango grelhado", "29,90", estoque);
            var raiz = (FrameworkElement)janela.Content;
            raiz.Measure(new Size(780, 580));
            raiz.Arrange(new Rect(0, 0, 780, 580));
            raiz.UpdateLayout();
            var elementos = AlinhamentoInterfaceTests.Filhos(raiz).ToArray();
            Assert.DoesNotContain(elementos.OfType<TextBox>(), t => AutomationProperties.GetName(t) is "Qtd. comprada" or "Total pago (R$)");
            var seletor = elementos.OfType<ComboBox>().Single(c => AutomationProperties.GetName(c) == "Insumo do estoque");
            seletor.SelectedIndex = 0;
            elementos.OfType<TextBox>().Single(t => AutomationProperties.GetName(t) == "Qtd. usada").Text = "300";
            Assert.True(elementos.OfType<Button>().Single(b => Equals(b.Content, "Usar custo")).IsEnabled);
            Assert.Contains(elementos.OfType<TextBlock>(), t => t.Text.StartsWith("Custo por porção: R$") && t.Text.EndsWith("6,00"));
            janela.Close();
        });
    }

    [Fact]
    public void PreencheCompraEUsoNaMesmaTelaEAtualizaCustoAoDigitar()
    {
        ThreadingHelper.EmSta(() =>
        {
            CarregamentoDeXamlTests.GarantirApp();
            var janela = new JanelaFichaTecnica("Frango grelhado", "29,90");
            var raiz = (FrameworkElement)janela.Content;
            raiz.Measure(new Size(780, 580));
            raiz.Arrange(new Rect(0, 0, 780, 580));
            raiz.UpdateLayout();
            var elementos = AlinhamentoInterfaceTests.Filhos(raiz).ToArray();
            TextBox Campo(string nome) => elementos.OfType<TextBox>().Single(t => AutomationProperties.GetName(t) == nome);
            var usar = elementos.OfType<Button>().Single(b => Equals(b.Content, "Usar custo"));
            Assert.False(usar.IsEnabled);
            Campo("Ingrediente").Text = "Frango";
            Campo("Qtd. comprada").Text = "1";
            Campo("Total pago (R$)").Text = "20,00";
            Campo("Qtd. usada").Text = "300";
            Assert.True(usar.IsEnabled);
            Assert.Contains(elementos.OfType<TextBlock>(), t => t.Text.StartsWith("Custo por porção: R$") && t.Text.EndsWith("6,00"));
            janela.Close();
        });
    }

    [Fact]
    public void CalculaComQuantidadeDaEmbalagemEValorTotalPago()
    {
        Assert.Equal(6m, CalculadoraFichaTecnica.CustoDaCompra(300, "g", 1, "kg", 20, 100));
        Assert.Equal(5m, CalculadoraFichaTecnica.CustoDaCompra(250, "ml", 500, "ml", 10, 100));
        Assert.Equal(7.50m, CalculadoraFichaTecnica.CustoDaCompra(300, "g", 1000, "g", 20, 80));
        Assert.Equal(3m, CalculadoraFichaTecnica.CustoDaCompra(2, "un", 12, "un", 18, 100));
    }

    [Fact]
    public void ConverteUnidadesEConsideraRendimento()
    {
        Assert.Equal(7.50m, CalculadoraFichaTecnica.CustoIngrediente(300, "g", 20, 80));
        Assert.Equal(1.54m, CalculadoraFichaTecnica.CustoIngrediente(250, "ml", 6.16m, 100));
        Assert.Equal(4m, CalculadoraFichaTecnica.CustoIngrediente(2, "un", 2, 100));
    }

    [Fact]
    public void CalculaMargemSobreVendaEArredondaParaCima()
    {
        Assert.Equal(29.32m, CalculadoraFichaTecnica.PrecoSugerido(17, 0, 12, 30));
        Assert.Equal(47.50m, CalculadoraFichaTecnica.PrecoSugerido(19, 18, 12, 30));
        Assert.Null(CalculadoraFichaTecnica.PrecoSugerido(17, 20, 30, 50));
    }
}
