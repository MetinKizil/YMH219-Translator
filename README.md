# YMH219 - Çok Dilli Çeviri Uygulaması

Nesne Tabanlı Programlama (YMH 219) dersi için, girilen metni bir web servisi üzerinden başka bir dile çeviren Windows Forms uygulaması.

**Öğrenci:** Muhammed Metin Kızıl
**Öğrenci No:** 250541038

## Kullanılan Teknolojiler

- C# / .NET 8, Windows Forms
- `HttpClient` ve `async` / `await`
- `System.Text.Json`
- Ek NuGet paketi kullanılmamıştır

## Kullanılan API

[MyMemory](https://mymemory.translated.net/doc/spec.php) çeviri servisi. Ücretsizdir ve **API anahtarı gerektirmez**; bu yüzden depoda gizli bilgi yoktur.

İstek örneği: `GET https://api.mymemory.translated.net/get?q=merhaba&langpair=tr|en`

## Kurulum ve Çalıştırma

Gereksinim: Windows, .NET 8 SDK (veya ".NET masaüstü geliştirme" yüklü Visual Studio 2022) ve internet bağlantısı.

```bash
dotnet run
```

## Temel Özellikler

- Hazır listeden kaynak ve hedef dil seçimi (8 dil), tek tuşla dilleri değiştirme
- Asenkron istek: çeviri sürerken pencere donmaz
- Çeviriyi panoya kopyalama
- Çeviri geçmişini listeleme, dosyaya kaydetme, geri açma ve temizleme
- Boş veya uzun metin, bağlantı hatası, zaman aşımı ve servis hatası için anlaşılır mesajlar

## Sınıf Yapısı

| Sınıf | Görevi |
|---|---|
| `CeviriServisi` | API isteği, JSON çözümleme, hata dönüştürme |
| `CeviriHatasi` | Kullanıcıya gösterilecek hata türü |
| `GecmisDeposu` | Geçmişi JSON dosyasında saklama |
| `Dil`, `CeviriKaydi` | Veri sınıfları |
| `TranslatorForm` | Arayüz |

Geçmiş dosyası: `%LocalAppData%\YMH219-Translator\gecmis.json`

## Ekran Görüntüleri

**Çeviri ve geçmiş**

![Çeviri ve geçmiş](screenshots/ceviri.png)

**Servise ulaşılamadığında hata mesajı**

![Servise ulaşılamadığında hata mesajı](screenshots/baglanti-hatasi.png)

## Bilinen Sınırlamalar

- İnternet bağlantısı gerekir.
- Servis tek istekte en fazla 500 bayt kabul eder.
- Ücretsiz kullanımın günlük sınırı vardır.
- Yazılan metin MyMemory sunucularına gönderilir; kişisel veya gizli bilgi yazılmamalıdır.
- Otomatik dil algılama yoktur; çeviri kalitesi servise bağlıdır.
