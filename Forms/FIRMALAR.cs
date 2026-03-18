using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace A101.Forms
{
    public partial class FIRMALAR : Form
    {
        public FIRMALAR()
        {
            InitializeComponent();
        }
        A101VTEntities db = new A101VTEntities();
        public void firmagetir()
        {/*
            var firma = from x in db.TBLFIRMALAR
                              //where x.DURUM == true
                          select new
                          {
                              x.FIRMAID,
                              x.FIRMAADI,
                              x.YETKILI,
                              x.UNVAN,
                              x.TELEFON,
                              x.ADRES,
                             // x.FIRMALOGO,
                              x.DURUM,
                              x.BORC

                          };
            */
            /*   dgvAbone.DataSource = ste.AboneListe().ToList();
               dgvAbone.Columns[0].Visible = false;
               AboneNo = Convert.ToInt32(dgvAbone.Rows[0].Cells[0].Value.ToString());*/

            dataGridView1.DataSource = db.FirmaGetir().ToList(); //OrderByDescending(x => x.FIRMAID).ToList();

            dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

            dataGridView1.Columns[0].Width = 75;

            dataGridView1.Columns[0].Visible = false;
            dataGridView1.Columns[1].HeaderText = "Firma";
            dataGridView1.Columns[2].HeaderText = "Yetkili";
            dataGridView1.Columns[3].HeaderText = "Ünvan";
            dataGridView1.Columns[4].HeaderText = "Telefon";
            dataGridView1.Columns[5].HeaderText = "Adres";
            dataGridView1.Columns[6].Visible = false;
            dataGridView1.Columns[7].HeaderText = "E-Posta";
        }
        private void FIRMALAR_Load(object sender, EventArgs e)
        {

            firmagetir();
        }

        private void Firmaara_TextChanged(object sender, EventArgs e)
        {
            var firmaadi = Firmaara.Text;
            try
            {
                dataGridView1.DataSource = db.FirmaAra(firmaadi).ToList();
                if (dataGridView1.RowCount == 0)
                {
                    MessageBox.Show("Kayıtlı firma bulunamadı");
                    Firmaara.Clear();
                    Firmaara.Focus();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Kayıtlı firma bulunamadı");
                Firmaara.Clear();
                Firmaara.Focus();
            }
            /*
            if (Firmaara.Text != "")
            {
                
                var arananlar = from x in db.TBLFIRMALAR
                                where
                                x.FIRMAADI.ToLower().Contains(Firmaara.Text.ToLower())
                                select new
                                {
                                    x.FIRMAID,
                                    x.FIRMAADI,
                                    x.YETKILI,
                                    x.UNVAN,
                                    x.TELEFON,
                                    x.ADRES,
                                    // x.FIRMALOGO,
                                    x.DURUM,
                                    x.BORC
                                };

                dataGridView1.DataSource = arananlar.OrderByDescending(x => x.FIRMAID).ToList();

                dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

                dataGridView1.Columns[0].Width = 75;

                dataGridView1.Columns[0].HeaderText = "ID";

            }
            else
            {
                firmagetir();
            }*/
        }

        private void ekle_Click(object sender, EventArgs e)
        {
            FIRMA_EKLE panelgecis = new FIRMA_EKLE();
            panelgecis.Show();
            //this.Hide();
        }

        private void duzenle_Click(object sender, EventArgs e)
        {
            FIRMA_GUNCELLE pf = new FIRMA_GUNCELLE();
            pf.firmagelenID = int.Parse(firmaid.Text);
            pf.Show();
            pf.TopMost = true;
            //pf.BringToFront();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //seçilen satır nosunu alalım
            int satirno = dataGridView1.SelectedCells[0].RowIndex;

            //buradaki personelin PERSONELID değerini alalım
            int firmaidd = int.Parse(dataGridView1.Rows[satirno].Cells[0].Value.ToString());
            //bu PERSONELID'sine ait personeli BULalım
            var hangiurun = db.TBLFIRMALAR.Find(firmaidd);
            firmaid.Text = hangiurun.FIRMAID.ToString();

        }

        private void kaldir_Click(object sender, EventArgs e)
        {
            var silinecekkayit = db.URUNLER.Find(int.Parse(firmaid.Text));

            DialogResult cevap = MessageBox.Show(silinecekkayit.URUNADI + "  Firma kaydını silmek istediğinize emin misiniz?", "FİRMA SİL", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                db.URUNLER.Remove(silinecekkayit); // silme komutu
                db.SaveChanges();
                MessageBox.Show("Firma Silindi");
                ((FIRMALAR)Application.OpenForms["FIRMALAR"]).firmagetir();

            }
        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel7_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void firmaid_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ara_Click(object sender, EventArgs e)
        {

        }
    }
    
}
