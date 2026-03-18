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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace A101.Forms
{
    public partial class CEKSENET : Form
    {A101VTEntities db = new A101VTEntities();
        public CEKSENET()
        {
            InitializeComponent();

        }
        public class ComboBoxItem
        {
            //public string Text { get; set; }
            //public int Value { get; set; }
        }


        /*   var ceksenet = from x in db.CEKSENET
                              //where x.DURUM == true
                          select new
                          {
                              x.CEKSENETID,
                              TUR = x.TUR ? "Ödendi" : "Ödenmedi", // x.TUR değerine göre metin belirleme
                              x.YAZMATARIHI,
                              x.ODEMETARIHI,
                              x.FIRMA,
                              x.TUTAR,
                              x.ACIKLAMA
                          };

           dataGridView1.DataSource = ceksenet.OrderByDescending(x => x.CEKSENETID).ToList();

           dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

           dataGridView1.Columns[0].Width = 75;

   dataGridView1.Columns[0].HeaderText = "ID";
   dataGridView1.Columns[1].HeaderText = "Durum"; // Durum sütunu için başlık ekleyin*/
        public void ceksenetgetir()
        {
            var ceksenet = from x in db.TBLCEKSENET
                              //where x.DURUM == true
                              select new
                              {
                                  x.CEKSENETID,
                                  TUR = x.TUR == false ? "ÇEK" : "SENET",
                                  x.YAZMATARIHI,
                                  x.ODEMETARIHI,
                                  x.TBLFIRMALAR.FIRMAADI,
                                  x.TUTAR,
                                  x.ACIKLAMA,
                                  DURUM = x.DURUM == false ? "Ödenmedi" : "Ödendi"
                              };
            
            if (ceksenet.Count() > 0)
            {
                textBox2.Text = ceksenet.Sum(x => x.TUTAR).ToString();
                textBox2.Text = string.Format("{0:N0}", Convert.ToDouble(textBox2.Text)) + "  ₺";
            }
            else
            {
                textBox2.Text = "";
            }

            dataGridView1.DataSource = ceksenet.OrderByDescending(x => x.CEKSENETID).ToList();

            dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

            dataGridView1.Columns[0].Width = 75;

            dataGridView1.Columns[0].Visible = false;
            dataGridView1.Columns[1].HeaderText = "Tür";
            dataGridView1.Columns[2].HeaderText = "Yazma Tarihi";
            dataGridView1.Columns[3].HeaderText = "Ödeme Tarihi";
            dataGridView1.Columns[4].HeaderText = "Firma";
            dataGridView1.Columns[5].HeaderText = "Tutar";
            dataGridView1.Columns[6].HeaderText = "Açıklama";
            dataGridView1.Columns[7].HeaderText = "Durum";

        }

        private void CEKSENET_Load(object sender, EventArgs e)
        {

           //comboBox1.Items.Add(new ComboBoxItem { Text = "ÇEK", Value = 1 });
           //comboBox1.Items.Add(new ComboBoxItem { Text = "SENET", Value = 2 });
            //comboBox1.Items.Add(new ComboBoxItem { Text = "TÜMÜ", Value = 3 });
            ceksenetgetir();
        }

        private void ode_Click(object sender, EventArgs e)
        {
            var odenecekkayit = db.TBLCEKSENET.Find(int.Parse(label1.Text));

            odenecekkayit.DURUM = true;

            db.SaveChanges();

            MessageBox.Show("Çek / Senet Kaydınız Tekrar Ödenmedi Olarak Güncellendi");

            ceksenetgetir();
        }

        private void firmaara_TextChanged(object sender, EventArgs e)
        {

            if (firmaara.Text != "")
            {
                var arananlar = from x in db.TBLCEKSENET
                                where
                                x.TBLFIRMALAR.FIRMAADI.ToLower().Contains(firmaara.Text.ToLower())
                                select new
                                {
                                    x.CEKSENETID,
                                    TUR = x.TUR == false ? "ÇEK" : "SENET",
                                    x.YAZMATARIHI,
                                    x.ODEMETARIHI,
                                    x.TBLFIRMALAR.FIRMAADI,
                                    x.TUTAR,
                                    x.ACIKLAMA,
                                    DURUM = x.DURUM == false ? "Ödenmedi" : "Ödendi"
                                };

                if (arananlar.Count() > 0)
                {
                    textBox2.Text = arananlar.Sum(x => x.TUTAR).ToString();
                    textBox2.Text = string.Format("{0:N0}", Convert.ToDouble(textBox2.Text)) + "  ₺";
                }
                else
                {
                    textBox2.Text = "";
                }

                dataGridView1.DataSource = arananlar.OrderByDescending(x => x.CEKSENETID).ToList();

                dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

                dataGridView1.Columns[0].Width = 75;

                dataGridView1.Columns[0].HeaderText = "ID";
              
            }
            else
            {
                ceksenetgetir();
            }
        }

        private void comboBox1_SelectionChangeCommitted(object sender, EventArgs e)
        {/*
            if (comboBox1.SelectedValue==ValueTuple=!)
            {

            }

                int arananDepID=int.Parse(comboBox1.SelectedValue.ToString());

            var arananlar = from x in db.TBLPERSONEL
                            where x.DURUM == true &
                            x.DEPARTMAN==arananDepID
                            select new
                            {
                                x.PERSONELID,
                                x.ADI,
                                x.SOYADI
                            };

            dataGridView1.DataSource = arananlar.OrderByDescending(x => x.PERSONELID).ToList();*/
        }

        private void ara_Click(object sender, EventArgs e)
        {
            var degerler = from x in db.TBLCEKSENET
                           where x.ODEMETARIHI >= dateTimePicker1.Value &&
                           x.ODEMETARIHI <= dateTimePicker2.Value
                           select new
                           {
                               x.CEKSENETID,
                               TUR = x.TUR == false ? "SENET":"ÇEK",
                               x.YAZMATARIHI,
                               x.ODEMETARIHI,
                               x.TBLFIRMALAR.FIRMAADI,
                               x.TUTAR,
                               x.ACIKLAMA,
                               DURUM = x.DURUM == false ? "Ödenmedi" : "Ödendi"
                           };

            if (degerler.Count() > 0)
            {
                textBox2.Text = degerler.Sum(x => x.TUTAR).ToString();
                textBox2.Text = string.Format("{0:N0}", Convert.ToDouble(textBox2.Text)) + "  ₺";
            }
            else
            {
                textBox2.Text = "";
            }
            dataGridView1.DataSource = degerler.OrderByDescending(x => x.CEKSENETID).ToList();
           
            dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

            dataGridView1.Columns[0].Width = 75;

            dataGridView1.Columns[0].HeaderText = "ID";

            //  textBox2.Text = degerler.Sum(x => x.TUTAR).ToString() + " TL ";
            //  textBox2.Text = string.Format("{0:N0}", Convert.ToDouble(textBox2.Text));
        }

        private void ceksenetyaz_Click(object sender, EventArgs e)
        {
            CEK_SENET_YAZ panelgecis = new CEK_SENET_YAZ();
            panelgecis.Show();
            //this.Hide();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            var ceksenet = from x in db.TBLCEKSENET
                               where x.TUR == true
                           select new
                           {
                               x.CEKSENETID,
                               TUR = x.TUR == false ? "SENET" : "ÇEK",
                               x.YAZMATARIHI,
                               x.ODEMETARIHI,
                               x.TBLFIRMALAR.FIRMAADI,
                               x.TUTAR,
                               x.ACIKLAMA,
                               DURUM = x.DURUM == false ? "Ödenmedi" : "Ödendi"
                           };

            if (ceksenet.Count() > 0)
            {
                textBox2.Text = ceksenet.Sum(x => x.TUTAR).ToString();
                textBox2.Text = string.Format("{0:N0}", Convert.ToDouble(textBox2.Text)) + "  ₺";
            }
            else
            {
                textBox2.Text = "";
            }

            dataGridView1.DataSource = ceksenet.OrderByDescending(x => x.CEKSENETID).ToList();

            dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

            dataGridView1.Columns[0].Width = 75;

            dataGridView1.Columns[0].HeaderText = "ID";
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            var ceksenet = from x in db.TBLCEKSENET
                           where x.TUR == false
                           select new
                           {
                               x.CEKSENETID,
                               TUR = x.TUR == false ? "SENET" : "ÇEK",
                               x.YAZMATARIHI,
                               x.ODEMETARIHI,
                               x.TBLFIRMALAR.FIRMAADI,
                               x.TUTAR,
                               x.ACIKLAMA,
                               DURUM = x.DURUM == false ? "Ödenmedi" : "Ödendi"
                           };

            if (ceksenet.Count() > 0)
            {
                textBox2.Text = ceksenet.Sum(x => x.TUTAR).ToString();
                textBox2.Text = string.Format("{0:N0}", Convert.ToDouble(textBox2.Text)) + "  ₺";
            }
            else
            {
                textBox2.Text = "";
            }

            dataGridView1.DataSource = ceksenet.OrderByDescending(x => x.CEKSENETID).ToList();

            dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

            dataGridView1.Columns[0].Width = 75;

            dataGridView1.Columns[0].HeaderText = "ID";
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            ceksenetgetir();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel9_Paint(object sender, PaintEventArgs e)
        {

        }

        private void radioButton6_CheckedChanged(object sender, EventArgs e)
        {
            var ceksenet = from x in db.TBLCEKSENET
                           where x.DURUM == false
                           select new
                           {
                               x.CEKSENETID,
                               TUR = x.TUR == false ? "SENET" : "ÇEK",
                               x.YAZMATARIHI,
                               x.ODEMETARIHI,
                               x.TBLFIRMALAR.FIRMAADI,
                               x.TUTAR,
                               x.ACIKLAMA,
                               DURUM = x.DURUM == false ? "Ödenmedi" : "Ödendi"
                           };

            dataGridView1.DataSource = ceksenet.OrderByDescending(x => x.CEKSENETID).ToList();

            dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

            dataGridView1.Columns[0].Width = 75;

            dataGridView1.Columns[0].HeaderText = "ID";
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            var ceksenet = from x in db.TBLCEKSENET
                           where x.DURUM == true
                           select new
                           {
                               x.CEKSENETID,
                               TUR = x.TUR == false ? "SENET" : "ÇEK",
                               x.YAZMATARIHI,
                               x.ODEMETARIHI,
                               x.TBLFIRMALAR.FIRMAADI,
                               x.TUTAR,
                               x.ACIKLAMA,
                               DURUM = x.DURUM == false ? "Ödenmedi" : "Ödendi"
                           };

            dataGridView1.DataSource = ceksenet.OrderByDescending(x => x.CEKSENETID).ToList();

            dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

            dataGridView1.Columns[0].Width = 75;

            dataGridView1.Columns[0].HeaderText = "ID";
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            ceksenetgetir();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void radioButton7_CheckedChanged(object sender, EventArgs e)
        {
            ceksenetgetir();
        }

        private void kaldir_Click(object sender, EventArgs e)
        {

            var silinecekkayit = db.TBLCEKSENET.Find(int.Parse(label1.Text));

            DialogResult cevap = MessageBox.Show(silinecekkayit.TBLFIRMALAR.FIRMAADI + " 'na ait " + silinecekkayit.TUR + " kaydını silmek istediğinize emin misiniz?", "ÇEK / SENET SİL", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                db.TBLCEKSENET.Remove(silinecekkayit);
                db.SaveChanges();
                MessageBox.Show("Kayıt Silindi");
                ceksenetgetir();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int satirno = dataGridView1.SelectedCells[0].RowIndex;

            int KayitID = int.Parse(dataGridView1.Rows[satirno].Cells[0].Value.ToString());
            label1.Text = KayitID.ToString();
        }

        private void btnodenmedi_Click(object sender, EventArgs e)
        {
            var odenecekkayit = db.TBLCEKSENET.Find(int.Parse(label1.Text));

            odenecekkayit.DURUM = false;

            db.SaveChanges();

            MessageBox.Show("Çek / Senet Kaydınız Tekrar Ödenmedi Olarak Güncellendi");

            ceksenetgetir();
        }

        private void radioButton3_CheckedChanged_1(object sender, EventArgs e)
        {
            var ceksenet = from x in db.TBLCEKSENET
                           where x.DURUM == true
                           select new
                           {
                               x.CEKSENETID,
                               TUR = x.TUR == false ? "SENET" : "ÇEK",
                               x.YAZMATARIHI,
                               x.ODEMETARIHI,
                               x.TBLFIRMALAR.FIRMAADI,
                               x.TUTAR,
                               x.ACIKLAMA,
                               DURUM = x.DURUM == false ? "Ödenmedi" : "Ödendi"
                           };

            dataGridView1.DataSource = ceksenet.OrderByDescending(x => x.CEKSENETID).ToList();

            dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

            dataGridView1.Columns[0].Width = 75;

            dataGridView1.Columns[0].HeaderText = "ID";
        }

        private void radioButton4_CheckedChanged_1(object sender, EventArgs e)
        {
            var ceksenet = from x in db.TBLCEKSENET
                           where x.DURUM == false
                           select new
                           {
                               x.CEKSENETID,
                               TUR = x.TUR == false ? "SENET" : "ÇEK",
                               x.YAZMATARIHI,
                               x.ODEMETARIHI,
                               x.TBLFIRMALAR.FIRMAADI,
                               x.TUTAR,
                               x.ACIKLAMA,
                               DURUM = x.DURUM == false ? "Ödenmedi" : "Ödendi"
                           };

            dataGridView1.DataSource = ceksenet.OrderByDescending(x => x.CEKSENETID).ToList();

            dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

            dataGridView1.Columns[0].Width = 75;

            dataGridView1.Columns[0].HeaderText = "ID";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ceksenetgetir();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
