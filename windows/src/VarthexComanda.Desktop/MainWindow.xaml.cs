using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using VarthexComanda.Desktop.Atendimento;
using VarthexComanda.Desktop.Backup;
using VarthexComanda.Desktop.Catalogo;
using VarthexComanda.Desktop.Configuracao;

namespace VarthexComanda.Desktop;

public partial class MainWindow : Window
{
    public static readonly RoutedCommand IrParaAtendimentoCommand = new();
    public static readonly RoutedCommand IrParaProdutosCommand = new();
    public static readonly RoutedCommand IrParaHistoricoCommand = new();
    public static readonly RoutedCommand IrParaBackupCommand = new();
    public static readonly RoutedCommand IrParaConfiguracoesCommand = new();

    private readonly AcessoGestor _acesso;
    private readonly ServicoColaboradores _colaboradores;
    private bool _restauracao;
    private bool _bloqueado = true;
    private bool _cozinhaAtiva;
    private string _areaPendente = "garcom";
    private readonly CozinhaView _cozinhaView;
    private readonly AcessoAtendimento _acessoAtendimento;
    private readonly BloqueioAtendimentoView _bloqueioView;
    private readonly AtendimentoView _atendimentoView;
    private readonly BalcaoView _balcaoView;
    private readonly ProdutosView _produtosView;
    private ProdutosView? _complementosView;
    private EstoqueInsumosView? _estoqueView;
    private readonly HistoricoView _historicoView;
    private readonly HistoricoPedidosView? _historicoPedidosView;
    private readonly BackupView _backupView;
    private readonly ConfiguracaoView _configuracaoView;
    private readonly Registros.RegistrosView _registrosView;


