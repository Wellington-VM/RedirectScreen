using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using Microsoft.Win32;
using Forms = System.Windows.Forms;
using Screen = System.Windows.Forms.Screen;

namespace RedirectScreen;

record CartaoMonitor(string Nome, string Detalhes, bool Atual);

public partial class MainWindow : Window
{
    // =====================================================
    // VARIÁVEIS
    // =====================================================

    const string ChaveInicio = @"Software\Microsoft\Windows\CurrentVersion\Run";
    const string NomeApp = "RedirectScreen";

    readonly Forms.NotifyIcon bandeja = new();
    readonly IntPtr minhaJanela;
    IntPtr janelaAlvo;
    DispatcherTimer? vigia;
    bool fechando;
    PrincipalWindow? principal;
    readonly Configuracoes config = Configuracoes.Carregar();

    // =====================================================
    // CONSTRUTOR
    // =====================================================

    public MainWindow()
    {
        InitializeComponent();

        ConfigurarJanela();
        minhaJanela = new WindowInteropHelper(this).EnsureHandle();
        RegistrarAtalho();
        CriarBandeja();
        AvisarAbertura();
    }

    // =====================================================
    // JANELA
    // =====================================================

    void ConfigurarJanela()
    {
        WindowStyle = WindowStyle.None;
        AllowsTransparency = true; // permite fade e cantos arredondados
        Background = Brushes.Transparent;
        ResizeMode = ResizeMode.NoResize;
        ShowInTaskbar = false;
        Topmost = true;
        WindowStartupLocation = WindowStartupLocation.Manual;

        KeyDown += (sender, e) =>
        {
            if (e.Key == Key.Escape) FecharBarra();

            // teclas 1 a 9 (fileira de cima ou teclado numérico)
            int escolha = -1;
            if (e.Key >= Key.D1 && e.Key <= Key.D9) escolha = e.Key - Key.D1;
            if (e.Key >= Key.NumPad1 && e.Key <= Key.NumPad9) escolha = e.Key - Key.NumPad1;

            if (escolha >= 0 && escolha < Lista.Children.Count)
                Lista.Children[escolha].RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        };

        // clicou fora, a barra fecha
        Deactivated += (sender, e) =>
        {
            if (IsVisible && !fechando) FecharBarra();
        };
    }

    // o X só esconde a barra
    protected override void OnClosing(CancelEventArgs e)
    {
        e.Cancel = true;
        Hide();
    }

    void MostrarBarra()
    {
        CriarCartoes(); // recria para refletir os monitores atuais

        var tela = Screen.FromPoint(Forms.Cursor.Position);
        fechando = false;
        BeginAnimation(OpacityProperty, null);
        Opacity = 0; // começa invisível para não piscar
        Show();
        WindowsApi.Centralizar(minhaJanela, tela);
        Activate();
        WindowsApi.SetForegroundWindow(minhaJanela);
        Lista.Children[0].Focus(); // permite usar setas e Enter

        AnimarEntrada();
    }

    // =====================================================
    // ANIMAÇÕES
    // =====================================================

    void AnimarEntrada()
    {
        var suavizar = new CubicEase { EasingMode = EasingMode.EaseOut };
        var duracao = TimeSpan.FromMilliseconds(220);

        // aparece aos poucos
        BeginAnimation(OpacityProperty,
            new DoubleAnimation(0, 1, duracao) { EasingFunction = suavizar });

        // e sobe 16 px
        var deslocamento = new TranslateTransform();
        Painel.RenderTransform = deslocamento;
        deslocamento.BeginAnimation(TranslateTransform.YProperty,
            new DoubleAnimation(16, 0, duracao) { EasingFunction = suavizar });
    }

    void FecharBarra()
    {
        fechando = true;
        var sumir = new DoubleAnimation(0, TimeSpan.FromMilliseconds(150));

        sumir.Completed += (sender, e) =>
        {
            if (fechando) Hide(); // ignora se a barra foi reaberta
        };

        BeginAnimation(OpacityProperty, sumir);
    }

    // =====================================================
    // CARTÕES DOS MONITORES
    // =====================================================

    void CriarCartoes()
    {
        Lista.Children.Clear();

        int numero = 1;
        var telas = Screen.AllScreens.OrderBy(t => t.Bounds.X).ThenBy(t => t.Bounds.Y);
        var telaDaJanela = Screen.FromHandle(janelaAlvo);

        foreach (Screen tela in telas)
        {
            var area = tela.Bounds;
            string detalhes = $"{area.Width} × {area.Height}";
            if (tela.Primary) detalhes = "Principal  ·  " + detalhes;
            if (area.Height > area.Width) detalhes += "  ·  Vertical";

            var botao = new Button();
            botao.Content = new CartaoMonitor($"Monitor {numero}", detalhes, tela.DeviceName == telaDaJanela.DeviceName);
            botao.ContentTemplate = (DataTemplate)FindResource("CartaoMonitor");
            botao.Click += (sender, e) => Redirecionar(tela);

            Lista.Children.Add(botao);
            numero++;
        }
    }

