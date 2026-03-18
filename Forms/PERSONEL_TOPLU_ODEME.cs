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
    public partial class PERSONEL_TOPLU_ODEME : Form
    {
        public PERSONEL_TOPLU_ODEME()
        {
            InitializeComponent();
        }

        A101VTEntities db = new A101VTEntities();

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show("Tüm personele maaş ödemeleri yapılacaktır onaylıyor musunuz?", "MAAŞ ÖDEME", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap == DialogResult.Yes)
            {
                var personeller = db.TBLPERSONEL.ToList(); // buraya şart eklenebilir

                foreach (var x in personeller)
                {
                    // 1- personeleödeme tablosuna kaydet
                    TBLPERSONELODEME yeni = new TBLPERSONELODEME();
                    yeni.ODEMETURU = 1;
                    yeni.TARIH = Convert.ToDateTime(DateTime.Now.ToShortDateString());
                    yeni.ODENEN = x.MAAS;
                    yeni.PERID = x.PERSONELID;
                    db.TBLPERSONELODEME.Add(yeni);
                    db.SaveChanges();
                    //2- bu ödemeleri kasaYA GİDER OLARAK GÖNDERELİM
                    TBLKASA yg = new TBLKASA();
                    yg.ACIKLAMA = x.ADI + " " + x.SOYADI + " 'e MAAŞ ÖDEMESİ YAPILDI";
                    yg.TUR = false;
                    yg.TARIH = yeni.TARIH;
                    yg.TUTAR = x.MAAS;
                    yg.GELIRGIDERTURU = 3;
                    db.TBLKASA.Add(yg);
                    db.SaveChanges();
                }
                MessageBox.Show("Tüm Personele Maaş Ödemesi Yapıldı");
            }
        }

        private void PERSONEL_TOPLU_ODEME_Load(object sender, EventArgs e)
        {
            var decler = from x in db.TBLODEMETUR
                         select x;

            comboBox1.DataSource = decler.ToList();

            comboBox1.ValueMember = "TURID";

            comboBox1.DisplayMember = "ODEMETURU";

            //
            var personeller = from x in db.TBLPERSONEL
                              where x.DURUM == true
                              select new
                              {
                                  x.PERSONELID,
                                  x.ADI,
                                  x.SOYADI,
                                  x.MAAS
                              };

            dataGridView1.DataSource = personeller.OrderByDescending(x => x.PERSONELID).ToList();

            dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

            dataGridView1.Columns[0].Width = 75;

            dataGridView1.Columns[0].Visible = false;
            dataGridView1.Columns[1].HeaderText = "Adı";
            dataGridView1.Columns[2].HeaderText = "Soyadı";
            dataGridView1.Columns[3].HeaderText = "Maaşı";

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var personeller = db.TBLPERSONEL.ToList();

            foreach (var x in personeller)
            {
                // 1- personeleödeme tablosuna kaydet
                TBLPERSONELODEME yeni = new TBLPERSONELODEME();
                yeni.ODEMETURU = Convert.ToInt32(comboBox1.SelectedValue);
                yeni.TARIH = Convert.ToDateTime(DateTime.Now.ToShortDateString());
                decimal oran = decimal.Parse(numericUpDown1.Value.ToString());
                yeni.ODENEN = Convert.ToDecimal(x.MAAS * (oran / 100));
                yeni.PERID = x.PERSONELID;
                db.TBLPERSONELODEME.Add(yeni);
                db.SaveChanges();
                //2- bu ödemeleri kasaya GİDER olarak gönderelim
                TBLKASA yg = new TBLKASA();
                yg.ACIKLAMA = x.ADI + " " + x.SOYADI + " 'e " + yeni.ODENEN + " " + yeni.TBLODEMETUR.ODEMETURU + " ödemesi yapıldı";
                yg.TUR = false;
                yg.TARIH = yeni.TARIH;
                yg.TUTAR = yeni.ODENEN;
                yg.GELIRGIDERTURU = 3;
                db.TBLKASA.Add(yg);
                db.SaveChanges();
            }
            MessageBox.Show("Ödeme Kayıtları Yapıldı");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show("Seçilen personele maaş ödemeleri yapılacaktır onaylıyor musunuz?", "MAAŞ ÖDEME", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap == DialogResult.Yes)
            {
                // DataGridView'de seçilen satırları al
                var selectedRows = dataGridView1.SelectedRows;

                foreach (DataGridViewRow row in selectedRows)
                {
                    // Seçilen satırdan PERSONELID'yi aldım
                    int personelId = Convert.ToInt32(row.Cells["PERSONELID"].Value); // "PERSONELID" hücresinin adını kontrol ettik

                    // Personeli veritabanından al
                    var x = db.TBLPERSONEL.FirstOrDefault(p => p.PERSONELID == personelId);
                    if (x != null)
                    {
                        // 1- personele ödeme tablosuna kaydettim
                        TBLPERSONELODEMET yeni = new TBLPERSONELODEMET();
                        yeni.ODEMEMETURT = 1;
                        yeni.TARIHT = DateTime.Now; // Güncel tarihi aldım
                        yeni.ODENENT = x.MAAS;
                        yeni.PERIDT = x.PERSONELID;
                        db.TBLPERSONELODEMET.Add(yeni);
                        db.SaveChanges();

                        // 2- bu ödemeleri kasa ya gider olarak gönderdim
                        TBLKASA yg = new TBLKASA();
                        yg.ACIKLAMA = x.ADI + " " + x.SOYADI + " 'e MAAŞ ÖDEMESİ YAPILDI";
                        yg.TUR = false;
                        yg.GELIRGIDERTURU =3;
                        yg.TARIH = yeni.TARIHT;
                        yg.TUTAR = x.MAAS;
                        db.TBLKASA.Add(yg);
                        db.SaveChanges();
                    }
                }
                MessageBox.Show("Seçilen personele maaş ödemesi yapıldı.");
            }
        }
    }
}
