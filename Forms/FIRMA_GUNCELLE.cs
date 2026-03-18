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
    public partial class FIRMA_GUNCELLE : Form
    {
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")] //fare ile formu kontrol et sürükle falan fistan
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);

        A101VTEntities db=new A101VTEntities(); 
        public FIRMA_GUNCELLE()
        {
            InitializeComponent();
        }

        public int firmagelenID;
        //////////////////////////////////////////////////////////////
        private void kaydet_Click(object sender, EventArgs e)
        {
            // "@" karakterinin zorunlu olması
            if (!ee.Text.Contains("@"))
            {
                MessageBox.Show("ee.Text alanı '@' karakterini içermelidir.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ee.Focus();
            }
            else
            {
                db.FirmaGuncelle(firmagelenID, f.Text, y.Text, u.Text, t.Text, a.Text, ee.Text);
                /*
                var firma = db.TBLFIRMALAR.Find(firmagelenID);
                firma.FIRMAADI = f.Text;
                firma.YETKILI = y.Text;
                firma.TELEFON = t.Text;
                firma.ADRES = a.Text;
                firma.EPOSTA = ee.Text;
                firma.UNVAN = u.Text;
                db.SaveChanges();*/
                MessageBox.Show("Firma Düzenlendi");
                ((FIRMALAR)Application.OpenForms["FIRMALAR"]).firmagetir();
                this.Close();
            }
         }

        private void NumberOnly_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Sadece sayı girişi
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void FIRMA_GUNCELLE_Load(object sender, EventArgs e)
        {
            var guncellenecekfirma = db.TBLFIRMALAR.Find(firmagelenID);
            f.Text = guncellenecekfirma.FIRMAADI;
            y.Text = guncellenecekfirma.YETKILI;
            t.Text = guncellenecekfirma.TELEFON;
            a.Text = guncellenecekfirma.ADRES;
            ee.Text = guncellenecekfirma.EPOSTA;
            u.Text = guncellenecekfirma.UNVAN;

            kaydet.Enabled = false;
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

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void F_TextChanged(object sender, EventArgs e)
        {
            // f metin kutusu boşsa kaydet butonunu devre dışı bırak
            kaydet.Enabled = !string.IsNullOrWhiteSpace(f.Text);
            kaydet.Enabled = !string.IsNullOrWhiteSpace(y.Text);
            kaydet.Enabled = !string.IsNullOrWhiteSpace(u.Text);
            kaydet.Enabled = !string.IsNullOrWhiteSpace(t.Text);
            kaydet.Enabled = !string.IsNullOrWhiteSpace(a.Text);
            kaydet.Enabled = !string.IsNullOrWhiteSpace(ee.Text);
        }
    }
}
