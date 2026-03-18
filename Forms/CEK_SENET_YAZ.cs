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
    public partial class CEK_SENET_YAZ : Form
    {
        public CEK_SENET_YAZ()
        {
            InitializeComponent();
        }

        A101VTEntities db=new A101VTEntities();

        private void kaydet_Click(object sender, EventArgs e)
        {

            TBLCEKSENET CEK = new TBLCEKSENET();
            CEK.ACIKLAMA = txtacıklama.Text;
            DateTime secilenTarih = Convert.ToDateTime(dtpYazma.Value);
            CEK.YAZMATARIHI = secilenTarih;
            DateTime seccilenTarih = Convert.ToDateTime(dtpOdeme.Value);
            CEK.ODEMETARIHI = seccilenTarih;
            CEK.FIRMA = Convert.ToInt32(cbFirma.SelectedValue);
            CEK.TUTAR = Convert.ToDecimal(tutar.Text);
            //AKSA.TUTAR = decimal.Parse(txttutar.Text.Replace(".", ",")); //Doğru
            if (rbcek.Checked)
            {
                CEK.TUR = true;
            }
            if (rbsenet.Checked)
            {
                CEK.TUR = false;
            }

            db.TBLCEKSENET.Add(CEK);
            db.SaveChanges();
           

            TBLKASA KAZANDAIRESI = new TBLKASA();
            //KAZANDAIRESI.TUR= true;
            KAZANDAIRESI.TARIH = secilenTarih;
            KAZANDAIRESI.TUTAR = Convert.ToDecimal(tutar.Text);
            KAZANDAIRESI.ACIKLAMA= "Çek / Senet - Kaydı yapıldı";
            if (rbcek.Checked)
            {
                KAZANDAIRESI.GELIRGIDERTURU = 1;
            }
            if (rbsenet.Checked)
            {
                KAZANDAIRESI.GELIRGIDERTURU = 2;
            }

            KAZANDAIRESI.TUR = false;
            db.TBLKASA.Add(KAZANDAIRESI);
            db.SaveChanges();

            MessageBox.Show("Çek/Senet Kaydı Yapıldı");
            ((CEKSENET)Application.OpenForms["CEKSENET"]).ceksenetgetir();
            this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tableLayoutPanel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void CEK_SENET_YAZ_Load(object sender, EventArgs e)
        {
            var depler = from x in db.TBLFIRMALAR
                         where x.DURUM == true
                         select x;

            cbFirma.DataSource = depler.ToList();

            cbFirma.ValueMember = "FIRMAID";
            cbFirma.DisplayMember = "FIRMAADI";
        }
    }
}
