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
    public partial class NEW_KASA : Form
    {
        public NEW_KASA()
        {
            InitializeComponent();
        }

        A101VTEntities db = new A101VTEntities();
        public int tonton;
        private void NEW_KASA_Load(object sender, EventArgs e)
        {
            label1.Text = tonton.ToString();


            var decler = from x in db.TBLODEMETUR
                         select x;

            comboBox1.DataSource = decler.ToList();

            comboBox1.ValueMember = "TURID";

            comboBox1.DisplayMember = "ODEMETURU";

            var kimbu = db.TBLPERSONEL.Find(tonton);

            label2.Text = kimbu.ADI;
            label3.Text = kimbu.SOYADI;
        }

        private void kaydet_Click(object sender, EventArgs e)
        {
            //personel ödeme kaydı
            TBLPERSONELODEMET yeni = new TBLPERSONELODEMET();

            yeni.ODEMEMETURT = Convert.ToInt32(comboBox1.SelectedValue);

            yeni.TARIHT = Convert.ToDateTime(dateTimePicker1.Value);

            yeni.ODENENT = Convert.ToDecimal(textBox1.Text);

            yeni.PERIDT = tonton;

            db.TBLPERSONELODEMET.Add(yeni);

            db.SaveChanges();

            //kasa gelir gider kaydı
            TBLKASA Kasakayıt = new TBLKASA();
            //KAZANDAIRESI.TUR= true;
            Kasakayıt.TARIH = Convert.ToDateTime(dateTimePicker1.Value);
            Kasakayıt.TUTAR = Convert.ToDecimal(textBox1.Text);
            Kasakayıt.ACIKLAMA = label2.Text + " " + label3.Text + " kişisine " + yeni.TBLODEMETUR.ODEMETURU + " ödemesi yapıldı";
            Kasakayıt.GELIRGIDERTURU = 3;
            Kasakayıt.TUR = false;
            db.TBLKASA.Add(Kasakayıt);
            db.SaveChanges();

            //günlük harcama kaydı

            TBLGUNLUKHARCAMA Gunlukharcamakayıt = new TBLGUNLUKHARCAMA();
            Gunlukharcamakayıt.TARIH = Convert.ToDateTime(dateTimePicker1.Value);
            Gunlukharcamakayıt.TUTAR = Convert.ToDecimal(textBox1.Text);
            Gunlukharcamakayıt.ACIKLAMA = label2.Text + " " + label3.Text + " kişisine " + yeni.TBLODEMETUR.ODEMETURU + " ödemesi yapıldı";
            Gunlukharcamakayıt.HARCAMATURU = 2;
            db.TBLGUNLUKHARCAMA.Add(Gunlukharcamakayıt);
            db.SaveChanges();

            MessageBox.Show(label2.Text + " " + label3.Text + " kişisine Ödeme Kaydınız Tamamlandı");
            ((PERSONEL_GORUNTULE)Application.OpenForms["PERSONEL_GORUNTULE"]).odemegetir();
            this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
