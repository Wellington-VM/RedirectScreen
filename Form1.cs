using System.Runtime.InteropServices;
namespace RedirectScreen;

public partial class Form1 : Form
{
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

    IntPtr janelaAlvo;

    public Form1()
    {
        InitializeComponent();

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
            {
                Location = new Point(tela.WorkingArea.X + 100, tela.WorkingArea.Y + 100);
            }
            ;

            Controls.Add(botao);
            numero++;
        }
    }
    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);

        // 1 = Alt, 2 = Ctrl
        if (!RegisterHotKey(Handle, 1, 1 | 2 | 4, (uint)Keys.M))
            MessageBox.Show("Esse atalho já está em uso.");
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == 0x0312) // mensagem de atalho apertado
        {
            janelaAlvo = GetForegroundWindow();
            Text = $"Janela capturada: {janelaAlvo}";
            WindowState = FormWindowState.Normal;
            Activate();
        }

        base.WndProc(ref m);
    }
    
    void MoverJanela(Screen tela)
    {
        if (janelaAlvo == IntPtr.Zero || janelaAlvo == Handle)
            return;

        bool maximizada = IsZoomed(janelaAlvo);
        if (maximizada) ShowWindow(janelaAlvo, 9); // 9 = restaurar

        // 0x1 = manter o tamanho, 0x4 = manter a ordem das janelas
        SetWindowPos(janelaAlvo, IntPtr.Zero,
            tela.WorkingArea.X + 100, tela.WorkingArea.Y + 100,
            0, 0, 0x1 | 0x4);

        if (maximizada) ShowWindow(janelaAlvo, 3); // 3 = maximizar

        WindowState = FormWindowState.Minimized;
    }

}