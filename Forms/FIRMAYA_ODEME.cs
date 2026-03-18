using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace A101.Forms
{
    public partial class FIRMAYA_ODEME : Form
    {
        public FIRMAYA_ODEME()
        {
            InitializeComponent();
        }
        A101VTEntities db = new A101VTEntities();

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void kaydet_Click(object sender, EventArgs e)
        {
            TBLFIRMAYAODEME yeni = new TBLFIRMAYAODEME();
            yeni.FIRMA = int.Parse(label3.Text);
            yeni.TARIH = Convert.ToDateTime(DateTime.Now.ToShortDateString());
            yeni.TUTAR = Convert.ToDecimal(textBox1.Text);
            yeni.ACIKLAMA = textBox2.Text;
            db.TBLFIRMAYAODEME.Add(yeni);
            db.SaveChanges();

            // 2- Bu ödeme Kasaya da kaydedilmeli

            TBLKASA yenikasa = new TBLKASA();
            yenikasa.ACIKLAMA = yeni.FIRMA + " firmasına ödeme yapıldı ";
            yenikasa.TUR = false;
            yenikasa.TARIH = yeni.TARIH;
            yenikasa.TUTAR = yeni.TUTAR;
            db.TBLKASA.Add(yenikasa);
            db.SaveChanges();
            //-------------

            MessageBox.Show("Ödeme Kaydı Yapıldı");
            ((STOK_TAKİP)Application.OpenForms["STOK_TAKİP"]).veriyazdır();
            this.Close();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            int secilensatir = dataGridView1.SelectedCells[0].RowIndex;

            int secilenID = int.Parse(dataGridView1.Rows[secilensatir].Cells[0].Value.ToString());

            var kayitbul = db.TBLFIRMALAR.Find(secilenID);

            label3.Text = secilenID.ToString();

            label2.Text = kayitbul.FIRMAADI;
        }

        private void FIRMAYA_ODEME_Load(object sender, EventArgs e)
        {

            var firmalar = from x in db.TBLFIRMALAR
                           select new
                           {
                               x.FIRMAID,
                               x.FIRMAADI,
                               x.TELEFON
                           };
            dataGridView1.DataSource = firmalar.ToList();
        }
    }
}
