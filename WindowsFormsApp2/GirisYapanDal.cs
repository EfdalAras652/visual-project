using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;   
using System.Data.SqlClient;
using System.Data;

namespace WindowsFormsApp2
{
    public class GirisYapanDal
    {
        SqlConnection _connection = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=HASTAKAYITBıl;Integrated Security=True");
    

    public void ConnectionControl()
        {
            if (_connection.State == ConnectionState.Closed)
            {
                _connection.Open();
            }
        }

        public void HastaGirisYapan(long TCNO,string Sifre)
        {
            ConnectionControl();
            SqlCommand command = new SqlCommand("Insert Into dbo.GirisYapanBilgi (GirisYapanTc, Sifresi) Values (@GirisYapanTc, @Sifresi)", _connection);
            command.Parameters.AddWithValue("@GirisYapanTC", TCNO);
            command.Parameters.AddWithValue("@Sifresi", Sifre);
            command.ExecuteNonQuery();
            _connection.Close();
        }



    } }
