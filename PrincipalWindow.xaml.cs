using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Threading;
using Microsoft.Win32;
using Screen = System.Windows.Forms.Screen;

namespace RedirectScreen;

public partial class PrincipalWindow : Window
{
    readonly MainWindow barra;

    public PrincipalWindow(MainWindow barra)
    {
        this.barra = barra;
        InitializeComponent();
        DesenharMapa();

        Activated += (sender, e) => Atalho.Text = $"Atalho para mover janelas: {barra.TextoAtalho}";

        // redesenha sozinho quando os monitores mudam
        SystemEvents.DisplaySettingsChanged += AoMudarMonitores;
        Closed += (sender, e) => SystemEvents.DisplaySettingsChanged -= AoMudarMonitores;
    }

    void AoMudarMonitores(object? sender, EventArgs e) => Dispatcher.Invoke(DesenharMapa);

    void DesenharMapa()
    {
        var telas = Screen.AllScreens.OrderBy(t => t.Bounds.X).ThenBy(t => t.Bounds.Y).ToList();
        Total.Text = $"{telas.Count} detectados";
        Mapa.Children.Clear();

        // retângulo que envolve todos os monitores
        double esquerda = telas.Min(t => t.Bounds.Left);
        double topo = telas.Min(t => t.Bounds.Top);
        double largura = telas.Max(t => t.Bounds.Right) - esquerda;
        double altura = telas.Max(t => t.Bounds.Bottom) - topo;

        // quanto reduzir para tudo caber no mapa
        double escala = Math.Min(Mapa.Width / largura, Mapa.Height / altura);
        double sobraX = (Mapa.Width - largura * escala) / 2;
        double sobraY = (Mapa.Height - altura * escala) / 2;

        int numero = 1;

        foreach (Screen tela in telas)
        {
            double largo = tela.Bounds.Width * escala - 8; // 8 = espaço entre eles
            double alto = tela.Bounds.Height * escala - 8;

            var icone = new TextBlock
            {
                Text = "\uE7F4",
                FontFamily = new System.Windows.Media.FontFamily("Segoe MDL2 Assets"),
                FontSize = 22,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            var bloco = new Border { Height = alto - 24, CornerRadius = new CornerRadius(8), Child = icone };
            var nome = new TextBlock
            {
                Text = tela.Primary ? "Principal" : $"Monitor {numero}",
                Margin = new Thickness(0, 6, 0, 0),
                HorizontalAlignment = HorizontalAlignment.Center
            };

            // segue o tema, mesmo se ele mudar com a tela aberta
            bloco.SetResourceReference(Border.BackgroundProperty, tela.Primary ? "Destaque" : "Borda");
            icone.SetResourceReference(TextBlock.ForegroundProperty, tela.Primary ? "TextoNoDestaque" : "Texto");

            var monitor = new StackPanel
            {
                Width = largo,
                ToolTip = $"{tela.Bounds.Width} × {tela.Bounds.Height}" // aparece ao passar o mouse
            };
            monitor.Children.Add(bloco);
            monitor.Children.Add(nome);

            Canvas.SetLeft(monitor, sobraX + (tela.Bounds.Left - esquerda) * escala);
            Canvas.SetTop(monitor, sobraY + (tela.Bounds.Top - topo) * escala);

            Mapa.Children.Add(monitor);
            numero++;
        }
    }

    // mostra um número grande no centro de cada tela por 2 segundos
    void Identificar(object sender, RoutedEventArgs e)
    {
        int numero = 1;

        foreach (var tela in Screen.AllScreens.OrderBy(t => t.Bounds.X).ThenBy(t => t.Bounds.Y))
        {
            var aviso = new Window
            {
                Width = 180, Height = 180,
                WindowStyle = WindowStyle.None, ResizeMode = ResizeMode.NoResize,
                Topmost = true, ShowInTaskbar = false, ShowActivated = false,
                Content = new TextBlock
                {
                    Text = numero.ToString(), FontSize = 96, FontWeight = FontWeights.Bold,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                }
            };
            aviso.SetResourceReference(BackgroundProperty, "Destaque");
            aviso.SetResourceReference(ForegroundProperty, "TextoNoDestaque");
            aviso.Show();
            WindowsApi.Centralizar(new WindowInteropHelper(aviso).Handle, tela);

            var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
            timer.Tick += (s, a) => { timer.Stop(); aviso.Close(); };
            timer.Start();
            numero++;
        }
    }

    void AbrirConfiguracoes(object sender, RoutedEventArgs e)
    {
        new ConfiguracoesWindow(barra) { Owner = this }.ShowDialog();
    }
}