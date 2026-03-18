using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace A101.Forms
{
    public partial class BILDIRIM : Form
    {
        public BILDIRIM()
        {
            InitializeComponent();
        }
        A101VTEntities db=new A101VTEntities();
        private Timer timer;

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void BILDIRIM_Load(object sender, EventArgs e)
        {
            Hatırlatıcıgetir();

            timer = new Timer();
            timer.Interval = 1000; // 1 saniye
            timer.Tick += Timer_Tick;

            CheckDate();
        }

        private void btnSetReminder_Click(object sender, EventArgs e)
        {/*
            DateTime selectedTime = dateTimePicker.Value;

            if (selectedTime > DateTime.Now)
            {
                timer.Start();
                MessageBox.Show("Hatırlatıcı ayarlandı!");
            }
            else
            {
                MessageBox.Show("Lütfen gelecekte bir tarih ve saat seçin.");
            }*/
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            
            /*
            if (dateTimePicker.Value <= DateTime.Now)
            {
                timer.Stop();
                MessageBox.Show("Hatırlatıcı: Zaman doldu!");
            }*/
        }

        private void button3_Click(object sender, EventArgs e)
        {
            TBLHATIRLAT HATIRLAT = new TBLHATIRLAT();
            HATIRLAT.BASLIK = txtbaslik.Text;
            HATIRLAT.ACIKLAMA = txtacıklama.Text;
            DateTime secilenTarih = dtp.Value;
            HATIRLAT.TARIH = secilenTarih;

            db.TBLHATIRLAT.Add(HATIRLAT);
            db.SaveChanges();
            MessageBox.Show("Hatırlatıcı Eklendi");

            Hatırlatıcıgetir();
            CheckDate();
        }

        private void Hatırlatıcıgetir()
        {
            var depler = from x in db.TBLHATIRLAT
                         select new
                         {
                             x.ID,
                             x.BASLIK,
                             x.ACIKLAMA,
                             x.TARIH
                         };

            dataGridView1.DataSource = depler.ToList();

            dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

            dataGridView1.ForeColor = Color.DarkGreen;
            dataGridView1.Columns[0].Visible = false;
            dataGridView1.Columns[1].HeaderText = "Başlık";
            dataGridView1.Columns[2].HeaderText = "Açıklama";
            dataGridView1.Columns[3].HeaderText = "Tarih";
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            /*

            if (reminderTime <= DateTime.Now)
            {
                timer.Stop();
                MessageBox.Show("Hatırlatıcı: Zaman doldu!");
            }
            */
        }

        private void CheckDate()
        {
      
                DateTime currentDateTime = DateTime.Now;

                // Tarih sütununun adını ve tablonun adını kendi veritabanınıza göre değiştirin
             //   var isDateMatch = 

                if (db.TBLHATIRLAT.Any(x => DbFunctions.TruncateTime(x.TARIH) <= DbFunctions.TruncateTime(currentDateTime)))
                {
                    MessageBox.Show("Hatırlatıcınızın Süresi Doldu!!!");
                }
               /* else
                {
                    MessageBox.Show("Sistem tarihi ile veritabanındaki tarih eşleşmiyor.");
                }*/

        }

        private void kaldir_Click(object sender, EventArgs e)
        {
            var silinecekkayit = db.TBLHATIRLAT.Find(int.Parse(lblhat.Text));

            DialogResult cevap = MessageBox.Show(silinecekkayit.BASLIK + "  hatırlatıcısını silmek istediğinize emin misiniz?", "HATIRLATICI SİL", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                db.TBLHATIRLAT.Remove(silinecekkayit); // silme komutu
                db.SaveChanges();
                MessageBox.Show("Hatırlatıcı Silindi");
                Hatırlatıcıgetir();

            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            //seçilen satır nosunu alalım
            int satirno = dataGridView1.SelectedCells[0].RowIndex;

            //buradaki personelin PERSONELID değerini alalım
            int hatid = int.Parse(dataGridView1.Rows[satirno].Cells[0].Value.ToString());

            //bu PERSONELID'sine ait personeli BULalım
            var hangiurun = db.TBLHATIRLAT.Find(hatid);
            lblhat.Text = hangiurun.ID.ToString();
        }
    }
}
