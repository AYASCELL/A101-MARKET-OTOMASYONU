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
    public partial class MUSTERI : Form
    {
        public MUSTERI()
        {
            InitializeComponent();
        }
        A101VTEntities db = new A101VTEntities();
        int AktifID = 0;
        private void MUSTERI_Load(object sender, EventArgs e)
        {
            musterigetir();
            
            if (db.TBLMUSTERI.Count() > 0)
            {
                int ilkkayitID = int.Parse(dataGridView1.Rows[0].Cells[0].Value.ToString());

                var ilkkayit = db.TBLMUSTERI.Find(ilkkayitID);

                AktifID = ilkkayitID;
                borcodemegetir(AktifID);
            }
        }

        public void musterigetir()
        {
            var ceksenet = from x in db.TBLMUSTERI
                               //where x.DURUM == true
                           select new
                           {
                               x.MUSTERIID,
                               x.MUSTERIADI,
                               x.MUSTERISOYADI,
                               x.TELEFON,
                               x.ADRES,
                               DURUM = x.DURUM == false ? "Ödenmedi" : "Ödendi"
                           };

            dataGridView1.DataSource = ceksenet.OrderByDescending(x => x.MUSTERIID).ToList();

            dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

            dataGridView1.Columns[0].Width = 75;

            dataGridView1.Columns[0].Visible = false;
            dataGridView1.Columns[1].HeaderText = "Adı";
            dataGridView1.Columns[2].HeaderText = "Soyadı";
            dataGridView1.Columns[3].HeaderText = "Telefon";
            dataGridView1.Columns[4].HeaderText = "Adres";
            dataGridView1.Columns[5].HeaderText = "Borç";


        }

        public void borcodemegetir(int id)
        {
            //1-Bu müşterinin ödeme kayıtlarını getir

            var odemeler = from x in db.TBLMUSTERIODEME
                           where x.MUSTERI == id
                           select new
                           {
                               x.ODEMEID,
                               x.TBLMUSTERI.MUSTERIADI,
                               x.TBLMUSTERI.MUSTERISOYADI,
                               x.TARIH,
                               x.ACIKLAMA,
                               x.TUTAR
                           };
            dataGridView2.DataSource = odemeler.OrderByDescending(x => x.TARIH).ToList();
            dataGridView2.Columns[0].Visible = false;
            dataGridView2.Columns[1].HeaderText = "Adı";
            dataGridView2.Columns[2].HeaderText = "Soyadı";
            dataGridView2.Columns[3].HeaderText = "Tarih";
            dataGridView2.Columns[4].HeaderText = "Açıklama";
            dataGridView2.Columns[5].HeaderText = "Tutar";

            //2-Bu müşterinin borç kayıtlarını getir

            var borclar = from x in db.TBLMUSTERIBORC
                          where x.MUSTERI == id
                          select new
                          {
                              x.BORCID,
                              x.TBLMUSTERI.MUSTERIADI, 
                              x.TBLMUSTERI.MUSTERISOYADI,
                              x.TARIH,
                              x.ACIKLAMA,
                              x.TUTAR
                          };
            dataGridView3.DataSource = borclar.OrderByDescending(x => x.TARIH).ToList();
            dataGridView3.Columns[0].Visible = false;
            dataGridView3.Columns[1].HeaderText = "Adı";
            dataGridView3.Columns[2].HeaderText = "Soyadı";
            dataGridView3.Columns[3].HeaderText = "Tarih";
            dataGridView3.Columns[4].HeaderText = "Açıklama";
            dataGridView3.Columns[5].HeaderText = "Tutar";

            //3- Bu müşterinin toplam borcunu yazdıralım

            decimal toplamborc = Convert.ToDecimal(borclar.Sum(x => x.TUTAR));
            textBox3.Text = toplamborc.ToString() + "  ₺";

            //4- Bu müşterinin toplam ödemesini yazdıralım

            decimal toplamodeme = Convert.ToDecimal(odemeler.Sum(x => x.TUTAR));
            textBox2.Text = toplamodeme.ToString() + "  ₺";

            //5- Kalan borcunu yazdıralım

            textBox4.Text = (toplamborc - toplamodeme).ToString() + "  ₺";
        }



        private void ekle_Click(object sender, EventArgs e)
        {
            MUSTERI_EKLE panelgecis = new MUSTERI_EKLE();
            panelgecis.Show();
            //this.Hide();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void urunara_TextChanged(object sender, EventArgs e)
        {

            if (urunara.Text != "")
            {
                var depler = from x in db.TBLMUSTERI
                             where (x.MUSTERIADI.ToLower().Contains(urunara.Text.ToLower())
                             || x.MUSTERISOYADI.ToLower().Contains(urunara.Text.ToLower()))
                             select new
                             {
                                 x.MUSTERIID,
                                 x.MUSTERIADI,
                                 x.MUSTERISOYADI,
                                 x.TELEFON,
                                 x.ADRES,
                                 DURUM = x.DURUM == false ? "Ödenmedi" : "Ödendi"
                             };

                dataGridView1.DataSource = depler.ToList();

                dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

                dataGridView1.ForeColor = Color.DarkGreen;
            }
            else
            {
                musterigetir();
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            var ceksenet = from x in db.TBLMUSTERI
                           where x.DURUM == false
                           select new
                           {
                               x.MUSTERIID,
                               x.MUSTERIADI,
                               x.MUSTERISOYADI,
                               x.TELEFON,
                               x.ADRES,
                               DURUM = x.DURUM == false ? "Ödenmedi" : "Ödendi"
                           };

            dataGridView1.DataSource = ceksenet.OrderByDescending(x => x.MUSTERIID).ToList();

            dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

            dataGridView1.Columns[0].Width = 75;

            dataGridView1.Columns[0].HeaderText = "ID";
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            var ceksenet = from x in db.TBLMUSTERI
                           where x.DURUM == true
                           select new
                           {
                               x.MUSTERIID,
                               x.MUSTERIADI,
                               x.MUSTERISOYADI,
                               x.TELEFON,
                               x.ADRES,
                               DURUM = x.DURUM == false ? "Ödenmedi" : "Ödendi"
                           };

            dataGridView1.DataSource = ceksenet.OrderByDescending(x => x.MUSTERIID).ToList();

            dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

            dataGridView1.Columns[0].Width = 75;

            dataGridView1.Columns[0].HeaderText = "ID";
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            musterigetir();
        }

        int odemearaID;
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            int satirno = dataGridView1.SelectedCells[0].RowIndex;

            int DepID = int.Parse(dataGridView1.Rows[satirno].Cells[0].Value.ToString());

            musterid.Text = DepID.ToString();


            var hangimusteri = db.TBLMUSTERI.Find(DepID);
            AktifID = DepID;
            odemearaID = DepID;
            borcodemegetir(AktifID);
        }

        private void duzenle_Click(object sender, EventArgs e)
        {
            MUSTERI_GUNCELLE dg = new MUSTERI_GUNCELLE();
            dg.musgelenID = int.Parse(musterid.Text);
            dg.ShowDialog();
        }

        private void kaldir_Click(object sender, EventArgs e)
        {
            var silinecekkayit = db.TBLMUSTERI.Find(int.Parse(musterid.Text));

            DialogResult cevap = MessageBox.Show(silinecekkayit.MUSTERIADI +" " +silinecekkayit.MUSTERISOYADI + "  Müşteri kaydını silmek istediğinize emin misiniz?", "Müşteri Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                db.TBLMUSTERI.Remove(silinecekkayit); // silme komutu
                db.SaveChanges();
                MessageBox.Show("Müşteri Silindi");
                ((MUSTERI)Application.OpenForms["MUSTERI"]).musterigetir();

            }
        }

        private void groupBox6_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            HESABA_YAZ f = new HESABA_YAZ();

            f.gelenid = AktifID;

            f.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var silinecekkayit = db.TBLMUSTERIBORC.Find(int.Parse(label7.Text));

            DialogResult cevap = MessageBox.Show(label7.Text + " No lu borç kaydını silmek istediğinize emin misiniz?", "BORÇ SİL", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                db.TBLMUSTERIBORC.Remove(silinecekkayit);
                db.SaveChanges();
                MessageBox.Show("Kayıt Silindi");
                borcodemegetir(AktifID);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            BORC_ODE f = new BORC_ODE();
            f.musgelenID = int.Parse(musterid.Text);
            f.gelenid = AktifID;

            f.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            var silinecekkayittt = db.TBLMUSTERIODEME.Find(int.Parse(label8.Text));

            DialogResult cevap = MessageBox.Show(label8.Text + " No lu ödeme kaydını silmek istediğinize emin misiniz?", "ÖDEME SİL", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                db.TBLMUSTERIODEME.Remove(silinecekkayittt);
                db.SaveChanges();
                MessageBox.Show("Kayıt Silindi");
                borcodemegetir(AktifID);
            }
        }

        private void dataGridView3_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int satirno = dataGridView3.SelectedCells[0].RowIndex;

            int BORCID = int.Parse(dataGridView3.Rows[satirno].Cells[0].Value.ToString());

            label7.Text = BORCID.ToString();
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int satirnooo = dataGridView2.SelectedCells[0].RowIndex;

            int ODEMEID = int.Parse(dataGridView2.Rows[satirnooo].Cells[0].Value.ToString());

            label8.Text = ODEMEID.ToString();
        }

        private void ara_Click(object sender, EventArgs e)
        {
            var odemeler = from x in db.TBLMUSTERIODEME
                           where x.MUSTERI == odemearaID && x.TARIH >= dateTimePicker1.Value &&
                           x.TARIH <= dateTimePicker2.Value
                           select new
                           {
                               x.ODEMEID,
                               x.TBLMUSTERI.MUSTERIADI,
                               x.TBLMUSTERI.MUSTERISOYADI,
                               x.TARIH,
                               x.ACIKLAMA,
                               x.TUTAR
                           };
            dataGridView2.DataSource = odemeler.OrderByDescending(x => x.TARIH).ToList();

            //4- Bu müşterinin toplam ödemesini yazdıralım

            decimal toplamodeme = Convert.ToDecimal(odemeler.Sum(x => x.TUTAR));
            textBox2.Text = toplamodeme.ToString() + "  ₺";

        }

        private void button6_Click(object sender, EventArgs e)
        {
            var borclar = from x in db.TBLMUSTERIBORC
                          where x.MUSTERI == odemearaID && x.TARIH >= dateTimePicker8.Value &&
                           x.TARIH <= dateTimePicker7.Value
                          select new
                          {
                              x.BORCID,
                              x.TBLMUSTERI.MUSTERIADI,
                              x.TBLMUSTERI.MUSTERISOYADI,
                              x.TARIH,
                              x.ACIKLAMA,
                              x.TUTAR
                          };
            dataGridView3.DataSource = borclar.OrderByDescending(x => x.TARIH).ToList();

            decimal toplamborc = Convert.ToDecimal(borclar.Sum(x => x.TUTAR));
            textBox3.Text = toplamborc.ToString() + "  ₺";

        }

        private void button5_Click(object sender, EventArgs e)
        {
            musterigetir();

            if (db.TBLMUSTERI.Count() > 0)
            {
                int ilkkayitID = int.Parse(dataGridView1.Rows[0].Cells[0].Value.ToString());

                var ilkkayit = db.TBLMUSTERI.Find(ilkkayitID);

                AktifID = ilkkayitID;
                borcodemegetir(AktifID);
            }
        }
    }
}
