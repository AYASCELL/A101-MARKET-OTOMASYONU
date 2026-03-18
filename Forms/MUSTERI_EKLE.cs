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
    public partial class MUSTERI_EKLE : Form
    { A101VTEntities db = new A101VTEntities();

        public MUSTERI_EKLE()
        {
            InitializeComponent();
        }

        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")] //fare ile formu kontrol et sürükle falan fistan
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);
        private void kaydet_Click(object sender, EventArgs e)
        {
            TBLMUSTERI muster = new TBLMUSTERI();
            muster.MUSTERIADI = ma.Text;
            muster.MUSTERISOYADI = ms.Text;
            muster.TELEFON = mt.Text;
            muster.ADRES = mad.Text;
           // tbmaas.Text = string.Format("{0:N0}", Convert.ToDecimal(tbmaas.Text));
            db.TBLMUSTERI.Add(muster);
            db.SaveChanges();
            MessageBox.Show("Müşteri Kaydı Yapıldı");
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
    }
}
