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
    public partial class GUNLUK_HARCAMA : Form
    {
        public GUNLUK_HARCAMA()
        {
            InitializeComponent();
        }
        A101VTEntities GH = new A101VTEntities();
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

            dataGridView1.DataSource = a101harcaharcabitmez.OrderByDescending(x => x.HARCAID).ToList();

            dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

            dataGridView1.Columns[0].Width = 75;

            dataGridView1.Columns[0].Visible = false;
            dataGridView1.Columns[1].HeaderText = "Harcama Türü";
            dataGridView1.Columns[2].HeaderText = "Tutar";
            dataGridView1.Columns[3].HeaderText = "Açıklama";
            dataGridView1.Columns[4].HeaderText = "Tarih";
        }
        private void GUNLUK_HARCAMA_Load(object sender, EventArgs e)
        {
            Harcamagetir();
        }
       
        private void ara_TextChanged(object sender, EventArgs e)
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

                dataGridView1.DataSource = a101harcaharcabitmeziara.OrderByDescending(x => x.HARCAID).ToList();

                dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

                dataGridView1.Columns[0].Width = 75;

                dataGridView1.Columns[0].HeaderText = "ID";
            }
            else
            {
                Harcamagetir();
            }
        }

        private void gelirara_Click(object sender, EventArgs e)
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

            dataGridView1.DataSource = a101harcaharcabitmezitarihleara.OrderByDescending(x => x.HARCAID).ToList();

            dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

            dataGridView1.Columns[0].Width = 75;

            dataGridView1.Columns[0].HeaderText = "ID";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Harcamagetir();
        }

        private void ekle_Click(object sender, EventArgs e)
        {
            GUNLUK_HARCAMA_EKLE pf=new GUNLUK_HARCAMA_EKLE();
            pf.Show();

        }
    }
}