using Translator.Models;
using Translator.Services;

namespace Translator;

/// <summary>Arayüz: dil seçimi, metin girişi ve çeviri sonucu.</summary>
public class TranslatorForm : Form
{
    private readonly CeviriServisi _servis = new();

    private readonly ComboBox _kaynakDil = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 150 };
    private readonly ComboBox _hedefDil = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 150 };
    private readonly Button _degistir = new() { Text = "⇄", AutoSize = true };
    private readonly Button _cevir = new() { Text = "Çevir", AutoSize = true };
    private readonly Button _temizle = new() { Text = "Temizle", AutoSize = true };
    private readonly Button _kopyala = new() { Text = "Çeviriyi Kopyala", AutoSize = true, Enabled = false };
    private readonly TextBox _metin = new() { Multiline = true, Dock = DockStyle.Fill, ScrollBars = ScrollBars.Vertical, PlaceholderText = "Çevrilecek metni yazın" };
    private readonly TextBox _sonuc = new() { Multiline = true, Dock = DockStyle.Fill, ScrollBars = ScrollBars.Vertical, ReadOnly = true, BackColor = Color.White };
    private readonly Label _durum = new() { Dock = DockStyle.Bottom, Height = 36, TextAlign = ContentAlignment.MiddleCenter };
    private readonly TableLayoutPanel _kutular = new() { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(6) };

    public TranslatorForm()
    {
        Text = "Çok Dilli Çeviri";
        ClientSize = new Size(820, 560);
        MinimumSize = new Size(700, 460);
        StartPosition = FormStartPosition.CenterScreen;

        _kaynakDil.Items.AddRange(Dil.Hepsi.ToArray());
        _hedefDil.Items.AddRange(Dil.Hepsi.ToArray());
        _kaynakDil.SelectedIndex = 0; // Türkçe
        _hedefDil.SelectedIndex = 1;  // İngilizce

        var ust = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(6) };
        ust.Controls.AddRange(new Control[] { _kaynakDil, _degistir, _hedefDil, _cevir, _temizle, _kopyala });

        _kutular.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        _kutular.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        _kutular.Controls.Add(_metin, 0, 0);
        _kutular.Controls.Add(_sonuc, 1, 0);

        // Dock sırası: son eklenen önce yerleşir
        Controls.Add(_kutular);
        Controls.Add(_durum);
        Controls.Add(ust);

        _cevir.Click += async (_, _) => await CevirAsync();
        _degistir.Click += (_, _) => DilleriDegistir();
        _temizle.Click += (_, _) => { _metin.Clear(); _sonuc.Clear(); _kopyala.Enabled = false; DurumYaz(""); };
        _kopyala.Click += (_, _) => { Clipboard.SetText(_sonuc.Text); DurumYaz("Çeviri panoya kopyalandı."); };
        FormClosed += (_, _) => _servis.Dispose();

        DurumYaz("Metni yazıp Çevir'e basın. Parola veya kişisel bilgi göndermeyin.");
    }

    // await sayesinde istek beklenirken pencere donmaz.
    private async Task CevirAsync()
    {
        var kaynak = (Dil)_kaynakDil.SelectedItem!;
        var hedef = (Dil)_hedefDil.SelectedItem!;
        string metin = _metin.Text;

        _cevir.Enabled = false;
        _kopyala.Enabled = false;
        _sonuc.Clear();
        DurumYaz("Çevriliyor...");

        try
        {
            string ceviri = await _servis.CevirAsync(metin, kaynak.Kod, hedef.Kod);
            if (IsDisposed) return; // beklerken pencere kapatılmış

            _sonuc.Text = ceviri;
            _kopyala.Enabled = true;
            DurumYaz($"{kaynak.Ad} → {hedef.Ad} çevirisi tamamlandı.");
        }
        catch (CeviriHatasi ex)
        {
            if (IsDisposed) return;
            DurumYaz(ex.Message, hata: true);
        }

        _cevir.Enabled = true;
    }

    private void DilleriDegistir()
    {
        (_kaynakDil.SelectedIndex, _hedefDil.SelectedIndex) = (_hedefDil.SelectedIndex, _kaynakDil.SelectedIndex);
        if (_sonuc.Text.Length > 0)
        {
            _metin.Text = _sonuc.Text;
            _sonuc.Clear();
            _kopyala.Enabled = false;
        }
    }

    private void DurumYaz(string mesaj, bool hata = false)
    {
        _durum.Text = mesaj;
        _durum.ForeColor = hata ? Color.White : Color.Black;
        _durum.BackColor = hata ? Color.Firebrick : Color.Gainsboro;
    }
}
