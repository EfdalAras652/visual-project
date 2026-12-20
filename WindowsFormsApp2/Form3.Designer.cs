namespace WindowsFormsApp2
{
    partial class Form3
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.dgvRandevuBilgi = new Guna.UI2.WinForms.Guna2DataGridView();
            this.btnRandevuAl = new Guna.UI2.WinForms.Guna2Button();
            this.btnGuncelle = new Guna.UI2.WinForms.Guna2Button();
            this.cmbSaat = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cmbDoktorAD = new Guna.UI2.WinForms.Guna2ComboBox();
            this.dtmPick = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRandevuBilgi)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Teal;
            this.panel1.Controls.Add(this.label1);
            this.panel1.ForeColor = System.Drawing.Color.Gray;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(794, 100);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(210, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(370, 39);
            this.label1.TabIndex = 0;
            this.label1.Text = "RANDEVU OLUŞTURMA";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(97, 163);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(123, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "DOKTOR ADI:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(154, 211);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(66, 22);
            this.label3.TabIndex = 2;
            this.label3.Text = "TARİH:";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(156, 260);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(64, 22);
            this.label4.TabIndex = 3;
            this.label4.Text = "SAAT: ";
            // 
            // dgvRandevuBilgi
            // 
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            this.dgvRandevuBilgi.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvRandevuBilgi.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvRandevuBilgi.ColumnHeadersHeight = 4;
            this.dgvRandevuBilgi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvRandevuBilgi.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgvRandevuBilgi.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvRandevuBilgi.Location = new System.Drawing.Point(454, 144);
            this.dgvRandevuBilgi.Name = "dgvRandevuBilgi";
            this.dgvRandevuBilgi.RowHeadersVisible = false;
            this.dgvRandevuBilgi.Size = new System.Drawing.Size(331, 183);
            this.dgvRandevuBilgi.TabIndex = 6;
            this.dgvRandevuBilgi.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvRandevuBilgi.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvRandevuBilgi.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvRandevuBilgi.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvRandevuBilgi.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvRandevuBilgi.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvRandevuBilgi.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvRandevuBilgi.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dgvRandevuBilgi.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvRandevuBilgi.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dgvRandevuBilgi.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvRandevuBilgi.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvRandevuBilgi.ThemeStyle.HeaderStyle.Height = 4;
            this.dgvRandevuBilgi.ThemeStyle.ReadOnly = false;
            this.dgvRandevuBilgi.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvRandevuBilgi.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvRandevuBilgi.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dgvRandevuBilgi.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvRandevuBilgi.ThemeStyle.RowsStyle.Height = 22;
            this.dgvRandevuBilgi.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvRandevuBilgi.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvRandevuBilgi.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRandevuBilgi_CellContentClick);
            // 
            // btnRandevuAl
            // 
            this.btnRandevuAl.BorderRadius = 12;
            this.btnRandevuAl.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnRandevuAl.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnRandevuAl.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnRandevuAl.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnRandevuAl.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnRandevuAl.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnRandevuAl.ForeColor = System.Drawing.Color.Black;
            this.btnRandevuAl.Location = new System.Drawing.Point(226, 316);
            this.btnRandevuAl.Name = "btnRandevuAl";
            this.btnRandevuAl.Size = new System.Drawing.Size(180, 45);
            this.btnRandevuAl.TabIndex = 7;
            this.btnRandevuAl.Text = "Randevu Oluştur";
            this.btnRandevuAl.Click += new System.EventHandler(this.btnRandevuAl_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.BorderRadius = 12;
            this.btnGuncelle.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnGuncelle.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnGuncelle.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnGuncelle.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnGuncelle.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnGuncelle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGuncelle.ForeColor = System.Drawing.Color.Black;
            this.btnGuncelle.Location = new System.Drawing.Point(454, 333);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(180, 45);
            this.btnGuncelle.TabIndex = 8;
            this.btnGuncelle.Text = "Güncelle / Sil";
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // cmbSaat
            // 
            this.cmbSaat.BackColor = System.Drawing.Color.Transparent;
            this.cmbSaat.BorderRadius = 12;
            this.cmbSaat.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbSaat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSaat.FillColor = System.Drawing.Color.White;
            this.cmbSaat.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbSaat.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbSaat.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbSaat.ForeColor = System.Drawing.Color.Black;
            this.cmbSaat.ItemHeight = 30;
            this.cmbSaat.Location = new System.Drawing.Point(226, 253);
            this.cmbSaat.Name = "cmbSaat";
            this.cmbSaat.Size = new System.Drawing.Size(215, 36);
            this.cmbSaat.TabIndex = 9;
            this.cmbSaat.SelectedIndexChanged += new System.EventHandler(this.cmbSaat_SelectedIndexChanged);
            // 
            // cmbDoktorAD
            // 
            this.cmbDoktorAD.BackColor = System.Drawing.Color.Transparent;
            this.cmbDoktorAD.BorderColor = System.Drawing.Color.Black;
            this.cmbDoktorAD.BorderRadius = 12;
            this.cmbDoktorAD.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbDoktorAD.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDoktorAD.FillColor = System.Drawing.Color.White;
            this.cmbDoktorAD.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbDoktorAD.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbDoktorAD.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbDoktorAD.ForeColor = System.Drawing.Color.Black;
            this.cmbDoktorAD.ItemHeight = 30;
            this.cmbDoktorAD.Location = new System.Drawing.Point(226, 155);
            this.cmbDoktorAD.Name = "cmbDoktorAD";
            this.cmbDoktorAD.Size = new System.Drawing.Size(215, 36);
            this.cmbDoktorAD.TabIndex = 10;
            this.cmbDoktorAD.SelectedIndexChanged += new System.EventHandler(this.  cmbDoktorAD_SelectedIndexChanged_1);
            this.cmbDoktorAD.SelectedValueChanged += new System.EventHandler(this.cmbDoktorAD_SelectedIndexChanged);
            // 
            // dtmPick
            // 
            this.dtmPick.BorderRadius = 12;
            this.dtmPick.Checked = true;
            this.dtmPick.FillColor = System.Drawing.Color.White;
            this.dtmPick.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtmPick.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.dtmPick.Location = new System.Drawing.Point(226, 204);
            this.dtmPick.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtmPick.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtmPick.Name = "dtmPick";
            this.dtmPick.Size = new System.Drawing.Size(215, 36);
            this.dtmPick.TabIndex = 11;
            this.dtmPick.Value = new System.DateTime(2025, 12, 2, 1, 19, 23, 976);
            this.dtmPick.ValueChanged += new System.EventHandler(this.dtmPick_ValueChanged);
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dtmPick);
            this.Controls.Add(this.cmbDoktorAD);
            this.Controls.Add(this.cmbSaat);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnRandevuAl);
            this.Controls.Add(this.dgvRandevuBilgi);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.panel1);
            this.Name = "Form3";
            this.Text = "RANDEVU EKRANI";
            this.Load += new System.EventHandler(this.Form3_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRandevuBilgi)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private Guna.UI2.WinForms.Guna2DataGridView dgvRandevuBilgi;
        private Guna.UI2.WinForms.Guna2Button btnRandevuAl;
        private Guna.UI2.WinForms.Guna2Button btnGuncelle;
        private Guna.UI2.WinForms.Guna2ComboBox cmbSaat;
        private Guna.UI2.WinForms.Guna2ComboBox cmbDoktorAD;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtmPick;
    }
}