using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form3 : Form
    {
        private int DoktorId = -1;
        private int HastaId = -1;
        private string HastaAdSoyad;   // ad + soyad buraya gelecek

        public Form3()
        {
            InitializeComponent();
            EkranYardimcisi.TabloAyarla(dgvRandevuBilgi);
            EkranYardimcisi.GeriButonuEkle(this, panel1, "ÇIKIŞ");
            EkranYardimcisi.Boyutlandir(this, panel1);
            EkranYardimcisi.KapanincaGiriseDon(this);
            
            // Geçmişe randevu alınamaz; mesai bittiyse yarından başla
            dtmPick.Value = EkranYardimcisi.IlkRandevuGunu();
            dtmPick.MinDate = DateTime.Today;
        }

        public Form3(int hastaId, string hastaAdSoyad) : this()
        {
            this.HastaId = hastaId;
            this.HastaAdSoyad = hastaAdSoyad;
        }

        // SAATLERİ DOLDURAN METOT (sadece BOŞ saatler eklenir)
        private void SaatleriYukle()
        {
            if (DoktorId <= 0)
            {
                EkranYardimcisi.SaatMesaji(cmbSaat, "Önce doktor seçiniz");
                return;
            }

            DateTime seciliTarih = dtmPick.Value.Date;

            RandevuDal dal = new RandevuDal();
            List<string> doluSaatler = dal.DoluSaatleriGetir(DoktorId, seciliTarih);

            EkranYardimcisi.SaatleriDoldur(cmbSaat, seciliTarih, doluSaatler, null);
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            if (HastaId <= 0)
            {
                MessageBox.Show("Hasta bilgisi bulunamadı (HastaId <= 0). Form3'ü açarken hasta ID'sini göndermelisin.");
                return;
            }

            // ----------------------------------------------------
            // 1) GRID SÜTUNLARI
            // ----------------------------------------------------
            dgvRandevuBilgi.Columns.Clear();
            dgvRandevuBilgi.ColumnCount = 4;
            dgvRandevuBilgi.Columns[0].Name = "Hasta Ad Soyad";
            dgvRandevuBilgi.Columns[1].Name = "Doktor";
            dgvRandevuBilgi.Columns[2].Name = "Tarih";
            dgvRandevuBilgi.Columns[3].Name = "Saat";
            dgvRandevuBilgi.Columns[0].HeaderText = "Hasta";
            dgvRandevuBilgi.Columns[1].FillWeight = 160;
            dgvRandevuBilgi.Columns[3].FillWeight = 60;

            // Gizli RandevuId sütunu
            if (dgvRandevuBilgi.Columns["RandevuId"] == null)
            {
                DataGridViewTextBoxColumn hiddenId = new DataGridViewTextBoxColumn();
                hiddenId.Name = "RandevuId";
                hiddenId.Visible = false;
                dgvRandevuBilgi.Columns.Add(hiddenId);
            }

            // ----------------------------------------------------
            // 2) DOKTOR COMBO DOLDUR
            // ----------------------------------------------------
            DoktorBilgiDAL dal = new DoktorBilgiDAL();
            List<string> doktorlar = dal.DoktorlariGetir();

            cmbDoktorAD.Items.Clear();
            cmbDoktorAD.Items.AddRange(doktorlar.ToArray());

            // Doktor seçilene kadar saat kutusunda uyarı yazar,
            // Doktor + Tarih seçilince boş saatler gelir.
            SaatleriYukle();

            // ----------------------------------------------------
            // 3) MEVCUT RANDEVULARI GRID'E YÜKLE
            // ----------------------------------------------------
            YukleRandevular();
        }

        // Eski randevuları grid'e dolduran metod
        private void YukleRandevular()
        {
            dgvRandevuBilgi.Rows.Clear();

            RandevuDal rDal = new RandevuDal();
            var randevular = rDal.GetByHastaId(this.HastaId);

            DoktorBilgiDAL dDal = new DoktorBilgiDAL();

            foreach (var r in randevular)
            {
                string doktorAd = dDal.DoktorAdiSoyadiGetir(r.DoktorId);

                dgvRandevuBilgi.Rows.Add(
                    this.HastaAdSoyad ?? "Hasta",           // 0
                    doktorAd,                               // 1
                    r.RandevuTarihi.ToShortDateString(),    // 2
                    r.RandevuSaati,                         // 3
                    r.RandevuId                             // gizli kolon
                );
            }
        }

        private void btnRandevuAl_Click(object sender, EventArgs e)
        {
            string doktor = cmbDoktorAD.SelectedItem?.ToString();
            string saat = cmbSaat.SelectedItem?.ToString();
            DateTime tarih = dtmPick.Value.Date;

            if (doktor == null || saat == null || !cmbSaat.Enabled)
            {
                MessageBox.Show("Lütfen doktor ve saat seçiniz.");
                return;
            }

            // DoktorId'yi bul
            DoktorBilgiDAL dal = new DoktorBilgiDAL();
            this.DoktorId = dal.DoktorIDGetir(doktor);

            if (this.DoktorId <= 0)
            {
                MessageBox.Show("Seçilen doktor için geçersiz ID döndü.");
                return;
            }

            // Randevuyu oluştur
            Randevu r = new Randevu
            {
                HastaId = this.HastaId,
                DoktorId = this.DoktorId,
                RandevuTarihi = tarih,
                RandevuSaati = saat
            };

            // Veritabanına ekle
            RandevuDal randevual = new RandevuDal();
            randevual.Add(r);

            MessageBox.Show("Randevu başarıyla oluşturuldu.");

            // Grid'i yeniden doldur
            YukleRandevular();

            // Aynı gün için saatleri tekrar hesapla (başka randevu almaya devam ederse)
            SaatleriYukle();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvRandevuBilgi.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen güncellenecek randevuyu seçiniz.");
                return;
            }

            DataGridViewRow row = dgvRandevuBilgi.SelectedRows[0];

            if (row.Cells["RandevuId"].Value == null)
            {
                MessageBox.Show("Seçilen satırda RandevuId bulunamadı.");
                return;
            }

            int randevuId = Convert.ToInt32(row.Cells["RandevuId"].Value);
            string doktorAd = row.Cells["Doktor"].Value.ToString();
            string tarih = row.Cells["Tarih"].Value.ToString();
            string saat = row.Cells["Saat"].Value.ToString();

            // Form5'i randevuId ve HastaId ile aç
            Form5 form5 = new Form5(randevuId, doktorAd, tarih, saat, this.HastaId);
            form5.ShowDialog();

            // Form5 kapandıktan sonra grid'i yenile
            YukleRandevular();
        }

        // DOKTOR SEÇİLİNCE DoktorId’yi güncelle ve saatleri yükle
        private void cmbDoktorAD_SelectedIndexChanged(object sender, EventArgs e)
        {
            string doktor = cmbDoktorAD.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(doktor))
                return;

            DoktorBilgiDAL dal = new DoktorBilgiDAL();
            this.DoktorId = dal.DoktorIDGetir(doktor);

            SaatleriYukle();
        }

        private void cmbSaat_SelectedIndexChanged(object sender, EventArgs e) { }
        private void dgvRandevuBilgi_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void dtmPick_ValueChanged(object sender, EventArgs e)
        {
            // Tarih değişince de saatleri yeniden hesapla
            SaatleriYukle();
        }

        private void label3_Click(object sender, EventArgs e) { }
        private void cmbDoktorAD_SelectedIndexChanged_1(object sender, EventArgs e) { }
    }
}