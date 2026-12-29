using System.Windows;

namespace RedirectScreen;

public partial class App : Application
{
    MainWindow? barra;

    void Iniciar(object sender, StartupEventArgs e)
    {
        Temas.Aplicar(Configuracoes.Carregar().Tema);
        barra = new MainWindow();
    }
}