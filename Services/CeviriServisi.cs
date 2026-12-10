using System.Diagnostics;
using System.Net;
using System.Text.Json;
using YMH219_Translator.Models;

namespace YMH219_Translator.Services;

/// <summary>
/// MyMemory Translation Web API üzerinden asenkron çeviri yapan,
/// JSON yanıtını System.Text.Json ile çözümleyen ve ağ/girdi hatalarını yöneten servis sınıfı.
/// </summary>
public class CeviriServisi
{
    // HttpClient, soket tükenmesini (socket exhaustion) önlemek için uygulama ömrü boyunca paylaşılır.
    private static readonly HttpClient _httpClient = new()
    {
        Timeout = TimeSpan.FromSeconds(12)
    };

    private const string ApiTemelUrlHttps = "https://api.mymemory.translated.net/get";
    private const string ApiTemelUrlHttp = "http://api.mymemory.translated.net/get";

    /// <summary>
    /// Çevrimdışı / ağ hatası durumunu test etmek veya simüle etmek için kullanılabilir.
    /// </summary>
    public bool CevrimdisiTestModu { get; set; }

    /// <summary>
    /// Verilen metni kaynak dilden hedef dile asenkron olarak çevirir.
    /// UI thread'ini bloklamadan çalışır ve tüm ağ/servis/JSON hatalarını yakalar.
    /// </summary>
    public async Task<CeviriSonucu> CevirAsync(
        string metin,
        string kaynakDilKodu,
        string hedefDilKodu,
        CancellationToken iptalBelirteci = default)
    {
        if (string.IsNullOrWhiteSpace(metin))
        {
            return CeviriSonucu.Hata(
                metin,
                kaynakDilKodu,
                hedefDilKodu,
                "Çevrilecek metin boş olamaz. Lütfen en az bir kelime veya cümle girin.");
        }

        if (string.Equals(kaynakDilKodu, hedefDilKodu, StringComparison.OrdinalIgnoreCase))
        {
            return new CeviriSonucu
            {
                Basarili = true,
                KaynakMetin = metin,
                CevrilenMetin = metin,
                KaynakDil = kaynakDilKodu,
                HedefDil = hedefDilKodu,
                EslesmeOrani = 1.0,
                SureMs = 0
            };
        }

        var kronometre = Stopwatch.StartNew();
        try
        {
            if (CevrimdisiTestModu)
            {
                throw new HttpRequestException(
                    "Bilgisayar çevrimdışı veya çeviri sunucusuna (api.mymemory.translated.net) ulaşılamıyor. (Ağ Bağlantısı Hatası)");
            }

            string kodlanmisMetin = Uri.EscapeDataString(metin.Trim());
            string sorgu = $"?q={kodlanmisMetin}&langpair={Uri.EscapeDataString(kaynakDilKodu)}|{Uri.EscapeDataString(hedefDilKodu)}";

            HttpResponseMessage yanit;
            try
            {
                yanit = await _httpClient.GetAsync(ApiTemelUrlHttps + sorgu, iptalBelirteci);
            }
            catch (HttpRequestException ex) when (
                ex.HttpRequestError == HttpRequestError.SecureConnectionError ||
                ex.Message.Contains("SSL", StringComparison.OrdinalIgnoreCase) ||
                ex.InnerException is System.Security.Authentication.AuthenticationException)
            {
                // Kurumsal/okul ağı TLS sertifika proxy'si HTTPS'i engellediğinde HTTP uç noktasına geri düş
                yanit = await _httpClient.GetAsync(ApiTemelUrlHttp + sorgu, iptalBelirteci);
            }

            using (yanit)
            {
                string jsonIcerik = await yanit.Content.ReadAsStringAsync(iptalBelirteci);

                if (!yanit.IsSuccessStatusCode)
                {
                    return CeviriSonucu.Hata(
                        metin,
                        kaynakDilKodu,
                        hedefDilKodu,
                        $"Çeviri servisi HTTP {(int)yanit.StatusCode} ({yanit.ReasonPhrase}) hatası döndürdü.",
                        kronometre.ElapsedMilliseconds);
                }

                return YanitJsonCozumle(metin, kaynakDilKodu, hedefDilKodu, jsonIcerik, kronometre.ElapsedMilliseconds);
            }
        }
        catch (HttpRequestException ex)
        {
            return CeviriSonucu.Hata(
                metin,
                kaynakDilKodu,
                hedefDilKodu,
                $"Ağ bağlantısı kurulamadı. İnternet bağlantınızı kontrol edin.\nAyrıntı: {ex.Message}",
                kronometre.ElapsedMilliseconds);
        }
        catch (TaskCanceledException)
        {
            return CeviriSonucu.Hata(
                metin,
                kaynakDilKodu,
                hedefDilKodu,
                "Çeviri isteği zaman aşımına uğradı (12 sn) veya kullanıcı tarafından iptal edildi.",
                kronometre.ElapsedMilliseconds);
        }
        catch (JsonException ex)
        {
            return CeviriSonucu.Hata(
                metin,
                kaynakDilKodu,
                hedefDilKodu,
                $"Servisten gelen JSON yanıtı çözümlenemedi: {ex.Message}",
                kronometre.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            return CeviriSonucu.Hata(
                metin,
                kaynakDilKodu,
                hedefDilKodu,
                $"Beklenmeyen bir hata oluştu: {ex.Message}",
                kronometre.ElapsedMilliseconds);
        }
    }

    private static CeviriSonucu YanitJsonCozumle(
        string metin,
        string kaynakDilKodu,
        string hedefDilKodu,
        string jsonIcerik,
        long sureMs)
    {
        using JsonDocument doc = JsonDocument.Parse(jsonIcerik);
        JsonElement kok = doc.RootElement;

        int durumKodu = 200;
        if (kok.TryGetProperty("responseStatus", out JsonElement statusProp))
        {
            if (statusProp.ValueKind == JsonValueKind.Number && statusProp.TryGetInt32(out int parsedStatus))
            {
                durumKodu = parsedStatus;
            }
            else if (statusProp.ValueKind == JsonValueKind.String && int.TryParse(statusProp.GetString(), out int strStatus))
            {
                durumKodu = strStatus;
            }
        }

        string? ayrinti = kok.TryGetProperty("responseDetails", out JsonElement detailsProp)
            ? detailsProp.GetString()
            : null;

        if (durumKodu != 200)
        {
            return CeviriSonucu.Hata(
                metin,
                kaynakDilKodu,
                hedefDilKodu,
                $"API çeviri hatası (Kod {durumKodu}): {ayrinti ?? "Bilinmeyen servis hatası"}",
                sureMs);
        }

        if (!kok.TryGetProperty("responseData", out JsonElement responseData) ||
            !responseData.TryGetProperty("translatedText", out JsonElement translatedProp))
        {
            return CeviriSonucu.Hata(
                metin,
                kaynakDilKodu,
                hedefDilKodu,
                "API yanıtında beklenen 'responseData.translatedText' alanı bulunamadı.",
                sureMs);
        }

        string cevrilen = WebUtility.HtmlDecode(translatedProp.GetString() ?? string.Empty);
        double eslesme = responseData.TryGetProperty("match", out JsonElement matchProp) && matchProp.ValueKind == JsonValueKind.Number
            ? matchProp.GetDouble()
            : 0.0;

        var alternatifler = new List<AlternatifCeviri>();
        if (kok.TryGetProperty("matches", out JsonElement matchesProp) && matchesProp.ValueKind == JsonValueKind.Array)
        {
            foreach (JsonElement item in matchesProp.EnumerateArray())
            {
                string? altCeviri = item.TryGetProperty("translation", out JsonElement tProp) ? tProp.GetString() : null;
                string? altKaynak = item.TryGetProperty("segment", out JsonElement sProp) ? sProp.GetString() : null;
                double altEslesme = item.TryGetProperty("match", out JsonElement mProp) && mProp.ValueKind == JsonValueKind.Number
                    ? mProp.GetDouble()
                    : 0.0;

                if (!string.IsNullOrWhiteSpace(altCeviri))
                {
                    string temizCeviri = WebUtility.HtmlDecode(altCeviri).Trim();
                    if (!alternatifler.Any(a => string.Equals(a.Ceviri, temizCeviri, StringComparison.OrdinalIgnoreCase)))
                    {
                        alternatifler.Add(new AlternatifCeviri
                        {
                            Kaynak = WebUtility.HtmlDecode(altKaynak ?? string.Empty).Trim(),
                            Ceviri = temizCeviri,
                            Eslesme = altEslesme
                        });
                    }
                }

                if (alternatifler.Count >= 5)
                {
                    break;
                }
            }
        }

        return new CeviriSonucu
        {
            Basarili = true,
            KaynakMetin = metin,
            CevrilenMetin = cevrilen,
            KaynakDil = kaynakDilKodu,
            HedefDil = hedefDilKodu,
            EslesmeOrani = eslesme,
            Alternatifler = alternatifler,
            SureMs = sureMs
        };
    }
}
