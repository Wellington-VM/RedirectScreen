using System.Runtime.InteropServices;
using System.Windows.Input;

namespace RedirectScreen;

// "partial": é a mesma classe MainWindow, só que em outro arquivo
public partial class MainWindow
{
    [DllImport("user32.dll")]
    static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    public string TextoAtalho => config.TextoAtalho;
    public string TemaAtual => config.Tema;

    public void MostrarPrincipal() => AbrirPrincipal();

    public bool InicioAutomatico
    {
        get => IniciaComWindows();
        set => DefinirInicio(value);
    }

    public void TrocarTema(string nome)
    {
        config.Tema = nome;
        config.Salvar();
        Temas.Aplicar(nome);
    }

    public bool TrocarAtalho(bool ctrl, bool alt, bool shift, Key tecla)
    {
        var antigo = (config.Ctrl, config.Alt, config.Shift, config.Tecla);

        UnregisterHotKey(minhaJanela, 1); // solta o atalho atual
        (config.Ctrl, config.Alt, config.Shift, config.Tecla) = (ctrl, alt, shift, tecla);

        if (WindowsApi.RegisterHotKey(minhaJanela, 1, config.Modificadores, config.TeclaVirtual))
        {
            config.Salvar();
            return true;
        }

        // não deu certo: volta para o anterior
        (config.Ctrl, config.Alt, config.Shift, config.Tecla) = antigo;
        WindowsApi.RegisterHotKey(minhaJanela, 1, config.Modificadores, config.TeclaVirtual);
        return false;
    }
}