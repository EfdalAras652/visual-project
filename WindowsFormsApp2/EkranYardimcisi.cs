using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace WindowsFormsApp2
{
    // Bütün formların ortak kullandığı küçük yardımcı metotlar
    public static class EkranYardimcisi
    {
        // Yazılar ve kutular en fazla bu kadar büyür
        private const float EnFazlaOran = 2f;

        // Bir form tam ekransa, sonraki form da tam ekran açılsın
        private static FormWindowState sonDurum = FormWindowState.Normal;

        // Kontrolün tasarımdaki ilk ölçüleri
        private class IlkOlcu
        {
            public Control Kontrol;
            public Rectangle Alan;
            public Font Yazi;
            public int SatirYuksekligi;
        }

        // ----------------------------------------------------
        // PENCERE BÜYÜYÜNCE İÇERİĞİ DE BÜYÜTEN METOT
        // ----------------------------------------------------
        public static void Boyutlandir(Form form, Control baslikPaneli)
        {
            form.StartPosition = FormStartPosition.CenterScreen;
            form.MinimumSize = form.Size;

            Size ilkBoyut = form.ClientSize;
            List<IlkOlcu> icerik = new List<IlkOlcu>();
            List<IlkOlcu> baslik = new List<IlkOlcu>();
            int baslikYuksekligi = baslikPaneli.Height;
            float sonOran = 1f;

            foreach (Control c in form.Controls)
                if (c != baslikPaneli) icerik.Add(OlcuAl(c));

            foreach (Control c in baslikPaneli.Controls)
                baslik.Add(OlcuAl(c));

            Action yerlestir = () =>
            {
                if (form.WindowState == FormWindowState.Minimized)
                    return;

                float oran = Math.Min((float)form.ClientSize.Width / ilkBoyut.Width,
                                      (float)form.ClientSize.Height / ilkBoyut.Height);
                oran = Math.Max(1f, Math.Min(EnFazlaOran, oran));

                bool yaziDegisti = Math.Abs(oran - sonOran) > 0.01f;
                if (yaziDegisti) sonOran = oran;

                // İçerik büyüdükten sonra kalan boşluğun ortasına yerleşir
                int solBosluk = (int)(form.ClientSize.Width - ilkBoyut.Width * oran) / 2;
                int ustBosluk = (int)(form.ClientSize.Height - ilkBoyut.Height * oran) / 2;

                form.SuspendLayout();

                baslikPaneli.SetBounds(0, 0, form.ClientSize.Width, (int)(baslikYuksekligi * oran));
                foreach (IlkOlcu o in baslik)
                {
                    Olcekle(o, oran, 0, 0, yaziDegisti);

                    // Geri butonu solda kalır, başlık yazısı ortalanır
                    if (!(o.Kontrol is Guna2Button))
                        o.Kontrol.Left = (baslikPaneli.Width - o.Kontrol.Width) / 2;
                    o.Kontrol.Top = (baslikPaneli.Height - o.Kontrol.Height) / 2;
                }

                foreach (IlkOlcu o in icerik)
                    Olcekle(o, oran, solBosluk, ustBosluk, yaziDegisti);

                form.ResumeLayout();
            };

            form.Load += (s, e) =>
            {
                if (!form.Modal) form.WindowState = sonDurum;
                yerlestir();
            };

            form.Resize += (s, e) =>
            {
                if (form.Visible && !form.Modal && form.WindowState != FormWindowState.Minimized)
                    sonDurum = form.WindowState;
                yerlestir();
            };
        }

        private static IlkOlcu OlcuAl(Control c)
        {
            IlkOlcu o = new IlkOlcu { Kontrol = c, Alan = c.Bounds, Yazi = c.Font };

            if (c is ComboBox) o.SatirYuksekligi = ((ComboBox)c).ItemHeight;
            if (c is DataGridView) o.Yazi = new Font("Segoe UI", 9F);

            return o;
        }

        private static void Olcekle(IlkOlcu o, float oran, int solBosluk, int ustBosluk, bool yaziDegisti)
        {
            if (yaziDegisti)
            {
                Font yeni = new Font(o.Yazi.FontFamily, o.Yazi.Size * oran, o.Yazi.Style, o.Yazi.Unit);

                if (o.Kontrol is DataGridView)
                    TabloYazisi((DataGridView)o.Kontrol, yeni, oran);
                else
                    o.Kontrol.Font = yeni;

                if (o.Kontrol is ComboBox)
                    ((ComboBox)o.Kontrol).ItemHeight = (int)(o.SatirYuksekligi * oran);
            }

            o.Kontrol.Location = new Point(solBosluk + (int)(o.Alan.X * oran),
                                           ustBosluk + (int)(o.Alan.Y * oran));

            // Label'lar yazıya göre kendi boyutunu ayarlar
            if (!(o.Kontrol is Label) && !(o.Kontrol is Guna2HtmlLabel))
                o.Kontrol.Size = new Size((int)(o.Alan.Width * oran), (int)(o.Alan.Height * oran));
        }

        // ----------------------------------------------------
        // TABLOLARIN ORTAK GÖRÜNÜMÜ
        // ----------------------------------------------------
        public static void TabloAyarla(DataGridView tablo)
        {
            tablo.ReadOnly = true;
            tablo.AllowUserToAddRows = false;
            tablo.AllowUserToDeleteRows = false;
            tablo.AllowUserToResizeRows = false;
            tablo.MultiSelect = false;
            tablo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tablo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tablo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            TabloYazisi(tablo, new Font("Segoe UI", 9F), 1f);
        }

        private static void TabloYazisi(DataGridView tablo, Font yazi, float oran)
        {
            tablo.DefaultCellStyle.Font = yazi;
            tablo.AlternatingRowsDefaultCellStyle.Font = yazi;
            tablo.ColumnHeadersDefaultCellStyle.Font = new Font(yazi, FontStyle.Bold);
            tablo.ColumnHeadersHeight = (int)(30 * oran);
            tablo.RowTemplate.Height = (int)(26 * oran);

            foreach (DataGridViewRow satir in tablo.Rows)
                satir.Height = tablo.RowTemplate.Height;
        }

        // ----------------------------------------------------
        // GERİ BUTONU VE GİRİŞ EKRANINA DÖNÜŞ
        // ----------------------------------------------------
        public static void GeriButonuEkle(Form form, Control baslikPaneli, string yazi)
        {
            Guna2Button btn = new Guna2Button
            {
                Text = yazi,
                Size = new Size(80, 32),
                Location = new Point(12, 12),
                BorderRadius = 10,
                FillColor = Color.FromArgb(50, 50, 50),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                TabStop = false
            };
            btn.Click += (s, e) => form.Close();
            baslikPaneli.Controls.Add(btn);
        }

        // Form kapanınca gizli duran giriş ekranını (Form1) tekrar gösterir
        public static void KapanincaGiriseDon(Form form)
        {
            form.FormClosed += (s, e) =>
            {
                bool baskaFormAcik = Application.OpenForms.Cast<Form>()
                    .Any(f => f != form && f.Visible && !(f is Form1));
                Form1 giris = Application.OpenForms.OfType<Form1>().FirstOrDefault();

                if (baskaFormAcik || giris == null)
                    return;

                giris.WindowState = sonDurum;
                giris.Show();
            };
        }

        // Randevu alınabilecek ilk gün: mesai bittiyse (17:30) yarın
        public static DateTime IlkRandevuGunu()
        {
            return DateTime.Now.TimeOfDay >= new TimeSpan(17, 30, 0)
                ? DateTime.Today.AddDays(1)
                : DateTime.Today;
        }

        // ----------------------------------------------------
        // SAAT KUTUSUNU SADECE BOŞ SAATLERLE DOLDURUR
        // ----------------------------------------------------
        public static void SaatleriDoldur(ComboBox cmbSaat, DateTime tarih, List<string> doluSaatler, string secilecekSaat)
        {
            cmbSaat.Items.Clear();

            // 09:00 - 17:30 arası, yarım saatte bir
            for (TimeSpan saat = new TimeSpan(9, 0, 0); saat <= new TimeSpan(17, 30, 0); saat += TimeSpan.FromMinutes(30))
            {
                string yazi = saat.ToString(@"hh\:mm");
                bool gecmisSaat = tarih.Date + saat <= DateTime.Now;

                if (!gecmisSaat && !doluSaatler.Contains(yazi))
                    cmbSaat.Items.Add(yazi);
            }

            if (cmbSaat.Items.Count == 0)
            {
                SaatMesaji(cmbSaat, "Boş saat yok");
                return;
            }

            cmbSaat.Enabled = true;
            if (secilecekSaat != null && cmbSaat.Items.Contains(secilecekSaat))
                cmbSaat.SelectedItem = secilecekSaat;
            else
                cmbSaat.SelectedIndex = 0;
        }

        // Saat seçilemiyorsa kutu boş kalmaz, nedenini yazar
        public static void SaatMesaji(ComboBox cmbSaat, string mesaj)
        {
            cmbSaat.Items.Clear();
            cmbSaat.Items.Add(mesaj);
            cmbSaat.SelectedIndex = 0;
            cmbSaat.Enabled = false;
        }
    }
}
