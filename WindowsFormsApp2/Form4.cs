using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;

namespace WindowsFormsApp2
{
    public partial class Form4 : Form
    {
        SqlConnection _connection = new SqlConnection(@"server=(localdb)\MSSQLLocalDB; initial catalog=HASTAKAYITBıl; Integrated security=True");

        void ConnectionControl()
        {
            if (_connection.State == ConnectionState.Closed)
            {
                _connection.Open();
            }
        }
        public Form4()
        {
            InitializeComponent();
            EkranYardimcisi.GeriButonuEkle(this, guna2GradientPanel1, "◀ GERİ");
            EkranYardimcisi.Boyutlandir(this, guna2GradientPanel1);
            EkranYardimcisi.KapanincaGiriseDon(this);
            this.AcceptButton = GONDER;
        }

        
        private string SifreDogruMu(string email, string tc, string tel)
        {
            ConnectionControl();
            string sifre = null;

            string sql = "SELECT sifre FROM dbo.HastaBilgiTablosu WHERE mail = @Mail AND TCNO = @TC AND Telefon = @Tel";

            using (SqlCommand cmd = new SqlCommand(sql, _connection))
            {
                cmd.Parameters.AddWithValue("@Mail", email);
                cmd.Parameters.AddWithValue("@TC", tc);
                cmd.Parameters.AddWithValue("@Tel", tel);

                object result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    sifre = result.ToString();
                }
            }

            _connection.Close();
            return sifre;
        }
        private void GONDER_Click(object sender, EventArgs e)
        {
            string email = txtMAIL.Text.Trim();
            string tc = txtTCNO.Text.Trim();
            string tel = txtTelNO.Text.Trim();

            // 1) Boş alan kontrolü
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(tc) ||
                string.IsNullOrWhiteSpace(tel))
            {
                MessageBox.Show("Lütfen TC, Telefon ve Mail alanlarını eksiksiz doldurun.");
                return;
            }

            // 2) TC kontrol (11 hane ve sadece rakam)
            if (tc.Length != 11 || !tc.All(char.IsDigit))
            {
                MessageBox.Show("TC Kimlik Numarası 11 haneli olmalıdır.");
                return;
            }

            // 3) Telefon kontrol (en az 10 hane)
            if (tel.Length < 10 || !tel.All(char.IsDigit))
            {
                MessageBox.Show("Telefon numarası geçerli değil. Sadece rakam giriniz.");
                return;
            }

            // 4) Veritabanından şifreyi çek (hem mail hem TC hem tel doğrulanacak)
            string sifre = SifreDogruMu(email, tc, tel);

            if (sifre == null)
            {
                MessageBox.Show("Bu bilgilerle eşleşen bir kullanıcı bulunamadı!");
                return;
            }

            try
            {
                // 5) Mail gönderme
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress("saglikocagisifre@gmail.com");
                mail.To.Add(email);
                mail.Subject = "Şifreniz";
                mail.Body = $"Merhaba,\n\nSistemde kayıtlı şifreniz: {sifre}\n\nİyi günler.";
                mail.IsBodyHtml = false;

                SmtpClient smtp = new SmtpClient();
                smtp.Host = "smtp.gmail.com";
                smtp.Port = 587;
                smtp.EnableSsl = true;

                smtp.Credentials = new NetworkCredential(
                    "saglikocagisifre@gmail.com",
                    "xnak hsaw uhip ptel"
                );

                smtp.Send(mail);

                MessageBox.Show("Şifreniz mail adresinize gönderildi.");
                this.Close();   // Giriş ekranına döner
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mail gönderilirken hata: " + ex.Message);
            }
        }
    }

}
