using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace WindowsFormsApp2
{
    public class DoktorBilgiDAL
    {
        SqlConnection _connection = new SqlConnection(
            @"server=(localdb)\MSSQLLocalDB; initial catalog=HASTAKAYITBıl; Integrated security=True");

        void ConnectionControl()
        {
            if (_connection.State == System.Data.ConnectionState.Closed)
            {
                _connection.Open();
            }
        }

        public List<string> DoktorlariGetir()
        {
            ConnectionControl();
            SqlCommand cmd = new SqlCommand(
                "SELECT ID, DoktorAD, DoktorSoyAd, Odasi FROM dbo.DoktorBilgi",
                _connection);

            SqlDataReader reader = cmd.ExecuteReader();
            List<string> liste = new List<string>();

            while (reader.Read())
            {
                string tamGorunen = $"{reader["DoktorAD"]} {reader["DoktorSoyAd"]} - Oda {reader["Odasi"]}";
                liste.Add(tamGorunen);
            }

            reader.Close();
            _connection.Close();

            return liste;
        }

        public int DoktorIDGetir(string doktorAdiSoyadiOdasi)
        {
            ConnectionControl();

            SqlCommand cmd = new SqlCommand(
                "SELECT ID " +
                "FROM dbo.DoktorBilgi " +
                "WHERE (DoktorAd + ' ' + DoktorSoyAd + ' - Oda ' + CAST(Odasi AS nvarchar(10))) = @doktorAdiSoyadiOdasi",
                _connection);

            cmd.Parameters.AddWithValue("@doktorAdiSoyadiOdasi", doktorAdiSoyadiOdasi);

            object result = cmd.ExecuteScalar();
            _connection.Close();

            if (result != null && result != DBNull.Value)
                return Convert.ToInt32(result);

            return -1; // bulunamadı
        }

        // ID → "Ad Soyad - Oda X" formatında string döndüren metot

        public string   HastaRandevuBilgisiGetir(int hastaId)
        {
            ConnectionControl();
            SqlCommand cmd = new SqlCommand(
                "SELECT R.ID AS RandevuID, D.DoktorAD, D.DoktorSoyAd, R.RandevuTarihi, R.RandevuSaati " +
                "FROM dbo.RandevuTablosu R " +
                "JOIN dbo.DoktorBilgi D ON R.DoktorID = D.ID " +
                "WHERE R.HastaID = @hastaId",
                _connection);
            cmd.Parameters.AddWithValue("@hastaId", hastaId);
            SqlDataReader reader = cmd.ExecuteReader();
            string sonuc = "Randevu Bulunamadı";
            if (reader.Read())
            {
                sonuc = $"Randevu ID: {reader["RandevuID"]}, Doktor: {reader["DoktorAD"]} {reader["DoktorSoyAd"]}, Tarih: {Convert.ToDateTime(reader["RandevuTarihi"]).ToShortDateString()}, Saat: {reader["RandevuSaati"]}";
            }
            reader.Close();
            _connection.Close();
            return sonuc;
        }
        public string DoktorAdiSoyadiGetir(int doktorId)
        {
            ConnectionControl();

            SqlCommand cmd = new SqlCommand(
                "SELECT DoktorAD, DoktorSoyAd, Odasi FROM dbo.DoktorBilgi WHERE ID = @id",
                _connection);
            cmd.Parameters.AddWithValue("@id", doktorId);

            SqlDataReader reader = cmd.ExecuteReader();
            string sonuc = "Bilinmeyen Doktor";

            if (reader.Read())
            {
                sonuc = $"{reader["DoktorAD"]} {reader["DoktorSoyAd"]} - Oda {reader["Odasi"]}";
            }

            reader.Close();
            _connection.Close();

            return sonuc;
        }
    }
}