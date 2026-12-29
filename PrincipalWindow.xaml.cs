using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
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
    }

    void AbrirConfiguracoes(object sender, RoutedEventArgs e)
    {
        new ConfiguracoesWindow(barra) { Owner = this }.ShowDialog();
    }

    void DesenharMapa()
    {
        var telas = Screen.AllScreens.OrderBy(t => t.Bounds.X).ThenBy(t => t.Bounds.Y).ToList();
        Total.Text = $"Monitores detectados: {telas.Count}";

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
            var monitor = new Border
            {
                Width = tela.Bounds.Width * escala - 6, // 6 = espaço entre eles
                Height = tela.Bounds.Height * escala - 6,
                CornerRadius = new CornerRadius(8),
                Background = Cor(tela.Primary ? "#3478F6" : "#343945"),
                Child = new TextBlock
                {
                    Text = numero.ToString(),
                    Foreground = Cor("#F3F4F6"),
                    FontSize = 24,
                    FontWeight = FontWeights.SemiBold,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                }
            };

            Canvas.SetLeft(monitor, sobraX + (tela.Bounds.Left - esquerda) * escala);
            Canvas.SetTop(monitor, sobraY + (tela.Bounds.Top - topo) * escala);

            Mapa.Children.Add(monitor);
            numero++;
        }
    }

    static Brush Cor(string hex) => (Brush)new BrushConverter().ConvertFromString(hex)!;
}