using System;
using System.Data.SqlClient;

namespace Proje.VeriYapisi
{
    public static class VeritabaniBaglantisi
    {
        // Veritabanına bağlanmak için gerekli bağlantı cümlesi (SSMS'teki isimle aynı olmalı)
        private static readonly string baglantiCumlesi =
            "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=SinavTakvimiDB;Integrated Security=True;";

        /// <summary>
        /// Yeni bir SQL bağlantı nesnesi oluşturur.
        /// </summary>
        public static SqlConnection BaglantiOlustur()
        {
            return new SqlConnection(baglantiCumlesi);
        }

        /// <summary>
        /// Bağlantıyı test eder ve sonucu mesajla birlikte döndürür.
        /// </summary>
        public static bool BaglantiyiTestEt(out string mesaj)
        {
            try
            {
                using (SqlConnection baglanti = BaglantiOlustur())
                {
                    baglanti.Open();
                    mesaj = "✅ Veritabanı bağlantısı başarılı.";
                    return true;
                }
            }
            catch (Exception ex)
            {
                mesaj = "❌ Veritabanına bağlanılamadı: " + ex.Message;
                return false;
            }
        }
    }
}
