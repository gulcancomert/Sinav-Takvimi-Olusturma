using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Proje.Modeller;

namespace Proje.IsKatmani
{
    /// <summary>
    /// Bölüm CRUD işlemlerini gerçekleştirir.
    /// </summary>
    public class BolumServisi
    {
        private readonly string _baglanti =
            "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=SinavTakvimiDB;Integrated Security=True;TrustServerCertificate=True";

        public List<Bolum> Listele()
        {
            var sonuc = new List<Bolum>();
            using (var cn = new SqlConnection(_baglanti))
            using (var cmd = new SqlCommand(@"SELECT BolumID, BolumAdi 
                                              FROM dbo.Bolumler 
                                              ORDER BY BolumAdi", cn))
            {
                cn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        sonuc.Add(new Bolum
                        {
                            BolumID = Convert.ToInt32(dr["BolumID"]),
                            BolumAdi = dr["BolumAdi"].ToString()
                        });
                    }
                }
            }
            return sonuc;
        }

        public void Ekle(string bolumAdi)
        {
            if (string.IsNullOrWhiteSpace(bolumAdi))
                throw new ArgumentException("Bölüm adı boş olamaz.");

            using (var cn = new SqlConnection(_baglanti))
            using (var cmd = new SqlCommand(@"INSERT INTO dbo.Bolumler (BolumAdi) VALUES (@adi)", cn))
            {
                cmd.Parameters.AddWithValue("@adi", bolumAdi.Trim());
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Guncelle(int bolumId, string bolumAdi)
        {
            if (bolumId <= 0)
                throw new ArgumentException("Geçersiz BölümID.");
            if (string.IsNullOrWhiteSpace(bolumAdi))
                throw new ArgumentException("Bölüm adı boş olamaz.");

            using (var cn = new SqlConnection(_baglanti))
            using (var cmd = new SqlCommand(@"UPDATE dbo.Bolumler 
                                              SET BolumAdi = @adi 
                                              WHERE BolumID = @id", cn))
            {
                cmd.Parameters.AddWithValue("@adi", bolumAdi.Trim());
                cmd.Parameters.AddWithValue("@id", bolumId);
                cn.Open();
                var etkilenen = cmd.ExecuteNonQuery();
                if (etkilenen == 0)
                    throw new InvalidOperationException("Güncellenecek kayıt bulunamadı.");
            }
        }

        public void Sil(int bolumId)
        {
            if (bolumId <= 0)
                throw new ArgumentException("Geçersiz BölümID.");

            using (var cn = new SqlConnection(_baglanti))
            using (var cmd = new SqlCommand(@"DELETE FROM dbo.Bolumler WHERE BolumID = @id", cn))
            {
                cmd.Parameters.AddWithValue("@id", bolumId);
                cn.Open();
                var etkilenen = cmd.ExecuteNonQuery();
                if (etkilenen == 0)
                    throw new InvalidOperationException("Silinecek kayıt bulunamadı.");
            }
        }
    }
}
