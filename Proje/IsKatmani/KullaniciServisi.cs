using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using Proje.Modeller;

namespace Proje.IsKatmani
{
    /// <summary>
    /// Kullanıcı/Koordinatör işlemleri.
    /// - Şifreler tek tip SHA-256 HEX (login ile tam uyumlu).
    /// - Koordinatör rolü 'BolumKoordinatoru' adına göre bulunur (RolID dinamik).
    /// </summary>
    public class KullaniciServisi
    {
        private readonly string _baglanti =
            "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=SinavTakvimiDB;Integrated Security=True;TrustServerCertificate=True";

        private static string Sha256Hex(string input)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input ?? ""));
                var sb = new StringBuilder(bytes.Length * 2);
                foreach (var b in bytes) sb.Append(b.ToString("X2"));
                return sb.ToString();
            }
        }

        private int GetRolId_BolumKoordinatoru(SqlConnection cn)
        {
            using (var cmd = new SqlCommand("SELECT RolID FROM dbo.Roller WHERE RolAdi = N'BolumKoordinatoru'", cn))
            {
                object o = cmd.ExecuteScalar();
                if (o == null || o == DBNull.Value)
                    throw new InvalidOperationException("Roller tablosunda 'BolumKoordinatoru' bulunamadı.");
                return Convert.ToInt32(o);
            }
        }

        public List<Kullanici> KoordinatorleriListele()
        {
            var liste = new List<Kullanici>();
            using (var cn = new SqlConnection(_baglanti))
            using (var cmd = new SqlCommand(@"
                SELECT k.KullaniciID, k.AdSoyad, k.Email, k.BolumID,
                       b.BolumAdi
                  FROM dbo.Kullanicilar k
                  INNER JOIN dbo.Bolumler b ON b.BolumID = k.BolumID
                  INNER JOIN dbo.Roller r ON r.RolID = k.RolID
                 WHERE r.RolAdi = N'BolumKoordinatoru'
                 ORDER BY b.BolumAdi, k.AdSoyad", cn))
            {
                cn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        liste.Add(new Kullanici
                        {
                            KullaniciID = Convert.ToInt32(dr["KullaniciID"]),
                            AdSoyad = dr["AdSoyad"].ToString(),
                            Email = dr["Email"].ToString(),
                            BolumID = Convert.ToInt32(dr["BolumID"]),
                            BolumAdi = dr["BolumAdi"].ToString()
                        });
                    }
                }
            }
            return liste;
        }

        public void KoordinatorEkle(string adSoyad, string email, string sifreDuz, int bolumId)
        {
            if (string.IsNullOrWhiteSpace(adSoyad)) throw new ArgumentException("Ad Soyad zorunlu.");
            if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("E-posta zorunlu.");
            if (bolumId <= 0) throw new ArgumentException("Geçerli bir bölüm seçin.");

            string sifreHex = Sha256Hex(string.IsNullOrEmpty(sifreDuz) ? "ChangeMe!2025" : sifreDuz);

            using (var cn = new SqlConnection(_baglanti))
            {
                cn.Open();
                int rolId = GetRolId_BolumKoordinatoru(cn);

                using (var cmd = new SqlCommand(@"
                    INSERT INTO dbo.Kullanicilar (AdSoyad, Email, Sifre, RolID, BolumID)
                    VALUES (@AdSoyad, @Email, @Sifre, @RolID, @BolumID)", cn))
                {
                    cmd.Parameters.AddWithValue("@AdSoyad", adSoyad.Trim());
                    cmd.Parameters.AddWithValue("@Email", email.Trim());
                    cmd.Parameters.AddWithValue("@Sifre", sifreHex);
                    cmd.Parameters.AddWithValue("@RolID", rolId);
                    cmd.Parameters.AddWithValue("@BolumID", bolumId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void KoordinatorGuncelle(int kullaniciId, string adSoyad, string email, int bolumId)
        {
            if (kullaniciId <= 0) throw new ArgumentException("Geçersiz KullaniciID.");
            if (string.IsNullOrWhiteSpace(adSoyad)) throw new ArgumentException("Ad Soyad zorunlu.");
            if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("E-posta zorunlu.");
            if (bolumId <= 0) throw new ArgumentException("Geçerli bir bölüm seçin.");

            using (var cn = new SqlConnection(_baglanti))
            using (var cmd = new SqlCommand(@"
                UPDATE dbo.Kullanicilar
                   SET AdSoyad = @AdSoyad, Email = @Email, BolumID = @BolumID
                 WHERE KullaniciID = @KullaniciID", cn))
            {
                cmd.Parameters.AddWithValue("@AdSoyad", adSoyad.Trim());
                cmd.Parameters.AddWithValue("@Email", email.Trim());
                cmd.Parameters.AddWithValue("@BolumID", bolumId);
                cmd.Parameters.AddWithValue("@KullaniciID", kullaniciId);
                cn.Open();
                var n = cmd.ExecuteNonQuery();
                if (n == 0) throw new InvalidOperationException("Güncellenecek kullanıcı bulunamadı.");
            }
        }

        public void KullaniciSifresiniAyarla(int kullaniciId, string yeniDuzSifre)
        {
            if (kullaniciId <= 0) throw new ArgumentException("Geçersiz KullaniciID.");
            string sifreHex = Sha256Hex(string.IsNullOrEmpty(yeniDuzSifre) ? "ChangeMe!2025" : yeniDuzSifre);

            using (var cn = new SqlConnection(_baglanti))
            using (var cmd = new SqlCommand(@"
                UPDATE dbo.Kullanicilar SET Sifre = @Sifre WHERE KullaniciID = @KullaniciID", cn))
            {
                cmd.Parameters.AddWithValue("@Sifre", sifreHex);
                cmd.Parameters.AddWithValue("@KullaniciID", kullaniciId);
                cn.Open();
                var n = cmd.ExecuteNonQuery();
                if (n == 0) throw new InvalidOperationException("Şifre güncellenemedi.");
            }
        }

        public void KullaniciSil(int kullaniciId)
        {
            if (kullaniciId <= 0) throw new ArgumentException("Geçersiz KullaniciID.");
            using (var cn = new SqlConnection(_baglanti))
            using (var cmd = new SqlCommand("DELETE FROM dbo.Kullanicilar WHERE KullaniciID = @id", cn))
            {
                cmd.Parameters.AddWithValue("@id", kullaniciId);
                cn.Open();
                var n = cmd.ExecuteNonQuery();
                if (n == 0) throw new InvalidOperationException("Silinecek kullanıcı bulunamadı.");
            }
        }
    }
}
