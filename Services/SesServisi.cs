using System.Reflection;

namespace YMH219_Translator.Services;

/// <summary>
/// Çevrilen metni Windows yerleşik SAPI (Speech API) aracılığıyla harici NuGet bağımlılığı olmadan seslendiren servis.
/// </summary>
public class SesServisi
{
    public bool SesliOku(string metin, out string hataMesaji)
    {
        hataMesaji = string.Empty;
        if (string.IsNullOrWhiteSpace(metin))
        {
            hataMesaji = "Seslendirilecek metin bulunamadı.";
            return false;
        }

        try
        {
            Type? sapiType = Type.GetTypeFromProgID("SAPI.SpVoice");
            if (sapiType == null)
            {
                hataMesaji = "Bu sistemde Windows SAPI seslendirme bileşeni bulunamadı.";
                return false;
            }

            object? voice = Activator.CreateInstance(sapiType);
            if (voice == null)
            {
                hataMesaji = "Seslendirme motoru başlatılamadı.";
                return false;
            }

            // SVSFlagsAsync = 1 (Arayüzü bloklamadan arka planda seslendirir)
            sapiType.InvokeMember("Speak", BindingFlags.InvokeMethod, null, voice, new object[] { metin, 1 });
            return true;
        }
        catch (Exception ex)
        {
            hataMesaji = $"Seslendirme sırasında hata oluştu: {ex.Message}";
            return false;
        }
    }
}
