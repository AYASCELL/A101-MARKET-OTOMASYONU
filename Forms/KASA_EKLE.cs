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
    public partial class KASA_EKLE : Form
    {
        public KASA_EKLE()
        {
            InitializeComponent();
        }
        A101VTEntities db=new A101VTEntities();

        private void kaydet_Click(object sender, EventArgs e)
        {

            TBLKASA AKSA = new TBLKASA();
            AKSA.ACIKLAMA = txtacıklama.Text;
            DateTime secilenTarih = dateTimePicker1.Value;
            AKSA.TARIH = secilenTarih;
            AKSA.TUTAR = Convert.ToDecimal(tutar.Text);
            AKSA.GELIRGIDERTURU = 5;
            //AKSA.TUTAR = decimal.Parse(txttutar.Text.Replace(".", ",")); //Doğru
            if (rbgelir.Checked)
            {
                AKSA.TUR = true;

            }
            if (rbgider.Checked)
            {
                AKSA.TUR = false;
            }

            db.TBLKASA.Add(AKSA);
            db.SaveChanges();

           
            MessageBox.Show("Gelir/Gider Kaydı Yapıldı");
        }
    }
}
