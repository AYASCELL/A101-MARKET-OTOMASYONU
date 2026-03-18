using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace A101.Forms
{
    public partial class BORC_ODE : Form
    {
        public BORC_ODE()
        {
            InitializeComponent();
        }
        A101VTEntities db = new A101VTEntities();
        public int gelenid;
        public int musgelenID;

        private void kaydet_Click(object sender, EventArgs e)
        {
            if (lbltutar.Text != "")
            {
                TBLMUSTERIODEME yeni = new TBLMUSTERIODEME();
                yeni.TUTAR = Convert.ToDecimal(tutar.Text);
                yeni.ACIKLAMA = txtacıklama.Text;
                yeni.TARIH = Convert.ToDateTime(DateTime.Now.ToShortDateString());
                yeni.MUSTERI = gelenid;
                db.TBLMUSTERIODEME.Add(yeni);


                TBLKASA KAZANDAIRESI = new TBLKASA();
                //KAZANDAIRESI.TUR= true;
                KAZANDAIRESI.TARIH = Convert.ToDateTime(DateTime.Now.ToShortDateString()); ;
                KAZANDAIRESI.TUTAR = Convert.ToDecimal(tutar.Text);
                KAZANDAIRESI.ACIKLAMA = "Müşteri Ödemesi Yapıldı: "+ txtacıklama.Text;
                KAZANDAIRESI.GELIRGIDERTURU = 6;


                KAZANDAIRESI.TUR = true;
                db.TBLKASA.Add(KAZANDAIRESI);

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

        private void BORC_ODE_Load(object sender, EventArgs e)
        {
            label7.Text = gelenid.ToString();
            var bulmusteri = db.TBLMUSTERI.Find(gelenid);
            label6.Text = bulmusteri.MUSTERIADI + " " + bulmusteri.MUSTERISOYADI;
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}
