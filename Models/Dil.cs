namespace Translator.Models;

/// <summary>Ekranda görünen adı ve API'nin beklediği kodu ile bir dil.</summary>
public record Dil(string Ad, string Kod)
{
    public override string ToString() => Ad; // ComboBox bu metni gösterir

    public static readonly IReadOnlyList<Dil> Hepsi = new[]
    {
        new Dil("Türkçe", "tr"),
        new Dil("İngilizce", "en"),
        new Dil("Almanca", "de"),
        new Dil("Fransızca", "fr"),
        new Dil("İspanyolca", "es"),
        new Dil("İtalyanca", "it"),
        new Dil("Rusça", "ru"),
        new Dil("Arapça", "ar")
    };
}
