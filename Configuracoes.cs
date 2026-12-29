using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows.Input;

namespace RedirectScreen;

public class Configuracoes
{
    // =====================================================
    // O QUE É SALVO (os valores aqui são o padrão)
    // =====================================================

    public bool Ctrl { get; set; } = true;
    public bool Alt { get; set; } = true;
    public bool Shift { get; set; } = true;
    public Key Tecla { get; set; } = Key.M;
    public string Tema { get; set; } = "Original";
    public bool JaAbriu { get; set; } = false;

    // =====================================================
    // VALORES CALCULADOS (não vão para o arquivo)
    // =====================================================

    // 1 = Alt, 2 = Ctrl, 4 = Shift
    [JsonIgnore]
    public uint Modificadores => (uint)((Alt ? 1 : 0) | (Ctrl ? 2 : 0) | (Shift ? 4 : 0));

    [JsonIgnore]
    public uint TeclaVirtual => (uint)KeyInterop.VirtualKeyFromKey(Tecla);

    [JsonIgnore]
    public string TextoAtalho =>
        (Ctrl ? "Ctrl + " : "") + (Alt ? "Alt + " : "") + (Shift ? "Shift + " : "") + (Tecla >= Key.D0 && Tecla <= Key.D9 ? ((int)(Tecla - Key.D0)).ToString() : Tecla.ToString());

    // =====================================================
    // ARQUIVO
    // =====================================================

    static readonly string Pasta = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "RedirectScreen");

    static readonly string Arquivo = Path.Combine(Pasta, "config.json");

    static readonly JsonSerializerOptions Opcoes = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() } // salva "M" em vez de um número
    };

    public static Configuracoes Carregar()
    {
        try
        {
            if (File.Exists(Arquivo))
                return JsonSerializer.Deserialize<Configuracoes>(File.ReadAllText(Arquivo), Opcoes)
                       ?? new Configuracoes();

            var nova = new Configuracoes();
            nova.Salvar(); // cria o arquivo na primeira vez
            return nova;
        }
        catch (Exception)
        {
            return new Configuracoes(); // arquivo com erro: usa o padrão
        }
    }

    public void Salvar()
    {
        Directory.CreateDirectory(Pasta);
        File.WriteAllText(Arquivo, JsonSerializer.Serialize(this, Opcoes));
    }
}