    public MainWindow(AtendimentoView atendimentoView, ProdutosView produtosView, HistoricoView historicoView, BackupView backupView, ConfiguracaoView configuracaoView, VarthexComanda.Infrastructure.Storage.AppPaths? paths = null, VarthexComanda.Application.Configuracao.IConfiguracaoRepository? configuracoes = null, HistoricoPedidosView? historicoPedidosView = null, VarthexComanda.Servidor.ServidorLocal? servidorLocal = null, VarthexComanda.Application.Atendimento.ConsultarFilaCozinha? filaCozinha = null, VarthexComanda.Application.Atendimento.AtualizarPreparo? atualizarPreparo = null, VarthexComanda.Application.Abstractions.RegistroEventos? registroEventos = null, VarthexComanda.Desktop.Configuracao.PrimeiraConfiguracao.PrimeiraConfiguracaoService? primeiraConfiguracao = null)
    {
        _primeiraConfiguracao=primeiraConfiguracao;
        InitializeComponent();
        Title = $"Comanda · Versão {VersaoDoAplicativo.Atual}";
        _acesso = new AcessoGestor(System.IO.Path.Combine((paths ?? new VarthexComanda.Infrastructure.Storage.AppPaths()).Root, "gestor.credencial"));
        _colaboradores = new ServicoColaboradores(System.IO.Path.Combine((paths ?? new VarthexComanda.Infrastructure.Storage.AppPaths()).Root, "colaboradores.json"));
        _acessoAtendimento = new AcessoAtendimento(System.IO.Path.Combine((paths ?? new VarthexComanda.Infrastructure.Storage.AppPaths()).Root, "atendimento.credencial"));
        _acessoAtendimento.GarantirPinInicial();
        _bloqueioView = new BloqueioAtendimentoView(_acessoAtendimento,_acesso,_colaboradores);
        CamadaBloqueio.Content = _bloqueioView;
        _cozinhaView = new CozinhaView(filaCozinha is null ? atendimentoView.ViewModel.ConsultarCozinha : filaCozinha.Quadro,
            atualizarPreparo is null ? null : atualizarPreparo.Executar, configuracoes);
        RegistrarAtalho(IrParaAtendimentoCommand, BotaoAtendimento, IrParaAtendimento);
        RegistrarAtalho(IrParaProdutosCommand, BotaoProdutos, IrParaProdutos);
        RegistrarAtalho(IrParaHistoricoCommand, BotaoHistorico, IrParaHistorico);
        RegistrarAtalho(IrParaBackupCommand, BotaoBackup, IrParaBackup);
        RegistrarAtalho(IrParaConfiguracoesCommand, BotaoConfiguracoes, IrParaConfiguracoes);
        _atendimentoView = atendimentoView;
        _cozinhaView.CancelarPedido=id=>{if(!_bloqueado&&PermiteColaborador("cozinha"))_atendimentoView.ViewModel.CancelarPedidoKds(id);};
        _cozinhaView.ImprimirPedidoKds=id=>
        {
            if(_bloqueado||!PermiteColaborador("cozinha"))return;
            var pedido=_atendimentoView.ViewModel.ConsultarPedidoKds(id);if(pedido is null)return;
            var preferencias=LerPreferencias();
            var nome=configuracaoView.ViewModel.NomeEstabelecimento;
            var texto=Configuracao.ComprovanteConta.MontarTexto(preferencias,nome,pedido.Comanda.Numero,pedido.Itens,pedido.Comanda.CodigoPedido);
            var impressao=_repositorioSistema is null?null:new VarthexComanda.Application.Configuracao.ConfiguracoesImpressaoService(_repositorioSistema);
            var layout=impressao?.LayoutTicket.Carregar();
            Configuracao.ComprovanteConta.Visualizar(this,texto,impressao?.ObterCaixaConfigurado(),criarDocumento:mm=>Configuracao.CupomTermico.Conta(preferencias,nome,pedido.Comanda,pedido.Itens,mm,layout:layout));
        };
        _balcaoView = new BalcaoView(new BalcaoViewModel(atendimentoView.ViewModel));
        _balcaoView.ViewModel.AbrirPedidoSolicitado += (pedido,novo) =>
        {
            if(_bloqueado||_cozinhaAtiva||_restauracao)return;
            _atendimentoView.AbrirPedidoBalcao(pedido,novo,this);
        };
        _produtosView = produtosView;
        _historicoView = historicoView;
        _historicoPedidosView = historicoPedidosView;
        if (_historicoPedidosView is not null) _historicoPedidosView.AbrirComandaSolicitado = comanda =>
        {
            if (_bloqueado || _cozinhaAtiva || _restauracao) return;
            _atendimentoView.ViewModel.SelecionarComandaCommand.Execute(comanda);
            MostrarConteudo(_atendimentoView);
        };
        _backupView = backupView;
        _configuracaoView = configuracaoView;
        _registrosView = new Registros.RegistrosView(new(registroEventos ?? servidorLocal?.Eventos ?? new(),
            new VarthexComanda.Infrastructure.Logging.ConsultarLogs((paths ?? new VarthexComanda.Infrastructure.Storage.AppPaths()).LogsDirectory)));
        _registrosView.IsEnabled = false;
        _bloqueioView.Desbloqueado += () =>
        {
            _areaPendente=_colaboradores.SessaoAtual?.Perfil ?? "garcom";
            if (_colaboradores.SessaoIndividualIniciada) { _acesso.EntrarColaborador(_colaboradores); _acessoAtendimento.EntrarSemSenha(); }
            else if (PodeDispensarSenha) { _acesso.EntrarSemSenha(); _acessoAtendimento.EntrarSemSenha(); }
            if(_acesso.Autenticado)
            {
                _bloqueado=false;_cozinhaAtiva=false;CamadaBloqueio.Visibility=Visibility.Collapsed;AreaSistema.IsEnabled=true;AtualizarPerfil();
                if(_restauracao)IrParaBackup();else MostrarConteudo(_atendimentoView);
            }
            else DesbloquearAtendimento();
        };
        ConteudoPrincipal.JanelaAtivaAlterada += AtualizarAbaAtiva;
        _pathsSistema=paths ?? new VarthexComanda.Infrastructure.Storage.AppPaths();
        _repositorioSistema=configuracoes;
        _atendimentoView.ImpressaoSolicitada=ImprimirConta;
        _atendimentoView.ImprimirPedido=ImprimirPedido;
        _atendimentoView.ViewModel.Autorizar = AutorizarOperacao;
        if (_produtosView.DataContext is ProdutosViewModel produtosVm) produtosVm.Autorizar = () => !_bloqueado && PermiteColaborador("produtos");
        foreach (var tela in new FrameworkElement[] { _produtosView, _historicoView, _backupView, _configuracaoView, _registrosView, _cozinhaView })
            if (PermissaoDaTela(tela) is { } id) ProtegerTela(tela, id);
        if (_historicoPedidosView is not null) ProtegerTela(_historicoPedidosView, "historico-pedidos");
        _atendimentoView.ViewModel.ObterOperador=()=>_colaboradores.SessaoAtual?.Nome ?? Environment.UserName;
        _atendimentoView.ViewModel.ObterResponsaveis=()=>_colaboradores.Listar().Where(c=>c.Ativo).Select(c=>c.Nome).Append(_colaboradores.SessaoAtual?.Nome ?? Environment.UserName).Distinct().Order().ToArray();
        _atendimentoView.OrigensCliente=()=>LerPreferencias().OrigensCliente;
        _cozinhaView.ViewModel.Autorizar = () => !_bloqueado && PermiteColaborador("cozinha");
        _cozinhaView.ConsultarLocais=()=>LerPreferencias().Cozinhas;
        AplicarFundoSistema();
        InicializarRibbon((paths ?? new VarthexComanda.Infrastructure.Storage.AppPaths()).Root);
        _configuracaoView.AcaoSolicitada += AcaoConfiguracao;
        _configuracaoView.ConsultarBackup = () => {
            _backupView.ViewModel.AtualizarLista();
            var ultimo = _backupView.ViewModel.Backups.OrderByDescending(b => b.CriadoEm).FirstOrDefault();
            return ultimo is null ? "Nenhum backup registrado." : $"{ultimo.CriadoEm.ToLocalTime():dd/MM/yyyy HH:mm} · {ultimo.Status}";
        };
        _configuracaoView.ConsultarLicenca = () => {
            try { var atual = new Licenciamento.ServicoLicenca().Verificar(); return atual.Vencimento is null ? "Licença vitalícia ativa · Sem vencimento." : $"Licença ativa até {atual.Vencimento.Value.ToOffset(TimeSpan.FromHours(-3)):dd/MM/yyyy HH:mm}."; }
            catch { return "Não foi possível confirmar a licença. Abra a ativação para verificar."; }
        };
        Closing += (_, e) => { if (_backupView.ViewModel.EmAndamento || (!_bloqueado && !PodeSairDasConfiguracoes())) e.Cancel=true; };
        Closed += (_,_) => _painelSenhas?.Dispose();
        _atendimentoView.ViewModel.AtendimentoConcluido += AoConcluirAtendimento;
        Loaded += (_,_)=>Dispatcher.BeginInvoke(new Action(()=>
        {
            // A configuração pendente é oferecida pela faixa, sem abrir um modal ao iniciar.
            AtualizarFaixaConfiguracao();
            SugerirConexaoDriveAposLogin();
        }));
        Loaded += (_,_)=>InicializarDicaMascote();
        Closed += (_,_)=>OcultarDicaMascote();
        InicializarServidor(servidorLocal);
        MostrarAreaPrincipal();
        if(!PodeDispensarSenha)BloquearAtendimento(false);
    }

