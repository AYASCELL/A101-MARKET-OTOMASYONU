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
    public partial class URUN_EKLE : Form
    {
        public URUN_EKLE()
        {
            InitializeComponent();
        }

        A101VTEntities db = new A101VTEntities();

        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")] //fare ile formu kontrol et sürükle falan fistan
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);

        private void tableLayoutPanel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void kaydet_Click(object sender, EventArgs e)
        {
            // Burada yapılacak işlemleri tanımlayın
            /*
            URUNLER URUN = new URUNLER();
            URUN.BARKODNO = b.Text;
            URUN.URUNADI = u.Text;
            URUN.ALISFIYATI = Convert.ToInt64(a.Text);
            a.Text = string.Format("{0:N0}", Convert.ToDecimal(a.Text));
            URUN.SATISFIYATI = Convert.ToInt64(s.Text);
            s.Text = string.Format("{0:N0}", Convert.ToDecimal(s.Text));
            URUN.MIKTAR = Convert.ToInt32(m.Text);
            URUN.MARKA = txtmarka.Text;
            URUN.FIRMA = Convert.ToInt32(comboBox1.SelectedValue);
            URUN.KATEGORI = Convert.ToInt32(comboBox2.SelectedValue);
            db.URUNLER.Add(URUN);
            db.SaveChanges();*/

            string barkod = b.Text;

            if (barkod.Length == 8 || barkod.Length == 13)
            {
                db.UrunEkle(b.Text, u.Text, Convert.ToDecimal(a.Text), Convert.ToDecimal(s.Text), Convert.ToInt32(m.Text), txtmarka.Text, Convert.ToInt32(comboBox1.SelectedValue), Convert.ToInt32(comboBox2.SelectedValue));
                MessageBox.Show("Ürün Kaydı Yapıldı");
                ((STOK)Application.OpenForms["STOK"]).urungetir();
                this.Close();
            }
            else
            {
                MessageBox.Show("Lütfen 8 veya 13 haneli bir barkod girin.");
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
        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void temizle_Click(object sender, EventArgs e)
        {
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

        private void URUN_EKLE_Load(object sender, EventArgs e)
        {
            var firmalar = db.TBLFIRMALAR.ToList();
            comboBox1.DataSource = firmalar;
            comboBox1.DisplayMember = "FIRMAADI";
            comboBox1.ValueMember = "FIRMAID";

            var depler = from x in db.TBLURUNKATEGORI
                         where x.DURUM == true
                         select x;

            comboBox2.DataSource = depler.ToList();

            comboBox2.ValueMember = "KATEGORIID";
            comboBox2.DisplayMember = "KATEGORIADI";

            b.MaxLength = 13;
            kaydet.Enabled = false;
        }

        private void FTextChanged(object sender, EventArgs e)
        {
            // f metin kutusu boşsa kaydet butonunu devre dışı bırak
            kaydet.Enabled = !string.IsNullOrWhiteSpace(b.Text);
            kaydet.Enabled = !string.IsNullOrWhiteSpace(u.Text);
            kaydet.Enabled = !string.IsNullOrWhiteSpace(m.Text);
            kaydet.Enabled = !string.IsNullOrWhiteSpace(s.Text);
            kaydet.Enabled = !string.IsNullOrWhiteSpace(a.Text);
            kaydet.Enabled = !string.IsNullOrWhiteSpace(txtmarka.Text);

            
        }
    }
}
