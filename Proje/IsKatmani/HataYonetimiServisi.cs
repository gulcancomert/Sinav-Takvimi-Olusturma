using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// ==================================
// 📄 Proje/IsKatmani/HataYonetimiServisi.cs
// ==================================
using System.Data.SqlClient;

namespace Proje.IsKatmani
{
    /// <summary>
    /// Hataları veritabanındaki HataLoglari tablosuna yazar.
    /// UI'dan bağımsızdır; yalnızca iş katmanının ortak yardımcısıdır.
    /// </summary>
    public class HataYonetimiServisi
    {
        private readonly string _baglanti =
            "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=SinavTakvimiDB;Integrated Security=True;TrustServerCertificate=True";

        public void Logla(int? kullaniciId, string mesaj, string detay = null)
        {
            try
            {
                using (var cn = new SqlConnection(_baglanti))
                using (var cmd = new SqlCommand(@"
                    INSERT INTO HataLoglari (KullaniciID, HataMesaji, Detay)
                    VALUES (@KullaniciID, @HataMesaji, @Detay);", cn))
                {
                    cmd.Parameters.AddWithValue("@KullaniciID", (object)kullaniciId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@HataMesaji", (object)mesaj ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Detay", (object)detay ?? DBNull.Value);
                    cn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch
            {
                // log yazılamasa da uygulamayı durdurma
            }
        }
    }
}
