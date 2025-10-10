// =============================================
// 📄 SinavTakvimi.UI/KullaniciDenetimleri/KullaniciYonetimi.xaml.cs
// =============================================
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using Proje.IsKatmani;
using Proje.Modeller;

namespace SinavTakvimi.UI.KullaniciDenetimleri
{
    public partial class KullaniciYonetimi : UserControl
    {
        private readonly GirisServisi _servis = new GirisServisi();

        public KullaniciYonetimi()
        {
            InitializeComponent();
            RollerYukle();
            ListeYukle();
            grid.SelectionChanged += Grid_SelectionChanged;
        }

        private void RollerYukle()
        {
            var dt = _servis.RollerGetir();
            cmbRol.ItemsSource = dt.DefaultView;
        }

        private void ListeYukle(string ara = null)
        {
            var liste = _servis.KullaniciListele(ara);
            grid.ItemsSource = liste; // List<Kullanici>
        }

        private void Ara_Click(object sender, RoutedEventArgs e)
        {
            ListeYukle(txtAra.Text?.Trim());
        }

        private void Yenile_Click(object sender, RoutedEventArgs e)
        {
            txtAra.Text = string.Empty;
            ListeYukle();
            TemizleForm();
        }

        private void Grid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var secili = grid.SelectedItem as Kullanici;
            if (secili == null) return;

            txtAdSoyad.Text = secili.AdSoyad;
            txtEmail.Text = secili.Email;
            txtSifre.Password = secili.Sifre;
            txtBolumID.Text = secili.BolumID.HasValue ? secili.BolumID.Value.ToString() : "";
            cmbRol.SelectedValue = secili.RolID;
        }

        private void Ekle_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var k = OkuForm();
                var id = _servis.KullaniciEkle(k);
                MessageBox.Show("Kullanıcı eklendi. ID: " + id, "Bilgi", MessageBoxButton.OK, MessageBoxImage.Information);
                ListeYukle();
                TemizleForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Guncelle_Click(object sender, RoutedEventArgs e)
        {
            var secili = grid.SelectedItem as Kullanici;
            if (secili == null)
            {
                MessageBox.Show("Lütfen listeden bir kullanıcı seçiniz.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var k = OkuForm();
                k.KullaniciID = secili.KullaniciID;
                _servis.KullaniciGuncelle(k);
                MessageBox.Show("Kullanıcı güncellendi.", "Bilgi", MessageBoxButton.OK, MessageBoxImage.Information);
                ListeYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Sil_Click(object sender, RoutedEventArgs e)
        {
            var secili = grid.SelectedItem as Kullanici;
            if (secili == null)
            {
                MessageBox.Show("Lütfen listeden bir kullanıcı seçiniz.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show("Silmek istediğinize emin misiniz?", "Onay", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                return;

            try
            {
                _servis.KullaniciSil(secili.KullaniciID);
                MessageBox.Show("Kullanıcı silindi.", "Bilgi", MessageBoxButton.OK, MessageBoxImage.Information);
                ListeYukle();
                TemizleForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private Kullanici OkuForm()
        {
            if (string.IsNullOrWhiteSpace(txtAdSoyad.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtSifre.Password) ||
                cmbRol.SelectedValue == null)
                throw new Exception("Ad Soyad, E-posta, Şifre ve Rol zorunludur.");

            int? bolumId = null;
            if (!string.IsNullOrWhiteSpace(txtBolumID.Text))
            {
                int tmp;
                if (!int.TryParse(txtBolumID.Text.Trim(), out tmp))
                    throw new Exception("BölümID sayısal olmalıdır.");
                bolumId = tmp;
            }

            return new Kullanici
            {
                AdSoyad = txtAdSoyad.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Sifre = txtSifre.Password,
                RolID = Convert.ToInt32(cmbRol.SelectedValue),
                BolumID = bolumId
            };
        }

        private void TemizleForm()
        {
            txtAdSoyad.Text = "";
            txtEmail.Text = "";
            txtSifre.Password = "";
            txtBolumID.Text = "";
            cmbRol.SelectedIndex = -1;
            grid.SelectedItem = null;
        }
    }
}
