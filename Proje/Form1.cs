using System;
using System.Windows.Forms;
using Proje.VeriYapisi;

namespace Proje
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string mesaj;
            bool sonuc = VeritabaniBaglantisi.BaglantiyiTestEt(out mesaj);

            if (sonuc)
                MessageBox.Show(mesaj, "Bağlantı Durumu", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show(mesaj, "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
 
