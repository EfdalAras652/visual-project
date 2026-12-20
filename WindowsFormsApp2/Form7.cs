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
    public partial class Form7 : Form
    {
        private int _doktorId;
        public Form7(int doktorId)
        {
            InitializeComponent();
            EkranYardimcisi.TabloAyarla(dgvDoktorPANEL);
            EkranYardimcisi.GeriButonuEkle(this, panel2, "ÇIKIŞ");
            EkranYardimcisi.Boyutlandir(this, panel2);
            EkranYardimcisi.KapanincaGiriseDon(this);
            this.Text = "DOKTOR PANELİ";
           _doktorId = doktorId;
        }
       

        private void Form7_Load(object sender, EventArgs e)
        {

            MessageBox.Show("Hoşgeldiniz Doktor Bey/Hanım");
            dgvDoktorPANEL.Rows.Clear();
            dgvDoktorPANEL.Columns.Clear();

            dgvDoktorPANEL.ColumnCount = 3;
            dgvDoktorPANEL.Columns[0].Name = "Hasta";
            dgvDoktorPANEL.Columns[1].Name = "Tarih";
            dgvDoktorPANEL.Columns[2].Name = "Saat";

            RandevuDal rDal = new RandevuDal();
            HastakayıtDAL hDal = new HastakayıtDAL();

            List<Randevu> liste = rDal.GetByDoktorId(_doktorId);

            foreach (var r in liste)
            {
                string hastaAdSoyad = hDal.HastaAdSoyadGetir(r.HastaId);

                dgvDoktorPANEL.Rows.Add(
                    hastaAdSoyad,
                    r.RandevuTarihi.ToShortDateString(),
                    r.RandevuSaati
                );
            }

        }
    }
}
