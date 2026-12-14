using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ButceTakip
{
    public partial class Form1 : Form
    {
        decimal toplamGelir = 0;
        decimal toplamGider = 0;
        decimal aylikLimit = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbTur.SelectedIndex = 1;
            OzetGuncelle();
        }

        private void cmbTur_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbKategori.Items.Clear();

            if (cmbTur.Text == "Gelir")
            {
                cmbKategori.Items.Add("Maaş");
                cmbKategori.Items.Add("Burs");
                cmbKategori.Items.Add("Harçlık");
                cmbKategori.Items.Add("Ek İş");
                cmbKategori.Items.Add("Diğer");
            }
            else
            {
                cmbKategori.Items.Add("Market");
                cmbKategori.Items.Add("Fatura");
                cmbKategori.Items.Add("Kira");
                cmbKategori.Items.Add("Ulaşım");
                cmbKategori.Items.Add("Yemek");
                cmbKategori.Items.Add("Eğlence");
                cmbKategori.Items.Add("Diğer");
            }

            cmbKategori.SelectedIndex = 0;
        }

        private void btnHareketEkle_Click(object sender, EventArgs e)
        {
            if (txtTutar.Text == "")
            {
                MessageBox.Show("Lütfen tutar giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                decimal tutar = Convert.ToDecimal(txtTutar.Text);

                if (tutar <= 0)
                {
                    MessageBox.Show("Tutar 0'dan büyük olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbTur.Text == "Gelir")
                {
                    toplamGelir += tutar;
                }
                else
                {
                    toplamGider += tutar;
                }

                string satir = cmbTur.Text + " | " + cmbKategori.Text + " | " + tutar.ToString() + " TL";
                if (txtAciklama.Text != "")
                {
                    satir += " - " + txtAciklama.Text;
                }

                lstHareketler.Items.Add(satir);
                OzetGuncelle();

                if (cmbTur.Text == "Gider")
                {
                    LimitKontrol();
                }

                txtTutar.Text = "";
                txtAciklama.Text = "";
            }
            catch
            {
                MessageBox.Show("Lütfen tutar alanına geçerli bir sayı giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimitBelirle_Click(object sender, EventArgs e)
        {
            if (txtLimit.Text == "")
            {
                MessageBox.Show("Lütfen aylık limit giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                decimal yeniLimit = Convert.ToDecimal(txtLimit.Text);

                if (yeniLimit <= 0)
                {
                    MessageBox.Show("Limit 0'dan büyük olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                aylikLimit = yeniLimit;
                txtLimit.Text = "";
                OzetGuncelle();
            }
            catch
            {
                MessageBox.Show("Lütfen limit alanına geçerli bir sayı giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show("Tüm kayıtlar temizlensin mi?", "Temizle", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                lstHareketler.Items.Clear();
                toplamGelir = 0;
                toplamGider = 0;
                aylikLimit = 0;
                OzetGuncelle();
            }
        }

        private void OzetGuncelle()
        {
            decimal kalanPara = toplamGelir - toplamGider;

            lblGelir.Text = "Gelir: " + toplamGelir.ToString() + " TL";
            lblGider.Text = "Gider: " + toplamGider.ToString() + " TL";
            lblKalan.Text = "Kalan: " + kalanPara.ToString() + " TL";

            if (kalanPara < 0)
            {
                lblKalan.ForeColor = Color.Red;
            }
            else
            {
                lblKalan.ForeColor = Color.Green;
            }

            if (aylikLimit == 0)
            {
                lblLimitDurum.Text = "  Aylık limit belirlenmedi";
                lblLimitDurum.BackColor = Color.LightGray;
                lblLimitDurum.ForeColor = Color.Black;
            }
            else
            {
                decimal yuzde = toplamGider * 100 / aylikLimit;
                int yuzdeTam = Convert.ToInt32(yuzde);

                if (toplamGider > aylikLimit)
                {
                    lblLimitDurum.Text = "  LİMİT AŞILDI: " + toplamGider.ToString() + " TL / " + aylikLimit.ToString() + " TL (%" + yuzdeTam.ToString() + ")";
                    lblLimitDurum.BackColor = Color.LightCoral;
                    lblLimitDurum.ForeColor = Color.White;
                }
                else if (yuzde >= 80)
                {
                    lblLimitDurum.Text = "  DİKKAT: " + toplamGider.ToString() + " TL / " + aylikLimit.ToString() + " TL (%" + yuzdeTam.ToString() + ")";
                    lblLimitDurum.BackColor = Color.Khaki;
                    lblLimitDurum.ForeColor = Color.Black;
                }
                else
                {
                    lblLimitDurum.Text = "  NORMAL: " + toplamGider.ToString() + " TL / " + aylikLimit.ToString() + " TL (%" + yuzdeTam.ToString() + ")";
                    lblLimitDurum.BackColor = Color.LightGreen;
                    lblLimitDurum.ForeColor = Color.DarkGreen;
                }
            }
        }

        private void LimitKontrol()
        {
            if (aylikLimit == 0)
            {
                return;
            }

            if (toplamGider > aylikLimit)
            {
                MessageBox.Show("Aylık bütçe limitini aştınız!\nLimit: " + aylikLimit.ToString() + " TL\nHarcanan: " + toplamGider.ToString() + " TL", "Limit Aşıldı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (toplamGider * 100 / aylikLimit >= 80)
            {
                MessageBox.Show("Aylık bütçe limitinin %80'ine ulaştınız!\nLimit: " + aylikLimit.ToString() + " TL\nHarcanan: " + toplamGider.ToString() + " TL", "Dikkat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
