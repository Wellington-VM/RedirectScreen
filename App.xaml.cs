using System.Windows;

namespace RedirectScreen;

public partial class App : Application
{
    MainWindow? barra;

    void Iniciar(object sender, StartupEventArgs e)
    {
        barra = new MainWindow();
    }
}