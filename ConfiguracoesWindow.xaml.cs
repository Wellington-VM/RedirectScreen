using System.Windows;
using System.Windows.Input;

namespace RedirectScreen;

public partial class ConfiguracoesWindow : Window
{
    readonly MainWindow barra;

    public ConfiguracoesWindow(MainWindow barra)
    {
        InitializeComponent();

        this.barra = barra;
        Atual.Text = barra.TextoAtalho;
        PreviewKeyDown += CapturarAtalho;
    }

    void CapturarAtalho(object sender, KeyEventArgs e)
    {
        // com Alt apertado, o WPF entrega a tecla em SystemKey
        Key tecla = e.Key == Key.System ? e.SystemKey : e.Key;
        bool ctrl = Keyboard.Modifiers.HasFlag(ModifierKeys.Control);
        bool alt = Keyboard.Modifiers.HasFlag(ModifierKeys.Alt);
        bool shift = Keyboard.Modifiers.HasFlag(ModifierKeys.Shift);

        if (alt && tecla == Key.F4) return; // deixa o Alt + F4 fechar

        e.Handled = true;

        if (tecla == Key.Escape)
        {
            Close();
            return;
        }

        // ainda só apertou modificadores: espera a tecla final
        if (tecla is Key.LeftCtrl or Key.RightCtrl or Key.LeftAlt or Key.RightAlt
            or Key.LeftShift or Key.RightShift or Key.LWin or Key.RWin)
            return;

        if (!ctrl && !alt)
        {
            Aviso.Text = "Use pelo menos Ctrl ou Alt junto com a tecla.";
            return;
        }

        if (barra.TrocarAtalho(ctrl, alt, shift, tecla))
        {
            Atual.Text = barra.TextoAtalho;
            Aviso.Text = "Atalho salvo!";
        }
        else
        {
            Aviso.Text = "Essa combinação já está em uso. Tente outra.";
        }
    }
}