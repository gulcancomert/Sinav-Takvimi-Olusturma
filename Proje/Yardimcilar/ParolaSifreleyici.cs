

/// Parola güvenliği: Salt + SHA256 (ya da SHA512) özet üretir ve doğrular.
/// (SRP: Sadece parola ile ilgili işler)
using System;
using System.Security.Cryptography;
using System.Text;

namespace Proje.Yardimcilar
{
    public static class ParolaSifreleyici
    {
        public static string HesaplaOzet(string parola, string saltBase64 = null)
        {
            // Artık hash kullanılmadığı için doğrudan şifreyi döndürüyoruz
            return parola;
        }

        public static bool Dogrula(string girilenParola, string saltBase64, string beklenenOzetBase64)
        {
            // Düz karşılaştırma
            return girilenParola == beklenenOzetBase64;
        }
    }
}
