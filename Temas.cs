using System.Windows;
using System.Windows.Media;

namespace RedirectScreen;

static class Temas
{
    public static void Aplicar(string nome)
    {
        // ordem: fundo, superfície, borda, realce (hover), texto, texto suave
        string[] c = nome switch
        {
            "Claro" => ["#F5F6F8", "#FFFFFF", "#E3E6EC", "#E3EDFF", "#17191F", "#5F6673"],
            "Escuro" => ["#17191F", "#22252D", "#343945", "#1C2C49", "#F3F4F6", "#9CA3AF"],
            _ => ["#111A2E", "#1C2C49", "#31466F", "#274070", "#F3F4F6", "#A7B4CC"] // Original
        };

        Definir("Fundo", c[0]);
        Definir("Superficie", c[1]);
        Definir("Borda", c[2]);
        Definir("Realce", c[3]);
        Definir("Texto", c[4]);
        Definir("TextoSuave", c[5]);

        // iguais em todos os temas
        Definir("Destaque", "#3478F6");
        Definir("DestaqueSuave", "#62A0FF");
        Definir("TextoNoDestaque", "#FFFFFF");
    }

    static void Definir(string chave, string cor) =>
        Application.Current.Resources[chave] =
            new SolidColorBrush((Color)ColorConverter.ConvertFromString(cor));
}