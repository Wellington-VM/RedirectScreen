using System.Windows;

namespace RedirectScreen;

public partial class App : Application
{
    MainWindow? barra;
    Mutex? trava; // garante que só exista um app aberto

    void Iniciar(object sender, StartupEventArgs e)
    {
        trava = new Mutex(true, "RedirectScreen.Unico", out bool primeiro);
        var pedido = new EventWaitHandle(false, EventResetMode.AutoReset, "RedirectScreen.Abrir");

        // já está aberto: pede para ele mostrar a tela e encerra esta cópia
        if (!primeiro)
        {
            pedido.Set();
            Shutdown();
            return;
        }

        Temas.Aplicar(Configuracoes.Carregar().Tema);
        barra = new MainWindow();

        ThreadPool.RegisterWaitForSingleObject(pedido,
            (estado, expirou) => Dispatcher.Invoke(() => barra.MostrarPrincipal()),
            null, -1, false);

        // aberto pela pessoa (e não junto com o Windows): mostra a tela principal
        if (!e.Args.Contains("--inicio"))
            barra.MostrarPrincipal();
    }
}