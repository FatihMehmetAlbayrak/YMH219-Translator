namespace YMH219_Translator.Models;

/// <summary>
/// Geçmiş listesinde ve JSON kalıcılık dosyasında saklanan tekil çeviri kaydı.
/// </summary>
public sealed class CeviriKaydi
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string KaynakDil { get; set; } = string.Empty;
    public string HedefDil { get; set; } = string.Empty;
    public string KaynakMetin { get; set; } = string.Empty;
    public string CevrilenMetin { get; set; } = string.Empty;
    public DateTime Tarih { get; set; } = DateTime.Now;

    public CeviriKaydi()
    {
    }

    public CeviriKaydi(string kaynakDil, string hedefDil, string kaynakMetin, string cevrilenMetin)
    {
        Id = Guid.NewGuid();
        KaynakDil = kaynakDil;
        HedefDil = hedefDil;
        KaynakMetin = kaynakMetin;
        CevrilenMetin = cevrilenMetin;
        Tarih = DateTime.Now;
    }

    public override string ToString()
    {
        string kisaltilmisKaynak = KaynakMetin.Length > 36 ? KaynakMetin[..36] + "..." : KaynakMetin;
        string kisaltilmisHedef = CevrilenMetin.Length > 36 ? CevrilenMetin[..36] + "..." : CevrilenMetin;
        return $"[{Tarih:HH:mm:ss}] {KaynakDil.ToUpperInvariant()} → {HedefDil.ToUpperInvariant()} | {kisaltilmisKaynak} ⇒ {kisaltilmisHedef}";
    }
}