    /// <summary>
    /// Modo de restauração (banco corrompido): só a aba Backup fica disponível, com a faixa de
    /// aviso no topo. As demais abas ficam desabilitadas para que nada leia ou escreva no banco.
    /// </summary>
    public void EntrarModoRestauracao()
    {
        _restauracao = true;
        BotaoAtendimento.IsEnabled = false;
        BotaoProdutos.IsEnabled = false;
        BotaoHistorico.IsEnabled = false;
        BotaoConfiguracoes.IsEnabled = false;
        FaixaRestauracao.Visibility = Visibility.Visible;

        _backupView.ViewModel.ModoRestauracao = true;
        ConteudoPrincipal.Limpar();
        MostrarAreaPrincipal();
    }

    // Atalhos Ctrl+1..5 seguem o estado do botao correspondente: no modo de restauracao as abas
    // desabilitadas nao respondem ao teclado (CanExecute = false).
    private void RegistrarAtalho(RoutedCommand comando, Button botao, Action acao)
    {
        CommandBindings.Add(new CommandBinding(
            comando,
            (_, _) => { if (!_bloqueado && botao.IsEnabled) acao(); },
            (_, e) => { e.CanExecute = !_bloqueado && botao.IsEnabled; e.Handled = true; }));
    }

    private void MostrarCozinha_Click(object sender, RoutedEventArgs e)
    {
        if (_bloqueado || !_cozinhaAtiva || _restauracao) return;
        _cozinhaView.Atualizar();
        MostrarConteudo(_cozinhaView);
    }

