using System.Windows;
using SinavTakvimi.UI.KullaniciDenetimleri;

namespace SinavTakvimi.UI.Ekranlar
{
    public partial class AdminPanel : Window
    {
        public AdminPanel()
        {
            InitializeComponent();
            // Varsayılan görünüm: Bölümler (istersen Kullanıcılar yapabilirsin)
            Icerik.Content = new BolumYonetimi();
        }

        private void Bolumler_Click(object sender, RoutedEventArgs e)
            => Icerik.Content = new BolumYonetimi();

        private void Koordinatorler_Click(object sender, RoutedEventArgs e)
            => Icerik.Content = new KoordinatorYonetimi();

        private void Derslikler_Click(object sender, RoutedEventArgs e)
            => Icerik.Content = new DerslikYonetimi();

        private void Dersler_Click(object sender, RoutedEventArgs e)
            => Icerik.Content = new DersYonetimi();

        private void Ogrenciler_Click(object sender, RoutedEventArgs e)
            => Icerik.Content = new OgrenciYonetimi();

        private void SinavProgrami_Click(object sender, RoutedEventArgs e)
            => Icerik.Content = new SinavProgrami();

        private void OturmaPlani_Click(object sender, RoutedEventArgs e)
            => Icerik.Content = new OturmaPlani();

        private void Raporlar_Click(object sender, RoutedEventArgs e)
            => Icerik.Content = new Raporlar();

        private void Kullanicilar_Click(object sender, RoutedEventArgs e)
            => Icerik.Content = new KullaniciYonetimi();

        private void Cikis_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().Show();
            Close();
        }
    }
}
