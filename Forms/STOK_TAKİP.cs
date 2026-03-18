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
    public partial class STOK_TAKİP : Form
    {
        public STOK_TAKİP()
        {
            InitializeComponent();
        }

        A101VTEntities db=new A101VTEntities(); 
        private void STOK_TAKİP_Load(object sender, EventArgs e)
        {
            veriyazdır();
        }

        public void veriyazdır()
        {

            // 1- firma hareketleri tablosu
            var hareketler = from x in db.TBLFIRMAHAREKETLERI
                             select new
                             {
                                 x.ID,
                                 x.URUNLER.URUNADI,
                                 x.TBLFIRMALAR.FIRMAADI,
                                 x.TARIH,
                                 x.MIKTAR,
                                 x.TUTAR
                             };
            dataGridView1.DataSource = hareketler.ToList();
            dataGridView1.Columns[0].Visible = false;
            dataGridView1.Columns[1].HeaderText = "Ürün";
            dataGridView1.Columns[2].HeaderText = "Firma";
            dataGridView1.Columns[3].HeaderText = "Tarih";
            dataGridView1.Columns[4].HeaderText = "Adet";
            dataGridView1.Columns[5].HeaderText = "Tutar";
            var toplamhareket = hareketler.Sum(x => x.TUTAR);
            textBox2.Text = toplamhareket.ToString() + " ₺";

            // 3- Firmalara ödeme tablosu

            var odemeler = from i in db.TBLFIRMAYAODEME
                           select new
                           {
                               i.ID,
                               i.TBLFIRMALAR.FIRMAADI,
                               i.TARIH,
                               i.ACIKLAMA,
                               i.TUTAR
                           };
            dataGridView2.DataSource = odemeler.ToList();
            dataGridView2.Columns[0].Visible = false;
            dataGridView2.Columns[1].HeaderText = "Firma";
            dataGridView2.Columns[2].HeaderText = "Tarih";
            dataGridView2.Columns[3].HeaderText = "Açıklama";
            dataGridView2.Columns[4].HeaderText = "Tutar";
            // 4 - toplam ödeme bulalım
            var toplamodeme = odemeler.Sum(i => i.TUTAR);
            textBox1.Text = toplamodeme.ToString() + " ₺";

            //5- kalan borcu yazdıralım

            var kalanborc = Convert.ToDouble(toplamhareket) - Convert.ToDouble(toplamodeme);
            textBox3.Text = kalanborc.ToString() + " ₺";
        }

        private void btntopluodeme_Click(object sender, EventArgs e)
        {
            FIRMAYA_ODEME C = new FIRMAYA_ODEME();
            C.ShowDialog();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            //sadece tıklanan satırdaki firma kayıtları gelsin

            int secilensatir = dataGridView1.SelectedCells[0].RowIndex;

            int secilenID = int.Parse(dataGridView1.Rows[secilensatir].Cells[0].Value.ToString());

            var kayitbull = db.TBLFIRMAHAREKETLERI.Find(secilenID);

            label4.Text = kayitbull.ID.ToString();

            var kayitbul = db.TBLFIRMAHAREKETLERI.Find(secilenID);

            int hangifirmaID = Convert.ToInt32(kayitbul.FIRMA);
            label7.Text = kayitbul.ToString();
            // 1- firma hareketlerini çağıralım
            var hareketler = from x in db.TBLFIRMAHAREKETLERI
                             where x.FIRMA == hangifirmaID
                             select new
                             {
                                 x.ID,
                                 x.URUNLER.URUNADI,
                                 x.TBLFIRMALAR.FIRMAADI,
                                 x.TARIH,
                                 x.MIKTAR,
                                 x.TUTAR
                             };
            dataGridView1.DataSource = hareketler.ToList();
            dataGridView1.Columns[0].Visible = false;
            dataGridView1.Columns[1].HeaderText = "Ürün";
            dataGridView1.Columns[2].HeaderText = "Firma";
            dataGridView1.Columns[3].HeaderText = "Tarih";
            dataGridView1.Columns[4].HeaderText = "Adet";
            dataGridView1.Columns[5].HeaderText = "Tutar";
            //  2- tutar alanının toplamını yazdıralım
            var toplamhareket = hareketler.Sum(x => x.TUTAR);
            textBox2.Text = toplamhareket.ToString() + " ₺";

            // 3- Firmalara ödemelerimizi getirelim

            var odemeler = from x in db.TBLFIRMAYAODEME
                           where x.FIRMA == hangifirmaID
                           select new
                           {
                               x.ID,
                               x.TBLFIRMALAR.FIRMAADI,
                               x.TARIH,
                               x.ACIKLAMA,
                               x.TUTAR
                           };
            dataGridView2.DataSource = odemeler.ToList();
            dataGridView2.Columns[0].Visible = false;
            dataGridView2.Columns[1].HeaderText = "Firma";
            dataGridView2.Columns[2].HeaderText = "Tarih";
            dataGridView2.Columns[3].HeaderText = "Açıklama";
            dataGridView2.Columns[4].HeaderText = "Tutar";
            // 4 - toplam ödeme bulalım
            var toplamodeme = odemeler.Sum(x => x.TUTAR);
            textBox1.Text = toplamodeme.ToString() + " ₺";

            //5- kalan borcu yazdıralım

            var kalanborc = Convert.ToDouble(toplamhareket) - Convert.ToDouble(toplamodeme);
            textBox3.Text = kalanborc.ToString() + " ₺";


        }

        private void btnodemesil_Click(object sender, EventArgs e)
        {
            var silinecekkayit = db.TBLFIRMAYAODEME.Find(int.Parse(label8.Text));

            DialogResult cevap = MessageBox.Show(label8.Text + " No lu ödeme kaydını silmek istediğinize emin misiniz?", "ÖDEME SİL", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                db.TBLFIRMAYAODEME.Remove(silinecekkayit);
                db.SaveChanges();
                MessageBox.Show("Kayıt Silindi");
                //borcodemegetir(AktifID);
            }
            veriyazdır();
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilensatirr = dataGridView2.SelectedCells[0].RowIndex;

            int secilenIDd = int.Parse(dataGridView2.Rows[secilensatirr].Cells[0].Value.ToString());

            var kayitbull = db.TBLFIRMAYAODEME.Find(secilenIDd);

            label8.Text = kayitbull.ID.ToString();
        }

        private void btnurunsil_Click(object sender, EventArgs e)
        {
            var silinecekkayitt = db.TBLFIRMAHAREKETLERI.Find(int.Parse(label4.Text));

            DialogResult cevap = MessageBox.Show(label4.Text + " No lu ürün kaydını silmek istediğinize emin misiniz?", "ÜRÜN SİL", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                db.TBLFIRMAHAREKETLERI.Remove(silinecekkayitt);
                db.SaveChanges();
                MessageBox.Show("Kayıt Silindi");
                veriyazdır();
            }
        }
    }
}
