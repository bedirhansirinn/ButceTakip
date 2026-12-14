namespace ButceTakip
{
    partial class Form1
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
            this.grpOzet = new System.Windows.Forms.GroupBox();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.lblLimitDurum = new System.Windows.Forms.Label();
            this.btnLimitBelirle = new System.Windows.Forms.Button();
            this.txtLimit = new System.Windows.Forms.TextBox();
            this.lblLimit = new System.Windows.Forms.Label();
            this.lblKalan = new System.Windows.Forms.Label();
            this.lblGider = new System.Windows.Forms.Label();
            this.lblGelir = new System.Windows.Forms.Label();
            this.grpHareket = new System.Windows.Forms.GroupBox();
            this.lstHareketler = new System.Windows.Forms.ListBox();
            this.btnHareketEkle = new System.Windows.Forms.Button();
            this.txtAciklama = new System.Windows.Forms.TextBox();
            this.lblAciklama = new System.Windows.Forms.Label();
            this.txtTutar = new System.Windows.Forms.TextBox();
            this.lblTutar = new System.Windows.Forms.Label();
            this.cmbKategori = new System.Windows.Forms.ComboBox();
            this.lblKategori = new System.Windows.Forms.Label();
            this.cmbTur = new System.Windows.Forms.ComboBox();
            this.lblTur = new System.Windows.Forms.Label();
            this.grpOzet.SuspendLayout();
            this.grpHareket.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpOzet
            // 
            this.grpOzet.Controls.Add(this.btnTemizle);
            this.grpOzet.Controls.Add(this.lblLimitDurum);
            this.grpOzet.Controls.Add(this.btnLimitBelirle);
            this.grpOzet.Controls.Add(this.txtLimit);
            this.grpOzet.Controls.Add(this.lblLimit);
            this.grpOzet.Controls.Add(this.lblKalan);
            this.grpOzet.Controls.Add(this.lblGider);
            this.grpOzet.Controls.Add(this.lblGelir);
            this.grpOzet.Location = new System.Drawing.Point(12, 12);
            this.grpOzet.Name = "grpOzet";
            this.grpOzet.Size = new System.Drawing.Size(596, 92);
            this.grpOzet.TabIndex = 0;
            this.grpOzet.TabStop = false;
            this.grpOzet.Text = "Aylık Bütçe Özeti";
            // 
            // lblGelir
            // 
            this.lblGelir.AutoSize = true;
            this.lblGelir.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblGelir.ForeColor = System.Drawing.Color.Green;
            this.lblGelir.Location = new System.Drawing.Point(15, 22);
            this.lblGelir.Name = "lblGelir";
            this.lblGelir.Size = new System.Drawing.Size(80, 16);
            this.lblGelir.TabIndex = 0;
            this.lblGelir.Text = "Gelir: 0 TL";
            // 
            // lblGider
            // 
            this.lblGider.AutoSize = true;
            this.lblGider.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblGider.ForeColor = System.Drawing.Color.Red;
            this.lblGider.Location = new System.Drawing.Point(185, 22);
            this.lblGider.Name = "lblGider";
            this.lblGider.Size = new System.Drawing.Size(83, 16);
            this.lblGider.TabIndex = 1;
            this.lblGider.Text = "Gider: 0 TL";
            // 
            // lblKalan
            // 
            this.lblKalan.AutoSize = true;
            this.lblKalan.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKalan.ForeColor = System.Drawing.Color.Green;
            this.lblKalan.Location = new System.Drawing.Point(355, 22);
            this.lblKalan.Name = "lblKalan";
            this.lblKalan.Size = new System.Drawing.Size(83, 16);
            this.lblKalan.TabIndex = 2;
            this.lblKalan.Text = "Kalan: 0 TL";
            // 
            // btnTemizle
            // 
            this.btnTemizle.Location = new System.Drawing.Point(508, 18);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(74, 24);
            this.btnTemizle.TabIndex = 3;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.UseVisualStyleBackColor = true;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            // 
            // lblLimit
            // 
            this.lblLimit.AutoSize = true;
            this.lblLimit.Location = new System.Drawing.Point(15, 58);
            this.lblLimit.Name = "lblLimit";
            this.lblLimit.Size = new System.Drawing.Size(84, 13);
            this.lblLimit.TabIndex = 4;
            this.lblLimit.Text = "Aylık Limit (TL):";
            // 
            // txtLimit
            // 
            this.txtLimit.Location = new System.Drawing.Point(108, 55);
            this.txtLimit.Name = "txtLimit";
            this.txtLimit.Size = new System.Drawing.Size(80, 20);
            this.txtLimit.TabIndex = 5;
            // 
            // btnLimitBelirle
            // 
            this.btnLimitBelirle.Location = new System.Drawing.Point(195, 53);
            this.btnLimitBelirle.Name = "btnLimitBelirle";
            this.btnLimitBelirle.Size = new System.Drawing.Size(68, 24);
            this.btnLimitBelirle.TabIndex = 6;
            this.btnLimitBelirle.Text = "Belirle";
            this.btnLimitBelirle.UseVisualStyleBackColor = true;
            this.btnLimitBelirle.Click += new System.EventHandler(this.btnLimitBelirle_Click);
            // 
            // lblLimitDurum
            // 
            this.lblLimitDurum.BackColor = System.Drawing.Color.LightGray;
            this.lblLimitDurum.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblLimitDurum.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblLimitDurum.ForeColor = System.Drawing.Color.Black;
            this.lblLimitDurum.Location = new System.Drawing.Point(273, 53);
            this.lblLimitDurum.Name = "lblLimitDurum";
            this.lblLimitDurum.Size = new System.Drawing.Size(309, 24);
            this.lblLimitDurum.TabIndex = 7;
            this.lblLimitDurum.Text = "  Aylık limit belirlenmedi";
            this.lblLimitDurum.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpHareket
            // 
            this.grpHareket.Controls.Add(this.lstHareketler);
            this.grpHareket.Controls.Add(this.btnHareketEkle);
            this.grpHareket.Controls.Add(this.txtAciklama);
            this.grpHareket.Controls.Add(this.lblAciklama);
            this.grpHareket.Controls.Add(this.txtTutar);
            this.grpHareket.Controls.Add(this.lblTutar);
            this.grpHareket.Controls.Add(this.cmbKategori);
            this.grpHareket.Controls.Add(this.lblKategori);
            this.grpHareket.Controls.Add(this.cmbTur);
            this.grpHareket.Controls.Add(this.lblTur);
            this.grpHareket.Location = new System.Drawing.Point(12, 114);
            this.grpHareket.Name = "grpHareket";
            this.grpHareket.Size = new System.Drawing.Size(596, 374);
            this.grpHareket.TabIndex = 1;
            this.grpHareket.TabStop = false;
            this.grpHareket.Text = "Gelir / Gider Hareketleri";
            // 
            // lblTur
            // 
            this.lblTur.AutoSize = true;
            this.lblTur.Location = new System.Drawing.Point(15, 27);
            this.lblTur.Name = "lblTur";
            this.lblTur.Size = new System.Drawing.Size(26, 13);
            this.lblTur.TabIndex = 0;
            this.lblTur.Text = "Tür:";
            // 
            // cmbTur
            // 
            this.cmbTur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTur.FormattingEnabled = true;
            this.cmbTur.Items.AddRange(new object[] {
            "Gelir",
            "Gider"});
            this.cmbTur.Location = new System.Drawing.Point(68, 24);
            this.cmbTur.Name = "cmbTur";
            this.cmbTur.Size = new System.Drawing.Size(110, 21);
            this.cmbTur.TabIndex = 1;
            this.cmbTur.SelectedIndexChanged += new System.EventHandler(this.cmbTur_SelectedIndexChanged);
            // 
            // lblKategori
            // 
            this.lblKategori.AutoSize = true;
            this.lblKategori.Location = new System.Drawing.Point(205, 27);
            this.lblKategori.Name = "lblKategori";
            this.lblKategori.Size = new System.Drawing.Size(49, 13);
            this.lblKategori.TabIndex = 2;
            this.lblKategori.Text = "Kategori:";
            // 
            // cmbKategori
            // 
            this.cmbKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKategori.FormattingEnabled = true;
            this.cmbKategori.Location = new System.Drawing.Point(268, 24);
            this.cmbKategori.Name = "cmbKategori";
            this.cmbKategori.Size = new System.Drawing.Size(314, 21);
            this.cmbKategori.TabIndex = 3;
            // 
            // lblTutar
            // 
            this.lblTutar.AutoSize = true;
            this.lblTutar.Location = new System.Drawing.Point(15, 57);
            this.lblTutar.Name = "lblTutar";
            this.lblTutar.Size = new System.Drawing.Size(35, 13);
            this.lblTutar.TabIndex = 4;
            this.lblTutar.Text = "Tutar:";
            // 
            // txtTutar
            // 
            this.txtTutar.Location = new System.Drawing.Point(68, 54);
            this.txtTutar.Name = "txtTutar";
            this.txtTutar.Size = new System.Drawing.Size(110, 20);
            this.txtTutar.TabIndex = 5;
            // 
            // lblAciklama
            // 
            this.lblAciklama.AutoSize = true;
            this.lblAciklama.Location = new System.Drawing.Point(205, 57);
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Size = new System.Drawing.Size(53, 13);
            this.lblAciklama.TabIndex = 6;
            this.lblAciklama.Text = "Açıklama:";
            // 
            // txtAciklama
            // 
            this.txtAciklama.Location = new System.Drawing.Point(268, 54);
            this.txtAciklama.Name = "txtAciklama";
            this.txtAciklama.Size = new System.Drawing.Size(314, 20);
            this.txtAciklama.TabIndex = 7;
            // 
            // btnHareketEkle
            // 
            this.btnHareketEkle.Location = new System.Drawing.Point(68, 84);
            this.btnHareketEkle.Name = "btnHareketEkle";
            this.btnHareketEkle.Size = new System.Drawing.Size(110, 26);
            this.btnHareketEkle.TabIndex = 8;
            this.btnHareketEkle.Text = "Ekle";
            this.btnHareketEkle.UseVisualStyleBackColor = true;
            this.btnHareketEkle.Click += new System.EventHandler(this.btnHareketEkle_Click);
            // 
            // lstHareketler
            // 
            this.lstHareketler.FormattingEnabled = true;
            this.lstHareketler.HorizontalScrollbar = true;
            this.lstHareketler.IntegralHeight = false;
            this.lstHareketler.Location = new System.Drawing.Point(15, 120);
            this.lstHareketler.Name = "lstHareketler";
            this.lstHareketler.Size = new System.Drawing.Size(567, 238);
            this.lstHareketler.TabIndex = 9;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(620, 500);
            this.Controls.Add(this.grpHareket);
            this.Controls.Add(this.grpOzet);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kişisel Bütçe Takip";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.grpOzet.ResumeLayout(false);
            this.grpOzet.PerformLayout();
            this.grpHareket.ResumeLayout(false);
            this.grpHareket.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpOzet;
        private System.Windows.Forms.Label lblGelir;
        private System.Windows.Forms.Label lblGider;
        private System.Windows.Forms.Label lblKalan;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Label lblLimit;
        private System.Windows.Forms.TextBox txtLimit;
        private System.Windows.Forms.Button btnLimitBelirle;
        private System.Windows.Forms.Label lblLimitDurum;
        private System.Windows.Forms.GroupBox grpHareket;
        private System.Windows.Forms.Label lblTur;
        private System.Windows.Forms.ComboBox cmbTur;
        private System.Windows.Forms.Label lblKategori;
        private System.Windows.Forms.ComboBox cmbKategori;
        private System.Windows.Forms.Label lblTutar;
        private System.Windows.Forms.TextBox txtTutar;
        private System.Windows.Forms.Label lblAciklama;
        private System.Windows.Forms.TextBox txtAciklama;
        private System.Windows.Forms.Button btnHareketEkle;
        private System.Windows.Forms.ListBox lstHareketler;
    }
}
