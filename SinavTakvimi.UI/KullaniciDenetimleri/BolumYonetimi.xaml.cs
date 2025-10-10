using Proje.IsKatmani;
using Proje.Modeller;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace SinavTakvimi.UI.KullaniciDenetimleri
{
    /// <summary>
    /// Bölüm yönetimi ekranı: Ekle, Güncelle, Sil, Listele
    /// </summary>
    public partial class BolumYonetimi : UserControl
    {
        private readonly BolumServisi _servis = new BolumServisi();
        private Bolum _secili;  // Seçili satır

        public BolumYonetimi()
        {
            InitializeComponent();
            ListeyiYukle();
        }

        private void ListeyiYukle()
        {
            try
            {
                List<Bolum> liste = _servis.Listele();
                dgBolumler.ItemsSource = liste;
                _secili = null;
                txtBolumAdi.Text = string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void dgBolumler_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _secili = dgBolumler.SelectedItem as Bolum;
            if (_secili != null)
                txtBolumAdi.Text = _secili.BolumAdi;
        }

        private void Ekle_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var ad = (txtBolumAdi.Text ?? "").Trim();
                if (string.IsNullOrWhiteSpace(ad))
                {
                    MessageBox.Show("Bölüm adı zorunludur.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                _servis.Ekle(ad);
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
                    MessageBox.Show("Güncellemek için listeden bir bölüm seçin.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var ad = (txtBolumAdi.Text ?? "").Trim();
                if (string.IsNullOrWhiteSpace(ad))
                {
                    MessageBox.Show("Bölüm adı zorunludur.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                _servis.Guncelle(_secili.BolumID, ad);
                ListeyiYukle();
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
                    MessageBox.Show("Silmek için listeden bir bölüm seçin.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (MessageBox.Show($"“{_secili.BolumAdi}” adlı bölümü silmek istiyor musunuz?",
                                    "Onay", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                    return;

                _servis.Sil(_secili.BolumID);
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