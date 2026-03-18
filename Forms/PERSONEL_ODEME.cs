using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace A101.Forms
{
    public partial class PERSONEL_ODEME : Form
    {
        public PERSONEL_ODEME()
        {
            InitializeComponent();
        }
        A101VTEntities db=new A101VTEntities();
        public int odemeekleID;
        public int perID;
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int satirnoo = dataGridView1.SelectedCells[0].RowIndex;
            int KayitID = int.Parse(dataGridView1.Rows[satirnoo].Cells[0].Value.ToString());
            label2.Text = KayitID.ToString();
        }
        public void odemegetir()
        {
            var odemeleri = from x in db.TBLPERSONELODEME
                            where x.PERID == odemeekleID
                            select new
                            {
                                x.PERODEMEID,
                                x.ODEMETURU,
                                x.TARIH,
                                x.ODENEN
                            };
            dataGridView1.DataSource = odemeleri.OrderByDescending(x => x.TARIH).ToList();

            if (odemeleri.Count() > 0)
            {
                lbltoplam.Text = odemeleri.Sum(x => x.ODENEN).ToString();
                lbltoplam.Text = string.Format("{0:N0}", Convert.ToDouble(lbltoplam.Text)) + "  ₺";
            }
            else
            {
                lbltoplam.Text = "";
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void kaydet_Click(object sender, EventArgs e)
        {

            TBLPERSONELODEME PERSONELODENECEKTUR = new TBLPERSONELODEME();
            PERSONELODENECEKTUR.ODEMETURU = Convert.ToInt32(comboBox1.SelectedValue);
            // DateTimePicker'dan tarihi al
            DateTime secilenTarih = datatimeodemetarihi.Value;
            PERSONELODENECEKTUR.TARIH = secilenTarih;
            PERSONELODENECEKTUR.ODENEN = Convert.ToDecimal(txtodene.Text);

            //PERSONEL.DURUM = true;

            db.TBLPERSONELODEME.Add(PERSONELODENECEKTUR);
            db.SaveChanges();
            MessageBox.Show("Ödeme Kaydı Yapıldı");

           // ((PERSONEL_GORUNTULE)Application.OpenForms["PERSONEL_GORUNTULE"]).PersonelGetir();

            //seçilen resim projemizdeki Debug klasöründeki Resimler klasörüne kaydedilmeli!!
           
            this.Close();


            /*
            TBLPERSONELODEME yeni = new TBLPERSONELODEME();

            yeni.ODEMETURU = Convert.ToInt32(comboBox1.SelectedValue);

           // yeni.TARIH = Convert.ToDateTime(datatimeodemetarihi.Value);

            //yeni.ODENEN = Convert.ToDecimal(txtodenenmiktar.Text);

           // yeni.ODENEN = Convert.ToInt64(txtodenenmiktar.Text);
           // txtodenenmiktar.Text = string.Format("{0:N0}", Convert.ToDecimal(txtodenenmiktar.Text));

           // yeni.PERID = odemeekleID;

            db.TBLPERSONELODEME.Add(yeni);

            db.SaveChanges();

            MessageBox.Show("Ödeme Kaydınız Tamamlandı");

            odemegetir();/*

            // bu ödeme KASA ya GİDER olarak ta kaydedilmeli
            
            TBLGELIRGIDER y = new TBLGELIRGIDER();

            y.TUR = "Gider";

            y.TARIH = Convert.ToDateTime(dateTimePicker1.Value);

            y.ACIKLAMA = label2.Text + " " + label3.Text + " kişisine " + yeni.TUR + " ödemesi yapıldı";

            y.TUTAR = yeni.ODENEN;

            db.TBLGELIRGIDER.Add(y);

            db.SaveChanges();*/
        }

        private void PERSONEL_ODEME_Load(object sender, EventArgs e)
        {

            //combobox1 in içini sql den dolduralım

            var odetur = from x in db.TBLODEMETUR
                         select x;

            comboBox1.DataSource = odetur.ToList();

            comboBox1.ValueMember = "TURID";
            comboBox1.DisplayMember = "ODEMETURU";
            ///////////////////////////////////////////////
            var guncellenecekpersonel = db.TBLPERSONEL.Find(odemeekleID);
            label1.Text = guncellenecekpersonel.PERSONELID.ToString();


            var odene = db.TBLPERSONEL.Find(odemeekleID);
            label3.Text = odene.ADI;
            label4.Text = odene.SOYADI;

            
        }
    }
}
