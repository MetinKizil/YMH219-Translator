namespace Translator.Models;

/// <summary>Geçmişteki bir çeviri.</summary>
public class CeviriKaydi
{
    public DateTime Zaman { get; set; } = DateTime.Now;
    public string KaynakKod { get; set; } = "";
    public string HedefKod { get; set; } = "";
    public string Metin { get; set; } = "";
    public string Ceviri { get; set; } = "";

    // ListBox'ta tek satır olarak görünür.
    public override string ToString() =>
        $"{Zaman:dd.MM HH:mm}  [{KaynakKod}→{HedefKod}]  {TekSatir(Metin)}  =  {TekSatir(Ceviri)}";

    private static string TekSatir(string metin)
    {
        string duz = metin.ReplaceLineEndings(" ");
        return duz.Length <= 40 ? duz : duz[..40] + "…";
    }
}
