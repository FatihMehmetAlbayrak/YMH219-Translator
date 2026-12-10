#nullable enable
using System.Drawing;
using System.Windows.Forms;

namespace YMH219_Translator;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    private MenuStrip _menuStrip = null!;
    private ToolStripMenuItem _menuDosya = null!;
    private ToolStripMenuItem _menuGecmisTxtDisaAktar = null!;
    private ToolStripMenuItem _menuGecmisTemizle = null!;
    private ToolStripMenuItem _menuCikis = null!;

    private ToolStripMenuItem _menuDiller = null!;
    private ToolStripMenuItem _menuDilTrEn = null!;
    private ToolStripMenuItem _menuDilEnTr = null!;
    private ToolStripMenuItem _menuDilTrDe = null!;
    private ToolStripMenuItem _menuDilTrFr = null!;
    private ToolStripMenuItem _menuDilTrEs = null!;

    private ToolStripMenuItem _menuTestVeYardim = null!;
    private ToolStripMenuItem _menuCevrimdisiMod = null!;
    private ToolStripMenuItem _menuKoyuTema = null!;
    private ToolStripMenuItem _menuUstteTut = null!;
    private ToolStripMenuItem _menuHakkinda = null!;

    private Panel _headerPanel = null!;
    private Label _lblBaslik = null!;
    private Label _lblAltBaslik = null!;
    private Button _btnTema = null!;
    private Button _btnUstteTut = null!;
    private Label _lblApiRozet = null!;
    private Label _lblBaglantiRozet = null!;

    private Panel _dilBarPanel = null!;
    private ComboBox _cmbKaynakDil = null!;
    private Button _btnDilDegistir = null!;
    private ComboBox _cmbHedefDil = null!;
    private Button _btnCevir = null!;
    private FlowLayoutPanel _pnlHizliCipler = null!;
    private ProgressBar _progressBar = null!;

    private SplitContainer _splitAna = null!;

    // Üst: Çeviri editörleri (Kaynak <-> Hedef)
    private Panel _solKart = null!;
    private Panel _sagKart = null!;
    private Label _lblKaynakBaslik = null!;
    private Label _lblHedefBaslik = null!;
    private Label _lblAlternatifBaslik = null!;
    private TextBox _txtKaynakMetin = null!;
    private TextBox _txtHedefMetin = null!;
    private ListBox _lstAlternatifler = null!;
    private Label _lblKaynakSayac = null!;
    private Label _lblHedefBilgi = null!;
    private Button _btnYaziBuyut = null!;
    private Button _btnYaziKucult = null!;
    private Button _btnKaynakTemizle = null!;
    private Button _btnOrnekMetin = null!;
    private Button _btnSesliOku = null!;
    private Button _btnKopyala = null!;

    // Alt: Çeviri Geçmişi ve Hata Bildirim Alanı
    private Panel _altPanelContainer = null!;
    private Panel _pnlHataBanner = null!;
    private Label _lblHataBanner = null!;
    private ListBox _lstGecmis = null!;
    private Label _lblGecmisSayac = null!;
    private Button _btnGecmisGizle = null!;
    private Button _btnGecmisDisaAktar = null!;
    private Button _btnGecmisTemizle = null!;

    private StatusStrip _statusStrip = null!;
    private ToolStripStatusLabel _lblDurum = null!;
    private ToolStripStatusLabel _lblSure = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        SuspendLayout();

        Text = "YMH219 — Çok Dilli Sözlük ve Çeviri Uygulaması (MyMemory Web API)";
        Size = new Size(1180, 820);
        MinimumSize = new Size(980, 680);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(241, 245, 249);
        Font = new Font("Segoe UI", 9.5F);
        KeyPreview = true;

        OlusturMenuStrip();
        OlusturHeaderPanel();
        OlusturDilBarPanel();
        OlusturStatusStrip();
        OlusturAnaIcerik();

        Controls.Add(_splitAna);
        Controls.Add(_dilBarPanel);
        Controls.Add(_headerPanel);
        Controls.Add(_menuStrip);
        Controls.Add(_statusStrip);
        MainMenuStrip = _menuStrip;

        ResumeLayout(false);
        PerformLayout();
    }

    private void OlusturMenuStrip()
    {
        _menuStrip = new MenuStrip
        {
            BackColor = Color.White,
            ForeColor = Color.FromArgb(30, 41, 59),
            Font = new Font("Segoe UI Semibold", 9.25F),
            Padding = new Padding(8, 3, 0, 3)
        };

        _menuDosya = new ToolStripMenuItem("📁 &Dosya");
        _menuGecmisTxtDisaAktar = new ToolStripMenuItem("📄 Çeviri Geçmişini .TXT Olarak Dışa Aktar...", null, (_, _) => GecmisTxtDisaAktarDialog());
        _menuGecmisTemizle = new ToolStripMenuItem("🗑️ Çeviri Geçmişini Temizle", null, (_, _) => GecmisTemizleKomutu());
        _menuCikis = new ToolStripMenuItem("🚪 Çıkış", null, (_, _) => Close());
        _menuDosya.DropDownItems.AddRange(new ToolStripItem[]
        {
            _menuGecmisTxtDisaAktar,
            _menuGecmisTemizle,
            new ToolStripSeparator(),
            _menuCikis
        });

        _menuDiller = new ToolStripMenuItem("🌐 &Hazır Dil Çiftleri");
        _menuDilTrEn = new ToolStripMenuItem("🇹🇷 Türkçe → 🇬🇧 İngilizce", null, (_, _) => HazirDilSec("tr", "en"));
        _menuDilEnTr = new ToolStripMenuItem("🇬🇧 İngilizce → 🇹🇷 Türkçe", null, (_, _) => HazirDilSec("en", "tr"));
        _menuDilTrDe = new ToolStripMenuItem("🇹🇷 Türkçe → 🇩🇪 Almanca", null, (_, _) => HazirDilSec("tr", "de"));
        _menuDilTrFr = new ToolStripMenuItem("🇹🇷 Türkçe → 🇫🇷 Fransızca", null, (_, _) => HazirDilSec("tr", "fr"));
        _menuDilTrEs = new ToolStripMenuItem("🇹🇷 Türkçe → 🇪🇸 İspanyolca", null, (_, _) => HazirDilSec("tr", "es"));
        _menuDiller.DropDownItems.AddRange(new ToolStripItem[]
        {
            _menuDilTrEn,
            _menuDilEnTr,
            _menuDilTrDe,
            _menuDilTrFr,
            _menuDilTrEs
        });

        _menuTestVeYardim = new ToolStripMenuItem("🛠️ &Görünüm, Ağ & Yardım");
        _menuKoyuTema = new ToolStripMenuItem("🌙 Koyu Tema (Dark Mode)")
        {
            CheckOnClick = true,
            Checked = false
        };
        _menuKoyuTema.CheckedChanged += (_, _) => TemaDegistir(_menuKoyuTema.Checked);

        _menuUstteTut = new ToolStripMenuItem("📌 Pencereyi Her Zaman Üstte Tut")
        {
            CheckOnClick = true,
            Checked = false
        };
        _menuUstteTut.CheckedChanged += (_, _) => UstteTutDegistir(_menuUstteTut.Checked);

        _menuCevrimdisiMod = new ToolStripMenuItem("📡 Çevrimdışı (Ağ Hatası) Test Modu")
        {
            CheckOnClick = true,
            Checked = false
        };
        _menuCevrimdisiMod.CheckedChanged += (_, _) => CevrimdisiModDegisti();
        _menuHakkinda = new ToolStripMenuItem("ℹ️ Uygulama Hakkında", null, (_, _) => HakkindaGoster());
        _menuTestVeYardim.DropDownItems.AddRange(new ToolStripItem[]
        {
            _menuKoyuTema,
            _menuUstteTut,
            new ToolStripSeparator(),
            _menuCevrimdisiMod,
            new ToolStripSeparator(),
            _menuHakkinda
        });

        _menuStrip.Items.AddRange(new ToolStripItem[] { _menuDosya, _menuDiller, _menuTestVeYardim });
    }

    private void OlusturHeaderPanel()
    {
        _headerPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 68,
            BackColor = Color.FromArgb(15, 23, 42),
            Padding = new Padding(16, 10, 16, 10)
        };

        _lblBaslik = new Label
        {
            Text = "🌍 YMH219 — Çok Dilli Sözlük ve Çeviri Uygulaması",
            Font = new Font("Segoe UI", 13.75F, FontStyle.Bold),
            ForeColor = Color.White,
            AutoSize = true,
            Location = new Point(16, 9)
        };

        _lblAltBaslik = new Label
        {
            Text = "Asenkron HttpClient • System.Text.Json • MyMemory API • Alternatif Anlamlar • Koyu/Açık Tema",
            Font = new Font("Segoe UI", 8.5F),
            ForeColor = Color.FromArgb(148, 163, 184),
            AutoSize = true,
            Location = new Point(18, 40)
        };

        var rozetFlow = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            WrapContents = false,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 8, 0, 0)
        };

        _btnTema = new Button
        {
            Text = "🌙 Koyu",
            Size = new Size(86, 30),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(51, 65, 85),
            ForeColor = Color.White,
            Font = new Font("Segoe UI Semibold", 8.75F),
            Margin = new Padding(0, 0, 6, 0),
            Cursor = Cursors.Hand
        };
        _btnTema.FlatAppearance.BorderSize = 0;
        _btnTema.Click += (_, _) => _menuKoyuTema.Checked = !_menuKoyuTema.Checked;

        _btnUstteTut = new Button
        {
            Text = "📌 Sabitle",
            Size = new Size(92, 30),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(51, 65, 85),
            ForeColor = Color.White,
            Font = new Font("Segoe UI Semibold", 8.75F),
            Margin = new Padding(0, 0, 6, 0),
            Cursor = Cursors.Hand
        };
        _btnUstteTut.FlatAppearance.BorderSize = 0;
        _btnUstteTut.Click += (_, _) => _menuUstteTut.Checked = !_menuUstteTut.Checked;

        _lblApiRozet = new Label
        {
            Text = "🔌 MyMemory API",
            Font = new Font("Segoe UI Semibold", 8.75F),
            ForeColor = Color.FromArgb(224, 242, 254),
            BackColor = Color.FromArgb(30, 58, 138),
            AutoSize = true,
            Padding = new Padding(9, 6, 9, 6),
            Margin = new Padding(0, 1, 6, 1)
        };

        _lblBaglantiRozet = new Label
        {
            Text = "🟢 Çevrimiçi",
            Font = new Font("Segoe UI Semibold", 8.75F),
            ForeColor = Color.FromArgb(220, 252, 231),
            BackColor = Color.FromArgb(22, 101, 52),
            AutoSize = true,
            Padding = new Padding(9, 6, 9, 6),
            Margin = new Padding(0, 1, 0, 1),
            Cursor = Cursors.Hand
        };
        _lblBaglantiRozet.Click += (_, _) => _menuCevrimdisiMod.Checked = !_menuCevrimdisiMod.Checked;

        rozetFlow.Controls.Add(_btnTema);
        rozetFlow.Controls.Add(_btnUstteTut);
        rozetFlow.Controls.Add(_lblApiRozet);
        rozetFlow.Controls.Add(_lblBaglantiRozet);

        _headerPanel.Controls.Add(rozetFlow);
        _headerPanel.Controls.Add(_lblBaslik);
        _headerPanel.Controls.Add(_lblAltBaslik);
    }

    private void OlusturDilBarPanel()
    {
        _dilBarPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 96,
            BackColor = Color.White,
            Padding = new Padding(14, 10, 14, 6)
        };

        var ustLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2
        };
        ustLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        ustLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));

        var barTablo = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 6,
            RowCount = 1
        };
        barTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 86F));
        barTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
        barTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 52F));
        barTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 82F));
        barTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
        barTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24F));

        var lblKaynak = new Label
        {
            Text = "Kaynak Dil:",
            Font = new Font("Segoe UI Semibold", 9.5F),
            ForeColor = Color.FromArgb(51, 65, 85),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };

        _cmbKaynakDil = new ComboBox
        {
            Dock = DockStyle.Fill,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 10F),
            Margin = new Padding(0, 6, 4, 4)
        };

        _btnDilDegistir = new Button
        {
            Text = "⇄",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(241, 245, 249),
            ForeColor = Color.FromArgb(30, 64, 175),
            Margin = new Padding(2, 4, 6, 4),
            Cursor = Cursors.Hand
        };
        _btnDilDegistir.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        _btnDilDegistir.Click += (_, _) => DilleriYerDegistir();

        var lblHedef = new Label
        {
            Text = "Hedef Dil:",
            Font = new Font("Segoe UI Semibold", 9.5F),
            ForeColor = Color.FromArgb(51, 65, 85),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };

        _cmbHedefDil = new ComboBox
        {
            Dock = DockStyle.Fill,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 10F),
            Margin = new Padding(0, 6, 10, 4)
        };

        _btnCevir = new Button
        {
            Text = "🔄 Çevir (Ctrl+Enter)",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI Semibold", 10F),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(37, 99, 235),
            ForeColor = Color.White,
            Margin = new Padding(4, 3, 0, 3),
            Cursor = Cursors.Hand
        };
        _btnCevir.FlatAppearance.BorderSize = 0;
        _btnCevir.Click += async (_, _) => await CeviriYapAsync();

        barTablo.Controls.Add(lblKaynak, 0, 0);
        barTablo.Controls.Add(_cmbKaynakDil, 1, 0);
        barTablo.Controls.Add(_btnDilDegistir, 2, 0);
        barTablo.Controls.Add(lblHedef, 3, 0);
        barTablo.Controls.Add(_cmbHedefDil, 4, 0);
        barTablo.Controls.Add(_btnCevir, 5, 0);

        // Hızlı Hedef Dil Çipleri
        _pnlHizliCipler = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = false,
            Padding = new Padding(0, 3, 0, 0),
            BackColor = Color.Transparent
        };

        var lblCipBaslik = new Label
        {
            Text = "Hızlı Hedef Dil:",
            Font = new Font("Segoe UI Semibold", 8.5F),
            ForeColor = Color.FromArgb(100, 116, 139),
            AutoSize = true,
            Margin = new Padding(0, 4, 8, 0)
        };
        _pnlHizliCipler.Controls.Add(lblCipBaslik);

        var hizliDiller = new (string Kod, string Etiket)[]
        {
            ("en", "🇬🇧 İngilizce"),
            ("de", "🇩🇪 Almanca"),
            ("fr", "🇫🇷 Fransızca"),
            ("es", "🇪🇸 İspanyolca"),
            ("tr", "🇹🇷 Türkçe"),
            ("ja", "🇯🇵 Japonca")
        };

        foreach (var (kod, etiket) in hizliDiller)
        {
            var cipBtn = new Button
            {
                Text = etiket,
                AutoSize = true,
                Height = 24,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(241, 245, 249),
                ForeColor = Color.FromArgb(51, 65, 85),
                Font = new Font("Segoe UI", 8.25F),
                Padding = new Padding(6, 0, 6, 0),
                Margin = new Padding(0, 0, 6, 0),
                Cursor = Cursors.Hand
            };
            cipBtn.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            string hedefKod = kod;
            cipBtn.Click += (_, _) => HedefDilSec(hedefKod);
            _pnlHizliCipler.Controls.Add(cipBtn);
        }

        _progressBar = new ProgressBar
        {
            Dock = DockStyle.Bottom,
            Height = 4,
            Style = ProgressBarStyle.Marquee,
            MarqueeAnimationSpeed = 25,
            Visible = false
        };

        ustLayout.Controls.Add(barTablo, 0, 0);
        ustLayout.Controls.Add(_pnlHizliCipler, 0, 1);

        _dilBarPanel.Controls.Add(ustLayout);
        _dilBarPanel.Controls.Add(_progressBar);
    }

    private void OlusturAnaIcerik()
    {
        _splitAna = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Horizontal,
            SplitterDistance = 395,
            SplitterWidth = 8,
            BackColor = Color.FromArgb(226, 232, 240),
            Padding = new Padding(12)
        };

        OlusturUstCeviriPanelleri(_splitAna.Panel1);
        OlusturAltGecmisPaneli(_splitAna.Panel2);
    }

    private void OlusturUstCeviriPanelleri(SplitterPanel ustPanel)
    {
        var tablo = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent
        };
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

        // Sol Kart: Kaynak Metin
        _solKart = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(12),
            Margin = new Padding(0, 0, 6, 0)
        };

        var solLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3
        };
        solLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        solLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        solLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));

        var solHeader = new Panel { Dock = DockStyle.Fill };
        _lblKaynakBaslik = new Label
        {
            Text = "✍️ Kaynak Metin",
            Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 41, 59),
            Dock = DockStyle.Left,
            AutoSize = true,
            Padding = new Padding(0, 4, 0, 0)
        };

        var fontFlow = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            WrapContents = false
        };
        _btnYaziKucult = OlusturKucukButon("A-", Color.FromArgb(241, 245, 249), Color.FromArgb(51, 65, 85), 38);
        _btnYaziKucult.Click += (_, _) => YaziBoyutuDegistir(-1f);
        _btnYaziBuyut = OlusturKucukButon("A+", Color.FromArgb(241, 245, 249), Color.FromArgb(51, 65, 85), 38);
        _btnYaziBuyut.Click += (_, _) => YaziBoyutuDegistir(1f);
        fontFlow.Controls.Add(_btnYaziKucult);
        fontFlow.Controls.Add(_btnYaziBuyut);
        solHeader.Controls.Add(_lblKaynakBaslik);
        solHeader.Controls.Add(fontFlow);

        _txtKaynakMetin = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            Font = new Font("Segoe UI", 11F),
            BackColor = Color.FromArgb(248, 250, 252),
            ForeColor = Color.FromArgb(15, 23, 42),
            BorderStyle = BorderStyle.FixedSingle,
            PlaceholderText = "Çevirmek istediğiniz kelime, ifade veya cümleyi buraya yazın..."
        };
        _txtKaynakMetin.TextChanged += (_, _) => _lblKaynakSayac.Text = $"{_txtKaynakMetin.Text.Length} karakter";

        var solAlt = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 6, 0, 0) };
        _lblKaynakSayac = new Label
        {
            Text = "0 karakter",
            Dock = DockStyle.Left,
            AutoSize = false,
            Width = 130,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 8.75F),
            ForeColor = Color.FromArgb(100, 116, 139)
        };

        var solButonlar = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            WrapContents = false
        };

        _btnOrnekMetin = OlusturKucukButon("✨ Örnek", Color.FromArgb(241, 245, 249), Color.FromArgb(51, 65, 85), 96);
        _btnOrnekMetin.Click += (_, _) => OrnekCumleYukle();

        _btnKaynakTemizle = OlusturKucukButon("🧹 Temizle", Color.FromArgb(254, 226, 226), Color.FromArgb(185, 28, 28), 98);
        _btnKaynakTemizle.Click += (_, _) =>
        {
            _txtKaynakMetin.Clear();
            _txtHedefMetin.Clear();
            _lstAlternatifler.Items.Clear();
            _pnlHataBanner.Visible = false;
            _txtKaynakMetin.Focus();
        };

        solButonlar.Controls.Add(_btnOrnekMetin);
        solButonlar.Controls.Add(_btnKaynakTemizle);
        solAlt.Controls.Add(_lblKaynakSayac);
        solAlt.Controls.Add(solButonlar);

        solLayout.Controls.Add(solHeader, 0, 0);
        solLayout.Controls.Add(_txtKaynakMetin, 0, 1);
        solLayout.Controls.Add(solAlt, 0, 2);
        _solKart.Controls.Add(solLayout);

        // Sağ Kart: Çevrilen Metin + Alternatif Sözlük Anlamları
        _sagKart = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(12),
            Margin = new Padding(6, 0, 0, 0)
        };

        var sagLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5
        };
        sagLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        sagLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 64F));
        sagLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        sagLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 36F));
        sagLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));

        _lblHedefBaslik = new Label
        {
            Text = "💬 Çeviri Sonucu",
            Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 58, 138),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };

        _txtHedefMetin = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            Font = new Font("Segoe UI", 11F),
            BackColor = Color.FromArgb(240, 249, 255),
            ForeColor = Color.FromArgb(15, 23, 42),
            BorderStyle = BorderStyle.FixedSingle,
            PlaceholderText = "Çeviri sonucu burada görünecektir..."
        };

        _lblAlternatifBaslik = new Label
        {
            Text = "📖 Alternatif Anlamlar ve Eşleşmeler (Çift tıkla -> uygula)",
            Font = new Font("Segoe UI Semibold", 8.5F),
            ForeColor = Color.FromArgb(71, 85, 105),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomLeft
        };

        _lstAlternatifler = new ListBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 8.75F),
            BackColor = Color.FromArgb(248, 250, 252),
            ForeColor = Color.FromArgb(30, 41, 59),
            BorderStyle = BorderStyle.FixedSingle,
            IntegralHeight = false
        };
        _lstAlternatifler.DoubleClick += LstAlternatifler_DoubleClick;

        var sagAlt = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 6, 0, 0) };
        _lblHedefBilgi = new Label
        {
            Text = "Henüz çeviri yapılmadı",
            Dock = DockStyle.Left,
            AutoSize = false,
            Width = 220,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 8.75F),
            ForeColor = Color.FromArgb(100, 116, 139)
        };

        var sagButonlar = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            WrapContents = false
        };

        _btnSesliOku = OlusturKucukButon("🔊 Sesli Oku", Color.FromArgb(224, 231, 255), Color.FromArgb(55, 48, 163), 116);
        _btnSesliOku.Click += (_, _) => SesliOkuKomutu();

        _btnKopyala = OlusturKucukButon("📋 Kopyala", Color.FromArgb(220, 252, 231), Color.FromArgb(22, 101, 52), 106);
        _btnKopyala.Click += (_, _) => KopyalaKomutu();

        sagButonlar.Controls.Add(_btnSesliOku);
        sagButonlar.Controls.Add(_btnKopyala);
        sagAlt.Controls.Add(_lblHedefBilgi);
        sagAlt.Controls.Add(sagButonlar);

        sagLayout.Controls.Add(_lblHedefBaslik, 0, 0);
        sagLayout.Controls.Add(_txtHedefMetin, 0, 1);
        sagLayout.Controls.Add(_lblAlternatifBaslik, 0, 2);
        sagLayout.Controls.Add(_lstAlternatifler, 0, 3);
        sagLayout.Controls.Add(sagAlt, 0, 4);
        _sagKart.Controls.Add(sagLayout);

        tablo.Controls.Add(_solKart, 0, 0);
        tablo.Controls.Add(_sagKart, 1, 0);
        ustPanel.Controls.Add(tablo);
    }

    private void OlusturAltGecmisPaneli(SplitterPanel altPanel)
    {
        _altPanelContainer = altPanel;
        altPanel.BackColor = Color.White;
        altPanel.Padding = new Padding(12);

        var altLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3
        };
        altLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        altLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        altLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        // Ağ / Servis Hata Bildirim Bandı
        _pnlHataBanner = new Panel
        {
            Dock = DockStyle.Top,
            Height = 46,
            BackColor = Color.FromArgb(254, 226, 226),
            Padding = new Padding(10, 6, 10, 6),
            Margin = new Padding(0, 0, 0, 6),
            Visible = false
        };

        _lblHataBanner = new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI Semibold", 9F),
            ForeColor = Color.FromArgb(153, 27, 27),
            TextAlign = ContentAlignment.MiddleLeft
        };
        _pnlHataBanner.Controls.Add(_lblHataBanner);

        // Geçmiş başlık çubuğu
        var gecmisHeader = new Panel { Dock = DockStyle.Fill };
        _lblGecmisSayac = new Label
        {
            Text = "🕘 Çeviri Geçmişi (0 kayıt) — Çift tıklayarak yükleyebilirsiniz",
            Dock = DockStyle.Left,
            AutoSize = false,
            Width = 500,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 41, 59),
            TextAlign = ContentAlignment.MiddleLeft
        };

        var gecmisButonlar = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            WrapContents = false
        };

        _btnGecmisGizle = OlusturKucukButon("▾ Daralt", Color.FromArgb(241, 245, 249), Color.FromArgb(51, 65, 85), 92);
        _btnGecmisGizle.Click += (_, _) => GecmisPanelDaraltAc();

        _btnGecmisDisaAktar = OlusturKucukButon("📄 .TXT Kaydet", Color.FromArgb(241, 245, 249), Color.FromArgb(51, 65, 85), 124);
        _btnGecmisDisaAktar.Click += (_, _) => GecmisTxtDisaAktarDialog();

        _btnGecmisTemizle = OlusturKucukButon("🗑️ Geçmişi Sil", Color.FromArgb(254, 226, 226), Color.FromArgb(185, 28, 28), 124);
        _btnGecmisTemizle.Click += (_, _) => GecmisTemizleKomutu();

        gecmisButonlar.Controls.Add(_btnGecmisGizle);
        gecmisButonlar.Controls.Add(_btnGecmisDisaAktar);
        gecmisButonlar.Controls.Add(_btnGecmisTemizle);
        gecmisHeader.Controls.Add(_lblGecmisSayac);
        gecmisHeader.Controls.Add(gecmisButonlar);

        // Özel Çizimli Modern Geçmiş Kartları
        _lstGecmis = new ListBox
        {
            Dock = DockStyle.Fill,
            DrawMode = DrawMode.OwnerDrawFixed,
            ItemHeight = 56,
            BackColor = Color.FromArgb(248, 250, 252),
            BorderStyle = BorderStyle.FixedSingle,
            IntegralHeight = false
        };
        _lstGecmis.DrawItem += LstGecmis_DrawItem;
        _lstGecmis.DoubleClick += LstGecmis_DoubleClick;

        altLayout.Controls.Add(_pnlHataBanner, 0, 0);
        altLayout.Controls.Add(gecmisHeader, 0, 1);
        altLayout.Controls.Add(_lstGecmis, 0, 2);

        altPanel.Controls.Add(altLayout);
    }

    private void OlusturStatusStrip()
    {
        _statusStrip = new StatusStrip
        {
            BackColor = Color.FromArgb(226, 232, 240)
        };

        _lblDurum = new ToolStripStatusLabel
        {
            Text = "✅ Hazır — Kaynak/hedef dil seçip metin girin.",
            Spring = true,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = Color.FromArgb(30, 41, 59)
        };

        _lblSure = new ToolStripStatusLabel
        {
            Text = "⏱️ Son İstek: -",
            ForeColor = Color.FromArgb(71, 85, 105),
            Font = new Font("Consolas", 8.75F)
        };

        _statusStrip.Items.AddRange(new ToolStripItem[] { _lblDurum, _lblSure });
    }

    private static Button OlusturKucukButon(string metin, Color arkaPlan, Color yaziRengi, int genislik)
    {
        var btn = new Button
        {
            Text = metin,
            Size = new Size(genislik, 29),
            FlatStyle = FlatStyle.Flat,
            BackColor = arkaPlan,
            ForeColor = yaziRengi,
            Font = new Font("Segoe UI Semibold", 8.75F),
            Margin = new Padding(4, 0, 0, 0),
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        return btn;
    }
}
