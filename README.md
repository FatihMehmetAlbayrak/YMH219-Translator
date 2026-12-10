# 🌍 YMH219 — Çok Dilli Sözlük ve Çeviri Uygulaması (API)

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Windows Forms](https://img.shields.io/badge/Platform-Windows_Forms-0078D7?logo=windows&logoColor=white)](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/)
[![C#](https://img.shields.io/badge/Language-C%23_13-239120?logo=csharp&logoColor=white)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![API](https://img.shields.io/badge/API-MyMemory_Translation-0F766E)](https://mymemory.translated.net/doc/spec.php)

Bu proje, **Nesne Tabanlı Programlama (YMH 219)** dersi Ek Uygulama Ödevi kapsamında C# ve .NET Windows Forms mimarisi kullanılarak geliştirilmiş asenkron bir **Çok Dilli Sözlük ve Çeviri Uygulaması**dır.

Uygulama, **`HttpClient`** ve **`async`/`await`** kullanarak arayüzü bloklamadan **MyMemory Translation Web API**'ye asenkron istekler gönderir, dönen JSON yanıtını **`System.Text.Json`** ile çözümler ve tüm çeviri mantığını **`CeviriServisi`** sınıfı içinde kapsüller.

---

## 📸 Ekran Görüntüleri

### 1. Canlı API Çevirisi ve Çeviri Geçmişi
MyMemory Web API üzerinden asenkron çeviri (`TR -> EN`, `EN -> DE`) ve `Data/ceviri_gecmisi.json` dosyasına kalıcı olarak kaydedilen çeviri geçmişi listesi:

![Canlı Çeviri ve Geçmiş](screenshots/01_canli_ceviri_ve_gecmis.png)

---

### 2. Çevrimdışı / Ağ Hatası Yönetimi
İnternet bağlantısı olmadığında veya çeviri servisine ulaşılamadığında (`HttpRequestException`) uygulama çökmeden kullanıcıya anlaşılır hata bildirimi göstermektedir:

![Çevrimdışı Ağ Hatası Yönetimi](screenshots/02_cevrimdisi_ag_hatasi_yonetimi.png)

---

## 🚀 Uygulamanın Temel Özellikleri

### ✅ Asgari Uygulama Gereksinimleri
- **Kaynak ve Hedef Dil Seçimi:** Türkçe, İngilizce, Almanca, Fransızca, İspanyolca, İtalyanca, Portekizce, Rusça, Arapça, Japonca, Korece, Çince, Felemenkçe ve Lehçe dahil 14 dil desteği.
- **Asenkron API Çağrısı (`async`/`await`):** `HttpClient` üzerinden yapılan çeviri istekleri sırasında UI thread'i donmaz; üst dil çubuğunda ilerleme göstergesi (`ProgressBar`) ve durum çubuğunda canlı bilgilendirme görüntülenir.
- **Ücretsiz / Anahtarsız API Tercihi:** Projede harici API anahtarı gerektirmeyen **MyMemory Translation API** (`https://api.mymemory.translated.net/get`) kullanılmıştır. Bu sayede repoda gizli anahtar/kimlik bilgisi tutulmasına gerek kalmadan doğrudan çalışır.
- **Kapsüllenmiş Servis Katmanı (`CeviriServisi`):** HTTP isteği, URL kodlama, `System.Text.Json` ile `responseData.translatedText` çözümleme, HTML entity çözme (`WebUtility.HtmlDecode`) ve istisna yakalama tamamen `CeviriServisi` sınıfında kapsüllenmiştir.
- **Ağ ve Girdi Hata Yönetimi:** Boş metin girişi, zaman aşımı (`TaskCanceledException`), ağ kopması (`HttpRequestException`) veya geçersiz JSON yanıtı (`JsonException`) durumlarında uygulama kapanmaz; kırmızı bildirim bandı ve durum çubuğu ile kullanıcıyı bilgilendirir.

### 🌟 İsteğe Bağlı Geliştirmeler (Bonus & Tasarım Eklentileri)
- 📖 **Alternatif Anlamlar & Eşleşme Oranları (`matches`):** MyMemory API'den dönen alternatif çeviriler ve eşleşme yüzdeleri sağ alt listede gösterilir; çift tıklandığında çeviri alanına uygulanır.
- 🎨 **Koyu / Açık Tema (Dark Mode) & Özel Çizimli Geçmiş Kartları:** Üst bardaki `🌙 Koyu` düğmesiyle tüm arayüz koyu temaya geçirilebilir; geçmiş listesi `OwnerDrawFixed` ile dil çifti rozetli modern kartlar şeklinde çizilir.
- 🌐 **Hızlı Hedef Dil Çipleri & Hazır Dil Çiftleri Menüsü:** Tek tıkla dil seçimi çipleri (`🇬🇧`, `🇩🇪`, `🇫🇷`, `🇪🇸`, `🇹🇷`, `🇯🇵`) ve `⇄` dilleri yer değiştirme butonu.
- 🔎 **Yazı Boyutu (`A+` / `A-`), `📌 Sabitle (TopMost)` ve `▾ Daralt`:** Okunabilirlik ve pencere odak kontrolü.
- 🕘 **Çeviri Geçmişi ve JSON Kalıcılığı (`GecmisServisi`):** Başarılı her çeviri `List<CeviriKaydi>` koleksiyonuna eklenir ve `Data/ceviri_gecmisi.json` dosyasına kaydedilir; geçmiş `.txt` olarak dışa aktarılabilir.
- 🔊 **Çevrilen Metni Sesli Okutma (`SesServisi`):** Çeviri sonucu Windows yerleşik `SAPI.SpVoice` motoru aracılığıyla arayüzü bloklamadan seslendirilebilir.
- 🚀 **Hızlı Başlatıcı (`start.bat`):** Tek tıkla derleyip uygulamayı başlatan batch betiği.
- 📡 **Çevrimdışı Ağ Hatası Test Modu:** `Görünüm, Ağ & Yardım` menüsünden veya üst rozetten çevrimdışı durum simüle edilerek hata yönetimi canlı olarak test edilebilir.

---

## 🛠️ Kullanılan Teknolojiler ve NuGet Paketleri

- **Programlama Dili:** C# 13
- **Çalışma Zamanı & SDK:** .NET 10.0 Windows Desktop SDK (`net10.0-windows`)
- **Arayüz Teknolojisi:** Windows Forms (WinForms)
- **Web İstekleri & Asenkron Programlama:** `System.Net.Http.HttpClient`, `async` / `await`, `CancellationToken`
- **JSON Çözümleme & Kalıcılık:** `System.Text.Json` (`JsonDocument`, `JsonSerializer`)
- **Çeviri Web Servisi:** MyMemory Translation API (Ücretsiz, REST/JSON)
- **Harici NuGet Paketi:** Harici üçüncü parti NuGet paketi kullanılmamıştır; tamamen .NET standart sınıf kütüphaneleri (BCL) ile geliştirilmiştir.

---

## 💻 Kurulum ve Çalıştırma Adımları

### Gereksinimler
- Windows 10 veya Windows 11 işletim sistemi
- İnternet bağlantısı (canlı MyMemory API çevirileri için)
- [.NET 10.0 SDK](https://dotnet.microsoft.com/download) (veya Visual Studio 2022+ `.NET Masaüstü Geliştirme` iş yükü)

### 1. Komut Satırı (CLI) ile Çalıştırma

```bash
# 1. Depoyu klonlayın
git clone https://github.com/FatihMehmetAlbayrak/YMH219-Translator.git
cd YMH219-Translator

# 2. Projeyi derleyin
dotnet build

# 3. Uygulamayı çalıştırın
dotnet run
```

### 2. Visual Studio ile Çalıştırma
1. Visual Studio'yu açın ve **`YMH219_Translator.csproj`** dosyasını açın.
2. Üst menüden **Start (`F5`)** tuşuna basarak uygulamayı derleyip başlatın.

---

## 📁 Proje Dizin Yapısı

```text
YMH219-Translator/
├── .gitignore                                     # bin/, obj/, .vs/, Data/ klasörlerini dışlayan kurallar
├── README.md                                      # Proje dokümantasyonu ve kullanım kılavuzu
├── EkOdev8_Ceviri_Foyu.pdf                        # Ödev yönergesi föyü
├── YMH219_Translator.csproj                       # .NET Windows Forms proje dosyası
├── Program.cs                                     # Uygulama giriş noktası (Main)
├── MainForm.cs                                    # Asenkron olay yöneticileri ve UI mantığı
├── MainForm.Designer.cs                           # Windows Forms kontrolleri ve yerleşim tasarımı
├── Models/
│   ├── DilSecenegi.cs                             # Dil seçeneği modeli ve desteklenen diller listesi
│   ├── CeviriSonucu.cs                            # API yanıtı, eşleşme oranı ve hata durum modeli
│   └── CeviriKaydi.cs                             # Çeviri geçmişi veri modeli
├── Services/
│   ├── CeviriServisi.cs                           # HttpClient + System.Text.Json ile MyMemory API servisi
│   ├── GecmisServisi.cs                           # JSON kalıcılık ve .txt dışa aktarma servisi
│   └── SesServisi.cs                              # Windows SAPI sesli okuma servisi
└── screenshots/
    ├── 01_canli_ceviri_ve_gecmis.png              # Canlı çeviri ve geçmiş ekran görüntüsü
    └── 02_cevrimdisi_ag_hatasi_yonetimi.png       # Çevrimdışı hata yönetimi ekran görüntüsü
```

---

## ⚠️ Bilinen Sınırlamalar ve Geliştirme Notları

- **API Kullanım Limiti:** Ücretsiz ve anahtarsız MyMemory API, anonim kullanımlarda günlük belirli bir karakter/istek kotasına sahiptir; yoğun kullanımda API tarafından hız sınırı yanıtı dönebilir.
- **Platform Bağımlılığı:** Uygulama `Windows Forms` ve `SAPI.SpVoice` kullandığı için yalnızca Windows işletim sisteminde çalışır.
- **Sesli Okuma Dilleri:** Sesli okutma özelliği Windows işletim sisteminde kurulu TTS ses paketlerine bağlıdır.

---

## 👤 Öğrenci Bilgileri

| Bilgi | Değer |
| :--- | :--- |
| **Adı Soyadı** | Fatih Mehmet Albayrak |
| **Öğrenci Numarası** | 250542001 |
| **Ders** | Nesne Tabanlı Programlama (YMH 219) |
| **Ödev** | Çok Dilli Sözlük ve Çeviri Uygulaması (API) |
| **GitHub Depo Adı** | `YMH219-Translator` |
