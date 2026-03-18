using System;
using System.Runtime.InteropServices;
using System.Security.Policy;
using System.Windows.Forms;

namespace A101.Forms
{
    public partial class DEPARTMAN_EKLE : Form
    { A101VTEntities db = new A101VTEntities();
        private ToolTip toolTip; // ToolTip nesnesini burada tanımlıyoruz

        public DEPARTMAN_EKLE()
        {
            InitializeComponent();
            toolTip = new ToolTip(); // ToolTip nesnesini oluşturuyoruz
            InitializeToolTips(); // ToolTip'leri başlatıyoruz
        }

       

        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);

        private void InitializeToolTips()
        {
            // Butonların üzerine gelindiğinde gösterilecek açıklamaları ayarlıyoruz
            toolTip.SetToolTip(kaydet, "Kaydet");
            toolTip.SetToolTip(temizle, "Temizle");
        }

        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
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

        private void resimekle_Click(object sender, EventArgs e)
        {
            // Resim ekleme işlemleri burada yapılacak
        }

        private void kaydet_Click(object sender, EventArgs e)
        {
            db.DepartmanKaydet(departmanekle.Text);
            /*
           TBLDEPARTMAN yeni = new TBLDEPARTMAN();

            yeni.DEPARTMANADI = departmanekle.Text;

            yeni.DURUM = true;

            db.TBLDEPARTMAN.Add(yeni);

            db.SaveChanges();
            */
            MessageBox.Show("Yeni Departman Kaydınız Tamamlandı");

            this.Close();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}