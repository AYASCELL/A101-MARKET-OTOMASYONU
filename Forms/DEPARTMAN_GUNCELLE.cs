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
    public partial class DEPARTMAN_GUNCELLE : Form
    {
        A101VTEntities db = new A101VTEntities();
        public int gelenID;
        public DEPARTMAN_GUNCELLE()
        {
            InitializeComponent();
        }

        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);

        private void kaydet_Click(object sender, EventArgs e)
        {

            db.DepartmanGuncelle(departmanguncelle.Text,gelenID);

        /*  var guncellenecekdep = db.TBLDEPARTMAN.Find(gelenID);

            guncellenecekdep.DEPARTMANADI = departmanguncelle.Text;

            db.SaveChanges();*/

            MessageBox.Show("Departman Güncellendi");

            ((DEPARTMAN)Application.OpenForms["DEPARTMAN"]).DepartmanGetir();

            this.Close();
        }

        private void DEPARTMAN_GUNCELLE_Load(object sender, EventArgs e)
        {
           // textBox1.Text = gelenID.ToString();

            //şimdi bu ID ye ait DepartmanAdını diğer textboxa yaz

            var departmanbul = db.TBLDEPARTMAN.Find(gelenID);

            departmanguncelle.Text = departmanbul.DEPARTMANADI;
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
    }
}
