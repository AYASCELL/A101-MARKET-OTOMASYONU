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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace A101.Forms
{
    public partial class PERSONEL_GORUNTULE : Form
    {
        public PERSONEL_GORUNTULE()
        {
            InitializeComponent();
        }

        A101VTEntities db = new A101VTEntities();

        int perfiltreaktar;
        //personel id sini taşıyacak ve tıklanan personelin maaş filtresinde görev alacak

        int perolanolmayanfiltreaktar = 0;
        // 0 tüm personelleri, 1 sadece olan personelleri, 2 olmayan personelleri listeleyecek
        int perolanolmayanfiltreaktar2 = 0;

        bool perolanolmayantruefalseaktar = true;
        // personellerin 0,1,2 değerine göre olup olmayacağı değerini taşır
        bool perolanolmayantruefalseaktar2 = true;

        public void PersonelGetir()
        {
            var personeller = from x in db.TBLPERSONEL
                              where x.DURUM == true
                              select new
                              {
                                  x.PERSONELID,
                                  x.ADI,
                                  x.SOYADI,
                                  x.GIRISTARIHI,
                                  x.CIKISTARIHI
                                  
                              };

            dataGridView1.DataSource = personeller.OrderByDescending(x => x.PERSONELID).ToList();

            dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

            dataGridView1.Columns[0].Width = 75;

            dataGridView1.Columns[0].Visible = false;
            dataGridView1.Columns[1].HeaderText = "Adı";
            dataGridView1.Columns[2].HeaderText = "Soyadı";
            dataGridView1.Columns[3].HeaderText = "Giriş Tarihi";
            dataGridView1.Columns[4].HeaderText = "Çıkış Tarihi";

        }

        private void ekle_Click(object sender, EventArgs e)
        {
            PERSONEL_EKLE panelgecis = new PERSONEL_EKLE();
            panelgecis.Show();
            //this.Hide();
        }

        private void kaldir_Click(object sender, EventArgs e)
        {
            var silinecekkayit = db.TBLPERSONEL.Find(int.Parse(perid.Text));

            DialogResult cevap = MessageBox.Show(silinecekkayit.ADI + " " + silinecekkayit.SOYADI + "  personel kaydını silmek istediğinize emin misiniz?", "DEPARTMAN SİL", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                silinecekkayit.DURUM = false;
                silinecekkayit.CIKISTARIHI = Convert.ToDateTime(DateTime.Now.ToShortDateString());
                db.SaveChanges();
                MessageBox.Show("Personel Silindi");
                ((PERSONEL_GORUNTULE)Application.OpenForms["PERSONEL_GORUNTULE"]).PersonelGetir();

            }
        }

        private void kaldir_MouseEnter(object sender, EventArgs e)
        {/*
            ToolTip toolTip = new ToolTip();

            // Butonun üzerine gelindiğinde gösterilecek açıklama
            toolTip.SetToolTip(kaldir, "Kaldır");*/
        }

        private void ekle_MouseEnter(object sender, EventArgs e)
        {/*
            ToolTip toolTip = new ToolTip();

            // Butonun üzerine gelindiğinde gösterilecek açıklama
            toolTip.SetToolTip(ekle, "Yeni Ekle");
            */
        }

        private void ara_MouseEnter(object sender, EventArgs e)
        {/*
            ToolTip toolTip = new ToolTip();

            // Butonun üzerine gelindiğinde gösterilecek açıklama
            toolTip.SetToolTip(ara, "ARA");*/
        }

        private void tableLayoutPanel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void toolTip1_Popup(object sender, PopupEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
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

        private void tableLayoutPanel8_Paint(object sender, PaintEventArgs e)
        {

        }

        private void uyrugu_Click(object sender, EventArgs e)
        {

        }

        private void cinsiyet_Click(object sender, EventArgs e)
        {

        }

        private void tckn_Click(object sender, EventArgs e)
        {

        }

        private void adi_Click(object sender, EventArgs e)
        {

        }

        private void soyadi_Click(object sender, EventArgs e)
        {

        }

        private void görevi_Click(object sender, EventArgs e)
        {

        }

        private void dogumyeri_Click(object sender, EventArgs e)
        {

        }

        private void doğumtarihi_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel9_Paint(object sender, PaintEventArgs e)
        {

        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (perolanolmayanfiltreaktar == 1)
            {
                perolanolmayantruefalseaktar = true;
            }
            if(perolanolmayanfiltreaktar==2)
            {
                perolanolmayantruefalseaktar = false;
            }

            if (textBox1.Text != "")
            { // eğer texbox içine yazılırsa bura
                if (perolanolmayanfiltreaktar==1 || perolanolmayanfiltreaktar==2)
                {
                    var depler = from x in db.TBLPERSONEL
                                 where x.DURUM == perolanolmayantruefalseaktar & ((x.ADI.ToLower().Contains(textBox1.Text.ToLower())
                                 || x.SOYADI.ToLower().Contains(textBox1.Text.ToLower())))
                                 select new
                                 {
                                     x.PERSONELID,
                                     x.ADI,
                                     x.SOYADI,
                                     x.GIRISTARIHI,
                                     x.CIKISTARIHI
                                 };

                    dataGridView1.DataSource = depler.ToList();

                    dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

                    dataGridView1.ForeColor = Color.DarkGreen;
                    dataGridView1.Columns[0].Visible = false;
                    dataGridView1.Columns[1].HeaderText = "Adı";
                    dataGridView1.Columns[2].HeaderText = "Soyadı";
                    dataGridView1.Columns[3].HeaderText = "Giriş Tarihi";
                    dataGridView1.Columns[4].HeaderText = "Çıkış Tarihi";
                }

                else
                {
                    var depler = from x in db.TBLPERSONEL
                                 where (x.ADI.ToLower().Contains(textBox1.Text.ToLower())
                                 || x.SOYADI.ToLower().Contains(textBox1.Text.ToLower()))
                                 select new
                                 {
                                     x.PERSONELID,
                                     x.ADI,
                                     x.SOYADI,
                                     x.GIRISTARIHI,
                                     x.CIKISTARIHI
                                 };

                    dataGridView1.DataSource = depler.ToList();

                    dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

                    dataGridView1.ForeColor = Color.DarkGreen;
                }
                
            }
            else
            {// eğer texbox içine yazılmaz ise bura
                if (perolanolmayanfiltreaktar == 1 || perolanolmayanfiltreaktar == 2)
                {
                    var depler = from x in db.TBLPERSONEL
                                 where x.DURUM == perolanolmayantruefalseaktar
                                 select new
                                 {
                                     x.PERSONELID,
                                     x.ADI,
                                     x.SOYADI,
                                     x.GIRISTARIHI,
                                     x.CIKISTARIHI
                                 };

                    dataGridView1.DataSource = depler.ToList();

                    dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

                    dataGridView1.ForeColor = Color.DarkGreen;
                }

                else
                {
                    var depler = from x in db.TBLPERSONEL
                                 select new
                                 {
                                     x.PERSONELID,
                                     x.ADI,
                                     x.SOYADI,
                                     x.GIRISTARIHI,
                                     x.CIKISTARIHI
                                 };

                    dataGridView1.DataSource = depler.ToList();

                    dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

                    dataGridView1.ForeColor = Color.DarkGreen;
                }
            }
        }

        private void tableLayoutPanel10_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guncelle_MouseEnter(object sender, EventArgs e)
        {/*
            ToolTip toolTip = new ToolTip();

            // Butonun üzerine gelindiğinde gösterilecek açıklama
            toolTip.SetToolTip(guncelle, "Güncelle");*/
        }

        private void PERSONEL_GORUNTULE_Load(object sender, EventArgs e)
        {
            //combobox1 in içini sql den dolduralım
            /*
            var turler = from x in db.TBLODEMETUR
                         select x;

            comboodeme.DataSource = turler.ToList();

            comboodeme.ValueMember = "TURID";
            comboodeme.DisplayMember = "ODEMETURU";
            */
            PersonelGetir();
            
            //combobox1 in içini sql den dolduralım
/*
            var depler = from x in db.TBLDEPARTMAN
            where x.DURUM == true
                         select x;

            comboodeme.DataSource = depler.ToList();

            comboodeme.ValueMember = "DEPARTMANID";
            comboodeme.DisplayMember = "DEPARTMANADI";*/

            //form açıldığında kayıt varsa ilk kayıt görünsün

            if (db.TBLPERSONEL.Count() > 0)
            {
                int ilkkayitID = int.Parse(dataGridView1.Rows[0].Cells[0].Value.ToString());

                var ilkkayit = db.TBLPERSONEL.Find(ilkkayitID);

                lbltckn.Text = ilkkayit.TC;
                lbladi.Text = ilkkayit.ADI;
                lblsoyadi.Text = ilkkayit.SOYADI;
                lbldogumyeri.Text = ilkkayit.DOGUMYERI;
                lbldoğumtarihi.Text = ilkkayit.DOGUMTARIHI.ToString();
                // lblmaas.Text = ilkkayit.MAAS.ToString();
                // lblmaas.Text = string.Format("{0:N0}", Convert.ToDouble(lblmaas.Text));
                lbldepartman.Text = ilkkayit.TBLDEPARTMAN.DEPARTMANADI.ToString();
                lblresimadi.Text = ilkkayit.RESIM;
                lblgirisstarih.Text= ilkkayit.GIRISTARIHI.ToString();
                lblgirisstarih.Text= ilkkayit.CIKISTARIHI.ToString();
                lbltel.Text = ilkkayit.TELEFON.ToString();
                perid.Text = ilkkayit.PERSONELID.ToString();
                if (ilkkayit.CINSIYET == true)
                {
                    //   rbevli.Checked = true;
                    lblcinsiyet.Text = "ERKEK";
                }
                else
                {
                    lblcinsiyet.Text = "KADIN";
                    //  rbbekar.Checked = true;
                }
                pictureBox1.ImageLocation = Application.StartupPath + "\\Resimler\\" + ilkkayit.RESIM;
            }
        }

        private void guncelle_Click(object sender, EventArgs e)
        {
            PERSONEL_GUNCELLE pf = new PERSONEL_GUNCELLE();
            pf.gelenID = int.Parse(perid.Text);
            pf.Show();
            pf.TopMost = true;
            //pf.BringToFront();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
            {

                var depler = from x in db.TBLPERSONEL
                             where x.DURUM == true & (x.ADI.ToLower().Contains(textBox1.Text.ToLower())
                             || x.ADI.ToLower().Contains(textBox1.Text.ToLower()))
                             select new
                             {
                                 x.PERSONELID,
                                 x.ADI,
                                 x.SOYADI,
                                 x.GIRISTARIHI,
                                 x.CIKISTARIHI
                             };

                dataGridView1.DataSource = depler.ToList();

                dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

                dataGridView1.ForeColor = Color.DarkGreen;
            }
            else
            {
                PersonelGetir();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            //seçilen satır nosunu alalım
            int satirno = dataGridView1.SelectedCells[0].RowIndex;

            //buradaki personelin PERSONELID değerini alalım
            int perID = int.Parse(dataGridView1.Rows[satirno].Cells[0].Value.ToString());
        
            //bu PERSONELID'sine ait personeli BULalım
            var hangipersonel = db.TBLPERSONEL.Find(perID);
            /////////////////////////////////////////////////////////////////
            //seçilen satır nosunu alalım
            int odenenturno = dataGridView1.SelectedCells[0].RowIndex;

            //buradaki personelin PERSONELID değerini alalım
            int odenenID = int.Parse(dataGridView1.Rows[odenenturno].Cells[0].Value.ToString());
            
            //bu odeme'sine ait personeli BULalım
            var hangiodenen = db.TBLPERSONEL.Find(odenenID);

            odenenelemanid.Text = hangiodenen.PERSONELID.ToString();
            ///////////////////////////////////////////////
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
            lblgirisstarih.Text = hangipersonel.GIRISTARIHI.ToString();
            lblresimadi.Text = hangipersonel.CIKISTARIHI.ToString();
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

            /********************************tıklanan personelin odeme bilgileri yazdıracak*/
            perfiltreaktar = perID; // psonel id sini metottan dışarı aktaracak bu sayede diğer filtreler çalışacak
            var odemeleri = from x in db.TBLPERSONELODEMET
                            where x.PERIDT == perID
                            select new
                            {
                                x.PERODEMEIDT,
                                x.TBLPERSONEL.ADI,
                                x.TBLPERSONEL.SOYADI,
                                x.TBLODEMETUR.ODEMETURU,
                                x.TARIHT,
                                x.ODENENT
                            };
            dataGridView2.DataSource = odemeleri.OrderByDescending(x => x.TARIHT).ToList();
            dataGridView2.Columns[0].Visible = false;
            dataGridView2.Columns[1].HeaderText = "Adı";
            dataGridView2.Columns[2].HeaderText = "Soyadı";
            dataGridView2.Columns[3].HeaderText = "Ödeme Türü";
            dataGridView2.Columns[4].HeaderText = "Tarih";
            dataGridView2.Columns[5].HeaderText = "Ödenen";


            if (odemeleri.Count() > 0)
            {
                lbltoplam.Text = odemeleri.Sum(x => x.ODENENT).ToString();
                lbltoplam.Text = string.Format("{0:N0}", Convert.ToDouble(lbltoplam.Text)) + "  ₺";
            }
            else
            {
                lbltoplam.Text = "";
            }
        }

        private void tableLayoutPanel7_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel11_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblmaas_Click(object sender, EventArgs e)
        {

        }

        private void lblmedeni_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void perid_Click(object sender, EventArgs e)
        {

        }

        private void lblsoyadi_Click(object sender, EventArgs e)
        {

        }

        private void lbldepartman_Click(object sender, EventArgs e)
        {

        }

        private void lblresimadi_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void btnode_Click(object sender, EventArgs e)
        {

            NEW_KASA Df = new NEW_KASA();
            Df.tonton = int.Parse(perid.Text);
            Df.Show();
            Df.TopMost = true;
            //pf.BringToFront();

            /*
            PERSONEL_ODEME pf = new PERSONEL_ODEME();
            pf.odemeekleID = int.Parse(odenenelemanid.Text);
            pf.Show();
            pf.TopMost = true;*/
            //pf.BringToFront();

            /*  TBLPERSONELODEME yeniii = new TBLPERSONELODEME();

              yeniii.ODEMETURU = Convert.ToInt32(comboodeme.SelectedValue);

              yeniii.TARIH = Convert.ToDateTime(datatimeodemetarihi.Value);

              yeniii.ODENEN = Convert.ToDecimal(txtodenenmiktar.Text);
             // txtodenenmiktar.Text = string.Format("{0:N0}", Convert.ToDecimal(txtodenenmiktar.Text));

              yeniii.PERID = int.Parse(perid.Text);

              db.TBLPERSONELODEME.Add(yeniii);

              db.SaveChanges();

              MessageBox.Show("Ödeme Kaydınız Tamamlandı");

              odemegetir();

              // bu ödeme KASA ya GİDER olarak ta kaydedilmeli

              TBLGELIRGIDER y = new TBLGELIRGIDER();

              y.TUR = "Gider";

              y.TARIH = Convert.ToDateTime(datatimeodemetarihi.Value);

              y.ACIKLAMA = label2.Text + " " + label3.Text + " kişisine " + yeni.TUR + " ödemesi yapıldı";

              y.TUTAR = yeni.ODENEN;

              db.TBLGELIRGIDER.Add(y);

              db.SaveChanges();*/
        }


        public void odemegetir()
        {
            int satirno = dataGridView1.SelectedCells[0].RowIndex;

            //buradaki personelin PERSONELID değerini alalım
            int perID = int.Parse(dataGridView1.Rows[satirno].Cells[0].Value.ToString());


            var odemeleri = from x in db.TBLPERSONELODEMET
                            where x.PERIDT == perID
                            select new
                            {
                                x.PERODEMEIDT,
                                x.TBLPERSONEL.ADI,x.TBLPERSONEL.SOYADI,
                                x.TBLODEMETUR.ODEMETURU,
                                x.TARIHT,
                                x.ODENENT
                            };
            dataGridView2.DataSource = odemeleri.OrderByDescending(x => x.TARIHT).ToList();
            dataGridView2.Columns[0].Visible = false;
            dataGridView2.Columns[1].HeaderText = "Adı";
            dataGridView2.Columns[2].HeaderText = "Soyadı";
            dataGridView2.Columns[3].HeaderText = "Ödeme Türü";
            dataGridView2.Columns[4].HeaderText = "Tarih";
            dataGridView2.Columns[5].HeaderText = "Ödenen";

            if (odemeleri.Count() > 0)
            {
                lbltoplam.Text = odemeleri.Sum(x => x.ODENENT).ToString();
                lbltoplam.Text = string.Format("{0:N0}", Convert.ToDouble(lbltoplam.Text)) + "  ₺";
            }
            else
            {
                lbltoplam.Text = "";
            }
        }

        private void comboodeme_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lbltoplam_Click(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btntopluodeme_Click(object sender, EventArgs e)
        {
            PERSONEL_TOPLU_ODEME panelgeciSs = new PERSONEL_TOPLU_ODEME();
            panelgeciSs.Show();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel15_Paint(object sender, PaintEventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel14_Paint(object sender, PaintEventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel17_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dateTimePicker3_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker4_ValueChanged(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel13_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void lblcikistarih_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel12_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void lblgirisstarih_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel9_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void odenenelemanid_Click(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel18_Paint(object sender, PaintEventArgs e)
        {

        }

        private void firmaara_TextChanged(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel16_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void persara_Click(object sender, EventArgs e)
        {
            if (perolanolmayanfiltreaktar == 1)
            {
                perolanolmayantruefalseaktar = true;
            }
            if (perolanolmayanfiltreaktar == 2)
            {
                perolanolmayantruefalseaktar = false;
            }


            if (perolanolmayanfiltreaktar == 1 || perolanolmayanfiltreaktar == 2)
            {
                var degerler = from x in db.TBLPERSONEL
                               where x.DURUM==perolanolmayantruefalseaktar && x.GIRISTARIHI >= dateTimePicker1.Value &&
                               x.GIRISTARIHI <= dateTimePicker2.Value
                               select new
                               {
                                   x.PERSONELID,
                                   x.ADI,
                                   x.SOYADI,
                                   x.GIRISTARIHI,
                                   x.CIKISTARIHI
                               };


                dataGridView1.DataSource = degerler.OrderByDescending(x => x.PERSONELID).ToList();

                dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

                dataGridView1.Columns[0].Width = 75;

                dataGridView1.Columns[0].HeaderText = "ID";
            }

            else
            {
                var degerler = from x in db.TBLPERSONEL
                               where x.GIRISTARIHI >= dateTimePicker1.Value &&
                               x.GIRISTARIHI <= dateTimePicker2.Value
                               select new
                               {
                                   x.PERSONELID,
                                   x.ADI,
                                   x.SOYADI,
                                   x.GIRISTARIHI,
                                   x.CIKISTARIHI
                               };


                dataGridView1.DataSource = degerler.OrderByDescending(x => x.PERSONELID).ToList();

                dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

                dataGridView1.Columns[0].Width = 75;

                dataGridView1.Columns[0].HeaderText = "ID";
            }
        }

        private void rbolanlist_CheckedChanged(object sender, EventArgs e)
        {
            perolanolmayanfiltreaktar = 1;
            PersonelGetir();
        }

        private void rbolmayanlist_CheckedChanged(object sender, EventArgs e)
        {
            perolanolmayanfiltreaktar = 2;
            var personeller = from x in db.TBLPERSONEL
                              where x.DURUM == false
                              select new
                              {
                                  x.PERSONELID,
                                  x.ADI,
                                  x.SOYADI,
                                  x.GIRISTARIHI,
                                  x.CIKISTARIHI

                              };

            dataGridView1.DataSource = personeller.OrderByDescending(x => x.PERSONELID).ToList();

            dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

            dataGridView1.Columns[0].Width = 75;

            dataGridView1.Columns[0].HeaderText = "ID";
        }
        private void btntumolanlist_Click(object sender, EventArgs e)
        {
            rbolanlist.Checked = false;
            rbolmayanlist.Checked = false;
            perolanolmayanfiltreaktar = 0; //0 tüm persnelleri filtreleyeceğini anlatır
            var personeller = from x in db.TBLPERSONEL
                              select new
                              {
                                  x.PERSONELID,
                                  x.ADI,
                                  x.SOYADI,
                                  x.GIRISTARIHI,
                                  x.CIKISTARIHI

                              };

            dataGridView1.DataSource = personeller.OrderByDescending(x => x.PERSONELID).ToList();

            dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

            dataGridView1.Columns[0].Width = 75;

            dataGridView1.Columns[0].HeaderText = "ID";
        }

        private void maasara_TextChanged(object sender, EventArgs e)
        {/*
            
            if (perolanolmayanfiltreaktar2 == 1)
            {
                perolanolmayantruefalseaktar2 = true;
            }
            if(perolanolmayanfiltreaktar2==2)
            {
                perolanolmayantruefalseaktar2 = false;
            }

            if (textBox1.Text != "")
            { // eğer texbox içine yazılırsa bura
                if (perolanolmayanfiltreaktar2==1 || perolanolmayanfiltreaktar2==2)
                {
                    // TextBox'tan alınan metni al
                    string searchText = maasara.Text.ToLower();

                    // LINQ sorgusu ile filtreleme
                    var odemeleri = from x in db.TBLPERSONELODEMET
                                    where x.TBLPERSONEL.DURUM == perolanolmayantruefalseaktar2 &&
                                          (x.TBLPERSONEL.ADI.ToLower().Contains(searchText) ||
                                           x.TBLPERSONEL.SOYADI.ToLower().Contains(searchText))
                                    select new
                                    {
                                        x.PERODEMEIDT,
                                        x.TBLPERSONEL.ADI,
                                        x.TBLPERSONEL.SOYADI,
                                        x.TBLODEMETUR.ODEMETURU,
                                        x.TARIHT,
                                        x.ODENENT
                                    };

                    // DataGridView'e veriyi bağlama
                    dataGridView2.DataSource = odemeleri.OrderByDescending(x => x.TARIHT).ToList();

                    // Toplam hesaplama
                    if (odemeleri.Count() > 0)
                    {
                        lbltoplam.Text = odemeleri.Sum(x => x.ODENENT).ToString();
                        lbltoplam.Text = string.Format("{0:N0}", Convert.ToDouble(lbltoplam.Text)) + "  ₺";
                    }
                    else
                    {
                        lbltoplam.Text = "";
                    }

                }

                else
                {
                    var odemeleri = from x in db.TBLPERSONELODEMET
                                    where  (x.TBLPERSONEL.ADI.ToLower().Contains(maasara.Text.ToLower())
                                 || x.TBLPERSONEL.SOYADI.ToLower().Contains(maasara.Text.ToLower())) //dışarı aktarılan personel id sini filtreledi
                                    select new
                                    {
                                        x.PERODEMEIDT,
                                        x.TBLPERSONEL.ADI,
                                        x.TBLPERSONEL.SOYADI,
                                        x.TBLODEMETUR.ODEMETURU,
                                        x.TARIHT,
                                        x.ODENENT
                                    };
                    dataGridView2.DataSource = odemeleri.OrderByDescending(x => x.TARIHT).ToList();

                    if (odemeleri.Count() > 0)
                    {
                        lbltoplam.Text = odemeleri.Sum(x => x.ODENENT).ToString();
                        lbltoplam.Text = string.Format("{0:N0}", Convert.ToDouble(lbltoplam.Text)) + "  ₺";
                    }
                    else
                    {
                        lbltoplam.Text = "";
                    }

                }
                
            }
            else
            {// eğer texbox içine yazılmaz ise bura

                if (perolanolmayanfiltreaktar == 1 || perolanolmayanfiltreaktar == 2)
                {
                    var odemeleri = from x in db.TBLPERSONELODEMET
                                    where x.TBLPERSONEL.DURUM == perolanolmayantruefalseaktar2 //dışarı aktarılan personel id sini filtreledi
                                    select new
                                    {
                                        x.PERODEMEIDT,
                                        x.TBLPERSONEL.ADI,
                                        x.TBLPERSONEL.SOYADI,
                                        x.TBLODEMETUR.ODEMETURU,
                                        x.TARIHT,
                                        x.ODENENT
                                    };
                    dataGridView2.DataSource = odemeleri.OrderByDescending(x => x.TARIHT).ToList();

                    if (odemeleri.Count() > 0)
                    {
                        lbltoplam.Text = odemeleri.Sum(x => x.ODENENT).ToString();
                        lbltoplam.Text = string.Format("{0:N0}", Convert.ToDouble(lbltoplam.Text)) + "  ₺";
                    }
                    else
                    {
                        lbltoplam.Text = "";
                    }

                }

                else
                {
                    var odemeleri = from x in db.TBLPERSONELODEMET
                                    select new
                                    {
                                        x.PERODEMEIDT,
                                        x.TBLPERSONEL.ADI,
                                        x.TBLPERSONEL.SOYADI,
                                        x.TBLODEMETUR.ODEMETURU,
                                        x.TARIHT,
                                        x.ODENENT
                                    };
                    dataGridView2.DataSource = odemeleri.OrderByDescending(x => x.TARIHT).ToList();

                    if (odemeleri.Count() > 0)
                    {
                        lbltoplam.Text = odemeleri.Sum(x => x.ODENENT).ToString();
                        lbltoplam.Text = string.Format("{0:N0}", Convert.ToDouble(lbltoplam.Text)) + "  ₺";
                    }
                    else
                    {
                        lbltoplam.Text = "";
                    }
                }
            }
            */
            FilterData();
        }

        private void FilterData()//////////////////////
        {
            // TextBox'tan alınan metni al
            string searchText = maasara.Text.ToLower();

            // Eğer TextBox boşsa, tüm kayıtları al
            if (string.IsNullOrEmpty(searchText))
            {
                var odemeleri = from x in db.TBLPERSONELODEMET
                                select new
                                {
                                    x.PERODEMEIDT,
                                    x.TBLPERSONEL.ADI,
                                    x.TBLPERSONEL.SOYADI,
                                    x.TBLODEMETUR.ODEMETURU,
                                    x.TARIHT,
                                    x.ODENENT
                                };

                dataGridView2.DataSource = odemeleri.OrderByDescending(x => x.TARIHT).ToList();
                if (odemeleri.Count() > 0)
                {
                    lbltoplam.Text = odemeleri.Sum(x => x.ODENENT).ToString();
                    lbltoplam.Text = string.Format("{0:N0}", Convert.ToDouble(lbltoplam.Text)) + "  ₺";
                }
                else
                {
                    lbltoplam.Text = "";
                }
            }
            else
            {
                // TextBox boş değilse, isimle filtreleme
                var odemeleri = from x in db.TBLPERSONELODEMET
                                where x.TBLPERSONEL.ADI.ToLower().Contains(searchText) ||
                                      x.TBLPERSONEL.SOYADI.ToLower().Contains(searchText)
                                select new
                                {
                                    x.PERODEMEIDT,
                                    x.TBLPERSONEL.ADI,
                                    x.TBLPERSONEL.SOYADI,
                                    x.TBLODEMETUR.ODEMETURU,
                                    x.TARIHT,
                                    x.ODENENT
                                };

                dataGridView2.DataSource = odemeleri.OrderByDescending(x => x.TARIHT).ToList();
                if (odemeleri.Count() > 0)
                {
                    lbltoplam.Text = odemeleri.Sum(x => x.ODENENT).ToString();
                    lbltoplam.Text = string.Format("{0:N0}", Convert.ToDouble(lbltoplam.Text)) + "  ₺";
                }
                else
                {
                    lbltoplam.Text = "";
                }
            }
        }
        /////////////////////////////////////////////////////////

        private void rbolanlist2_CheckedChanged(object sender, EventArgs e)
        {
            perolanolmayanfiltreaktar2 = 1;
            egerfiltre();
            maasgetir();
        }

        private void rbolmayanlist2_CheckedChanged(object sender, EventArgs e)
        {
            perolanolmayanfiltreaktar2 = 2;
            egerfiltre();
            maasgetir(); 
        }

        private void egerfiltre()
        {
            if (perolanolmayanfiltreaktar2 == 1)
            {
                perolanolmayantruefalseaktar2 = true;
            }
            if (perolanolmayanfiltreaktar2 == 2)
            {
                perolanolmayantruefalseaktar2 = false;
            }
        }
        private void btntumolanlist2_Click(object sender, EventArgs e)
        {
            rbolanlist2.Checked = false;
            rbolmayanlist2.Checked = false;
            perolanolmayanfiltreaktar = 0; //0 tüm persnellerin maaşını filtreleyeceğini anlatır
            var odemeleri = from x in db.TBLPERSONELODEMET
                          //  where x.PERIDT == perfiltreaktar //dışarı aktarılan personel id sini filtreledi
                            select new
                            {
                                x.PERODEMEIDT,
                                x.TBLPERSONEL.ADI,
                                x.TBLPERSONEL.SOYADI,
                                x.TBLODEMETUR.ODEMETURU,
                                x.TARIHT,
                                x.ODENENT
                            };
            dataGridView2.DataSource = odemeleri.OrderByDescending(x => x.TARIHT).ToList();

            if (odemeleri.Count() > 0)
            {
                lbltoplam.Text = odemeleri.Sum(x => x.ODENENT).ToString();
                lbltoplam.Text = string.Format("{0:N0}", Convert.ToDouble(lbltoplam.Text)) + "  ₺";
            }
            else
            {
                lbltoplam.Text = "";
            }
        }

        private void maasgetir()
        {
            var odemeleri = from x in db.TBLPERSONELODEMET
                            where x.TBLPERSONEL.DURUM==perolanolmayantruefalseaktar2 //dışarı aktarılan personel id sini filtreledi
                            select new
                            {
                                x.PERODEMEIDT,
                                x.TBLPERSONEL.ADI,
                                x.TBLPERSONEL.SOYADI,
                                x.TBLODEMETUR.ODEMETURU,
                                x.TARIHT,
                                x.ODENENT
                            };
            dataGridView2.DataSource = odemeleri.OrderByDescending(x => x.TARIHT).ToList();

            if (odemeleri.Count() > 0)
            {
                lbltoplam.Text = odemeleri.Sum(x => x.ODENENT).ToString();
                lbltoplam.Text = string.Format("{0:N0}", Convert.ToDouble(lbltoplam.Text)) + "  ₺";
            }
            else
            {
                lbltoplam.Text = "";
            }
        }

        private void btnmaasara_Click(object sender, EventArgs e)
        {
            Filtredate();
        }

        private void Filtredate()
        {
            // Seçilen tarihleri al
            DateTime startDate = dateTimePicker3.Value.Date; // Başlangıç tarihi
            DateTime endDate = dateTimePicker4.Value.Date;   // Bitiş tarihi

            // Eğer başlangıç tarihi, bitiş tarihinden sonra ise bir hata mesajı gösterebilirsiniz
            if (startDate > endDate)
            {
                MessageBox.Show("Başlangıç tarihi, bitiş tarihinden sonra olamaz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Tarih aralığına göre filtreleme
            var odemeleri = from x in db.TBLPERSONELODEMET
                            where x.TARIHT >= startDate && x.TARIHT <= endDate
                            select new
                            {
                                x.PERODEMEIDT,
                                x.TBLPERSONEL.ADI,
                                x.TBLPERSONEL.SOYADI,
                                x.TBLODEMETUR.ODEMETURU,
                                x.TARIHT,
                                x.ODENENT
                            };

            // DataGridView'e veriyi bağlama
            dataGridView2.DataSource = odemeleri.OrderByDescending(x => x.TARIHT).ToList();

            // Toplam hesaplama
            if (odemeleri.Count() > 0)
            {
                lbltoplam.Text = odemeleri.Sum(x => x.ODENENT).ToString();
                lbltoplam.Text = string.Format("{0:N0}", Convert.ToDouble(lbltoplam.Text)) + "  ₺";
            }
            else
            {
                lbltoplam.Text = "";
            }
        }

    }
}
