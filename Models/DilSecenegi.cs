namespace YMH219_Translator.Models;

/// <summary>
/// Çeviri işleminde seçilebilen bir dili (kod ve görünen ad) temsil eder.
/// </summary>
public sealed class DilSecenegi
{
    public string Kod { get; }
    public string Ad { get; }
    public string Bayrak { get; }

    public DilSecenegi(string kod, string ad, string bayrak = "")
    {
        Kod = kod;
        Ad = ad;
        Bayrak = bayrak;
    }

    public override string ToString() => string.IsNullOrEmpty(Bayrak) ? $"{Ad} ({Kod})" : $"{Bayrak} {Ad} ({Kod})";
}

/// <summary>
/// Uygulamada desteklenen hazır dil listesi.
/// </summary>
public static class DesteklenenDiller
{
    public static readonly IReadOnlyList<DilSecenegi> Liste = new List<DilSecenegi>
    {
        new("tr", "Türkçe", "🇹🇷"),
        new("en", "İngilizce", "🇬🇧"),
        new("de", "Almanca", "🇩🇪"),
        new("fr", "Fransızca", "🇫🇷"),
        new("es", "İspanyolca", "🇪🇸"),
        new("it", "İtalyanca", "🇮🇹"),
        new("pt", "Portekizce", "🇵🇹"),
        new("ru", "Rusça", "🇷🇺"),
        new("ar", "Arapça", "🇸🇦"),
        new("ja", "Japonca", "🇯🇵"),
        new("ko", "Korece", "🇰🇷"),
        new("zh-CN", "Çince (Basitleştirilmiş)", "🇨🇳"),
        new("nl", "Felemenkçe", "🇳🇱"),
        new("pl", "Lehçe", "🇵🇱")
    };
}
