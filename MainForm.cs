using System.Drawing.Drawing2D;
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
    private bool _koyuTemaAktif;
    private bool _gecmisDaraltildi;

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
        _splitAna.SplitterDistance = 395;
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
            _lstAlternatifler.Items.Clear();
            DurumGuncelle("Çeviri başarısız oldu — hata ayrıntısı görüntülendi.", uyariMi: true);
            return;
        }

        _txtHedefMetin.Text = sonuc.CevrilenMetin;
        _lblHedefBilgi.Text = $"Eşleşme: %{sonuc.EslesmeOrani * 100:0} • {sonuc.CevrilenMetin.Length} karakter";
        DurumGuncelle($"Çeviri tamamlandı ({kaynakDil.Kod.ToUpperInvariant()} -> {hedefDil.Kod.ToUpperInvariant()}).");

        _lstAlternatifler.Items.Clear();
        foreach (var alt in sonuc.Alternatifler)
        {
            _lstAlternatifler.Items.Add(alt);
        }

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
            _lstAlternatifler.Items.Clear();
        }
    }

    private void HedefDilSec(string hedefKod)
    {
        int hIdx = DesteklenenDiller.Liste.ToList().FindIndex(d => d.Kod == hedefKod);
        if (hIdx >= 0)
        {
            _cmbHedefDil.SelectedIndex = hIdx;
            DurumGuncelle($"Hedef dil hızlı seçildi: {DesteklenenDiller.Liste[hIdx].Ad}");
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

    private void YaziBoyutuDegistir(float delta)
    {
        float yeniBoyut = Math.Clamp(_txtKaynakMetin.Font.Size + delta, 8.5f, 20f);
        _txtKaynakMetin.Font = new Font("Segoe UI", yeniBoyut);
        _txtHedefMetin.Font = new Font("Segoe UI", yeniBoyut);
        DurumGuncelle($"Yazı boyutu ayarlandı: {yeniBoyut:0.#} pt");
    }

    private void LstAlternatifler_DoubleClick(object? sender, EventArgs e)
    {
        if (_lstAlternatifler.SelectedItem is AlternatifCeviri alt)
        {
            _txtHedefMetin.Text = alt.Ceviri;
            DurumGuncelle($"Alternatif çeviri uygulandı (Eşleşme: %{alt.Eslesme * 100:0}).");
        }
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

    private void GecmisPanelDaraltAc()
    {
        _gecmisDaraltildi = !_gecmisDaraltildi;
        if (_gecmisDaraltildi)
        {
            _splitAna.SplitterDistance = _splitAna.Height - 95;
            _btnGecmisGizle.Text = "▸ Genişlet";
        }
        else
        {
            _splitAna.SplitterDistance = 395;
            _btnGecmisGizle.Text = "▾ Daralt";
        }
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

    private void UstteTutDegistir(bool aktif)
    {
        TopMost = aktif;
        _btnUstteTut.BackColor = aktif ? Color.FromArgb(37, 99, 235) : Color.FromArgb(51, 65, 85);
        _btnUstteTut.Text = aktif ? "📌 Sabitlendi" : "📌 Sabitle";
        DurumGuncelle(aktif ? "Pencere her zaman üstte tutuluyor." : "Pencere sabitlemesi kaldırıldı.");
    }

    private void TemaDegistir(bool koyu)
    {
        _koyuTemaAktif = koyu;

        Color formArka = koyu ? Color.FromArgb(15, 23, 42) : Color.FromArgb(241, 245, 249);
        Color kartArka = koyu ? Color.FromArgb(30, 41, 59) : Color.White;
        Color girdiArka = koyu ? Color.FromArgb(15, 23, 42) : Color.FromArgb(248, 250, 252);
        Color hedefArka = koyu ? Color.FromArgb(17, 24, 39) : Color.FromArgb(240, 249, 255);
        Color yaziAna = koyu ? Color.FromArgb(241, 245, 249) : Color.FromArgb(15, 23, 42);
        Color yaziAlt = koyu ? Color.FromArgb(148, 163, 184) : Color.FromArgb(71, 85, 105);
        Color barArka = koyu ? Color.FromArgb(30, 41, 59) : Color.White;
        Color statusArka = koyu ? Color.FromArgb(30, 41, 59) : Color.FromArgb(226, 232, 240);

        BackColor = formArka;
        _splitAna.BackColor = koyu ? Color.FromArgb(51, 65, 85) : Color.FromArgb(226, 232, 240);
        _dilBarPanel.BackColor = barArka;
        _solKart.BackColor = kartArka;
        _sagKart.BackColor = kartArka;
        _altPanelContainer.BackColor = kartArka;
        _statusStrip.BackColor = statusArka;

        _menuStrip.BackColor = kartArka;
        _menuStrip.ForeColor = yaziAna;

        _lblKaynakBaslik.ForeColor = yaziAna;
        _lblHedefBaslik.ForeColor = koyu ? Color.FromArgb(147, 197, 253) : Color.FromArgb(30, 58, 138);
        _lblAlternatifBaslik.ForeColor = yaziAlt;
        _lblGecmisSayac.ForeColor = yaziAna;
        _lblSure.ForeColor = yaziAlt;

        _txtKaynakMetin.BackColor = girdiArka;
        _txtKaynakMetin.ForeColor = yaziAna;
        _txtHedefMetin.BackColor = hedefArka;
        _txtHedefMetin.ForeColor = yaziAna;

        _lstAlternatifler.BackColor = girdiArka;
        _lstAlternatifler.ForeColor = yaziAna;
        _lstGecmis.BackColor = girdiArka;
        _lstGecmis.Invalidate();

        _btnTema.Text = koyu ? "☀️ Açık" : "🌙 Koyu";
        _btnTema.BackColor = koyu ? Color.FromArgb(217, 119, 6) : Color.FromArgb(51, 65, 85);

        DurumGuncelle(koyu ? "Koyu tema (Dark Mode) etkinleştirildi." : "Açık tema etkinleştirildi.");
    }

    private void CevrimdisiModDegisti()
    {
        _ceviriServisi.CevrimdisiTestModu = _menuCevrimdisiMod.Checked;
        if (_ceviriServisi.CevrimdisiTestModu)
        {
            _lblBaglantiRozet.Text = "🔴 Çevrimdışı Test";
            _lblBaglantiRozet.BackColor = Color.FromArgb(153, 27, 27);
            _lblBaglantiRozet.ForeColor = Color.FromArgb(254, 226, 226);
            DurumGuncelle("Çevrimdışı test modu aktif — bir sonraki çeviri isteğinde ağ hatası simüle edilecek.", uyariMi: true);
        }
        else
        {
            _lblBaglantiRozet.Text = "🟢 Çevrimiçi";
            _lblBaglantiRozet.BackColor = Color.FromArgb(22, 101, 52);
            _lblBaglantiRozet.ForeColor = Color.FromArgb(220, 252, 231);
            _pnlHataBanner.Visible = false;
            DurumGuncelle("Çevrimiçi mod etkinleştirildi.");
        }
    }

    private void LstGecmis_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= _lstGecmis.Items.Count) return;
        if (_lstGecmis.Items[e.Index] is not CeviriKaydi kayit) return;

        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        bool secili = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
        Color zeminRenk = _koyuTemaAktif ? Color.FromArgb(15, 23, 42) : Color.FromArgb(248, 250, 252);
        using (var zemin = new SolidBrush(zeminRenk))
        {
            g.FillRectangle(zemin, e.Bounds);
        }

        Rectangle kart = new Rectangle(e.Bounds.X + 4, e.Bounds.Y + 3, e.Bounds.Width - 8, e.Bounds.Height - 6);
        Color kartArka = secili
            ? (_koyuTemaAktif ? Color.FromArgb(30, 58, 138) : Color.FromArgb(219, 234, 254))
            : (_koyuTemaAktif ? Color.FromArgb(30, 41, 59) : Color.White);
        Color kenarlik = secili
            ? Color.FromArgb(59, 130, 246)
            : (_koyuTemaAktif ? Color.FromArgb(51, 65, 85) : Color.FromArgb(226, 232, 240));

        using (var firca = new SolidBrush(kartArka))
        using (var kalem = new Pen(kenarlik, secili ? 1.5f : 1f))
        {
            g.FillRectangle(firca, kart);
            g.DrawRectangle(kalem, kart);
        }

        // Dil Çifti Rozeti
        string rozetMetin = $"{kayit.KaynakDil.ToUpperInvariant()} → {kayit.HedefDil.ToUpperInvariant()}";
        using var rozetFont = new Font("Segoe UI", 8F, FontStyle.Bold);
        SizeF rozetBoyut = g.MeasureString(rozetMetin, rozetFont);
        Rectangle rozetKutu = new Rectangle(kart.X + 10, kart.Y + 7, (int)rozetBoyut.Width + 10, 18);
        using (var rozetArka = new SolidBrush(Color.FromArgb(37, 99, 235)))
        using (var rozetYazi = new SolidBrush(Color.White))
        {
            g.FillRectangle(rozetArka, rozetKutu);
            g.DrawString(rozetMetin, rozetFont, rozetYazi, rozetKutu.X + 5, rozetKutu.Y + 2);
        }

        // Saat Damgası
        string saat = kayit.Tarih.ToString("dd.MM.yyyy HH:mm:ss");
        using var saatFont = new Font("Segoe UI", 8F);
        SizeF saatBoyut = g.MeasureString(saat, saatFont);
        Color saatRenk = _koyuTemaAktif ? Color.FromArgb(148, 163, 184) : Color.FromArgb(100, 116, 139);
        using (var saatFirca = new SolidBrush(saatRenk))
        {
            g.DrawString(saat, saatFont, saatFirca, kart.Right - saatBoyut.Width - 10, kart.Y + 7);
        }

        // Kaynak -> Çeviri satırı
        string icerikMetin = $"{kayit.KaynakMetin}   ⇒   {kayit.CevrilenMetin}";
        using var icerikFont = new Font("Segoe UI", 9F);
        Rectangle metinAlan = new Rectangle(kart.X + 10, kart.Y + 28, kart.Width - 20, 18);
        Color metinRenk = _koyuTemaAktif ? Color.FromArgb(241, 245, 249) : Color.FromArgb(30, 41, 59);
        TextRenderer.DrawText(g, icerikMetin, icerikFont, metinAlan, metinRenk, TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
    }

    private void HataBannerGoster(string mesaj)
    {
        _lblHataBanner.Text = $"⚠️ {mesaj.Replace("\n", " ")}";
        _pnlHataBanner.Visible = true;
    }

    private void DurumGuncelle(string mesaj, bool uyariMi = false)
    {
        _lblDurum.Text = $"{(uyariMi ? "⚠️" : "✅")} [{DateTime.Now:HH:mm:ss}] {mesaj}";
        _lblDurum.ForeColor = uyariMi
            ? Color.FromArgb(220, 38, 38)
            : (_koyuTemaAktif ? Color.FromArgb(241, 245, 249) : Color.FromArgb(30, 41, 59));
    }

    private void HakkindaGoster()
    {
        MessageBox.Show(
            "YMH219 — Çok Dilli Sözlük ve Çeviri Uygulaması (API)\n\n" +
            "• Öğrenci: Fatih Mehmet Albayrak (250542001)\n" +
            "• API: MyMemory Translation API (ücretsiz, anahtarsız)\n" +
            "• Özellikler: Asenkron HttpClient (async/await), System.Text.Json çözümleme, " +
            "Alternatif Anlamlar (matches), Koyu/Açık Tema, Özel Çizimli Geçmiş Kartları, Sesli Okuma (SAPI)",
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

            // 1. Ekran Görüntüsü: Canlı API çevirisi + alternatif anlamlar + özel çizimli geçmiş kartları
            HazirDilSec("tr", "en");
            _txtKaynakMetin.Text = "Merhaba! Nesne tabanlı programlama dersi kapsamında asenkron çeviri uygulaması geliştiriyoruz.";
            await CeviriYapAsync();

            HazirDilSec("en", "de");
            _txtKaynakMetin.Text = "Object-oriented programming makes software modular and maintainable.";
            await CeviriYapAsync();

            Application.DoEvents();
            await Task.Delay(250);
            FormuPngOlarakKaydet(Path.Combine(goruntuKlasoru, "01_canli_ceviri_ve_gecmis.png"));

            // 2. Ekran Görüntüsü: Koyu Tema (Dark Mode) + Çevrimdışı ağ hatası yönetimi
            _menuKoyuTema.Checked = true;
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
