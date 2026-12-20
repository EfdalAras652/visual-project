using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            EkranYardimcisi.GeriButonuEkle(this, panel1, "◀ GERİ");
            EkranYardimcisi.Boyutlandir(this, panel1);
            EkranYardimcisi.KapanincaGiriseDon(this);
            this.AcceptButton = btnKayıtol2;
        }

        private void btnKayıtol2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(g2txtAd.Text) ||
        string.IsNullOrWhiteSpace(g2txtSoyad.Text) ||
        string.IsNullOrWhiteSpace(g2txtTc.Text) ||
        string.IsNullOrWhiteSpace(g2txtTel.Text) ||
        string.IsNullOrWhiteSpace(g2txtSifre.Text) ||
        string.IsNullOrWhiteSpace(g2txtMail.Text) ||
        string.IsNullOrWhiteSpace(g2txtAdres.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz!",
                                "Eksik Bilgi",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return; // kayıt işlemini durdur
            }

            // 2) Number (TC ve Telefon) valid mi?
            if (!long.TryParse(g2txtTc.Text, out _) ||
                !long.TryParse(g2txtTel.Text, out _))
            {
                MessageBox.Show("TC No ve Telefon sadece rakam olmalıdır!",
                                "Hatalı Giriş",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                return;
            }

            if (g2txtTc.Text.Trim().Length != 11)
            {
                MessageBox.Show("TC Kimlik Numarası 11 haneli olmalıdır!",
                                "Hatalı Giriş",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                return;
            }

            HastakayıtDAL hastakayıtDAL = new HastakayıtDAL();

            if (hastakayıtDAL.TcKayitliMi(Convert.ToInt64(g2txtTc.Text)))
            {
                MessageBox.Show("Bu TC No ile zaten kayıt var. Giriş yapabilirsiniz.",
                                "Kayıt Mevcut",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            hastakayıtDAL.HastaEkle(new HASTAKAYIT
            {
                HastaAd = g2txtAd.Text.Trim(),
                HastaSoyad = g2txtSoyad.Text.Trim(),
                TCNO = Convert.ToInt64(g2txtTc.Text),
                Telefon = Convert.ToInt64(g2txtTel.Text),
                sifre = g2txtSifre.Text.Trim(),
                adres= g2txtAdres.Text.Trim(),
                mail= g2txtMail.Text.Trim()
            });

           MessageBox.Show("Kayıt Başarılı");
            this.Close();  // Kapanınca giriş ekranı tekrar görünür
        }
    }
}