    private void AtualizarAbaAtiva()
    {
        foreach (var (botao, conteudo) in new (Button, object)[]
        {
            (BotaoAtendimento, _atendimentoView), (BotaoProdutos, _produtosView),
            (BotaoHistorico, _historicoView), (BotaoBackup, _backupView),
            (BotaoConfiguracoes, _configuracaoView), (BotaoCozinha, _cozinhaView)
        })
        {
            var ativa = !_bloqueado && ReferenceEquals(ConteudoPrincipal.JanelaAtiva?.Conteudo, conteudo);
            botao.Tag = ativa ? "ativa" : null;
            System.Windows.Automation.AutomationProperties.SetItemStatus(botao, ativa ? "Tela atual" : "");
        }
    }

    private void MostrarAtendimento_Click(object sender, RoutedEventArgs e) => IrParaAtendimento();

    private void MostrarProdutos_Click(object sender, RoutedEventArgs e) => IrParaProdutos();

    private void MostrarHistorico_Click(object sender, RoutedEventArgs e) => IrParaHistorico();

    private void MostrarBackup_Click(object sender, RoutedEventArgs e) => IrParaBackup();

    private void MostrarConfiguracao_Click(object sender, RoutedEventArgs e) => IrParaConfiguracoes();
    private void MostrarLicenca_Click(object sender, RoutedEventArgs e) { if (!_bloqueado && _acesso.Autenticado && !_restauracao) ((App)System.Windows.Application.Current).RenovarLicenca(); }

    private void IrParaAtendimento()
    {
        if (!PermiteColaborador("atendimento")) return;
        if (_bloqueado || _cozinhaAtiva || _restauracao) return;
        _atendimentoView.ViewModel.AtualizarCategorias();
        _atendimentoView.ViewModel.AtualizarComandasAbertas();
        MostrarConteudo(_atendimentoView);
    }

    private void IrParaBalcao()
    {
        if (!PermiteColaborador("atendimento")) return;
        if(_bloqueado||_cozinhaAtiva||_restauracao)return;
        _balcaoView.ViewModel.AtualizarCommand.Execute(null);
        MostrarConteudo(_balcaoView);
    }

    private readonly Dictionary<UIElement,JanelaInterna> _janelasInternas=new();
    private JanelaInterna ObterJanela(UIElement view)
    {
        if(_janelasInternas.TryGetValue(view,out var existente))return existente;
        var titulo=view==_atendimentoView?"Mesas / comandas":view==_balcaoView?"Balcão":view==_produtosView?"Produtos":view==_complementosView?"Complementos":view==_estoqueView?"Estoque de insumos":view==_historicoView?"Histórico de vendas":view==_historicoPedidosView?"Histórico de pedidos":view==_registrosView?"Logs e fila de eventos":view==_cozinhaView?"Cozinha (KDS)":view==_backupView?"Backup e restauração":"Configurações";
        var janela=new JanelaInterna(titulo,view,(view==_historicoPedidosView||view==_cozinhaView)?0:view==_atendimentoView?760:720,(view==_historicoPedidosView||view==_cozinhaView)?0:view==_atendimentoView||view==_registrosView?540:360);
        if(view==_atendimentoView)
        {
            void AjustarMinimoAtendimento()=>janela.DefinirMinimoConteudo(_atendimentoView.ViewModel.ComandaAtual is null?0:760,_atendimentoView.ViewModel.ComandaAtual is null?0:540);
            AjustarMinimoAtendimento();
            _atendimentoView.ViewModel.PropertyChanged+=(_,e)=>
            {
                if(e.PropertyName==nameof(AtendimentoViewModel.ComandaAtual))AjustarMinimoAtendimento();
            };
        }
        janela.FecharSolicitado += _ =>
        {
            Dispatcher.BeginInvoke(new Action(()=>
            {
                if(ConteudoPrincipal.JanelaAtiva is null)
                    CategoriasRibbon.Children.OfType<Button>().FirstOrDefault(b=>Equals(b.Content,_categoriaRibbon))?.Focus();
            }));
        };
        _janelasInternas.Add(view,janela);return janela;
    }
    private void IrParaProdutos()
    {
        if(_bloqueado||!PodeGerir()||!PermiteColaborador("produtos"))return;
        MostrarConteudo(_produtosView);
    }

    private void IrParaEstoque()
    {
        if (!PodeGerir() || !PermiteColaborador("produtos")) return;
        if (((ProdutosViewModel)_produtosView.DataContext).EstoqueInsumos is not { } estoque) return;
        if (_estoqueView is null)
        {
            _estoqueView = new EstoqueInsumosView(estoque);
            ProtegerTela(_estoqueView, "produtos");
        }
        MostrarConteudo(_estoqueView);
        _estoqueView.Atualizar();
    }

