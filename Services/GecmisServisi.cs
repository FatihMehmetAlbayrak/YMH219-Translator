using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using YMH219_Translator.Models;

namespace YMH219_Translator.Services;

/// <summary>
/// Çeviri geçmişini bellekte yöneten ve JSON dosyasına kaydedip yükleyen servis sınıfı.
/// </summary>
public class GecmisServisi
{
    private readonly List<CeviriKaydi> _kayitlar = new();
    private readonly JsonSerializerOptions _jsonSecenekleri;

    public string DosyaYolu { get; }
    public IReadOnlyList<CeviriKaydi> Kayitlar => _kayitlar.AsReadOnly();

    public GecmisServisi(string? ozelDosyaYolu = null)
    {
        string veriKlasoru = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
        Directory.CreateDirectory(veriKlasoru);

        DosyaYolu = string.IsNullOrWhiteSpace(ozelDosyaYolu)
            ? Path.Combine(veriKlasoru, "ceviri_gecmisi.json")
            : ozelDosyaYolu;

        _jsonSecenekleri = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
        };
    }

    public void Yukle()
    {
        try
        {
            if (!File.Exists(DosyaYolu))
            {
                return;
            }

            using var reader = new StreamReader(DosyaYolu, Encoding.UTF8);
            string json = reader.ReadToEnd();
            if (string.IsNullOrWhiteSpace(json))
            {
                return;
            }

            var liste = JsonSerializer.Deserialize<List<CeviriKaydi>>(json, _jsonSecenekleri);
            if (liste != null)
            {
                _kayitlar.Clear();
                _kayitlar.AddRange(liste);
            }
        }
        catch
        {
            // Bozuk geçmiş dosyası uygulamanın açılışını engellememelidir.
        }
    }

    public void EkleVeKaydet(CeviriKaydi kayit)
    {
        _kayitlar.Insert(0, kayit);
        if (_kayitlar.Count > 100)
        {
            _kayitlar.RemoveRange(100, _kayitlar.Count - 100);
        }
        Kaydet();
    }

    public void TemizleVeKaydet()
    {
        _kayitlar.Clear();
        Kaydet();
    }

    public void Kaydet()
    {
        string? klasor = Path.GetDirectoryName(DosyaYolu);
        if (!string.IsNullOrEmpty(klasor))
        {
            Directory.CreateDirectory(klasor);
        }

        string json = JsonSerializer.Serialize(_kayitlar, _jsonSecenekleri);
        using var writer = new StreamWriter(DosyaYolu, append: false, Encoding.UTF8);
        writer.Write(json);
    }

    public void TxtOlarakDisaAktar(string hedefDosyaYolu)
    {
        var sb = new StringBuilder();
        sb.AppendLine("========================================================================");
        sb.AppendLine("  YMH219 ÇOK DİLLİ SÖZLÜK VE ÇEVİRİ UYGULAMASI — ÇEVİRİ GEÇMİŞİ");
        sb.AppendLine($"  Oluşturulma Tarihi: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
        sb.AppendLine($"  Toplam Kayıt      : {_kayitlar.Count}");
        sb.AppendLine("========================================================================");
        sb.AppendLine();

        foreach (var k in _kayitlar)
        {
            sb.AppendLine($"[{k.Tarih:dd.MM.yyyy HH:mm:ss}] {k.KaynakDil.ToUpperInvariant()} -> {k.HedefDil.ToUpperInvariant()}");
            sb.AppendLine($"  Kaynak  : {k.KaynakMetin}");
            sb.AppendLine($"  Çeviri  : {k.CevrilenMetin}");
            sb.AppendLine("------------------------------------------------------------------------");
        }

        using var writer = new StreamWriter(hedefDosyaYolu, append: false, Encoding.UTF8);
        writer.Write(sb.ToString());
    }
}
