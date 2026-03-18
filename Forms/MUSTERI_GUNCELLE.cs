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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace A101.Forms
{
    public partial class MUSTERI_GUNCELLE : Form
    {
        public MUSTERI_GUNCELLE()
        {
            InitializeComponent();

        }
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")] //fare ile formu kontrol et sürükle falan fistan
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);
        A101VTEntities db=new A101VTEntities();
        public int musgelenID;
        private void kaydet_Click(object sender, EventArgs e)
        {
            var Musteri = db.TBLMUSTERI.Find(musgelenID);
            Musteri.MUSTERIADI = ma.Text;
            Musteri.MUSTERISOYADI = ms.Text;
            Musteri.TELEFON = mt.Text;
            Musteri.ADRES = mad.Text;
            db.SaveChanges();
            MessageBox.Show("Müşteri Düzenlendi");
            ((MUSTERI)Application.OpenForms["MUSTERI"]).musterigetir();
            this.Close();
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

        private void MUSTERI_GUNCELLE_Load(object sender, EventArgs e)
        {

            var guncellenecekpersonel = db.TBLMUSTERI.Find(musgelenID);

            ma.Text = guncellenecekpersonel.MUSTERIADI;
            ms.Text = guncellenecekpersonel.MUSTERISOYADI;
            mt.Text = guncellenecekpersonel.TELEFON;
            mad.Text = guncellenecekpersonel.ADRES;
        }
    }
}
