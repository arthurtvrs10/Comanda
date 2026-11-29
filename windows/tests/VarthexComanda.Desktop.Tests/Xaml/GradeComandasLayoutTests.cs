using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using VarthexComanda.Desktop.Atendimento;

namespace VarthexComanda.Desktop.Tests.Xaml;

public class GradeComandasLayoutTests
{
    [Fact]
    public void CartoesMantemFundoNeutroEIdentificamSituacaoSomenteNaFaixa()
    {
        ThreadingHelper.EmSta(()=>
        {
            CarregamentoDeXamlTests.GarantirApp();
            try
            {
                foreach(var escuro in new[]{false,true})
                {
                    TemaInterface.Aplicar(escuro);
                    var (vm,_)=CarregamentoDeXamlTests.CriarAtendimento();vm.FecharEdicaoCommand.Execute(null);vm.Slots.Clear();
                    var estados=new[]{
                        (false,false,VarthexComanda.Domain.PrioridadeComanda.Normal,"Livre","Soft"),
                        (true,false,VarthexComanda.Domain.PrioridadeComanda.Normal,"Normal","PrioridadeNormal"),
                        (true,false,VarthexComanda.Domain.PrioridadeComanda.Alta,"Mediana","PrioridadeMediana"),
                        (true,false,VarthexComanda.Domain.PrioridadeComanda.Urgente,"Alta","PrioridadeAlta"),
                        (true,true,VarthexComanda.Domain.PrioridadeComanda.Urgente,"Em fechamento","PrioridadeMediana")};
                    foreach(var (aberta,fechando,prioridade,_,_) in estados)
                        vm.Slots.Add(new ComandaSlotItem { Numero=vm.Slots.Count+1,Aberta=aberta,Bloqueada=fechando,Prioridade=prioridade,TotalFormatado="R$ 10,00",TempoFormatado=aberta?"00:05:00":"" });
                    var view=new AtendimentoView(vm);
                    view.Measure(new Size(800,350));view.Arrange(new Rect(0,0,800,350));Atualizar(view);
                    var cartoes=AlinhamentoInterfaceTests.Filhos(view).OfType<Button>().Where(b=>b.CommandParameter is ComandaSlotItem).ToArray();
                    Assert.Equal(estados.Length,cartoes.Length);
                    for(var i=0;i<cartoes.Length;i++)
                    {
                        Color Cor(string chave)=>((SolidColorBrush)System.Windows.Application.Current.Resources[chave]).Color;
                        var faixa=AlinhamentoInterfaceTests.Filhos(cartoes[i]).OfType<Border>().Single(b=>b.Name=="FaixaSituacaoComanda");
                        Assert.Equal(Cor("Surface"),((SolidColorBrush)cartoes[i].Background).Color);
                        Assert.Equal(Cor(estados[i].Item5),((SolidColorBrush)faixa.Background).Color);
                        Assert.Equal(estados[i].Item4,Assert.IsType<TextBlock>(faixa.Child).Text);
                    }
                    SalvarPrevia(view,$"faixas-situacoes-{(escuro?"escuro":"claro")}");
                    vm.Slots[1].Bloqueada=true;Atualizar(view);
                    var atualizada=AlinhamentoInterfaceTests.Filhos(cartoes[1]).OfType<Border>().Single(b=>b.Name=="FaixaSituacaoComanda");
                    Assert.Equal("Em fechamento",Assert.IsType<TextBlock>(atualizada.Child).Text);
                }
            }
            finally { TemaInterface.Aplicar(false); }
        });
    }

    [Fact]
    public void GradeDistribuiCartoesAteALateralERolaAteAUltimaComanda()
    {
        ThreadingHelper.EmSta(()=>
        {
            CarregamentoDeXamlTests.GarantirApp();
            var (vm,_)=CarregamentoDeXamlTests.CriarAtendimento();vm.FecharEdicaoCommand.Execute(null);
            var view=new AtendimentoView(vm);
            var rolagem=(ScrollViewer)view.FindName("RolagemComandas");
            foreach(var escuro in new[]{false,true})
            foreach(var largura in new[]{462d,800d,1180d,1920d})
            {
                TemaInterface.Aplicar(escuro,false);
                view.Measure(new Size(largura,350));view.Arrange(new Rect(0,0,largura,350));view.UpdateLayout();
                rolagem.ScrollToTop();Atualizar(view);
                var cartoes=AlinhamentoInterfaceTests.Filhos(view).OfType<Button>().Where(b=>b.CommandParameter is ComandaSlotItem).ToArray();
                Assert.Equal(vm.Slots.Count,cartoes.Length);
                var topo=cartoes[0].TranslatePoint(new Point(),rolagem).Y;
                var primeiraLinha=cartoes.Where(b=>Math.Abs(b.TranslatePoint(new Point(),rolagem).Y-topo)<1).ToArray();
                Assert.True(primeiraLinha.Length>=3);
                // O último cartão da linha deve terminar junto à barra, com só seu espaço de 4 DIP.
                var ultimo=primeiraLinha[^1];
                var direita=ultimo.TranslatePoint(new Point(ultimo.ActualWidth,0),rolagem).X;
                Assert.InRange(rolagem.ViewportWidth-direita,3,5);
                Assert.Equal(ScrollBarVisibility.Visible,rolagem.VerticalScrollBarVisibility);
                Assert.Equal(0,rolagem.ScrollableWidth);
                Assert.True(rolagem.ScrollableHeight>0);
                Assert.Equal(Visibility.Collapsed,((TextBlock)view.FindName("MensagemGrade")).Visibility);
                SalvarPrevia(view,$"grade-comandas-{(escuro?"escuro":"claro")}-{largura}");
                rolagem.ScrollToBottom();Atualizar(view);
                Assert.Equal(rolagem.ScrollableHeight,rolagem.VerticalOffset);
                var fim=cartoes[^1].TranslatePoint(new Point(0,cartoes[^1].ActualHeight),rolagem).Y;
                Assert.InRange(fim,0,rolagem.ViewportHeight);
                Assert.Same(vm.AbrirOuSelecionarSlotCommand,cartoes[^1].Command);
                Assert.Equal(vm.Slots[^1],cartoes[^1].CommandParameter);
            }
            vm.Mensagem="Confira o número da comanda.";Atualizar(view);
            Assert.Equal(Visibility.Visible,((TextBlock)view.FindName("MensagemGrade")).Visibility);
            Assert.Equal(vm.Mensagem,((TextBlock)view.FindName("MensagemGrade")).Text);
            TemaInterface.Aplicar(false,false);
        });
    }

