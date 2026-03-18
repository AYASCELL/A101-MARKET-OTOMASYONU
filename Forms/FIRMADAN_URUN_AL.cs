using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace A101.Forms
{
    public partial class FIRMADAN_URUN_AL : Form
    {
        public FIRMADAN_URUN_AL()
        {
            InitializeComponent();
        }
        A101VTEntities db = new A101VTEntities();
        private void label4_Click(object sender, EventArgs e)
        {

        }
        public void firmaurungetir()
        {
            var firmalar = from x in db.TBLFIRMALAR
                           select new
                           {
                               x.FIRMAID,
                               x.FIRMAADI,
                               x.TELEFON
                           };
            dataGridView2.DataSource = firmalar.ToList();

            var urunler = from x in db.URUNLER
                        //  where x.DURUM == true
                          select new
                          {
                              x.URUNID,
                              x.URUNADI,
                              x.ALISFIYATI,
                              x.SATISFIYATI,
                              x.MARKA,
                              x.TBLFIRMALAR.FIRMAADI,
                             // x.TBLKATEGORI.KATEGORIADI,
                              x.MIKTAR
                          };
            dataGridView1.DataSource = urunler.ToList();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            TBLFIRMAHAREKETLERI yeni = new TBLFIRMAHAREKETLERI();
            yeni.URUN = int.Parse(textBox2.Text);
            if (textBox9.Text != "")
            {
                yeni.ACIKLAMA = textBox9.Text;
            }
            else
            {
                yeni.ACIKLAMA = textBox5.Text + " firmasından " + int.Parse(numericUpDown1.Value.ToString()) + " adet " + textBox1.Text + " alındı";
            }
            yeni.TUTAR = Convert.ToDecimal(textBox7.Text);
            yeni.TARIH = Convert.ToDateTime(DateTime.Now.ToShortDateString());
            yeni.MIKTAR = int.Parse(numericUpDown1.Value.ToString());
            yeni.FIRMA = int.Parse(textBox6.Text);
            db.TBLFIRMAHAREKETLERI.Add(yeni);
            db.SaveChanges();

            // 2 - Bu ürünün STOK MİKTARI artırılmalı
            //TBLURUNLER tablosunda güncelleme yapmalıyız

            var artacakurun = db.URUNLER.Find(yeni.URUN);
            artacakurun.MIKTAR = artacakurun.MIKTAR + yeni.MIKTAR;
            db.SaveChanges();

            // 3 - ÇEK yada SENET işarteli ise onay alarak ÇEK SENET tablosuna kaydedelim

            if (radioButton1.Checked || radioButton2.Checked)
            {
                DialogResult cevap = MessageBox.Show("Çek/Senet kaydı yapılmasını onaylıyor musunuz?", "ÇEK/SENET KAYIT", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (cevap == DialogResult.Yes)
                {
                    TBLCEKSENET yenics = new TBLCEKSENET();
                    yenics.FIRMA = yeni.FIRMA;
                    if (radioButton1.Checked) yenics.TUR = true;
                    if (radioButton2.Checked) yenics.TUR = false;
                    yenics.YAZMATARIHI = Convert.ToDateTime(dateTimePicker1.Value.ToShortDateString());
                    yenics.ODEMETARIHI = Convert.ToDateTime(dateTimePicker2.Value.ToShortDateString());
                    yenics.DURUM = false;
                    yenics.TUTAR = yeni.TUTAR;
                    yenics.ACIKLAMA = yeni.ACIKLAMA;
                    db.TBLCEKSENET.Add(yenics);
                    db.SaveChanges();
                }
            }
            MessageBox.Show("Kayıt Yapıldı");
        }
        

        private void FIRMADAN_URUN_AL_Load(object sender, EventArgs e)
        {
            firmaurungetir();
        }
        
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
           int secilensatir = dataGridView1.SelectedCells[0].RowIndex;

            int secilenID = int.Parse(dataGridView1.Rows[secilensatir].Cells[0].Value.ToString());

            var kayitbul = db.URUNLER.Find(secilenID);

            textBox2.Text = secilenID.ToString();

            textBox1.Text = kayitbul.URUNADI;
        }
         
        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            groupBox1.Visible = true;
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            groupBox1.Visible = true;
        }


        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilensatir = dataGridView2.SelectedCells[0].RowIndex;

            int secilenID = int.Parse(dataGridView2.Rows[secilensatir].Cells[0].Value.ToString());

            var kayitbul = db.TBLFIRMALAR.Find(secilenID);

            textBox6.Text = secilenID.ToString();

            textBox5.Text = kayitbul.FIRMAADI;
        }

        private void dataGridView2_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
