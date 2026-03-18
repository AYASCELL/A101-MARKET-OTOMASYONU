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
    public partial class DEPARTMAN : Form
    {
        public DEPARTMAN()
        {
            InitializeComponent();
        }
        A101VTEntities db = new A101VTEntities();


        public void DepartmanGetir()
        {
            dataGridView1.DataSource = db.DeparmanGetir().ToList();
            /*
            var depler = from x in db.TBLDEPARTMAN
                         where x.DURUM == true
                         select new
                         {
                             x.DEPARTMANID,
                             x.DEPARTMANADI
                         };*/

           // dataGridView1.DataSource = depler.ToList();

            dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

            dataGridView1.ForeColor = Color.DarkGreen;
            dataGridView1.Columns[0].Visible = false;
            dataGridView1.Columns[1].HeaderText = "Departman Adı";
        }


        private void ara_MouseDown(object sender, MouseEventArgs e)
        {
            ToolTip toolTip = new ToolTip();

            // Butonun üzerine gelindiğinde gösterilecek açıklama
            toolTip.SetToolTip(ara, "ARA");
        }

        private void DEPARTMAN_Load(object sender, EventArgs e)
        {
            DepartmanGetir();
            //ilk kayıt ID sini de label3 e yaz

            int ilkID = int.Parse(dataGridView1.Rows[0].Cells[0].Value.ToString());

            label3.Text = ilkID.ToString();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }



        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {/*
            var depadi = textBox1.Text;
            try
            {
                dataGridView1.DataSource = db.DepartmanAra(int.Parse(depadi)).ToList();
                if (dataGridView1.RowCount == 0)
                {
                    MessageBox.Show("Kayıtlı Departman bulunamadı");
                    textBox1.Clear();
                    textBox1.Focus();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Kayıtlı Departman bulunamadı");
                textBox1.Clear();
                textBox1.Focus();
            }*/
            if (textBox1.Text != "")
            {

                var depler = from x in db.TBLDEPARTMAN
                             where x.DURUM == true & x.DEPARTMANADI.ToLower().Contains(textBox1.Text.ToLower())
                             select new
                             {
                                 x.DEPARTMANID,
                                 x.DEPARTMANADI
                             };

                dataGridView1.DataSource = depler.ToList();

                dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

                dataGridView1.ForeColor = Color.DarkGreen;
            }
            else
            {
                DepartmanGetir();
            }
        }

        private void adi_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void ara_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
            {

                var depler = from x in db.TBLDEPARTMAN
                             where x.DURUM == true & x.DEPARTMANADI.ToLower().Contains(textBox1.Text.ToLower())
                             select new
                             {
                                 x.DEPARTMANID,
                                 x.DEPARTMANADI
                             };

                dataGridView1.DataSource = depler.ToList();

                dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

                dataGridView1.ForeColor = Color.DarkGreen;
            }
            else
            {
                DepartmanGetir();
            }
        }

        private void tableLayoutPanel9_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox2_TextChanged_2(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {


            int satirnoo = dataGridView1.SelectedCells[0].RowIndex;

            int DepIDD = int.Parse(dataGridView1.Rows[satirnoo].Cells[0].Value.ToString());


            if (textBox1.Text != "")
            {

                var depler = from x in db.TBLPERSONEL
                             where x.DURUM == true & x.DEPARTMAN == DepIDD & (x.ADI.ToLower().Contains(textBox2.Text.ToLower())
                             || x.ADI.ToLower().Contains(textBox2.Text.ToLower()))
                             select new
                             {
                                 x.PERSONELID,
                                 x.ADI,
                                 x.SOYADI
                             };

                dataGridView2.DataSource = depler.ToList();

                dataGridView2.Font = new Font("verdana", 12, FontStyle.Bold);

                dataGridView2.ForeColor = Color.DarkGreen;
                dataGridView2.Columns[0].Visible = false;
                dataGridView2.Columns[1].HeaderText = "Adı";
                dataGridView2.Columns[2].HeaderText = "Soyadı"; 
            }
            else
            {
                var personeller = from x in db.TBLPERSONEL
                                  where x.DURUM == true & x.DEPARTMAN == DepIDD
                                  select new
                                  {
                                      x.PERSONELID,
                                      x.ADI,
                                      x.SOYADI
                                  };

                dataGridView2.DataSource = personeller.OrderByDescending(x => x.PERSONELID).ToList();

                //dataGridView2.Font = new Font("verdana", 12, FontStyle.Bold);
                dataGridView2.Font = new Font("verdana", 12, FontStyle.Bold);

                dataGridView2.ForeColor = Color.DarkGreen;

                dataGridView2.Columns[0].Width = 75;

                dataGridView2.Columns[0].Visible = false;
                dataGridView2.Columns[1].HeaderText = "Adı";
                dataGridView2.Columns[2].HeaderText = "Soyadı";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {


            int satirnoo = dataGridView1.SelectedCells[0].RowIndex;

            int DepIDD = int.Parse(dataGridView1.Rows[satirnoo].Cells[0].Value.ToString());


            if (textBox1.Text != "")
            {

                var depler = from x in db.TBLPERSONEL
                             where x.DURUM == true & x.DEPARTMAN == DepIDD & (x.ADI.ToLower().Contains(textBox2.Text.ToLower())
                             || x.ADI.ToLower().Contains(textBox2.Text.ToLower()))
                             select new
                             {
                                 x.PERSONELID,
                                 x.ADI,
                                 x.SOYADI
                             };

                dataGridView2.DataSource = depler.ToList();

                dataGridView2.Font = new Font("verdana", 12, FontStyle.Bold);

                dataGridView2.ForeColor = Color.DarkGreen;
                dataGridView2.Columns[0].Visible = false;
                dataGridView2.Columns[1].HeaderText = "Adı";
                dataGridView2.Columns[2].HeaderText = "Soyadı";
            }
            else
            {
                var personeller = from x in db.TBLPERSONEL
                                  where x.DURUM == true & x.DEPARTMAN == DepIDD
                                  select new
                                  {
                                      x.PERSONELID,
                                      x.ADI,
                                      x.SOYADI
                                  };

                dataGridView2.DataSource = personeller.OrderByDescending(x => x.PERSONELID).ToList();

                //dataGridView2.Font = new Font("verdana", 12, FontStyle.Bold);
                dataGridView2.Font = new Font("verdana", 12, FontStyle.Bold);

                dataGridView2.ForeColor = Color.DarkGreen;

                dataGridView2.Columns[0].Width = 75;

                dataGridView2.Columns[0].Visible = false;
                dataGridView2.Columns[1].HeaderText = "Adı";
                dataGridView2.Columns[2].HeaderText = "Soyadı";
            }
        }
        /////////////////////////////////////////////

        private void departman_ekle_Click(object sender, EventArgs e)
        {
            DEPARTMAN_EKLE panelgecis = new DEPARTMAN_EKLE();
            panelgecis.Show();
            //this.Hide();
        }

        private void departman_sil_Click(object sender, EventArgs e)
        {
            var silinecekkayit = db.TBLDEPARTMAN.Find(int.Parse(label3.Text));

            DialogResult cevap = MessageBox.Show(silinecekkayit.DEPARTMANADI + " departmanını silmek istediğinize emin misiniz?", "DEPARTMAN SİL", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                db.DepartmanSil(Convert.ToInt32(silinecekkayit));/*
                silinecekkayit.DURUM = false;*/
                db.SaveChanges();
                MessageBox.Show("Departman Silindi");

            }

        }

        private void departman_düzenle_Click(object sender, EventArgs e)
        {
            DEPARTMAN_GUNCELLE dg = new DEPARTMAN_GUNCELLE();
            dg.gelenID = int.Parse(label3.Text);
            dg.ShowDialog();
        }

        private void departman_ekle_MouseEnter(object sender, EventArgs e)
        {

            ToolTip toolTip = new ToolTip();

            // Butonun üzerine gelindiğinde gösterilecek açıklama
            toolTip.SetToolTip(departman_ekle, "Ekle");
        }

        private void departman_sil_MouseEnter(object sender, EventArgs e)
        {
            ToolTip toolTip = new ToolTip();

            // Butonun üzerine gelindiğinde gösterilecek açıklama
            toolTip.SetToolTip(departman_sil, "Sil");
        }

        private void departman_düzenle_MouseEnter(object sender, EventArgs e)
        {
            ToolTip toolTip = new ToolTip();

            // Butonun üzerine gelindiğinde gösterilecek açıklama
            toolTip.SetToolTip(departman_düzenle, "Düzenle");
        }

        private void dataGridView2_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void tableLayoutPanel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void lblmaas_Click(object sender, EventArgs e)
        {

        }

        private void lblmedeni_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void perid_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel8_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblcinsiyet_Click(object sender, EventArgs e)
        {

        }

        private void lbltckn_Click(object sender, EventArgs e)
        {

        }

        private void lbladi_Click(object sender, EventArgs e)
        {

        }

        private void lblsoyadi_Click(object sender, EventArgs e)
        {

        }

        private void lbldepartman_Click(object sender, EventArgs e)
        {

        }

        private void lbldogumyeri_Click(object sender, EventArgs e)
        {

        }

        private void lbldoğumtarihi_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel11_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblresimadi_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel10_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel7_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void toolTip1_Popup(object sender, PopupEventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int satirno = dataGridView1.SelectedCells[0].RowIndex;

            int DepID = int.Parse(dataGridView1.Rows[satirno].Cells[0].Value.ToString());

            //  dataGridView2.DataSource = db.DepartmanPersonelGetir(DepID).ToList();

            var personeller = from x in db.TBLPERSONEL
                              where x.DURUM == true & x.DEPARTMAN == DepID
                              select new
                              {
                                  x.PERSONELID,
                                  x.ADI,
                                  x.SOYADI
                              };

            dataGridView2.DataSource = personeller.OrderByDescending(x => x.PERSONELID).ToList();

            //dataGridView2.Font = new Font("verdana", 12, FontStyle.Bold);
            dataGridView2.Font = new Font("verdana", 12, FontStyle.Bold);

            dataGridView2.ForeColor = Color.DarkGreen;

            dataGridView2.Columns[0].Width = 75;

            dataGridView2.Columns[0].Visible = false;
            dataGridView2.Columns[1].HeaderText = "Adı";
            dataGridView2.Columns[2].HeaderText = "Soyadı";
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            //seçilen satır nosunu alalım
            int ssatirno = dataGridView2.SelectedCells[0].RowIndex;

            //buradaki personelin PERSONELID değerini alalım
            int pperID = int.Parse(dataGridView2.Rows[ssatirno].Cells[0].Value.ToString());

            //bu PERSONELID'sine ait personeli BULalım
            var hangipersonel = db.TBLPERSONEL.Find(pperID);

            lbltckn.Text = hangipersonel.TC;
            lbladi.Text = hangipersonel.ADI;
            lblsoyadi.Text = hangipersonel.SOYADI;
            lbldogumyeri.Text = hangipersonel.DOGUMYERI;
            lbldoğumtarihi.Text = hangipersonel.DOGUMTARIHI.ToString();
            lblmaas.Text = hangipersonel.MAAS.ToString();
            lblmedeni.Text = hangipersonel.MEDENI.ToString();
            lblmaas.Text = hangipersonel.MAAS.ToString();
            // lblmaas.Text = string.Format("{0:N0}", Convert.ToDouble(lblmaas.Text));
            lbldepartman.Text = hangipersonel.TBLDEPARTMAN.DEPARTMANADI.ToString();
            lblresimadi.Text = hangipersonel.RESIM;
            perid.Text = hangipersonel.PERSONELID.ToString();
            if (hangipersonel.CINSIYET == true)
            {
                lblcinsiyet.Text = "ERKEK";
                //  rbevli.Checked = true;
            }
            else
            {
                lblcinsiyet.Text = "KADIN";
                // rbbekar.Checked = true;
            }

            if (hangipersonel.MEDENI == true)
            {
                lblmedeni.Text = "EVLİ";
                //  rbevli.Checked = true;
            }
            if (hangipersonel.MEDENI == false)
            {
                lblmedeni.Text = "BEKAR";
                // rbbekar.Checked = true;
            }
            pictureBox1.ImageLocation = Application.StartupPath + "\\Resimler\\" + hangipersonel.RESIM;
        }
    }
}
