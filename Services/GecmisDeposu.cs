using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using Translator.Models;

namespace Translator.Services;

/// <summary>Çeviri geçmişini bellekte tutar ve JSON dosyasına kaydeder.</summary>
public class GecmisDeposu
{
    private const int EnFazlaKayit = 100;

    private static readonly JsonSerializerOptions Secenekler = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
    };

    private readonly string _dosya;
    private readonly List<CeviriKaydi> _kayitlar = new(); // en yeni kayıt başta

    public IReadOnlyList<CeviriKaydi> Kayitlar => _kayitlar;

    public GecmisDeposu(string dosya) => _dosya = dosya;

    /// <summary>Dosya yoksa veya okunamıyorsa false döner ve geçmiş boş kalır.</summary>
    public bool Yukle()
    {
        _kayitlar.Clear();
        if (!File.Exists(_dosya)) return true;

        try
        {
            var okunan = JsonSerializer.Deserialize<List<CeviriKaydi?>>(File.ReadAllText(_dosya), Secenekler);
            foreach (CeviriKaydi? kayit in okunan ?? new())
                if (kayit is { Metin: not null, Ceviri: not null })
                    _kayitlar.Add(kayit);
            return true;
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    public void Ekle(CeviriKaydi kayit)
    {
        _kayitlar.Insert(0, kayit);
        if (_kayitlar.Count > EnFazlaKayit)
            _kayitlar.RemoveAt(_kayitlar.Count - 1);
        Kaydet();
    }

    public void Temizle()
    {
        _kayitlar.Clear();
        Kaydet();
    }

    private void Kaydet()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_dosya)!);
        File.WriteAllText(_dosya, JsonSerializer.Serialize(_kayitlar, Secenekler));
    }
}
