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
    public partial class URUN_GUNCELLE : Form
    {
        public URUN_GUNCELLE()
        {
            InitializeComponent();
        }
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")] //fare ile formu kontrol et sürükle falan fistan
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);


        A101VTEntities db =new A101VTEntities();
        public int urungelenID;
        

        private void kaydet_Click(object sender, EventArgs e)
        {
                string barkod = b.Text;

                if (barkod.Length == 8 || barkod.Length == 13)
                {
                    db.UrunGuncelle(urungelenID,b.Text, u.Text, Convert.ToDecimal(a.Text), Convert.ToDecimal(s.Text), Convert.ToInt32(m.Text), txtmarka.Text, Convert.ToInt32(comboBox1.SelectedValue), Convert.ToInt32(comboBox2.SelectedValue));
                    MessageBox.Show("Ürün Düzenlendi");
                    ((STOK)Application.OpenForms["STOK"]).urungetir();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Lütfen 8 veya 13 haneli bir barkod girin.");
                }
            /*
                // Barkod geçerli, veritabanı güncelleme işlemlerini yap
                var urun = db.URUNLER.Find(urungelenID);
                urun.URUNADI = u.Text;
                urun.BARKODNO = barkod;
                urun.ALISFIYATI = Convert.ToInt64(a.Text);
                a.Text = string.Format("{0:N0}", Convert.ToDecimal(a.Text));
                urun.SATISFIYATI = Convert.ToInt64(s.Text);
                urun.MARKA = textBox1.Text;
                s.Text = string.Format("{0:N0}", Convert.ToDecimal(s.Text));
                urun.FIRMA = Convert.ToInt32(comboBox1.SelectedValue);
                urun.MIKTAR = Convert.ToInt32(m.Text);
                db.SaveChanges();
                MessageBox.Show("Ürün Düzenlendi");
                ((STOK)Application.OpenForms["STOK"]).urungetir();
                this.Close();
            */

        }
        private void URUN_GUNCELLE_Load(object sender, EventArgs e)
        {
            /*var urungoster = from x in db.URUNLER
            select x;
            */var firmalar = db.TBLFIRMALAR.ToList();
            comboBox1.DataSource = firmalar;
            comboBox1.DisplayMember = "FIRMAADI";
            comboBox1.ValueMember = "FIRMAID";
            var guncellenecekurun = db.URUNLER.Find(urungelenID);
            b.Text = guncellenecekurun.BARKODNO;
            u.Text = guncellenecekurun.URUNADI;
            txtmarka.Text = guncellenecekurun.MARKA;
            a.Text = guncellenecekurun.ALISFIYATI.ToString();
            a.Text = string.Format("{0:N0}", Convert.ToDouble(a.Text));
            s.Text = guncellenecekurun.SATISFIYATI.ToString();
            s.Text = string.Format("{0:N0}", Convert.ToDouble(s.Text));
            m.Text = guncellenecekurun.MIKTAR.ToString();

            b.Focus(); // barkod

            var depler = from x in db.TBLURUNKATEGORI
                         where x.DURUM == true
                         select x;

            comboBox2.DataSource = depler.ToList();

            comboBox2.ValueMember = "KATEGORIID";
            comboBox2.DisplayMember = "KATEGORIADI";

            b.MaxLength = 13;
            kaydet.Enabled = false;

            //sayısal kısıtlamalar
            this.b.KeyPress += new KeyPressEventHandler(this.TextBox_KeyPress);
            this.a.KeyPress += new KeyPressEventHandler(this.TextBox_KeyPress);
            this.s.KeyPress += new KeyPressEventHandler(this.TextBox_KeyPress);
            this.m.KeyPress += new KeyPressEventHandler(this.TextBox_KeyPress);



        }

        private void TextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Sayı (0-9) veya geri tuşuna (Backspace) basılmadıysa
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Olayı işlenmiş olarak işaretle
            }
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
