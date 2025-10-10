using System;
using System.Threading.Tasks;
using System.Windows;
using Proje.IsKatmani;

namespace SinavTakvimi.UI.Ekranlar
{
    public partial class AdminGiris : Window
    {
        public AdminGiris()
        {
            InitializeComponent();
        }

        private async void Giris_Click(object sender, RoutedEventArgs e)
        {
            lblHata.Text = "";
            var eposta = (txtEposta.Text ?? "").Trim();
            var parola = txtParola.Password ?? "";

            if (string.IsNullOrWhiteSpace(eposta) || string.IsNullOrWhiteSpace(parola))
            {
                lblHata.Text = "E-posta ve şifre zorunludur.";
                return;
            }

            try
            {
                var servis = new GirisServisi();
                bool basarili = await Task.Run(() => servis.GirisYap(eposta, parola, "Admin"));

                if (basarili)
                {
                    new AdminPanel().Show();
                    this.Close();
                }
                else
                {
                    lblHata.Text = "Giriş başarısız.";
                }
            }
            catch (Exception ex)
            {
                lblHata.Text = ex.Message;
            }
        }

        private void Geri_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().Show();
            this.Close();
        }
    }
}
