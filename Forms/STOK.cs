using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.Remoting.Contexts;
/*
using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;*/

namespace A101.Forms
{
    public partial class STOK : Form
    {
       
        public STOK()
        {
            InitializeComponent();
            
        }
        A101VTEntities db=new A101VTEntities();
        public void urungetir()
        {
            var urunler  = from x in db.URUNLER
                               //where x.DURUM == true
                           select new
                           {
                               x.URUNID,
                               x.BARKODNO,
                               x.TBLFIRMALAR.FIRMAADI,
                               x.MARKA,
                               x.URUNADI,
                               x.ALISFIYATI,
                               x.SATISFIYATI,
                               x.MIKTAR,
                               x.TBLURUNKATEGORI.KATEGORIADI
                           };

            dataGridView1.DataSource = urunler.OrderByDescending(x => x.URUNID).ToList();

            dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

            dataGridView1.Columns[0].Width = 75;

            dataGridView1.Columns[0].Visible = false;
            dataGridView1.Columns[1].HeaderText = "Barkod No";
            dataGridView1.Columns[2].HeaderText = "Firma Adı";
            dataGridView1.Columns[3].HeaderText = "Marka";
            dataGridView1.Columns[4].HeaderText = "Ürün Adı";
            dataGridView1.Columns[5].HeaderText = "Alış Fiyatı";
            dataGridView1.Columns[6].HeaderText = "Satış Fiyatı";
            dataGridView1.Columns[7].HeaderText = "Miktar";
            dataGridView1.Columns[8].HeaderText = "Kategori Adı";


        }

        private void yeni_stok_ekle_Click(object sender, EventArgs e)
        {

        }

        private void stokdüzenle_Click(object sender, EventArgs e)
        {

        }

        private void stoksil_Click(object sender, EventArgs e)
        {

        }

        private void STOK_Load(object sender, EventArgs e)
        {
            urungetir();
            urid.Text = dataGridView1.Rows[0].Cells[0].Value.ToString();
        }



        private void ekle_Click(object sender, EventArgs e)
        {

            URUN_EKLE panelgecis = new URUN_EKLE();
            panelgecis.Show();
            //this.Hide();
        }

        private void duzenle_Click(object sender, EventArgs e)
        {

            URUN_GUNCELLE pf = new URUN_GUNCELLE();
            pf.urungelenID = int.Parse(urid.Text);
            pf.Show();
            pf.TopMost = true;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int satirno = dataGridView1.SelectedCells[0].RowIndex;

            int urunid = int.Parse(dataGridView1.Rows[satirno].Cells[0].Value.ToString());

            var hangiurun = db.URUNLER.Find(urunid);
            urid.Text = hangiurun.URUNID.ToString();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void kaldir_Click(object sender, EventArgs e)
        {
            var silinecekkayit = db.URUNLER.Find(int.Parse(urid.Text));

            DialogResult cevap = MessageBox.Show(silinecekkayit.BARKODNO+ " " + silinecekkayit.URUNADI + "  Ürün kaydını silmek istediğinize emin misiniz?", "ÜRÜN SİL", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                db.URUNLER.Remove(silinecekkayit); // silme komutu
                db.SaveChanges();
                MessageBox.Show("Ürün Silindi");
                ((STOK)Application.OpenForms["STOK"]).urungetir();

            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            var urunler = from x in db.URUNLER
                              //where x.DURUM == true
                          select new
                          {
                              x.URUNID,
                              x.BARKODNO,
                              x.TBLFIRMALAR.FIRMAADI,
                              x.MARKA,
                              x.URUNADI,
                              x.TBLURUNKATEGORI.KATEGORIADI,
                              x.ALISFIYATI,
                              x.SATISFIYATI,
                              x.MIKTAR
                          };

            dataGridView1.DataSource = urunler.OrderBy(x => x.ALISFIYATI).ToList();

            dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

            dataGridView1.Columns[0].Width = 75;

            dataGridView1.Columns[0].HeaderText = "ID";
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            var urunler = from x in db.URUNLER
                              //where x.DURUM == true
                          select new
                          {
                              x.URUNID,
                              x.BARKODNO,
                              x.TBLFIRMALAR.FIRMAADI,
                              x.MARKA,
                              x.URUNADI,
                              x.TBLURUNKATEGORI.KATEGORIADI,
                              x.ALISFIYATI,
                              x.SATISFIYATI,
                              x.MIKTAR
                          };

            dataGridView1.DataSource = urunler.OrderByDescending(x => x.ALISFIYATI).ToList();

            dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

            dataGridView1.Columns[0].Width = 75;

            dataGridView1.Columns[0].HeaderText = "ID";
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            urungetir();
        }

        private void radioButton6_CheckedChanged(object sender, EventArgs e)
        {
            var urunler = from x in db.URUNLER
                              //where x.DURUM == true
                          select new
                          {
                              x.URUNID,
                              x.BARKODNO,
                              x.TBLFIRMALAR.FIRMAADI,
                              x.MARKA,
                              x.URUNADI,
                              x.TBLURUNKATEGORI.KATEGORIADI,
                              x.ALISFIYATI,
                              x.SATISFIYATI,
                              x.MIKTAR
                          };

            dataGridView1.DataSource = urunler.OrderBy(x => x.SATISFIYATI).ToList();

            dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

            dataGridView1.Columns[0].Width = 75;

            dataGridView1.Columns[0].HeaderText = "ID";
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            var urunler = from x in db.URUNLER
                              //where x.DURUM == true
                          select new
                          {
                              x.URUNID,
                              x.BARKODNO,
                              x.TBLFIRMALAR.FIRMAADI,
                              x.MARKA,
                              x.URUNADI,
                              x.TBLURUNKATEGORI.KATEGORIADI,
                              x.ALISFIYATI,
                              x.SATISFIYATI,
                              x.MIKTAR
                          };

            dataGridView1.DataSource = urunler.OrderByDescending(x => x.SATISFIYATI).ToList();

            dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

            dataGridView1.Columns[0].Width = 75;

            dataGridView1.Columns[0].HeaderText = "ID";
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            urungetir();
        }

        private void urunara_TextChanged(object sender, EventArgs e)
        {

            if (urunara.Text != "")
            {
                var arananlar = from x in db.URUNLER
                                where
                                x.URUNADI.ToLower().Contains(urunara.Text.ToLower())
                                select new
                                {
                                    x.URUNID,
                                    x.BARKODNO,
                                    x.TBLFIRMALAR.FIRMAADI,
                                    x.MARKA,
                                    x.URUNADI,
                                    x.TBLURUNKATEGORI.KATEGORIADI,
                                    x.ALISFIYATI,
                                    x.SATISFIYATI,
                                    x.MIKTAR
                                };

                dataGridView1.DataSource = arananlar.OrderByDescending(x => x.URUNID).ToList();

                dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

                dataGridView1.Columns[0].Width = 75;

                dataGridView1.Columns[0].HeaderText = "ID";

            }
            else
            {
                urungetir();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FIRMADAN_URUN_AL pf = new FIRMADAN_URUN_AL();
            pf.Show();
        }
    }
}
