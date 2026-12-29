using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace RedirectScreen;

static class Notificacao
{
    public static void Mostrar(string titulo, string mensagem)
    {
        // pega o ícone de dentro do próprio .exe
        using var icone = System.Drawing.Icon.ExtractAssociatedIcon(Environment.ProcessPath!)!;
        var imagem = Imaging.CreateBitmapSourceFromHIcon(
            icone.Handle, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());

        var textos = new StackPanel { Margin = new Thickness(12, 0, 0, 0), Width = 260 };
        textos.Children.Add(new TextBlock { Text = titulo, FontWeight = FontWeights.SemiBold });
        textos.Children.Add(new TextBlock
        {
            Text = mensagem,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 4, 0, 0)
        });

        var linha = new StackPanel { Orientation = Orientation.Horizontal };
        linha.Children.Add(new Image { Source = imagem, Width = 32, Height = 32 });
        linha.Children.Add(textos);

        var cartao = new Border
        {
            Child = linha,
            Padding = new Thickness(16),
            CornerRadius = new CornerRadius(12),
            BorderThickness = new Thickness(1.5)
        };
        cartao.SetResourceReference(Border.BackgroundProperty, "Superficie");
        cartao.SetResourceReference(Border.BorderBrushProperty, "Borda");

        var janela = new Window
        {
            Content = cartao,
            SizeToContent = SizeToContent.WidthAndHeight,
            WindowStyle = WindowStyle.None,
            AllowsTransparency = true,
            Background = Brushes.Transparent,
            ShowInTaskbar = false,
            ShowActivated = false, // não rouba o foco
            Topmost = true,
            Opacity = 0
        };
        janela.SetResourceReference(Control.ForegroundProperty, "Texto");
        janela.MouseLeftButtonUp += (s, e) => janela.Close();

        // canto inferior direito da tela principal
        janela.Loaded += (s, e) =>
        {
            janela.Left = SystemParameters.WorkArea.Right - janela.ActualWidth - 16;
            janela.Top = SystemParameters.WorkArea.Bottom - janela.ActualHeight - 16;
            janela.BeginAnimation(UIElement.OpacityProperty,
                new DoubleAnimation(1, TimeSpan.FromMilliseconds(250)));
        };

        janela.Show();

        // some sozinha depois de 4 segundos
        var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(4) };
        timer.Tick += (s, e) =>
        {
            timer.Stop();
            var sumir = new DoubleAnimation(0, TimeSpan.FromMilliseconds(250));
            sumir.Completed += (s2, e2) => janela.Close();
            janela.BeginAnimation(UIElement.OpacityProperty, sumir);
        };
        timer.Start();
    }
}