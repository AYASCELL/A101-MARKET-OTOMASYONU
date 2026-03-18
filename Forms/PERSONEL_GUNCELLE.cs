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
    public partial class PERSONEL_GUNCELLE : Form
    {
        A101VTEntities db = new A101VTEntities();
        public PERSONEL_GUNCELLE()
        {
            InitializeComponent();
        }
        
        public int gelenID;

        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")] //fare ile formu kontrol et sürükle falan fistan
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);


        private void PERSONEL_GUNCELLE_Load(object sender, EventArgs e)
        {

            //combobox1 in içini sql den dolduralım

            var depler = from x in db.TBLDEPARTMAN
                         where x.DURUM == true
                         select x;

            comboBox1.DataSource = depler.ToList();

            comboBox1.ValueMember = "DEPARTMANID";
            comboBox1.DisplayMember = "DEPARTMANADI";

            var guncellenecekpersonel = db.TBLPERSONEL.Find(gelenID);

            tbtc.Text = guncellenecekpersonel.TC;
            tbadi.Text = guncellenecekpersonel.ADI;
            tbsoyadi.Text = guncellenecekpersonel.SOYADI;
            tbdogumyeri.Text = guncellenecekpersonel.DOGUMYERI;

            // DOGUMTARIHI'ni kontrol et ve DateTimePicker'a ata
            if (guncellenecekpersonel.DOGUMTARIHI.HasValue) // Nullable kontrolü
            {
                dateTimePicker1.Value = guncellenecekpersonel.DOGUMTARIHI.Value; // Null değilse değerini al
            }
            else
            {
                dateTimePicker1.Value = DateTime.Now; // Null ise varsayılan olarak bugünün tarihini ata
            }
            tbmaas.Text = guncellenecekpersonel.MAAS.ToString();
            tbmaas.Text = string.Format("{0:N0}", Convert.ToDouble(tbmaas.Text));
            comboBox1.SelectedValue = guncellenecekpersonel.DEPARTMAN;
            if (guncellenecekpersonel.MEDENI == true)
            {
                rbevli.Checked = true;
            }
            else
            {
                rbbekar.Checked = true;
            }
            if (guncellenecekpersonel.CINSIYET == true)
            {
                rbevli.Checked = true;
            }
            else
            {
                rbbekar.Checked = true;
            }

            pictureBox1.ImageLocation = Application.StartupPath + "\\Resimler\\" + guncellenecekpersonel.RESIM;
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
                this.WindowState = FormWindowState.Normal; if (WindowState == FormWindowState.Normal)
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

        private void kaydet_Click(object sender, EventArgs e)
        {


            var PERSONEL = db.TBLPERSONEL.Find(gelenID);
            PERSONEL.TC = tbtc.Text;
            PERSONEL.ADI = tbadi.Text;
            PERSONEL.SOYADI = tbsoyadi.Text;
            PERSONEL.DOGUMYERI = tbdogumyeri.Text;
            // DateTimePicker'dan tarihi al
            DateTime secilenTarih = dateTimePicker1.Value;
            PERSONEL.DOGUMTARIHI = secilenTarih;
            // Tarihi bir mesaj kutusunda göster
            // MessageBox.Show("Seçilen Tarih: " + secilenTarih.ToString("dd/MM/yyyy"));

            PERSONEL.MAAS = Convert.ToDecimal(tbmaas.Text);
            //tbmaas.Text = string.Format("{0:N0}", Convert.ToDecimal(tbmaas.Text));
            PERSONEL.DEPARTMAN = Convert.ToInt32(comboBox1.SelectedValue);
            if (rberkek.Checked)
            {
                PERSONEL.CINSIYET = true;
            }
            if (rbkadin.Checked)
            {
                PERSONEL.CINSIYET = false;
            }

            if (rbevli.Checked)
            {
                PERSONEL.MEDENI = true;
            }
            if (rbbekar.Checked)
            {
                PERSONEL.MEDENI = false;
            }

            if (lbresimadi.Text == "yok")
            {
                PERSONEL.RESIM = "resimyok.jpg";
            }
            else
            {
                PERSONEL.RESIM = lbresimadi.Text;
            }
            PERSONEL.DURUM = true;

            db.SaveChanges();
            MessageBox.Show("Personel Kaydı Yapıldı");

            ((PERSONEL_GORUNTULE)Application.OpenForms["PERSONEL_GORUNTULE"]).PersonelGetir();

            //seçilen resim projemizdeki Debug klasöründeki Resimler klasörüne kaydedilmeli!!

            pictureBox1.Image.Save(Application.StartupPath + "\\Resimler\\" + openFileDialog1.SafeFileName, System.Drawing.Imaging.ImageFormat.Jpeg);

            this.Close();
        }

        private void resimekle_Click(object sender, EventArgs e)
        {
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
    }
}
