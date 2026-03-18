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
    public partial class MUHASEBE: Form
    {
        public MUHASEBE()
        {
            InitializeComponent();
        }
        A101VTEntities db = new A101VTEntities();
        A101VTEntities GH = new A101VTEntities();

        private void MUHASEBE_Load(object sender, EventArgs e)
        {
            kasagelir();
            kasagider();
            Harcamagetir();
            karzararhesapla();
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
            dataGridView2.Columns[1].HeaderText = "Türü";
            dataGridView2.Columns[2].HeaderText = "Gelir-Gider Türü";
            dataGridView2.Columns[3].HeaderText = "Tarih";
            dataGridView2.Columns[4].HeaderText = "Tutar";
            dataGridView2.Columns[5].HeaderText = "Açıklama";

            if (ceksenet.Count() > 0)
            {
                tbgider.Text = ceksenet.Sum(x => x.TUTAR).ToString();
                tbgider.Text = string.Format("{0:N0}", Convert.ToDouble(tbgider.Text)) + "  ₺";
            }
            else
            {
                tbgider.Text = "";
            }

            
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
            dataGridView1.Columns[1].HeaderText = "Türü";
            dataGridView1.Columns[2].HeaderText = "Gelir-Gider Türü";
            dataGridView1.Columns[3].HeaderText = "Tarih";
            dataGridView1.Columns[4].HeaderText = "Tutar";
            dataGridView1.Columns[5].HeaderText = "Açıklama";

            if (ceksenet.Count() > 0)
            {
                tbbelir.Text = ceksenet.Sum(x => x.TUTAR).ToString();
                tbbelir.Text = string.Format("{0:N0}", Convert.ToDouble(tbbelir.Text)) + "  ₺";
            }
            else
            {
                tbbelir.Text = "";
            }
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            kasagelir();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            kasagider();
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

            if (degerler.Count() > 0)
            {
                tbbelir.Text = degerler.Sum(x => x.TUTAR).ToString();
                tbbelir.Text = string.Format("{0:N0}", Convert.ToDouble(tbbelir.Text)) + "  ₺";
            }
            else
            {
                tbbelir.Text = "";
            }
            karzararhesapla();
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
            dataGridView2.Columns[0].Visible = false;
            dataGridView2.Columns[1].HeaderText = "Türü";
            dataGridView2.Columns[2].HeaderText = "Gelir-Gider Türü";
            dataGridView2.Columns[3].HeaderText = "Tarih";
            dataGridView2.Columns[4].HeaderText = "Tutar";
            dataGridView2.Columns[5].HeaderText = "Açıklama";



            if (degerler.Count() > 0)
            {
                tbgider.Text = degerler.Sum(x => x.TUTAR).ToString();
                tbgider.Text = string.Format("{0:N0}", Convert.ToDouble(tbgider.Text)) + "  ₺";
            }
            else
            {
                tbgider.Text = "";
            }
            karzararhesapla();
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

                dataGridView2.Columns[0].Visible = false;
                dataGridView2.Columns[1].HeaderText = "Türü";
                dataGridView2.Columns[2].HeaderText = "Gelir-Gider Türü";
                dataGridView2.Columns[3].HeaderText = "Tarih";
                dataGridView2.Columns[4].HeaderText = "Tutar";
                dataGridView2.Columns[5].HeaderText = "Açıklama";

                if (arananlar.Count() > 0)
                {
                    tbgider.Text = arananlar.Sum(x => x.TUTAR).ToString();
                    tbgider.Text = string.Format("{0:N0}", Convert.ToDouble(tbgider.Text)) + "  ₺";
                }
                else
                {
                    tbgider.Text = "";
                }

            }
            else
            {
                kasagider();
            }
            karzararhesapla();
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

                if (arananlar.Count() > 0)
                {
                    tbbelir.Text = arananlar.Sum(x => x.TUTAR).ToString();
                    tbbelir.Text = string.Format("{0:N0}", Convert.ToDouble(tbbelir.Text)) + "  ₺";
                }
                else
                {
                    tbbelir.Text = "";
                }

            }
            else
            {
                kasagelir();
            }
            karzararhesapla();
        }

        public void karzararhesapla()
        {/*
            int gelir = int.Parse(tbbelir.Text);
            int gider = int.Parse(tbgider.Text);
            decimal karzarar = gelir - gider;
            tbkar.Text = karzarar.ToString();*/
        }



        public void Harcamagetir()
        {

            var a101harcaharcabitmez = from x in GH.TBLGUNLUKHARCAMA

                                       select new
                                       {
                                           x.HARCAID,
                                           x.TBLHARCAMATUR.HARCAMATURU,
                                           x.TUTAR,
                                           x.ACIKLAMA,
                                           x.TARIH
                                       };

            dataGridView3.DataSource = a101harcaharcabitmez.OrderByDescending(x => x.HARCAID).ToList();
                        
            dataGridView3.Font = new Font("verdana", 12, FontStyle.Bold);
                        
            dataGridView3.Columns[0].Width = 75;

            dataGridView3.Columns[0].Visible = false;
            dataGridView3.Columns[1].HeaderText = "Harcama Türü";
            dataGridView3.Columns[2].HeaderText = "Tutar";
            dataGridView3.Columns[3].HeaderText = "Açıklama";
            dataGridView3.Columns[4].HeaderText = "Tarih";
            

            if (a101harcaharcabitmez.Count() > 0)
            {
                tbharcama.Text = a101harcaharcabitmez.Sum(x => x.TUTAR).ToString();
                tbharcama.Text = string.Format("{0:N0}", Convert.ToDouble(tbharcama.Text)) + "  ₺";
            }
            else
            {
                tbharcama.Text = "";
            }
        }

        private void ara2_TextChanged(object sender, EventArgs e)
        {

            if (ara.Text != "")
            {
                var a101harcaharcabitmeziara = from x in GH.TBLGUNLUKHARCAMA
                                               where x.ACIKLAMA.ToLower().Contains(ara.Text.ToLower())
                                               select new
                                               {
                                                   x.HARCAID,
                                                   x.TBLHARCAMATUR.HARCAMATURU,
                                                   x.TUTAR,
                                                   x.ACIKLAMA,
                                                   x.TARIH
                                               };

                dataGridView3.DataSource = a101harcaharcabitmeziara.OrderByDescending(x => x.HARCAID).ToList();
                            
                dataGridView3.Font = new Font("verdana", 12, FontStyle.Bold);
                            
                dataGridView3.Columns[0].Width = 75;
                            
                dataGridView3.Columns[0].HeaderText = "ID";

                if (a101harcaharcabitmeziara.Count() > 0)
                {
                    tbharcama.Text = a101harcaharcabitmeziara.Sum(x => x.TUTAR).ToString();
                    tbharcama.Text = string.Format("{0:N0}", Convert.ToDouble(tbharcama.Text)) + "  ₺";
                    
                }
                else
                {
                    tbharcama.Text = "";
                }
            }
            else
            {
                Harcamagetir();
            }
        }

        private void gelirara2_Click(object sender, EventArgs e)
        {
            var a101harcaharcabitmezitarihleara = from x in GH.TBLGUNLUKHARCAMA
                                                  where x.TARIH >= dateTimePicker4.Value &&
                                                  x.TARIH <= dateTimePicker3.Value
                                                  select new
                                                  {
                                                      x.HARCAID,
                                                      x.TBLHARCAMATUR.HARCAMATURU,
                                                      x.TUTAR,
                                                      x.ACIKLAMA,
                                                      x.TARIH
                                                  };

            dataGridView3.DataSource = a101harcaharcabitmezitarihleara.OrderByDescending(x => x.HARCAID).ToList();
                        
            dataGridView3.Font = new Font("verdana", 12, FontStyle.Bold);
                        
            dataGridView3.Columns[0].Width = 75;
                        
            dataGridView3.Columns[0].HeaderText = "ID";

            if (a101harcaharcabitmezitarihleara.Count() > 0)
            {
                tbharcama.Text = a101harcaharcabitmezitarihleara.Sum(x => x.TUTAR).ToString();
                tbharcama.Text = string.Format("{0:N0}", Convert.ToDouble(tbharcama.Text)) + "  ₺";
            }
            else
            {
                tbharcama.Text = "";
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Harcamagetir();
        }
    }
}
