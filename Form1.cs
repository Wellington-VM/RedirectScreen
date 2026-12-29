using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace RedirectScreen;

public partial class Form1 : Form
{
    // =====================================================
    // FUNÇÕES DO WINDOWS
    // =====================================================

    [DllImport("user32.dll")]
    static extern bool RegisterHotKey(IntPtr hWnd, int id, uint modificadores, uint tecla);

    [DllImport("user32.dll")]
    static extern IntPtr GetForegroundWindow();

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
    // VARIÁVEIS
    // =====================================================

    const string ChaveInicio = @"Software\Microsoft\Windows\CurrentVersion\Run";
    const string NomeApp = "RedirectScreen";

    IntPtr janelaAlvo;
    NotifyIcon bandeja = new NotifyIcon();

    // =====================================================
    // CONSTRUTOR
    // =====================================================

    public Form1()
    {
        InitializeComponent();

        ConfigurarJanela();
        CriarBotoes();
        CriarBandeja();
        AvisarAbertura();
    }

    // =====================================================
    // MONTAGEM DA TELA
    // =====================================================

    void ConfigurarJanela()
    {
        Text = "Redirect Screen";
        FormBorderStyle = FormBorderStyle.FixedToolWindow;
        ShowInTaskbar = false;   // não aparece na barra de tarefas
        TopMost = true;          // fica na frente das outras janelas
        StartPosition = FormStartPosition.Manual;
        KeyPreview = true;

        // Esc fecha a barra sem mover nada
        KeyDown += (sender, e) =>
        {
            if (e.KeyCode == Keys.Escape) Hide();
        };
    }

    void CriarBotoes()
    {
        int numero = 1;
        var telas = Screen.AllScreens.OrderBy(t => t.Bounds.X).ThenBy(t => t.Bounds.Y);

        foreach (Screen tela in telas)
        {
            Button botao = new Button();
            string principal = tela.Primary ? " (principal)" : "";
            botao.Text = $"Monitor {numero}{principal}";
            botao.Size = new Size(200, 40);
            botao.Location = new Point(20, 20 + (numero - 1) * 50);
            botao.Click += (sender, e) => MoverJanela(tela);

            Controls.Add(botao);
            numero++;
        }

        // ajusta a altura da janela à quantidade de botões
        ClientSize = new Size(240, 30 + (numero - 1) * 50);
    }

    // =====================================================
    // BANDEJA E NOTIFICAÇÃO
    // =====================================================

    void CriarBandeja()
    {
        var menu = new ContextMenuStrip();

        var inicio = new ToolStripMenuItem("Iniciar com o Windows");
        inicio.Checked = IniciaComWindows();
        inicio.CheckOnClick = true;
        inicio.Click += (sender, e) => DefinirInicio(inicio.Checked);
        menu.Items.Add(inicio);

        menu.Items.Add("Sair", null, (sender, e) =>
        {
            bandeja.Visible = false;
            Application.Exit();
        });

        bandeja.Icon = SystemIcons.Application;
        bandeja.Text = "Redirect Screen";
        bandeja.ContextMenuStrip = menu;
        bandeja.Visible = true;
    }

    void AvisarAbertura()
    {
        // quando o Windows abre o app, ele recebe "--inicio" e fica quieto
        if (Environment.GetCommandLineArgs().Contains("--inicio"))
            return;

        bandeja.ShowBalloonTip(3000, "Redirect Screen está aberto",
            "Aperte Ctrl + Alt + Shift + M para mover uma janela.", ToolTipIcon.Info);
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
            chave.SetValue(NomeApp, $"\"{Application.ExecutablePath}\" --inicio");
        else
            chave.DeleteValue(NomeApp, false);
    }

    // =====================================================
    // COMPORTAMENTO DA JANELA
    // =====================================================

    protected override void SetVisibleCore(bool value)
    {
        if (!IsHandleCreated) // primeira vez: começa escondido
        {
            CreateHandle();
            value = false;
        }
        base.SetVisibleCore(value);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (e.CloseReason == CloseReason.UserClosing) // o X só esconde
        {
            e.Cancel = true;
            Hide();
        }
        base.OnFormClosing(e);
    }

    void MostrarBarra()
    {
        // aparece no centro da tela onde o mouse está
        Rectangle area = Screen.FromPoint(Cursor.Position).WorkingArea;
        Location = new Point(
            area.X + (area.Width - Width) / 2,
            area.Y + (area.Height - Height) / 2);

        Show();
        Activate();
    }

    // =====================================================
    // ATALHO GLOBAL
    // =====================================================

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);

        // 1 = Alt, 2 = Ctrl, 4 = Shift
        if (!RegisterHotKey(Handle, 1, 1 | 2 | 4, (uint)Keys.M))
            MessageBox.Show("Esse atalho já está em uso.");
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == 0x0312) // mensagem de atalho apertado
        {
            IntPtr ativa = GetForegroundWindow();

            if (ativa != Handle)
                janelaAlvo = ativa;

            MostrarBarra();
        }

        base.WndProc(ref m);
    }

    // =====================================================
    // MOVER A JANELA
    // =====================================================

    void MoverJanela(Screen tela)
    {
        Hide(); // a barra some assim que você escolhe

        if (janelaAlvo == IntPtr.Zero)
            return;

        GetWindowRect(janelaAlvo, out RECT r);
        var area = Rectangle.FromLTRB(r.Left, r.Top, r.Right, r.Bottom);

        // Tela cheia: move já no tamanho do novo monitor
        if (area == Screen.FromHandle(janelaAlvo).Bounds)
        {
            SetWindowPos(janelaAlvo, IntPtr.Zero,
                tela.Bounds.X, tela.Bounds.Y,
                tela.Bounds.Width, tela.Bounds.Height, 0x4);
            return;
        }

        // Janela normal ou maximizada
        bool maximizada = IsZoomed(janelaAlvo);
        if (maximizada) ShowWindow(janelaAlvo, 9); // 9 = restaurar

        // 0x1 = manter o tamanho, 0x4 = manter a ordem das janelas
        SetWindowPos(janelaAlvo, IntPtr.Zero,
            tela.WorkingArea.X + 100, tela.WorkingArea.Y + 100,
            0, 0, 0x1 | 0x4);

        if (maximizada) ShowWindow(janelaAlvo, 3); // 3 = maximizar
    }
}