using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace WindowsFormsApp2
{
    public class RandevuDal
    {
        SqlConnection _connection = new SqlConnection(
            @"server=(localdb)\MSSQLLocalDB; initial catalog=HASTAKAYITBıl; Integrated security=True");

        public void ConnectionControl()
        {
            if (_connection.State == System.Data.ConnectionState.Closed)
            {
                _connection.Open();
            }
        }

        // TÜM RANDEVULARI ÇEK
        public List<Randevu> GetAll()
        {
            ConnectionControl();
            SqlCommand command = new SqlCommand("SELECT * FROM dbo.RandevuTablosu", _connection);
            SqlDataReader reader = command.ExecuteReader();
            List<Randevu> randevuList = new List<Randevu>();

            while (reader.Read())
            {
                Randevu randevu = new Randevu
                {
                    // PK kolonu: ID
                    RandevuId = Convert.ToInt32(reader["ID"]),
                    HastaId = Convert.ToInt32(reader["HastaId"]),
                    DoktorId = Convert.ToInt32(reader["DoktorId"]),
                    RandevuTarihi = Convert.ToDateTime(reader["RandevuTarihi"]),
                    RandevuSaati = reader["RandevuSaati"].ToString()
                };
                randevuList.Add(randevu);
            }

            reader.Close();
            _connection.Close();
            return randevuList;
        }

        // BELİRLİ DOKTOR + TARİH İÇİN DOLU SAATLER (YENİ RANDEVU İÇİN)
        public List<string> DoluSaatleriGetir(int doktorId, DateTime tarih)
        {
            ConnectionControl();

            using (SqlCommand cmd = new SqlCommand(
                "SELECT RandevuSaati " +
                "FROM dbo.RandevuTablosu " +
                "WHERE DoktorID = @d AND RandevuTarihi = @t",
                _connection))
            {
                cmd.Parameters.AddWithValue("@d", doktorId);
                cmd.Parameters.AddWithValue("@t", tarih.Date);   // RandevuTarihi = date

                SqlDataReader dr = cmd.ExecuteReader();
                List<string> liste = new List<string>();

                while (dr.Read())
                    liste.Add(dr["RandevuSaati"].ToString());

                dr.Close();
                _connection.Close();
                return liste;
            }
        }

        // GÜNCELLEME İÇİN: AYNI DOKTOR+TARİH’TE, BU ID HARİÇ DOLU SAATLER
        public List<string> DoluSaatleriGetirGuncelle(int doktorId, DateTime tarih, int randevuId)
        {
            ConnectionControl();

            using (SqlCommand cmd = new SqlCommand(
                "SELECT RandevuSaati " +
                "FROM dbo.RandevuTablosu " +
                "WHERE DoktorID = @d AND RandevuTarihi = @t AND ID <> @id",
                _connection))
            {
                cmd.Parameters.AddWithValue("@d", doktorId);
                cmd.Parameters.AddWithValue("@t", tarih.Date);
                cmd.Parameters.AddWithValue("@id", randevuId);

                SqlDataReader dr = cmd.ExecuteReader();
                List<string> liste = new List<string>();

                while (dr.Read())
                    liste.Add(dr["RandevuSaati"].ToString());

                dr.Close();
                _connection.Close();
                return liste;
            }
        }

        // YENİ RANDEVU EKLE
        public void Add(Randevu randevu)
        {
            ConnectionControl();
            SqlCommand command = new SqlCommand(
                "INSERT INTO dbo.RandevuTablosu (HastaId, DoktorId, RandevuTarihi, RandevuSaati) " +
                "VALUES (@HastaId, @DoktorId, @RandevuTarihi, @RandevuSaati)",
                _connection);

            command.Parameters.AddWithValue("@HastaId", randevu.HastaId);
            command.Parameters.AddWithValue("@DoktorId", randevu.DoktorId);
            command.Parameters.AddWithValue("@RandevuTarihi", randevu.RandevuTarihi);
            command.Parameters.AddWithValue("@RandevuSaati", randevu.RandevuSaati);

            command.ExecuteNonQuery();
            _connection.Close();
        }

        // BİR HASTANIN TÜM RANDEVULARI
        public List<Randevu> GetByHastaId(int hastaId)
        {
            ConnectionControl();

            SqlCommand command = new SqlCommand(
                "SELECT * FROM dbo.RandevuTablosu WHERE HastaId = @HastaId ORDER BY RandevuTarihi, RandevuSaati",
                _connection);
            command.Parameters.AddWithValue("@HastaId", hastaId);

            SqlDataReader reader = command.ExecuteReader();
            List<Randevu> list = new List<Randevu>();

            while (reader.Read())
            {
                list.Add(new Randevu
                {
                    RandevuId = Convert.ToInt32(reader["ID"]),   // PK kolonu
                    HastaId = Convert.ToInt32(reader["HastaId"]),
                    DoktorId = Convert.ToInt32(reader["DoktorId"]),
                    RandevuTarihi = Convert.ToDateTime(reader["RandevuTarihi"]),
                    RandevuSaati = reader["RandevuSaati"].ToString()
                });
            }

            reader.Close();
            _connection.Close();
            return list;
        }

        // TEK RANDEVU GETİR (ID İLE)
        public Randevu GetById(int ID)
        {
            ConnectionControl();

            SqlCommand command = new SqlCommand(
                "SELECT * FROM dbo.RandevuTablosu WHERE ID = @ID",
                _connection);
            command.Parameters.AddWithValue("@ID", ID);

            SqlDataReader reader = command.ExecuteReader();
            Randevu r = null;

            if (reader.Read())
            {
                r = new Randevu
                {
                    RandevuId = Convert.ToInt32(reader["ID"]),
                    HastaId = Convert.ToInt32(reader["HastaId"]),
                    DoktorId = Convert.ToInt32(reader["DoktorId"]),
                    RandevuTarihi = Convert.ToDateTime(reader["RandevuTarihi"]),
                    RandevuSaati = reader["RandevuSaati"].ToString()
                };
            }

            reader.Close();
            _connection.Close();
            return r;
        }

        // RANDEVU GÜNCELLE
        public void Update(Randevu randevu)
        {
            ConnectionControl();
            SqlCommand command = new SqlCommand(
                "UPDATE dbo.RandevuTablosu " +
                "SET HastaId=@HastaId, DoktorId=@DoktorId, RandevuTarihi=@RandevuTarihi, RandevuSaati=@RandevuSaati " +
                "WHERE ID=@ID",
                _connection);

            command.Parameters.AddWithValue("@HastaId", randevu.HastaId);
            command.Parameters.AddWithValue("@DoktorId", randevu.DoktorId);
            command.Parameters.AddWithValue("@RandevuTarihi", randevu.RandevuTarihi);
            command.Parameters.AddWithValue("@RandevuSaati", randevu.RandevuSaati);
            command.Parameters.AddWithValue("@ID", randevu.RandevuId);

            command.ExecuteNonQuery();
            _connection.Close();
        }

        // RANDEVU SİL
        public void Delete(int randevuId)
        {
            ConnectionControl();

            SqlCommand command = new SqlCommand(
                "DELETE FROM dbo.RandevuTablosu WHERE ID = @ID",
                _connection);

            command.Parameters.AddWithValue("@ID", randevuId);

            command.ExecuteNonQuery();
            _connection.Close();
        }

    
    public List<Randevu> GetByDoktorId(int doktorId)
        {
            ConnectionControl();

            SqlCommand command = new SqlCommand(
                "SELECT * FROM dbo.RandevuTablosu WHERE DoktorID= @DoktorId ORDER BY RandevuTarihi, RandevuSaati",
                _connection);

            command.Parameters.AddWithValue("@DoktorId", doktorId);

            SqlDataReader reader = command.ExecuteReader();
            List<Randevu> list = new List<Randevu>();

            while (reader.Read())
            {
                list.Add(new Randevu
                {
                    RandevuId = Convert.ToInt32(reader["ID"]),   // PK kolonu ID ise
                    HastaId = Convert.ToInt32(reader["HastaId"]),
                    DoktorId = Convert.ToInt32(reader["DoktorId"]),
                    RandevuTarihi = Convert.ToDateTime(reader["RandevuTarihi"]),
                    RandevuSaati = reader["RandevuSaati"].ToString()
                });
            }

            reader.Close();
            _connection.Close();
            return list;
        }

    } }
