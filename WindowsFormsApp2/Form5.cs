using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form5 : Form
    {
        private int RandevuId;
        private int HastaId;
        private string DoktorAd;
        private string Tarih;
        private string Saat;

        public int DoktorId { get; set; }
        private string EskiRandevuSaati;   // Güncellenecek randevunun eski saati

        public Form5()
        {
            InitializeComponent();
            EkranYardimcisi.TabloAyarla(dtTarih);
            EkranYardimcisi.GeriButonuEkle(this, panel1, "◀ GERİ");
            EkranYardimcisi.Boyutlandir(this, panel1);
        }

        public Form5(int randevuId, string doktorAd, string tarih, string saat, int hastaId) : this()
        {
            this.RandevuId = randevuId;
            this.DoktorAd = doktorAd;
            this.Tarih = tarih;
            this.Saat = saat;
            this.HastaId = hastaId;
        }

        // GÜNCELLEME İÇİN SAATLERİ DOLDURAN METOT
        private void SaatleriYukle()
        {
            if (DoktorId <= 0)
            {
                EkranYardimcisi.SaatMesaji(cmbSaat, "Önce doktor seçiniz");
                return;
            }

            DateTime seciliTarih = dtmTime.Value.Date;

            RandevuDal dal = new RandevuDal();
            // Bu formda RandevuId, kendi randevumuzun ID’si
            List<string> doluSaatler = dal.DoluSaatleriGetirGuncelle(DoktorId, seciliTarih, this.RandevuId);

            // Boşsa eski saat seçili gelir
            EkranYardimcisi.SaatleriDoldur(cmbSaat, seciliTarih, doluSaatler, EskiRandevuSaati);
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            // ----------------------------------------------------
            // 1) Doktor listesini doldur
            // ----------------------------------------------------
            DoktorBilgiDAL dDal = new DoktorBilgiDAL();
            DoktorAD.Items.Clear();
            DoktorAD.Items.AddRange(dDal.DoktorlariGetir().ToArray());

            // ----------------------------------------------------
            // 2) Bu randevuyu veritabanından çek
            // ----------------------------------------------------
            RandevuDal rDal = new RandevuDal();
            Randevu secili = rDal.GetById(this.RandevuId);

            if (secili == null)
            {
                MessageBox.Show("Randevu bulunamadı!");
                this.Close();
                return;
            }

            // DoktorId ve eski saat bilgisini sakla
            this.DoktorId = secili.DoktorId;
            this.EskiRandevuSaati = secili.RandevuSaati;

            // ----------------------------------------------------
            // 3) Tarih ve saat alanlarını doldur
            // ----------------------------------------------------
            // Geçmiş tarihli randevu ancak bugün veya sonrasına alınabilir
            dtmTime.Value = secili.RandevuTarihi < DateTime.Today ? EkranYardimcisi.IlkRandevuGunu() : secili.RandevuTarihi;
            dtmTime.MinDate = DateTime.Today;
            // Saat doluluk hesabı yapıldıktan sonra cmbSaat doldurulacak

            // ----------------------------------------------------
            // 4) Doktoru otomatik seç
            // ----------------------------------------------------
            DoktorAD.Text = dDal.DoktorAdiSoyadiGetir(secili.DoktorId);

            // ----------------------------------------------------
            // 5) Saatleri (boş olacak şekilde) yükle
            // ----------------------------------------------------
            SaatleriYukle();

            // ----------------------------------------------------
            // 6) Grid (dtTarih) doldur (sadece gösterim için)
            // ----------------------------------------------------
            dtTarih.Columns.Clear();
            dtTarih.Rows.Clear();

            dtTarih.ColumnCount = 4;
            dtTarih.Columns[0].Name = "Hasta Id";
            dtTarih.Columns[1].Name = "Doktor";
            dtTarih.Columns[2].Name = "Tarih";
            dtTarih.Columns[3].Name = "Saat";
            dtTarih.Columns[1].FillWeight = 180;
            dtTarih.Columns[3].FillWeight = 70;

            dtTarih.Rows.Add(
                secili.HastaId,
                DoktorAD.Text,
                secili.RandevuTarihi.ToShortDateString(),
                secili.RandevuSaati
            );
        }

        // ESKİ (boş) handler – ister bırak, ister sil
        private void cmbSaat_SelectedIndexChanged(object sender, EventArgs e) { }

        // Doktor değişince: DoktorId güncelle + saatleri tekrar yükle
        private void DoktorAD_SelectedIndexChanged(object sender, EventArgs e)
        {
            DoktorBilgiDAL dDal = new DoktorBilgiDAL();
            DoktorId = dDal.DoktorIDGetir(DoktorAD.Text);
            SaatleriYukle();
        }

        // Bu eski handler’ı, asıl güncelleme koduna yönlendirelim
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            btnGuncelle_Click_1(sender, e);
        }

        // ASIL GÜNCELLEME
        private void btnGuncelle_Click_1(object sender, EventArgs e)
        {
            if (DoktorAD.SelectedItem == null || !cmbSaat.Enabled || string.IsNullOrWhiteSpace(cmbSaat.Text))
            {
                MessageBox.Show("Doktor ve saat seçmelisiniz.");
                return;
            }

            DoktorBilgiDAL dDal = new DoktorBilgiDAL();
            RandevuDal rDal = new RandevuDal();

            int doktorId = dDal.DoktorIDGetir(DoktorAD.Text);

            if (doktorId <= 0)
            {
                MessageBox.Show("Doktor ID bulunamadı.");
                return;
            }

            Randevu r = new Randevu
            {
                RandevuId = this.RandevuId,
                HastaId = this.HastaId,
                DoktorId = doktorId,
                RandevuTarihi = dtmTime.Value.Date,
                RandevuSaati = cmbSaat.Text
            };

            rDal.Update(r);

            MessageBox.Show("Randevu başarıyla güncellendi!");

            this.Close();
        }

        private void btnSil_Click_1(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bu randevuyu silmek istediğinize emin misiniz?",
                "Randevu Sil",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            RandevuDal dal = new RandevuDal();
            dal.Delete(this.RandevuId);

            MessageBox.Show("Randevu başarıyla silindi.");

            this.Close();
        }

        private void dtmTime_ValueChanged(object sender, EventArgs e)
        {
            // Tarih değiştiğinde saatleri yeniden hesapla
            SaatleriYukle();
        }
    }
}