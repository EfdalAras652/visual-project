using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        public string Sf;
       
        public Form1()
        {
            InitializeComponent();
            EkranYardimcisi.Boyutlandir(this, panel1);
            this.AcceptButton = btnGiris;   // Enter ile giriş
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnKayıtOl_Click(object sender, EventArgs e)
        {
            
            Form2 form = new Form2();
            form.Show();
            this.Hide();


        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string tc = txtBoxTCNO.Text.Trim();
            string sifre = txtBoxSIFRE.Text.Trim();
            if (string.IsNullOrWhiteSpace(tc) || string.IsNullOrWhiteSpace(sifre))
            {
                MessageBox.Show("TC ve şifre boş olamaz.");
                return;
            }

            if (!long.TryParse(tc, out long tcNo))
            {
                MessageBox.Show("TC No sadece rakam olmalıdır.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(
                @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=HASTAKAYITBıl;Integrated Security=True"))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT ID, HastaAd, HastaSoyad FROM HastaBilgiTablosu " +
                    "WHERE TcNo=@tc AND Sifre=@sifre", conn);

                cmd.Parameters.AddWithValue("@tc", tcNo);
                cmd.Parameters.AddWithValue("@sifre", sifre);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    int hastaId = (int)dr["ID"];
                    string adSoyad = dr["HastaAd"].ToString().Trim() + " " + dr["HastaSoyad"].ToString().Trim();

                    // İster debug için göster:
                    // MessageBox.Show($"Giriş başarılı. HastaId = {hastaId}, {adSoyad}");

                    // Sadece başarılı girişler kaydedilir
                    GirisYapanDal grs = new GirisYapanDal();
                    grs.HastaGirisYapan(tcNo, sifre);
                    txtBoxSIFRE.Text = "";

                    Form3 frm = new Form3(hastaId, adSoyad);   // 🔴 ÖNEMLİ
                    frm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("TC veya şifre hatalı.");
                }

                dr.Close();




            }
        }

        private void txtBoxTCNO_TextChanged(object sender, EventArgs e)
        {
            
        }

        public void txtBoxSIFRE_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Form form = new Form4();
            form.Show();
            this.Hide();
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            Form6 fr = new Form6();
            fr.Show();
            this.Hide();
        }
    }
}
