using System.Drawing.Imaging;
using YMH219_Translator.Models;
using YMH219_Translator.Services;

namespace YMH219_Translator;

public partial class MainForm : Form
{
    private readonly CeviriServisi _ceviriServisi;
    private readonly GecmisServisi _gecmisServisi;
    private readonly SesServisi _sesServisi;
    private readonly bool _otomatikEkranGoruntusuModu;

    public MainForm(bool otomatikEkranGoruntusuModu = false)
    {
        _otomatikEkranGoruntusuModu = otomatikEkranGoruntusuModu;
        _ceviriServisi = new CeviriServisi();
        _gecmisServisi = new GecmisServisi();
        _sesServisi = new SesServisi();

        InitializeComponent();

        DilleriYukle();
        KeyDown += MainForm_KeyDown;
        Shown += MainForm_Shown;
    }

    private void DilleriYukle()
    {
        foreach (var dil in DesteklenenDiller.Liste)
        {
            _cmbKaynakDil.Items.Add(dil);
            _cmbHedefDil.Items.Add(dil);
        }

        _cmbKaynakDil.SelectedIndex = 0; // Türkçe (tr)
        _cmbHedefDil.SelectedIndex = 1;  // İngilizce (en)
    }

    private async void MainForm_Shown(object? sender, EventArgs e)
    {
        _splitAna.SplitterDistance = 360;
        _gecmisServisi.Yukle();
        GecmisListesiniYenile();

        if (_otomatikEkranGoruntusuModu)
        {
            await OtomatikEkranGoruntuleriniUretAsync();
        }
    }

