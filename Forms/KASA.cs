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
    public partial class KASA : Form
    {
        public KASA()
        {
            InitializeComponent();
        }
        A101VTEntities db = new A101VTEntities();
        private void KASA_Load(object sender, EventArgs e)
        {
            kasagelir();
            kasagider();
        }
        public void kasagider()
        {

            var ceksenet = from x in db.TBLKASA
                           where x.TUR == false
                           select new
                           {
                               x.KASAID,
                               TUR = x.TUR == false ? "GİDER" : "GELİR",
                               x.TBLGELIRGIDERTUR.GELIRGIDERTURU,
                               x.TARIH,
                               x.TUTAR,
                               x.ACIKLAMA
                           };

            dataGridView2.DataSource = ceksenet.OrderByDescending(x => x.KASAID).ToList();

            dataGridView2.Font = new Font("verdana", 12, FontStyle.Bold);

            dataGridView2.Columns[0].Width = 75;

            dataGridView2.Columns[0].Visible = false;
            dataGridView2.Columns[1].HeaderText = "Tür";
            dataGridView2.Columns[2].HeaderText = "Gelir-Gider Türü";
            dataGridView2.Columns[3].HeaderText = "Tarih";
            dataGridView2.Columns[4].HeaderText = "Tutar";
            dataGridView2.Columns[5].HeaderText = "Açıklama";
        }
        public void kasagelir()
        {

            var ceksenet = from x in db.TBLKASA
                           where x.TUR == true
                           select new
                           {
                               x.KASAID,
                               TUR = x.TUR == false ? "GİDER" : "GELİR",
                               x.TBLGELIRGIDERTUR.GELIRGIDERTURU,
                               x.TARIH,
                               x.TUTAR,
                               x.ACIKLAMA,
                           };

            dataGridView1.DataSource = ceksenet.OrderByDescending(x => x.KASAID).ToList();

            dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

            dataGridView1.Columns[0].Width = 75;

            dataGridView1.Columns[0].Visible = false;
            dataGridView1.Columns[1].HeaderText = "Tür";
            dataGridView1.Columns[2].HeaderText = "Gelir-Gider Türü";
            dataGridView1.Columns[3].HeaderText = "Tarih";
            dataGridView1.Columns[4].HeaderText = "Tutar";
            dataGridView1.Columns[5].HeaderText = "Açıklama";
        }
        /*
        public void kasagetir()
        {
            var ceksenet = from x in db.TBLKASA 
                               //where  x.TUR == false
                           select new
                           {
                               x.KASAID,
                               TUR = x.TUR == false ? "GİDER" : "GELİR",
                               x.TBLGELIRGIDERTUR.GELIRGIDERTURU,
                               x.TARIH,
                               x.TUTAR,        
                               x.ACIKLAMA,
                           };

            dataGridView1.DataSource = ceksenet.OrderByDescending(x => x.KASAID).ToList();

            dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

            dataGridView1.Columns[0].Width = 75;

            dataGridView1.Columns[0].HeaderText = "ID";


        }*/

        private void ceksenetyaz_Click(object sender, EventArgs e)
        {
            KASA_EKLE panelgecis = new KASA_EKLE();
            panelgecis.Show();
            //this.Hide();
        }

        private void rbgelir_CheckedChanged(object sender, EventArgs e)
        {

            var ceksenet = from x in db.TBLKASA
                               where  x.TUR == true
                           select new
                           {
                               x.KASAID,
                               TUR = x.TUR == false ? "GİDER" : "GELİR",
            x.TBLGELIRGIDERTUR.GELIRGIDERTURU,
                               x.TARIH,
                               x.TUTAR,
                               x.ACIKLAMA,
                           };

            dataGridView1.DataSource = ceksenet.OrderByDescending(x => x.KASAID).ToList();

            dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

            dataGridView1.Columns[0].Width = 75;

            dataGridView1.Columns[0].HeaderText = "ID";
        }

        private void rbgider_CheckedChanged(object sender, EventArgs e)
        {

            var ceksenet = from x in db.TBLKASA
                               where  x.TUR == false
                           select new
                           {
                               x.KASAID,
                               TUR = x.TUR == false ? "GİDER" : "GELİR",
            x.TBLGELIRGIDERTUR.GELIRGIDERTURU,
                               x.TARIH,
                               x.TUTAR,
                               x.ACIKLAMA,
                           };

            dataGridView1.DataSource = ceksenet.OrderByDescending(x => x.KASAID).ToList();

            dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

            dataGridView1.Columns[0].Width = 75;

            dataGridView1.Columns[0].HeaderText = "ID";
        }

     
        private void firmaara_TextChanged(object sender, EventArgs e)
        {

            if (firmaara.Text != "")
            {
                var arananlar = from x in db.TBLKASA
                                where x.TUR == true &&
                                x.ACIKLAMA.ToLower().Contains(firmaara.Text.ToLower())
                                select new
                                {
                                    x.KASAID,
                                    TUR = x.TUR == false ? "GİDER" : "GELİR",
                                    x.TBLGELIRGIDERTUR.GELIRGIDERTURU,
                                    x.TARIH,
                                    x.TUTAR,
                                    x.ACIKLAMA,
                                };

                dataGridView1.DataSource = arananlar.OrderByDescending(x => x.KASAID).ToList();

                dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

                dataGridView1.Columns[0].Width = 75;

                dataGridView1.Columns[0].HeaderText = "ID";

            }
            else
            {
                kasagelir();
            }
        }

        private void tableLayoutPanel9_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
            {
                var arananlar = from x in db.TBLKASA
                                where x.TUR == false &&
                                x.ACIKLAMA.ToLower().Contains(textBox1.Text.ToLower())
                                select new
                                {
                                    x.KASAID,
                                    TUR = x.TUR == false ? "GİDER" : "GELİR",
                                    x.TBLGELIRGIDERTUR.GELIRGIDERTURU,
                                    x.TARIH,
                                    x.TUTAR,
                                    x.ACIKLAMA,
                                };

                dataGridView2.DataSource = arananlar.OrderByDescending(x => x.KASAID).ToList();

                dataGridView2.Font = new Font("verdana", 12, FontStyle.Bold);

                dataGridView2.Columns[0].Width = 75;

                dataGridView2.Columns[0].HeaderText = "ID";
                
            }
            else
            {
                kasagider();
            }
        }


        private void ara_Click(object sender, EventArgs e)
        {
            var degerler = from x in db.TBLKASA
                           where x.TUR == false && x.TARIH >= dateTimePicker1.Value &&
                           x.TARIH <= dateTimePicker2.Value
                           select new
                           {
                               x.KASAID,
                               TUR = x.TUR == false ? "GİDER" : "GELİR",
                               x.TBLGELIRGIDERTUR.GELIRGIDERTURU,
                               x.TARIH,
                               x.TUTAR,
                               x.ACIKLAMA,
                           };
            dataGridView2.DataSource = degerler.OrderByDescending(x => x.KASAID).ToList();
            dataGridView2.Font = new Font("verdana", 12, FontStyle.Bold);

            dataGridView2.Columns[0].Width = 75;

            dataGridView2.Columns[0].HeaderText = "ID";
        }

        private void gelirara_Click(object sender, EventArgs e)
        {
            var degerler = from x in db.TBLKASA
                           where x.TUR == true && x.TARIH >= dateTimePicker4.Value &&
                           x.TARIH <= dateTimePicker3.Value
                           select new
                           {
                               x.KASAID,
                               TUR = x.TUR == false ? "GİDER" : "GELİR",
                               x.TBLGELIRGIDERTUR.GELIRGIDERTURU,
                               x.TARIH,
                               x.TUTAR,
                               x.ACIKLAMA,
                           };
            dataGridView1.DataSource = degerler.OrderByDescending(x => x.KASAID).ToList();
            dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

            dataGridView1.Columns[0].Width = 75;

            dataGridView1.Columns[0].HeaderText = "ID";
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            kasagelir();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            kasagider();
        }

        private void kaldir_Click(object sender, EventArgs e)
        {

        }
    }
}
