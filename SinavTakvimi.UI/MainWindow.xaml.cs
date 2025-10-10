using System.Windows;
using SinavTakvimi.UI.Ekranlar;

namespace SinavTakvimi.UI
{
    public partial class MainWindow : Window
    {
        private void AdminButton_Click(object sender, RoutedEventArgs e)
        {
            new AdminGiris().Show();
            this.Close();
        }

        private void KoordinatorButton_Click(object sender, RoutedEventArgs e)
        {
            new KoordinatorGiris().Show();
            this.Close();
        }
    }
}