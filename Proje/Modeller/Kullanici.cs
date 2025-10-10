using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/// Bu model, uygulamadaki kullanıcı varlığını temsil eder.
/// (SRP: Sadece veri taşıma; davranış içermez)
// =============================================================
// SINAV TAKVİMİ - MODEL: Kullanici
// -------------------------------------------------------------
// Veritabanı: Kullanicilar (KullaniciID, AdSoyad, Email, Sifre, RolID, BolumID)
// Bu model isimleri DB kolonlarıyla birebir eşleşir.
// =============================================================
namespace Proje.Modeller
{
    public class Kullanici
    {
        public int KullaniciID { get; set; }
        public string AdSoyad { get; set; }
        public string RolAdi { get; set; }
        public string Email { get; set; }
        public string Sifre { get; set; }
        public int RolID { get; set; }
        public int? BolumID { get; set; }
        public string BolumAdi { get; set; }// NULL olabilir
    }
}