    [Fact]
    public void JanelaPequenaMantemARolagemNaGradeSemRolarATelaInteira()
    {
        var pasta=Path.Combine(Path.GetTempPath(),"grade-rolagem-"+Guid.NewGuid());
        try
        {
            ThreadingHelper.EmSta(()=>
            {
                CarregamentoDeXamlTests.GarantirApp();
                var janela=CarregamentoDeXamlTests.CriarMainWindow(new VarthexComanda.Infrastructure.Storage.AppPaths(pasta));
                var flags=BindingFlags.Instance|BindingFlags.NonPublic;
                var tipo=typeof(MainWindow);
                var view=(AtendimentoView)tipo.GetField("_atendimentoView",flags)!.GetValue(janela)!;
                view.ViewModel.FecharEdicaoCommand.Execute(null);
                tipo.GetField("_bloqueado",flags)!.SetValue(janela,false);
                ((FrameworkElement)janela.FindName("CamadaBloqueio")).Visibility=Visibility.Collapsed;
                ((FrameworkElement)janela.FindName("AreaSistema")).IsEnabled=true;
                tipo.GetMethod("AtualizarPerfil",flags)!.Invoke(janela,null);
                MainWindow.IrParaAtendimentoCommand.Execute(null,janela);
                var area=(AreaTrabalhoInterna)janela.FindName("ConteudoPrincipal");
                var interna=Assert.IsType<JanelaInterna>(area.JanelaAtiva);
                var raiz=(FrameworkElement)janela.Content;
                raiz.Measure(new Size(1280,780));raiz.Arrange(new Rect(0,0,1280,780));raiz.UpdateLayout();
                if(interna.Maximizada)interna.AlternarMaximizar();
                AreaTrabalhoInternaTests.Redimensionar(interna,"inferior direita",-10000,-10000);Atualizar(raiz);
                var externa=AlinhamentoInterfaceTests.Filhos(interna).OfType<ScrollViewer>().Single(s=>s.Name=="ViewportJanelaInterna");
                var grade=(ScrollViewer)view.FindName("RolagemComandas");
                Assert.Equal(0,externa.ScrollableWidth);Assert.Equal(0,externa.ScrollableHeight);
                Assert.True(grade.ScrollableHeight>0);Assert.True(grade.ActualHeight>0);
                Assert.True(grade.TranslatePoint(new Point(grade.ActualWidth,grade.ActualHeight),interna).Y<=AreaTrabalhoInternaTests.Posicao(interna).Y+AreaTrabalhoInternaTests.Moldura(interna).ActualHeight);
                SalvarPrevia(raiz,"grade-comandas-janela-pequena");
                // Ao editar, o formulário volta a ter rolagem externa para preservar seus campos.
                view.ViewModel.AbrirOuSelecionarSlotCommand.Execute(view.ViewModel.Slots.First());Atualizar(raiz);
                Assert.True(externa.ScrollableHeight>0);
                area.Limpar();
            });
        }
        finally { if(Directory.Exists(pasta))Directory.Delete(pasta,true); }
    }

    private static void Atualizar(FrameworkElement elemento)
    {
        elemento.UpdateLayout();
    }
    private static void SalvarPrevia(FrameworkElement elemento,string nome)
    {
        var pasta=Environment.GetEnvironmentVariable("VARTHEX_PREVIAS_TESTE");if(string.IsNullOrWhiteSpace(pasta))return;
        Directory.CreateDirectory(pasta);var bitmap=new RenderTargetBitmap((int)elemento.ActualWidth,(int)elemento.ActualHeight,96,96,PixelFormats.Pbgra32);bitmap.Render(elemento);
        var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(bitmap));using var arquivo=File.Create(Path.Combine(pasta,nome+".png"));encoder.Save(arquivo);
    }
}