    // =====================================================
    // REDIRECIONAR
    // =====================================================

    void Redirecionar(Screen destino)
    {
        vigia?.Stop(); // cancela a vigia anterior

        IntPtr janela = janelaAlvo;
        bool eraTelaCheia = janela != IntPtr.Zero && WindowsApi.EstaEmTelaCheia(janela);

        WindowsApi.MoverJanela(janela, destino);
        FecharBarra();

        if (eraTelaCheia)
            VigiarSaidaDaTelaCheia(janela, destino);
    }

    // quando a janela sair da tela cheia, leva de novo para o destino
    void VigiarSaidaDaTelaCheia(IntPtr janela, Screen destino)
    {
        int vezesForaDaTelaCheia = 0;
        vigia = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(60) };

        vigia.Tick += (sender, e) =>
        {
            var timer = (DispatcherTimer)sender!;

            if (!WindowsApi.IsWindow(janela)) // a janela foi fechada
            {
                timer.Stop();
                return;
            }

            vezesForaDaTelaCheia = WindowsApi.EstaEmTelaCheia(janela) ? 0 : vezesForaDaTelaCheia + 1;

            // espera duas checagens para o programa terminar a transição
            if (vezesForaDaTelaCheia == 2)
            {
                timer.Stop();
                WindowsApi.MoverJanela(janela, destino);
            }
        };

        vigia.Start();
    }

    // =====================================================
    // ATALHO GLOBAL
    // =====================================================

    void RegistrarAtalho()
    {
        HwndSource.FromHwnd(minhaJanela).AddHook(ReceberMensagem);

        if (!WindowsApi.RegisterHotKey(minhaJanela, 1, config.Modificadores, config.TeclaVirtual))
            MessageBox.Show($"O atalho {config.TextoAtalho} já está em uso.");
    }

    IntPtr ReceberMensagem(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam, ref bool tratada)
    {
        if (msg == 0x0312) // mensagem de atalho apertado
        {
            IntPtr ativa = WindowsApi.GetForegroundWindow();

            if (ativa != minhaJanela)
                janelaAlvo = ativa;

            MostrarBarra();
            tratada = true;
        }

        return IntPtr.Zero;
    }

    // =====================================================
    // BANDEJA E NOTIFICAÇÃO
    // =====================================================

    void CriarBandeja()
    {
        var menu = new Forms.ContextMenuStrip();

        void AbrirPrincipal()
        {
            if (principal == null || !principal.IsLoaded)
                principal = new PrincipalWindow(this);

            principal.Show();
            principal.Activate();
        }

        menu.Items.Add("Configurações", null, (sender, e) => new ConfiguracoesWindow(this).ShowDialog());

        menu.Items.Add("Abrir", null, (sender, e) => AbrirPrincipal());
        bandeja.DoubleClick += (sender, e) => AbrirPrincipal();

        var inicio = new Forms.ToolStripMenuItem("Iniciar com o Windows");
        inicio.Checked = IniciaComWindows();
        inicio.CheckOnClick = true;
        inicio.Click += (sender, e) => DefinirInicio(inicio.Checked);
        menu.Items.Add(inicio);

        menu.Items.Add("Sair", null, (sender, e) =>
        {
            bandeja.Visible = false;
            Application.Current.Shutdown();
        });

        bandeja.Icon = System.Drawing.SystemIcons.Application;
        bandeja.Text = "Redirect Screen";
        bandeja.ContextMenuStrip = menu;
        bandeja.Visible = true;
    }

    void AvisarAbertura()
    {
        if (Environment.GetCommandLineArgs().Contains("--inicio"))
            return;

        bandeja.ShowBalloonTip(3000, "Redirect Screen está aberto",
            $"Aperte {config.TextoAtalho} para mover uma janela.", Forms.ToolTipIcon.Info);
    }

    // =====================================================
    // INICIAR COM O WINDOWS
    // =====================================================

    bool IniciaComWindows()
    {
        using var chave = Registry.CurrentUser.CreateSubKey(ChaveInicio);
        return chave.GetValue(NomeApp) != null;
    }

    void DefinirInicio(bool ativar)
    {
        using var chave = Registry.CurrentUser.CreateSubKey(ChaveInicio);

        if (ativar)
            chave.SetValue(NomeApp, $"\"{Environment.ProcessPath}\" --inicio");
        else
            chave.DeleteValue(NomeApp, false);
    }
}