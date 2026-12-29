using System.Runtime.InteropServices;
using Screen = System.Windows.Forms.Screen;

namespace RedirectScreen;

static class WindowsApi
{
    // =====================================================
    // FUNÇÕES DO WINDOWS
    // =====================================================

    [DllImport("user32.dll")]
    public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint modificadores, uint tecla);

    [DllImport("user32.dll")]
    public static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    public static extern bool SetForegroundWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    static extern bool SetWindowPos(IntPtr hWnd, IntPtr depoisDe, int x, int y, int largura, int altura, uint flags);

    [DllImport("user32.dll")]
    static extern bool ShowWindow(IntPtr hWnd, int comando);

    [DllImport("user32.dll")]
    static extern bool IsZoomed(IntPtr hWnd);

    [DllImport("user32.dll")]
    static extern bool GetWindowRect(IntPtr hWnd, out RECT rect);

    [StructLayout(LayoutKind.Sequential)]
    struct RECT { public int Left, Top, Right, Bottom; }

    // =====================================================
    // TELA CHEIA
    // =====================================================

    // tela cheia = a janela cobre o monitor inteiro (com 2 px de folga)
    public static bool EstaEmTelaCheia(IntPtr janela)
    {
        GetWindowRect(janela, out RECT r);
        var tela = Screen.FromHandle(janela).Bounds;

        return r.Left <= tela.Left + 2 && r.Top <= tela.Top + 2
            && r.Right >= tela.Right - 2 && r.Bottom >= tela.Bottom - 2;
    }

    [DllImport("user32.dll")]
    public static extern bool IsWindow(IntPtr hWnd);

    // =====================================================
    // MOVER A JANELA DE OUTRO PROGRAMA
    // =====================================================

    public static void MoverJanela(IntPtr janela, Screen tela)
    {
        if (janela == IntPtr.Zero)
            return;

        if (EstaEmTelaCheia(janela))
        {
            SetWindowPos(janela, IntPtr.Zero,
                tela.Bounds.X, tela.Bounds.Y,
                tela.Bounds.Width, tela.Bounds.Height, 0x4);
            return;
        }

        bool maximizada = IsZoomed(janela);
        if (maximizada) ShowWindow(janela, 9); // 9 = restaurar

        // 0x1 = manter o tamanho, 0x4 = manter a ordem das janelas
        SetWindowPos(janela, IntPtr.Zero,
            tela.WorkingArea.X + 100, tela.WorkingArea.Y + 100,
            0, 0, 0x1 | 0x4);

        if (maximizada) ShowWindow(janela, 3); // 3 = maximizar
    }

    // =====================================================
    // CENTRALIZAR A NOSSA BARRA
    // =====================================================

    public static void Centralizar(IntPtr janela, Screen tela)
    {
        GetWindowRect(janela, out RECT r);
        var area = tela.WorkingArea;

        SetWindowPos(janela, IntPtr.Zero,
            area.X + (area.Width - (r.Right - r.Left)) / 2,
            area.Y + (area.Height - (r.Bottom - r.Top)) / 2,
            0, 0, 0x1 | 0x4);
    }
}