    private async void MainForm_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Control && e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            await CeviriYapAsync();
        }
    }

    private async Task CeviriYapAsync()
    {
        if (_cmbKaynakDil.SelectedItem is not DilSecenegi kaynakDil ||
            _cmbHedefDil.SelectedItem is not DilSecenegi hedefDil)
        {
            return;
        }

        string metin = _txtKaynakMetin.Text.Trim();
        if (string.IsNullOrWhiteSpace(metin))
        {
            HataBannerGoster("Lütfen çevirmek istediğiniz metni girin.");
            DurumGuncelle("Boş metin çevrilemez.", uyariMi: true);
            _txtKaynakMetin.Focus();
            return;
        }

        _pnlHataBanner.Visible = false;
        IslemDurumuAyarla(devamEdiyor: true);
        DurumGuncelle($"'{kaynakDil.Ad}' -> '{hedefDil.Ad}' çevirisi API'den bekleniyor (asenkron)...");

        CeviriSonucu sonuc = await _ceviriServisi.CevirAsync(metin, kaynakDil.Kod, hedefDil.Kod);

        IslemDurumuAyarla(devamEdiyor: false);
        _lblSure.Text = $"⏱️ Son İstek: {sonuc.SureMs} ms";

        if (!sonuc.Basarili)
        {
            HataBannerGoster(sonuc.HataMesaji ?? "Bilinmeyen çeviri hatası.");
            _lblHedefBilgi.Text = "Çeviri başarısız";
            DurumGuncelle("Çeviri başarısız oldu — hata ayrıntısı görüntülendi.", uyariMi: true);
            return;
        }

        _txtHedefMetin.Text = sonuc.CevrilenMetin;
        _lblHedefBilgi.Text = $"Eşleşme: %{sonuc.EslesmeOrani * 100:0} • {sonuc.CevrilenMetin.Length} karakter";
        DurumGuncelle($"Çeviri tamamlandı ({kaynakDil.Kod.ToUpperInvariant()} -> {hedefDil.Kod.ToUpperInvariant()}).");

        var kayit = new CeviriKaydi(kaynakDil.Kod, hedefDil.Kod, metin, sonuc.CevrilenMetin);
        _gecmisServisi.EkleVeKaydet(kayit);
        GecmisListesiniYenile();
    }

    private void IslemDurumuAyarla(bool devamEdiyor)
    {
        _btnCevir.Enabled = !devamEdiyor;
        _btnCevir.Text = devamEdiyor ? "⏳ Çevriliyor..." : "🔄 Çevir (Ctrl+Enter)";
        _progressBar.Visible = devamEdiyor;
        _cmbKaynakDil.Enabled = !devamEdiyor;
        _cmbHedefDil.Enabled = !devamEdiyor;
        _btnDilDegistir.Enabled = !devamEdiyor;
    }

    private void DilleriYerDegistir()
    {
        int kaynakIdx = _cmbKaynakDil.SelectedIndex;
        int hedefIdx = _cmbHedefDil.SelectedIndex;
        _cmbKaynakDil.SelectedIndex = hedefIdx;
        _cmbHedefDil.SelectedIndex = kaynakIdx;

        if (!string.IsNullOrWhiteSpace(_txtHedefMetin.Text))
        {
            _txtKaynakMetin.Text = _txtHedefMetin.Text;
            _txtHedefMetin.Clear();
        }
    }

    private void HazirDilSec(string kaynakKod, string hedefKod)
    {
        int kIdx = DesteklenenDiller.Liste.ToList().FindIndex(d => d.Kod == kaynakKod);
        int hIdx = DesteklenenDiller.Liste.ToList().FindIndex(d => d.Kod == hedefKod);
        if (kIdx >= 0) _cmbKaynakDil.SelectedIndex = kIdx;
        if (hIdx >= 0) _cmbHedefDil.SelectedIndex = hIdx;
        DurumGuncelle($"Dil çifti seçildi: {kaynakKod.ToUpperInvariant()} -> {hedefKod.ToUpperInvariant()}");
    }

    private void OrnekCumleYukle()
    {
        _txtKaynakMetin.Text = "Nesne tabanlı programlama dersi kapsamında asenkron API çağrıları ve JSON çözümleme öğreniyoruz.";
        HazirDilSec("tr", "en");
    }

    private void SesliOkuKomutu()
    {
        string metin = _txtHedefMetin.Text;
        if (!_sesServisi.SesliOku(metin, out string hata))
        {
            DurumGuncelle(hata, uyariMi: true);
            MessageBox.Show(hata, "Sesli Okuma", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        DurumGuncelle("Çevrilen metin sesli okunuyor...");
    }

    private void KopyalaKomutu()
    {
        if (string.IsNullOrWhiteSpace(_txtHedefMetin.Text))
        {
            DurumGuncelle("Kopyalanacak çeviri metni yok.", uyariMi: true);
            return;
        }
        Clipboard.SetText(_txtHedefMetin.Text);
        DurumGuncelle("Çeviri sonucu panoya kopyalandı.");
    }

    private void GecmisListesiniYenile()
    {
        _lstGecmis.BeginUpdate();
        _lstGecmis.Items.Clear();
        foreach (var kayit in _gecmisServisi.Kayitlar)
        {
            _lstGecmis.Items.Add(kayit);
        }
        _lstGecmis.EndUpdate();
        _lblGecmisSayac.Text = $"🕘 Çeviri Geçmişi ({_gecmisServisi.Kayitlar.Count} kayıt) — Çift tıklayarak yükleyebilirsiniz";
    }

    private void LstGecmis_DoubleClick(object? sender, EventArgs e)
    {
        if (_lstGecmis.SelectedItem is not CeviriKaydi secili)
        {
            return;
        }

        HazirDilSec(secili.KaynakDil, secili.HedefDil);
        _txtKaynakMetin.Text = secili.KaynakMetin;
        _txtHedefMetin.Text = secili.CevrilenMetin;
        _pnlHataBanner.Visible = false;
        DurumGuncelle("Seçili geçmiş kaydı editöre yüklendi.");
    }

    private void GecmisTxtDisaAktarDialog()
    {
        if (_gecmisServisi.Kayitlar.Count == 0)
        {
            MessageBox.Show("Dışa aktarılacak çeviri geçmişi bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Çeviri Geçmişini Düz Metin (.txt) Olarak Kaydet",
            Filter = "Metin Dosyası (*.txt)|*.txt",
            FileName = $"ceviri_gecmisi_{DateTime.Now:yyyyMMdd}.txt"
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            _gecmisServisi.TxtOlarakDisaAktar(dialog.FileName);
            DurumGuncelle($"Çeviri geçmişi dışa aktarıldı -> {Path.GetFileName(dialog.FileName)}");
        }
    }

    private void GecmisTemizleKomutu()
    {
        if (_gecmisServisi.Kayitlar.Count == 0) return;

        var onay = MessageBox.Show("Tüm çeviri geçmişini silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (onay == DialogResult.Yes)
        {
            _gecmisServisi.TemizleVeKaydet();
            GecmisListesiniYenile();
            DurumGuncelle("Çeviri geçmişi temizlendi.");
        }
    }

    private void CevrimdisiModDegisti()
    {
        _ceviriServisi.CevrimdisiTestModu = _menuCevrimdisiMod.Checked;
        if (_ceviriServisi.CevrimdisiTestModu)
        {
            _lblBaglantiRozet.Text = "🔴 Çevrimdışı Test Modu";
            _lblBaglantiRozet.BackColor = Color.FromArgb(153, 27, 27);
            _lblBaglantiRozet.ForeColor = Color.FromArgb(254, 226, 226);
            DurumGuncelle("Çevrimdışı test modu aktif — bir sonraki çeviri isteğinde ağ hatası simüle edilecek.", uyariMi: true);
        }
        else
        {
            _lblBaglantiRozet.Text = "🟢 Çevrimiçi Mod";
            _lblBaglantiRozet.BackColor = Color.FromArgb(22, 101, 52);
            _lblBaglantiRozet.ForeColor = Color.FromArgb(220, 252, 231);
            _pnlHataBanner.Visible = false;
            DurumGuncelle("Çevrimiçi mod etkinleştirildi.");
        }
    }

    private void HataBannerGoster(string mesaj)
    {
        _lblHataBanner.Text = $"⚠️ {mesaj.Replace("\n", " ")}";
        _pnlHataBanner.Visible = true;
    }

    private void DurumGuncelle(string mesaj, bool uyariMi = false)
    {
        _lblDurum.Text = $"{(uyariMi ? "⚠️" : "✅")} [{DateTime.Now:HH:mm:ss}] {mesaj}";
        _lblDurum.ForeColor = uyariMi ? Color.FromArgb(185, 28, 28) : Color.FromArgb(30, 41, 59);
    }

    private void HakkindaGoster()
    {
        MessageBox.Show(
            "YMH219 — Çok Dilli Sözlük ve Çeviri Uygulaması (API)\n\n" +
            "• Öğrenci: Fatih Mehmet Albayrak (250542001)\n" +
            "• API: MyMemory Translation API (ücretsiz, anahtarsız)\n" +
            "• Özellikler: Asenkron HttpClient (async/await), System.Text.Json çözümleme, " +
            "Çeviri Geçmişi (JSON/.TXT), Sesli Okuma (SAPI), Çevrimdışı Ağ Hatası Yönetimi",
            "Uygulama Hakkında",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private async Task OtomatikEkranGoruntuleriniUretAsync()
    {
        try
        {
            string projeKoku = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", ".."));
            string goruntuKlasoru = Path.Combine(projeKoku, "screenshots");
            Directory.CreateDirectory(goruntuKlasoru);

            // 1. Ekran Görüntüsü: Canlı API ile başarılı çeviri + geçmiş kaydı
            HazirDilSec("tr", "en");
            _txtKaynakMetin.Text = "Merhaba! Nesne tabanlı programlama dersi kapsamında asenkron çeviri uygulaması geliştiriyoruz.";
            await CeviriYapAsync();

            // Eğer canlı ağ erişimi yoksa (ör. sandbox), ikinci dil çifti yerine mevcut durumu göster
            if (_txtHedefMetin.Text.Length > 0)
            {
                HazirDilSec("en", "de");
                _txtKaynakMetin.Text = "Object-oriented programming makes software modular and maintainable.";
                await CeviriYapAsync();
            }

            Application.DoEvents();
            await Task.Delay(250);
            FormuPngOlarakKaydet(Path.Combine(goruntuKlasoru, "01_canli_ceviri_ve_gecmis.png"));

            // 2. Ekran Görüntüsü: Çevrimdışı / Ağ hatası durumu yönetimi
            _menuCevrimdisiMod.Checked = true;
            HazirDilSec("tr", "fr");
            _txtKaynakMetin.Text = "İnternet bağlantısı kesildiğinde uygulama çökmeden hata mesajı gösterir.";
            await CeviriYapAsync();

            Application.DoEvents();
            await Task.Delay(250);
            FormuPngOlarakKaydet(Path.Combine(goruntuKlasoru, "02_cevrimdisi_ag_hatasi_yonetimi.png"));
        }
        finally
        {
            Close();
        }
    }

    private void FormuPngOlarakKaydet(string dosyaYolu)
    {
        using var bmp = new Bitmap(Width, Height);
        DrawToBitmap(bmp, new Rectangle(0, 0, Width, Height));
        bmp.Save(dosyaYolu, ImageFormat.Png);
    }
}
