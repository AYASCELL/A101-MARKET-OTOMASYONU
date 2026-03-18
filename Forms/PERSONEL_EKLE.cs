using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace A101.Forms
{
    public partial class PERSONEL_EKLE : Form
    {
        public PERSONEL_EKLE()
        {
            InitializeComponent();
        }

        A101VTEntities db=new A101VTEntities();

        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")] //fare ile formu kontrol et sürükle falan fistan
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);


        private void PERSONEL_EKLE_Load(object sender, EventArgs e)
        {
            //combobox1 in içini sql den dolduralım

            var depler = from x in db.TBLDEPARTMAN
                         where x.DURUM == true
                         select x;

            comboBox1.DataSource = depler.ToList();

            comboBox1.ValueMember = "DEPARTMANID";
            comboBox1.DisplayMember = "DEPARTMANADI";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnMaximize_Click(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Normal)
                this.WindowState = FormWindowState.Maximized;
            else
                this.WindowState = FormWindowState.Normal;
        }

        private void bntMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void temizle_MouseEnter(object sender, EventArgs e)
        {
            ToolTip toolTip = new ToolTip();

            // Butonun üzerine gelindiğinde gösterilecek açıklama
            toolTip.SetToolTip(temizle, "Temizle");
        }

        private void kaydet_MouseEnter(object sender, EventArgs e)
        {
            ToolTip toolTip = new ToolTip();

            // Butonun üzerine gelindiğinde gösterilecek açıklama
            toolTip.SetToolTip(kaydet, "Kaydet");
        }

        private void resimekle_MouseEnter(object sender, EventArgs e)
        {
            ToolTip toolTip = new ToolTip();

            // Butonun üzerine gelindiğinde gösterilecek açıklama
            toolTip.SetToolTip(resimekle, "Resim Ekle");
        }

        private void resimkaldir_MouseEnter(object sender, EventArgs e)
        {
            ToolTip toolTip = new ToolTip();

            // Butonun üzerine gelindiğinde gösterilecek açıklama
            toolTip.SetToolTip(resimkaldir, "Resim Kaldır");
        }

        private void tableLayoutPanel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void kaydet_Click(object sender, EventArgs e)
        {
                
            TBLPERSONEL PERSONEL = new TBLPERSONEL();
            PERSONEL.TC = tbtc.Text;
            PERSONEL.ADI = tbadi.Text;
            PERSONEL.SOYADI = tbsoyadi.Text;
            PERSONEL.DOGUMYERI = tbdogumyeri.Text;
            // DateTimePicker'dan tarihi al
            DateTime secilenTarih = dateTimePicker1.Value;
            PERSONEL.DOGUMTARIHI = secilenTarih;
            // Tarihi bir mesaj kutusunda göster
            // MessageBox.Show("Seçilen Tarih: " + secilenTarih.ToString("dd/MM/yyyy"));
            PERSONEL.MAAS = Convert.ToInt64(tbmaas.Text);
            tbmaas.Text = string.Format("{0:N0}", Convert.ToDecimal(tbmaas.Text));
            PERSONEL.DEPARTMAN = Convert.ToInt32(comboBox1.SelectedValue);
            PERSONEL.TELEFON = tbtel.Text;

            /*bool CINSIYET=true;*/
            if (rberkek.Checked)
            {
                PERSONEL.CINSIYET = true;
            }
            if (rbkadin.Checked)
            {
                PERSONEL.CINSIYET = false;
            }
            
            /*bool MEDENI=true;*/
            if (rbevli.Checked)
            {
                PERSONEL.MEDENI = true;
            }
            if (rbbekar.Checked)
            {
                PERSONEL.MEDENI = false;
            }
            var RESIM="";
            if (lbresimadi.Text == "yok")
            {
               RESIM = "resimyok.jpg";
            }
            else
            {
               RESIM = lbresimadi.Text;
            }
            bool DURUM = true;
             DateTime GIRISTARIHI = Convert.ToDateTime(DateTime.Now.ToShortDateString());
            /*
                        db.PersonelEkle(
                 tbtc.Text,
                 tbadi.Text,
                 tbsoyadi.Text,
                 Convert.ToInt32(comboBox1.SelectedValue),
                 CINSIYET, // bool
                 tel, // nvarchar(13)
                 tbdogumyeri.Text,
                 secilenTarih,
                 MEDENI, // bool
                 MAAS, // MAAS değişkeninin türünü kontrol edin
                 lbresimadi.Text
             ); */
            db.TBLPERSONEL.Add(PERSONEL);
            db.SaveChanges();
            MessageBox.Show("Personel Kaydı Yapıldı");

           ((PERSONEL_GORUNTULE)Application.OpenForms["PERSONEL_GORUNTULE"]).PersonelGetir();

            //seçilen resim projemizdeki Debug klasöründeki Resimler klasörüne kaydedilmeli!!

            pictureBox1.Image.Save(Application.StartupPath + "\\Resimler\\" + openFileDialog1.SafeFileName, System.Drawing.Imaging.ImageFormat.Jpeg);

            this.Close();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void resimekle_Click(object sender, EventArgs e)
        {
            //resim seç

            try
            {
                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    pictureBox1.Image = Image.FromFile(openFileDialog1.FileName);

                    lbresimadi.Text = openFileDialog1.SafeFileName;
                }
            }
            catch (Exception)
            {

                throw;
            }

        }

        private void tbtc_Enter(object sender, EventArgs e)
        {
            tbadi.SelectAll();
            tbadi.ForeColor = Color.Black;
        }

        private void tbadi_Enter(object sender, EventArgs e)
        {
            tbadi.SelectAll();
            tbadi.ForeColor = Color.Black;
        }

        private void tbsoyadi_Enter(object sender, EventArgs e)
        {
            tbadi.SelectAll();
            tbadi.ForeColor = Color.Black;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void resimkaldir_Click(object sender, EventArgs e)
        {
            //resim seç

            string resimyok = @"Resimler/resimyok.png";
            pictureBox1.Image=Image.FromFile(resimyok);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void temizle_Click(object sender, EventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void lbresimadi_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tbtel_TextChanged(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void tbmaas_TextChanged(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void medenicu_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void rbbekar_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rbevli_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void tbtc_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbadi_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbsoyadi_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel8_Paint(object sender, PaintEventArgs e)
        {

        }

        private void rbkadin_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rberkek_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void tbdogumyeri_TextChanged(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void openFileDialog1_FileOk(object sender, CancelEventArgs e)
        {

        }
    }
}