    private void IrParaComplementos()
    {
        if(!PodeGerir() || !PermiteColaborador("produtos"))return;
        try
        {
            if(_complementosView is null)
            {
                var vm=((ProdutosViewModel)_produtosView.DataContext).CriarCatalogoComplementos();
                vm.Autorizar=()=>!_bloqueado && PermiteColaborador("produtos");
                vm.PrepararComplementos();
                _complementosView=new ProdutosView(vm);ProtegerTela(_complementosView,"produtos");
            }
            else ((ProdutosViewModel)_complementosView.DataContext).PesquisarCommand.Execute(null);
            MostrarConteudo(_complementosView);
        }
        catch { JanelaAviso.Mostrar("Complementos","Não foi possível abrir o catálogo de complementos. Tente novamente.",TipoAviso.Erro); }
    }

    private void IrParaHistorico()
    {
        if (!PermiteColaborador("historico-vendas")) return;
        if (_bloqueado || _cozinhaAtiva || _restauracao) return;
        _historicoView.ViewModel.AtualizarVendas();
        MostrarConteudo(_historicoView);
    }

    private void IrParaHistoricoPedidos()
    {
        if (!PermiteColaborador("historico-pedidos")) return;
        if (_bloqueado || _cozinhaAtiva || _restauracao || _historicoPedidosView is null) return;
        _historicoPedidosView.ViewModel.Atualizar();
        MostrarConteudo(_historicoPedidosView);
    }

    private void IrParaBackup()
    {
        if (_bloqueado || (!_restauracao && !PodeGerir()) || (_restauracao && !_acesso.Autenticado) || !PermiteColaborador("backup")) return;
        if (!_restauracao) { AcaoConfiguracao("backups"); return; }
        _backupView.ViewModel.AtualizarLista();
        MostrarConteudo(_backupView);
    }

    private void IrParaConfiguracoes()
    {
        if (!PodeGerir() || !PermiteColaborador("configuracoes")) return;
        AbrirSistemaConfiguracoes();
    }

    private void AlternarPerfil_Click(object sender, RoutedEventArgs e)
    {
        if (_colaboradores.SessaoIndividualIniciada) { BloquearAtendimento(false); return; }
        if (_bloqueado || _cozinhaAtiva) return;
        if (!PodeSairDasConfiguracoes()) return;
        if (_acesso.Autenticado)
        {
            _acesso.Sair();
            ConteudoPrincipal.Limpar();
        }
        else if(PodeDispensarSenha)_acesso.EntrarSemSenha(_colaboradores.SessaoAtual is not null);
        else if (new JanelaAcessoGestor(_acesso) { Owner = this }.ShowDialog() == true && _restauracao)
            IrParaBackup();
        AtualizarPerfil();
    }

    private void Bloquear_Click(object sender, RoutedEventArgs e)
    {
        if(PodeDispensarSenha)return;
        if (!PodeSairDasConfiguracoes()) return;
        if (_atendimentoView.ViewModel.ComandaAtual is not null)
            _atendimentoView.ViewModel.FecharEdicaoCommand.Execute(null);
        BloquearAtendimento(false);
    }

    private bool PodeDispensarSenha
    {
        get
        {
            return !_restauracao && !_colaboradores.SessaoIndividualIniciada && !LerPreferencias().SolicitarSenha;
        }
    }

    private void AoConcluirAtendimento()
    {
        // Fechar um pedido mantém a identidade e as permissões da sessão quando
        // a opção de solicitar senha está desligada.
        if (!_restauracao && !LerPreferencias().SolicitarSenha) return;
        BloquearAtendimento();
    }

    private void BloquearAtendimento() => BloquearAtendimento(true);
    private void BloquearAtendimento(bool permitirAcessoSemSenha)
    {
        ConteudoPrincipal.Limpar();
        _painelSenhas?.FecharChamador();
        _bloqueado = true;
        _acesso.Sair();
        _acessoAtendimento.Bloquear();
        _colaboradores.Sair();
        _cozinhaAtiva = false;
        AreaSistema.IsEnabled = false;
        AreaSistema.Visibility = Visibility.Visible;
        CamadaBloqueio.Visibility = Visibility.Visible;
        _bloqueioView.Reiniciar();
        AtualizarPerfil();
        if(permitirAcessoSemSenha&&PodeDispensarSenha){_acesso.EntrarSemSenha(_colaboradores.SessaoAtual is not null);_acessoAtendimento.EntrarSemSenha();DesbloquearAtendimento();}
        Dispatcher.BeginInvoke(new Action(() => { if (_bloqueado && CamadaBloqueio.Visibility == Visibility.Visible) _bloqueioView.Focus(); }));
    }

