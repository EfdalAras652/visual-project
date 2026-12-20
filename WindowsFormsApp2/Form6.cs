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


namespace WindowsFormsApp2
{
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
            EkranYardimcisi.GeriButonuEkle(this, panel1, "◀ GERİ");
            EkranYardimcisi.Boyutlandir(this, panel1);
            EkranYardimcisi.KapanincaGiriseDon(this);
            this.AcceptButton = btnGiris;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string tc = txtDoktorTC.Text.Trim();
            string sifre = txtDoktorSifre.Text.Trim();



            if (string.IsNullOrWhiteSpace(tc) || string.IsNullOrWhiteSpace(sifre))
            {
                MessageBox.Show("TC ve şifre boş olamaz.");
                return;
            }
            using (SqlConnection _connection = new SqlConnection(@"server=(localdb)\MSSQLLocalDB; initial catalog=HASTAKAYITBıl; Integrated security=True"))
            {
                _connection.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT ID FROM dbo.DoktorBilgi WHERE TcNo = @TCNO AND Sifre = @Sifre", _connection))
                {
                    cmd.Parameters.AddWithValue("@TCNO", tc);
                    cmd.Parameters.AddWithValue("@Sifre", sifre);
                    object result = cmd.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                    {
                        MessageBox.Show("Geçersiz TC veya şifre.");
                        return;
                    }
                    int doktorId = Convert.ToInt32(result);
                    Form7 frm7 = new Form7(doktorId);
                    frm7.Show();
                    this.Close();
                }
               
            }
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            BackColor = Color.LightBlue;

        }
    }
}
