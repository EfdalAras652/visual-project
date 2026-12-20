using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public class HastakayıtDAL
    {
        SqlConnection _connection = new SqlConnection(@"server=(localdb)\MSSQLLocalDB; initial catalog=HASTAKAYITBıl; Integrated security=True");

        void ConnectionControl()
        {
            if (_connection.State == ConnectionState.Closed)
            {
                _connection.Open();
            }
        }

        public void HastaEkle(HASTAKAYIT hastakayıt)
        {
            ConnectionControl();
            SqlCommand command = new SqlCommand("insert into dbo.HastaBilgiTablosu ( HastaAd, HastaSoyad, adres, mail, sifre, TCNO, Telefon) values ( @HastaAd, @HastaSoyad, @adres, @mail, @sifre,@TCNO,@Telefon)", _connection);

            command.Parameters.AddWithValue("@HastaAd", hastakayıt.HastaAd);
            command.Parameters.AddWithValue("@HastaSoyad", hastakayıt.HastaSoyad);

            command.Parameters.AddWithValue("@adres", hastakayıt.adres);
            command.Parameters.AddWithValue("@mail", hastakayıt.mail);
            command.Parameters.AddWithValue("@sifre", hastakayıt.sifre);
            command.Parameters.AddWithValue("@TCNO", hastakayıt.TCNO);
            command.Parameters.AddWithValue("@Telefon", hastakayıt.Telefon);
            command.ExecuteNonQuery();
            _connection.Close();
        }

        // Aynı TC ile ikinci kayıt açılmasın
        public bool TcKayitliMi(long TCNO)
        {
            ConnectionControl();
            SqlCommand command = new SqlCommand("select COUNT(*) from dbo.HastaBilgiTablosu where TCNO=@TCNO", _connection);
            command.Parameters.AddWithValue("@TCNO", TCNO);
            int sonuc = Convert.ToInt32(command.ExecuteScalar());
            _connection.Close();
            return sonuc > 0;
        }

        public bool HastaVarmi(long TCNO, string sifre)
        {
            ConnectionControl();
            SqlCommand command = new SqlCommand("select COUNT(*) from dbo.HastaBilgiTablosu where TCNO=@TCNO and sifre=@sifre", _connection);
            command.Parameters.AddWithValue("@TCNO", TCNO);
            command.Parameters.AddWithValue("@sifre", sifre);
            int sonuc = Convert.ToInt32(command.ExecuteScalar());

            _connection.Close();

            return sonuc > 0;


        }
        public int HastaIDGetir(long tc, string sifre)
        {
            ConnectionControl();

            SqlCommand cmd = new SqlCommand(
                "SELECT ID FROM HastaBilgiTablosu WHERE TCNO = @TC AND sifre = @SIFRE",
                _connection);

            cmd.Parameters.AddWithValue("@TC", tc);
            cmd.Parameters.AddWithValue("@SIFRE", sifre);

            object result = cmd.ExecuteScalar();
            _connection.Close();

            if (result != null)
                return Convert.ToInt32(result);
            else
                return -1; // Bulunamadı
        }
        public string HastaAdSoyadGetir(int hastaId)
        {
            ConnectionControl();

            using (SqlCommand cmd = new SqlCommand(
                "SELECT HastaAd, HastaSoyad FROM dbo.HastaBilgiTablosu WHERE ID = @id",
                _connection))
            {
                cmd.Parameters.AddWithValue("@id", hastaId);

                SqlDataReader dr = cmd.ExecuteReader();
                string sonuc = "";

                if (dr.Read())
                {
                    string ad = dr["HastaAd"].ToString().Trim();
                    string soyad = dr["HastaSoyad"].ToString().Trim();
                    sonuc = ad + " " + soyad;
                }

                dr.Close();
                _connection.Close();
                return sonuc;
            }
        }

    }
}
