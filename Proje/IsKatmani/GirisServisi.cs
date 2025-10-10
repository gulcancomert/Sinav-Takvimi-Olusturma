// ===============================
// 📄 Proje/IsKatmani/GirisServisi.cs
//  + Admin/Kullanıcı CRUD burada
// ===============================
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Proje.Modeller;

namespace Proje.IsKatmani
{
    /// <summary>
    /// Giriş/doğrulama ve kullanıcı yönetimi (CRUD).
    /// Şifre düz metin karşılaştırılır (proje gereği). Prod için hash/salt önerilir.
    /// </summary>
    public class GirisServisi
    {
        private readonly string _baglanti =
            "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=SinavTakvimiDB;Integrated Security=True;TrustServerCertificate=True";

        private readonly HataYonetimiServisi _hata = new HataYonetimiServisi();

        // --- GİRİŞ ---
        public bool GirisYap(string email, string sifre, string rol)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(sifre))
                throw new ArgumentException("E-posta ve şifre boş olamaz.");

            try
            {
                using (var cn = new SqlConnection(_baglanti))
                using (var cmd = new SqlCommand(@"
                    SELECT TOP 1 k.KullaniciID, k.AdSoyad, k.Email, k.Sifre, k.RolID, k.BolumID, r.RolAdi
                      FROM Kullanicilar k
                      INNER JOIN Roller r ON k.RolID = r.RolID
                     WHERE LOWER(k.Email) = LOWER(@Email);", cn))
                {
                    cmd.Parameters.AddWithValue("@Email", email.Trim().ToLower());
                    cn.Open();
                    using (var dr = cmd.ExecuteReader())
                    {
                        if (!dr.Read())
                            throw new Exception("Kullanıcı bulunamadı.");

                        var sifreVeriTaban = dr["Sifre"].ToString();
                        var rolAdi = dr["RolAdi"].ToString();

                        if (sifreVeriTaban != sifre)
                            throw new Exception("Şifre hatalı.");

                        if (!string.Equals(rolAdi, rol, StringComparison.OrdinalIgnoreCase))
                            throw new Exception("Yetkisiz rol. Bu rol ile giriş yapamazsınız.");

                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                _hata.Logla(null, "Giriş Hatası", ex.ToString());
                throw;
            }
        }

        // --- ROLLER ---
        public DataTable RollerGetir()
        {
            var dt = new DataTable();
            using (var cn = new SqlConnection(_baglanti))
            using (var da = new SqlDataAdapter("SELECT RolID, RolAdi FROM Roller ORDER BY RolAdi;", cn))
            {
                da.Fill(dt);
            }
            return dt;
        }

        // --- KULLANICI LİSTELE (arama opsiyonel) ---
        public List<Kullanici> KullaniciListele(string ara = null)
        {
            var liste = new List<Kullanici>();
            using (var cn = new SqlConnection(_baglanti))
            using (var cmd = new SqlCommand(@"
                SELECT k.KullaniciID, k.AdSoyad, k.Email, k.Sifre, k.RolID, k.BolumID, r.RolAdi
                  FROM Kullanicilar k
                  INNER JOIN Roller r ON k.RolID = r.RolID
                 WHERE (@Ara IS NULL)
                    OR (k.AdSoyad LIKE '%' + @Ara + '%' OR k.Email LIKE '%' + @Ara + '%')
                 ORDER BY k.KullaniciID DESC;", cn))
            {
                cmd.Parameters.AddWithValue("@Ara", (object)ara ?? DBNull.Value);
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
                            Sifre = dr["Sifre"].ToString(),
                            RolID = Convert.ToInt32(dr["RolID"]),
                            RolAdi = dr["RolAdi"].ToString(),
                            BolumID = dr["BolumID"] == DBNull.Value ? (int?)null : Convert.ToInt32(dr["BolumID"])
                        });
                    }
                }
            }
            return liste;
        }

        // --- KULLANICI EKLE ---
        public int KullaniciEkle(Kullanici k)
        {
            if (string.IsNullOrWhiteSpace(k.AdSoyad) ||
                string.IsNullOrWhiteSpace(k.Email) ||
                string.IsNullOrWhiteSpace(k.Sifre))
                throw new ArgumentException("AdSoyad, Email ve Şifre zorunludur.");

            using (var cn = new SqlConnection(_baglanti))
            using (var cmd = new SqlCommand(@"
                INSERT INTO Kullanicilar (AdSoyad, Email, Sifre, RolID, BolumID)
                VALUES (@AdSoyad, @Email, @Sifre, @RolID, @BolumID);
                SELECT SCOPE_IDENTITY();", cn))
            {
                cmd.Parameters.AddWithValue("@AdSoyad", k.AdSoyad.Trim());
                cmd.Parameters.AddWithValue("@Email", k.Email.Trim());
                cmd.Parameters.AddWithValue("@Sifre", k.Sifre); // düz metin
                cmd.Parameters.AddWithValue("@RolID", k.RolID);
                cmd.Parameters.AddWithValue("@BolumID", (object)k.BolumID ?? DBNull.Value);

                cn.Open();
                var idObj = cmd.ExecuteScalar();
                return Convert.ToInt32(idObj);
            }
        }

        // --- KULLANICI GÜNCELLE ---
        public void KullaniciGuncelle(Kullanici k)
        {
            if (k.KullaniciID <= 0)
                throw new ArgumentException("Geçersiz KullaniciID.");

            using (var cn = new SqlConnection(_baglanti))
            using (var cmd = new SqlCommand(@"
                UPDATE Kullanicilar
                   SET AdSoyad = @AdSoyad,
                       Email   = @Email,
                       Sifre   = @Sifre,
                       RolID   = @RolID,
                       BolumID = @BolumID
                 WHERE KullaniciID = @Id;", cn))
            {
                cmd.Parameters.AddWithValue("@AdSoyad", k.AdSoyad.Trim());
                cmd.Parameters.AddWithValue("@Email", k.Email.Trim());
                cmd.Parameters.AddWithValue("@Sifre", k.Sifre);
                cmd.Parameters.AddWithValue("@RolID", k.RolID);
                cmd.Parameters.AddWithValue("@BolumID", (object)k.BolumID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Id", k.KullaniciID);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // --- KULLANICI SİL ---
        public void KullaniciSil(int kullaniciId)
        {
            using (var cn = new SqlConnection(_baglanti))
            using (var cmd = new SqlCommand("DELETE FROM Kullanicilar WHERE KullaniciID = @Id;", cn))
            {
                cmd.Parameters.AddWithValue("@Id", kullaniciId);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
