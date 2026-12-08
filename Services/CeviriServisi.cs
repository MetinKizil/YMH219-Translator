using System.Net;
using System.Text;
using System.Text.Json;

namespace Translator.Services;

/// <summary>Kullanıcıya doğrudan gösterilebilecek mesaj taşıyan çeviri hatası.</summary>
public class CeviriHatasi : Exception
{
    public CeviriHatasi(string mesaj, Exception? neden = null) : base(mesaj, neden) { }
}

/// <summary>MyMemory web servisi üzerinden metin çevirir. API anahtarı gerekmez.</summary>
public sealed class CeviriServisi : IDisposable
{
    public const int EnFazlaBayt = 500; // servisin tek istekte kabul ettiği sınır

    private readonly HttpClient _istemci;

    public CeviriServisi(string adres = "https://api.mymemory.translated.net/")
    {
        _istemci = new HttpClient { BaseAddress = new Uri(adres), Timeout = TimeSpan.FromSeconds(15) };
    }

    public async Task<string> CevirAsync(string metin, string kaynakKod, string hedefKod)
    {
        metin = metin.Trim();
        if (metin.Length == 0)
            throw new CeviriHatasi("Çevrilecek metni yazın.");
        if (kaynakKod == hedefKod)
            throw new CeviriHatasi("Kaynak ve hedef dil farklı olmalı.");
        if (Encoding.UTF8.GetByteCount(metin) > EnFazlaBayt)
            throw new CeviriHatasi($"Metin çok uzun. Servis en fazla {EnFazlaBayt} bayt kabul ediyor.");

        // Metin ve dil çifti adrese güvenli biçimde kodlanır.
        string istek = $"get?q={Uri.EscapeDataString(metin)}&langpair={Uri.EscapeDataString(kaynakKod + "|" + hedefKod)}";

        try
        {
            using HttpResponseMessage yanit = await _istemci.GetAsync(istek);
            if (yanit.StatusCode == HttpStatusCode.TooManyRequests)
                throw new CeviriHatasi("Günlük ücretsiz çeviri sınırı doldu. Daha sonra deneyin.");
            if (!yanit.IsSuccessStatusCode)
                throw new CeviriHatasi($"Çeviri servisi hata döndürdü (HTTP {(int)yanit.StatusCode}).");

            return Cozumle(await yanit.Content.ReadAsStringAsync());
        }
        catch (HttpRequestException ex)
        {
            throw new CeviriHatasi("Servise ulaşılamadı. İnternet bağlantınızı kontrol edin.", ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new CeviriHatasi("Servis zamanında yanıt vermedi. Tekrar deneyin.", ex);
        }
    }

    // Beklenen yanıt: {"responseData":{"translatedText":"..."},"responseStatus":200,"responseDetails":""}
    public static string Cozumle(string json)
    {
        try
        {
            using JsonDocument belge = JsonDocument.Parse(json);
            JsonElement kok = belge.RootElement;

            // servis hata kodunu bazen sayı, bazen metin olarak gönderir
            string durum = kok.GetProperty("responseStatus").ToString();
            if (durum != "200")
            {
                string ayrinti = kok.TryGetProperty("responseDetails", out JsonElement d) ? d.ToString() : "";
                throw new CeviriHatasi("Çeviri yapılamadı: " + (ayrinti.Length > 0 ? ayrinti : "hata kodu " + durum));
            }

            string? ceviri = kok.GetProperty("responseData").GetProperty("translatedText").GetString();
            if (string.IsNullOrWhiteSpace(ceviri))
                throw new CeviriHatasi("Servis boş çeviri döndürdü.");

            return WebUtility.HtmlDecode(ceviri);
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            throw new CeviriHatasi("Servisin yanıtı anlaşılamadı.", ex);
        }
    }

    public void Dispose() => _istemci.Dispose();
}