    private void DesbloquearAtendimento()
    {
        if (!_acessoAtendimento.Autenticado) return;
        // Mantém a barreira ativa se o carregamento dos dados falhar.
        try
        {
            if (!_restauracao)
            {
                _atendimentoView.ViewModel.AtualizarCategorias();
                _atendimentoView.ViewModel.AtualizarComandasAbertas();
            }
            _bloqueado = false;
            AreaSistema.IsEnabled = true;
            AreaSistema.Visibility = Visibility.Visible;
            CamadaBloqueio.Visibility = Visibility.Collapsed;
            _cozinhaAtiva = _areaPendente == "cozinha";
            if (_cozinhaAtiva) _cozinhaView.Atualizar();
            if(!_restauracao)MostrarConteudo(_cozinhaAtiva?_cozinhaView:_atendimentoView);
            AtualizarPerfil();
        }
        catch
        {
            BloquearAtendimento(false);
            throw;
        }
    }

    private void MostrarAreaPrincipal()
    {
        _areaPendente = "garcom";
        BloquearAtendimento();
        ConteudoPrincipal.Limpar();
        CamadaBloqueio.Visibility = Visibility.Collapsed;
        AreaSistema.IsEnabled = true;
        SelecionarCategoriaRibbon("Principal");
    }

    private void MenuPrincipal_Click(object sender, RoutedEventArgs e)
    {
        if (!PodeSairDasConfiguracoes()) return;
        if (_atendimentoView.ViewModel.ComandaAtual is not null)
            _atendimentoView.ViewModel.FecharEdicaoCommand.Execute(null);
        MostrarAreaPrincipal();
    }

