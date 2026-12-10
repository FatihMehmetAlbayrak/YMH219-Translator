namespace YMH219_Translator.Models;

/// <summary>
/// MyMemory API yanıtındaki alternatif sözlük/çeviri karşılığını temsil eder.
/// </summary>
public sealed class AlternatifCeviri
{
    public string Kaynak { get; init; } = string.Empty;
    public string Ceviri { get; init; } = string.Empty;
    public double Eslesme { get; init; }

    public override string ToString() => $"[%{Eslesme * 100:0}] {Ceviri}  ←  {Kaynak}";
}

/// <summary>
/// Çeviri API çağrısının sonucunu, başarı durumunu ve varsa hata açıklamasını taşır.
/// </summary>
public sealed class CeviriSonucu
{
    public bool Basarili { get; init; }
    public string KaynakMetin { get; init; } = string.Empty;
    public string CevrilenMetin { get; init; } = string.Empty;
    public string KaynakDil { get; init; } = string.Empty;
    public string HedefDil { get; init; } = string.Empty;
    public double EslesmeOrani { get; init; }
    public List<AlternatifCeviri> Alternatifler { get; init; } = new();
    public string? HataMesaji { get; init; }
    public long SureMs { get; init; }

    public static CeviriSonucu Hata(string kaynakMetin, string kaynakDil, string hedefDil, string hataMesaji, long sureMs = 0)
        => new()
        {
            Basarili = false,
            KaynakMetin = kaynakMetin,
            KaynakDil = kaynakDil,
            HedefDil = hedefDil,
            HataMesaji = hataMesaji,
            SureMs = sureMs
        };
}
