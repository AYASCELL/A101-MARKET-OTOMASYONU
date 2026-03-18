using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace A101.Forms
{
    public partial class HESABA_YAZ : Form
    {
        public HESABA_YAZ()
        {
            InitializeComponent();
        }
        A101VTEntities db=new A101VTEntities();
        public int gelenid;

        private void HESABA_YAZ_Load(object sender, EventArgs e)
        {
            label7.Text = gelenid.ToString();
            var bulmusteri = db.TBLMUSTERI.Find(gelenid);
            label6.Text = bulmusteri.MUSTERIADI + " " + bulmusteri.MUSTERISOYADI;
        }

        private void kaydet_Click(object sender, EventArgs e)
        {

            if (txttutar.Text != "")
            {
                TBLMUSTERIBORC yeni = new TBLMUSTERIBORC();
                yeni.TUTAR = Convert.ToDecimal(tutar.Text);

                yeni.ACIKLAMA = txtacıklama.Text;
                yeni.TARIH = Convert.ToDateTime(DateTime.Now.ToShortDateString());
                yeni.MUSTERI = gelenid;
                db.TBLMUSTERIBORC.Add(yeni);
                db.SaveChanges();
                MessageBox.Show("Borç Kaydedildi");
                ((MUSTERI)Application.OpenForms["MUSTERI"]).borcodemegetir(gelenid);
                this.Close();
            }
            else
            {
                MessageBox.Show("Lütfen Tutar Giriniz");
            }
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void temizle_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txttutar_Click(object sender, EventArgs e)
        {

        }

        private void tutar_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtacıklama_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void bntMinimize_Click(object sender, EventArgs e)
        {

        }

        private void btnMaximize_Click(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}