    private void EscolherArea(string area)
    {
        if (!PodeSairDasConfiguracoes()) return;
        if (area is "garcom" or "cozinha")
        {
            if (_restauracao) { JanelaAviso.Mostrar("Recuperação", "Entre como gestor para restaurar o banco antes de iniciar a operação.", TipoAviso.Informacao); return; }
            _areaPendente = area;
            BloquearAtendimento();
            return;
        }
        if (_restauracao && area is not ("gestor" or "backup"))
        { JanelaAviso.Mostrar("Recuperação", "Somente a restauração de backup está disponível.", TipoAviso.Informacao); return; }
        if(PodeDispensarSenha)_acesso.EntrarSemSenha(_colaboradores.SessaoAtual is not null);
        else if (new JanelaAcessoGestor(_acesso) { Owner = this }.ShowDialog() != true) return;
        _bloqueado = false;
        _cozinhaAtiva = false;
        CamadaBloqueio.Visibility = Visibility.Collapsed;
        AreaSistema.Visibility = Visibility.Visible;
        AreaSistema.IsEnabled = true;
        AtualizarPerfil();
        try
        {
            switch (_restauracao ? "backup" : area)
            {
                case "backup": IrParaBackup(); break;
                case "historico": IrParaHistorico(); break;
                case "configuracoes": IrParaConfiguracoes(); break;
                case "licenca": IrParaConfiguracoes(); _configuracaoView.AbrirSecao(4); break;
                default: IrParaProdutos(); break;
            }
        }
        catch
        {
            MostrarAreaPrincipal();
            JanelaAviso.Mostrar("Comanda", "Não foi possível abrir essa área. Tente novamente.", TipoAviso.Erro);
        }
    }

    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
        base.OnPreviewKeyDown(e);
        if (!e.Handled && !_bloqueado && ReferenceEquals(ConteudoPrincipal.JanelaAtiva?.Conteudo, _atendimentoView)
            && _atendimentoView.DigitarNumeroNaGrade(e.Key, e.KeyboardDevice.Modifiers, e.OriginalSource as DependencyObject))
        { e.Handled = true; return; }
        if (e.Key == Key.K && Keyboard.Modifiers == ModifierKeys.Control)
        { AbrirPesquisa(); e.Handled = true; return; }
        if (e.Handled || e.IsRepeat || Keyboard.Modifiers != ModifierKeys.None || !AreaSistema.IsEnabled || !_bloqueado) return;
        var area = e.Key switch { Key.F1 => "garcom", Key.F2 => "cozinha", Key.F3 => "gestor", _ => null };
        if (area is null) return;
        e.Handled = true;
        EscolherArea(area);
    }

    private void ConfigurarPin()
    {
        if (new JanelaAcessoGestor(_acesso) { Owner = this }.ShowDialog() == true)
            _bloqueioView.IniciarConfiguracao();
        _acesso.Sair();
        AtualizarPerfil();
    }

    private void AtualizarPerfil()
    {
        AtualizarFaixaConfiguracao();
        SugerirConexaoDriveAposLogin();
        if (_acesso.Autenticado && !_acesso.AutenticadoPorColaborador) _colaboradores.Sair();
        foreach (var botao in new[] { BotaoProdutos, BotaoBackup, BotaoConfiguracoes, BotaoLicenca })
        {
            var id = botao == BotaoProdutos ? "produtos" : botao == BotaoBackup ? "backup" : botao == BotaoLicenca ? "assinatura" : "configuracoes";
            var permitido = (_acesso.Autenticado || _colaboradores.SessaoIndividualIniciada) && PermiteColaborador(id);
            botao.Visibility = permitido ? Visibility.Visible : Visibility.Collapsed;
            if (botao == BotaoLicenca || (botao == BotaoBackup && !_restauracao)) botao.Visibility=Visibility.Collapsed;
            botao.IsEnabled = !_bloqueado && permitido && (!_restauracao || botao == BotaoBackup);
        }
        BotaoAtendimento.IsEnabled = !_bloqueado && !_cozinhaAtiva && !_restauracao && PermiteColaborador("atendimento");
        BotaoHistorico.IsEnabled = !_bloqueado && !_cozinhaAtiva && !_restauracao && PermiteColaborador("historico-vendas");
        BotaoPerfil.IsEnabled = !_bloqueado && !_cozinhaAtiva;
        BotaoAtendimento.Visibility = _cozinhaAtiva ? Visibility.Collapsed : Visibility.Visible;
        BotaoHistorico.Visibility = _cozinhaAtiva ? Visibility.Collapsed : Visibility.Visible;
        BotaoPerfil.Visibility = _cozinhaAtiva ? Visibility.Collapsed : Visibility.Visible;
        BotaoCozinha.Visibility = _cozinhaAtiva ? Visibility.Visible : Visibility.Collapsed;
        BotaoCozinha.IsEnabled = !_bloqueado && _cozinhaAtiva && !_restauracao;
        RotuloPerfil.Text = _cozinhaAtiva ? "Cozinha · consulta" : _acesso.Autenticado ? "Gestor" : "Garçom";
        UsuarioRodape.Text = $"Usuário: {_colaboradores.SessaoAtual?.Nome ?? Environment.UserName} · {(_bloqueado ? "Acesso bloqueado" : RotuloPerfil.Text)}";
        LicencaRodape.Text = _configuracaoView.ConsultarLicenca?.Invoke() ?? "Licença: consultar ativação";
        LicencaRodape.ToolTip = LicencaRodape.Text;
        BotaoBackupRodape.IsEnabled = true;
        AtualizarAbaAtiva();
        _registrosView.IsEnabled = PodeGerir();
        BotaoPerfil.Content = _colaboradores.SessaoIndividualIniciada ? "Trocar usuário" : _acesso.Autenticado ? "Voltar ao garçom" : "Entrar como gestor";
        CommandManager.InvalidateRequerySuggested();
        AtualizarRibbon();
    }

    private readonly AvisosInicioSessao _avisosInicio = new();
    private void SugerirConexaoDriveAposLogin()
    {
        if(!_avisosInicio.TentarAgendar(IsLoaded&&IsVisible,_acesso.Autenticado,_bloqueado,_restauracao))return;
        Dispatcher.BeginInvoke(DispatcherPriority.ContextIdle,new Action(()=>
        {
            if(!_acesso.Autenticado||_bloqueado||!IsVisible||_restauracao){_avisosInicio.Reagendar();return;}
            try
            {
                var dados=new Licenciamento.ServicoLicenca().Verificar();
                if(Licenciamento.JanelaAvisoVencimento.DeveAvisar(dados,DateTimeOffset.UtcNow))
                    new Licenciamento.JanelaAvisoVencimento(dados){Owner=this}.ShowDialog();
            }
            catch { /* A ativação e a validade continuam sob responsabilidade do fluxo de licença. */ }
            if(!_acesso.Autenticado||_bloqueado||!IsVisible||_restauracao)return;
            if(!_backupView.ViewModel.DeveSugerirOneDrive)return;
            _backupView.AbrirConexaoOneDrive();
        }));
    }

    private void MostrarConteudo(UIElement view)
    {
        if (_bloqueado || (PermissaoDaTela(view) is { } permissao && !PermiteColaborador(permissao))) return;
        var janela=ObterJanela(view);
        ConteudoPrincipal.Abrir(janela);
        if(ReferenceEquals(view,_cozinhaView) || ReferenceEquals(view,_atendimentoView) || ReferenceEquals(view,_balcaoView)
            || ReferenceEquals(view,_produtosView) || ReferenceEquals(view,_historicoView) || ReferenceEquals(view,_historicoPedidosView) || ReferenceEquals(view,_complementosView) || ReferenceEquals(view,_estoqueView))
        {
            WindowState=WindowState.Maximized;
            if(!janela.Maximizada)janela.AlternarMaximizar();
        }
        AtualizarAbaAtiva();
        // Foco no primeiro controle util da tela; adiado ate a nova tela ser carregada.
        Dispatcher.BeginInvoke(DispatcherPriority.Input, new Action(() =>
        {
            try
            {
                if(ReferenceEquals(ConteudoPrincipal.JanelaAtiva,janela))
                    janela.MoveFocus(new TraversalRequest(FocusNavigationDirection.First));
            }
            catch (Exception)
            {
                // Foco inicial e apenas conveniencia: nunca deve derrubar a troca de tela.
            }
        }));
    }

    private bool PodeSairDasConfiguracoes() => !_configuracaoView.ViewModel.TemAlteracoes || _configuracaoView.ConfirmarSaida();

    private void AcaoConfiguracao(string acao)
    {
        if(!PodeGerir() || !PermiteColaborador(acao is "backups" or "criar-backup" ? "backup" : acao == "licenca" ? "assinatura" : "configuracoes")) return;
        if(acao=="primeiros-passos"){if(_configuracoesModal?.TemAlteracoes==true){JanelaAviso.Mostrar("Primeiros passos","Salve ou descarte as alterações das configurações antes de abrir o assistente.");return;}_configuracoesModal?.Close();Dispatcher.BeginInvoke(new Action(AbrirPrimeirosPassos));return;}
        if(acao=="recuperacao-email" && (!_colaboradores.SessaoIndividualIniciada || _colaboradores.Pode("colaboradores")))
        {
            if(new RecuperacaoEmail.JanelaRecuperacaoEmail(_acesso,true,_configuracoesModal??(Window)this).ShowDialog()==true)
                JanelaAviso.Mostrar("E-mail de recuperação","E-mail verificado e vinculado ao gestor neste computador.");
        }
        else if(acao=="recuperacao" && (!_colaboradores.SessaoIndividualIniciada || _colaboradores.Pode("colaboradores")))
        {
            new JanelaRecuperacaoGestor(_acesso,false,_configuracoesModal??(Window)this).ShowDialog();
        }
        else if(acao is "senha" or "pin")
        {
            AbrirAlteracaoAcesso(acao=="pin");
        }
        else if(acao=="licenca") { ((App)System.Windows.Application.Current).RenovarLicenca();_configuracaoView.AtualizarSecao(); }
        else if(acao is "backups" or "criar-backup")
        {
            _backupView.ViewModel.VoltarConfiguracao();
            var janela=new Window { Title="Backups e restauração",Owner=_configuracoesModal??(Window)this,Width=Math.Min(1100,SystemParameters.WorkArea.Width),Height=Math.Min(700,SystemParameters.WorkArea.Height),WindowStartupLocation=WindowStartupLocation.CenterOwner,Content=_backupView,ResizeMode=ResizeMode.CanResize };
            janela.MinWidth = 760; janela.MinHeight = 480;
            janela.Closing += (_, e) => { if (_backupView.ViewModel.EmAndamento) e.Cancel = true; };
            if (acao == "criar-backup")
            {
                var iniciou = false;
                janela.Loaded += async (_, _) =>
                {
                    if (iniciou) return;
                    iniciou = true;
                    await _backupView.CriarBackupComProgressoAsync(_configuracaoView.ViewModel.PastaBackupExterna);
                };
            }
            try { janela.ShowDialog(); } finally { janela.Content=null; }
            _configuracaoView.AtualizarSecao();
        }
    }
}



