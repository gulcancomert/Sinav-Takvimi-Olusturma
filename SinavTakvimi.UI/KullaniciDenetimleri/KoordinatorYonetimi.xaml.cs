using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using Proje.IsKatmani;
using Proje.Modeller;

namespace SinavTakvimi.UI.KullaniciDenetimleri
{
    public partial class KoordinatorYonetimi : UserControl
    {
        private readonly KullaniciServisi _servis = new KullaniciServisi();
        private readonly BolumServisi _bolumServisi = new BolumServisi();
        private Kullanici _secili;

        public KoordinatorYonetimi()
        {
            InitializeComponent();
            BolumleriYukle();
            ListeyiYukle();
        }

        private void BolumleriYukle()
        {
            try
            {
                cmbBolum.ItemsSource = _bolumServisi.Listele();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ListeyiYukle()
        {
            try
            {
                List<Kullanici> liste = _servis.KoordinatorleriListele();
                dgKullanicilar.ItemsSource = liste;
                _secili = null;
                txtAdSoyad.Text = txtEmail.Text = string.Empty;
                txtSifre.Password = string.Empty;
                cmbBolum.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void dgKullanicilar_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _secili = dgKullanicilar.SelectedItem as Kullanici;
            if (_secili != null)
            {
                txtAdSoyad.Text = _secili.AdSoyad;
                txtEmail.Text = _secili.Email;
                cmbBolum.SelectedValue = _secili.BolumID;
                txtSifre.Password = string.Empty; // güvenlik için boş
            }
        }

        private void Ekle_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtAdSoyad.Text) ||
                    string.IsNullOrWhiteSpace(txtEmail.Text) ||
                    cmbBolum.SelectedValue == null)
                {
                    MessageBox.Show("Ad Soyad, E-posta ve Bölüm zorunludur.", "Uyarı",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Şifre boş gönderilirse servis içinde default tanımlanır.
                _servis.KoordinatorEkle(
                    txtAdSoyad.Text.Trim(),
                    txtEmail.Text.Trim(),
                    txtSifre.Password,
                    (int)cmbBolum.SelectedValue);

                ListeyiYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Guncelle_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_secili == null)
                {
                    MessageBox.Show("Güncellemek için listeden bir koordinatör seçin.",
                        "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtAdSoyad.Text) ||
                    string.IsNullOrWhiteSpace(txtEmail.Text) ||
                    cmbBolum.SelectedValue == null)
                {
                    MessageBox.Show("Ad Soyad, E-posta ve Bölüm zorunludur.", "Uyarı",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                _servis.KoordinatorGuncelle(
                    _secili.KullaniciID,
                    txtAdSoyad.Text.Trim(),
                    txtEmail.Text.Trim(),
                    (int)cmbBolum.SelectedValue);

                ListeyiYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SifreSifirla_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_secili == null)
                {
                    MessageBox.Show("Şifre sıfırlamak için listeden bir koordinatör seçin.",
                        "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var yeni = txtSifre.Password; // boşsa servis default verir
                _servis.KullaniciSifresiniAyarla(_secili.KullaniciID, yeni);
                MessageBox.Show("Şifre güncellendi.", "Bilgi", MessageBoxButton.OK, MessageBoxImage.Information);
                txtSifre.Password = string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Sil_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_secili == null)
                {
                    MessageBox.Show("Silmek için listeden bir koordinatör seçin.",
                        "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (MessageBox.Show($"“{_secili.AdSoyad}” adlı koordinatörü silmek istiyor musunuz?",
                                    "Onay", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                    return;

                _servis.KullaniciSil(_secili.KullaniciID);
                ListeyiYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Yenile_Click(object sender, RoutedEventArgs e)
        {
            ListeyiYukle();
        }
    }
}
