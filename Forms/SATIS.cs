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
    public partial class SATIS : Form
    {
        public SATIS()
        {
            InitializeComponent();
        }

        A101VTEntities db = new A101VTEntities();
        int AktifID = 0;
        private void SATIS_Load(object sender, EventArgs e)
        {
            urungetir();
            musterigetir();

            if (db.TBLMUSTERI.Count() > 0)
            {
                int ilkkayitID = int.Parse(dataGridView2.Rows[0].Cells[0].Value.ToString());

                var ilkkayit = db.TBLMUSTERI.Find(ilkkayitID);

                AktifID = ilkkayitID;
              //  borcodemegetir(AktifID);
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
                             // /*  DURUM =*/ x.DURUM /*== false ? "Ödenmedi" : "Ödendi"*/
                           };

            dataGridView2.DataSource = ceksenet.OrderByDescending(x => x.MUSTERIID).ToList();

            dataGridView2.Font = new Font("verdana", 12, FontStyle.Bold);

            dataGridView2.Columns[0].Width = 75;

            dataGridView2.Columns[0].Visible = false;
            dataGridView2.Columns[1].HeaderText = "Adı";
            dataGridView2.Columns[2].HeaderText = "Soyadı";
            dataGridView2.Columns[3].HeaderText = "Telefon";
            dataGridView2.Columns[4].HeaderText = "Adres";
        }
        private void urungetir()
        {

            var personeller = from x in db.URUNLER
                              select new
                              {
                                  x.URUNID,
                                  x.URUNADI,
                                  x.SATISFIYATI,
                                  x.MIKTAR,
                                  x.MARKA,
                                  x.TBLFIRMALAR.FIRMAADI

                              };

            dataGridView1.DataSource = personeller.OrderByDescending(x => x.URUNID).ToList();

            dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

            dataGridView1.Columns[0].Width = 75;

            dataGridView1.Columns[0].Visible = false;
            dataGridView1.Columns[1].HeaderText = "Ürün";
            dataGridView1.Columns[2].HeaderText = "Fiyat";
            dataGridView1.Columns[3].HeaderText = "Adet";
            dataGridView1.Columns[4].HeaderText = "Marka";
            dataGridView1.Columns[5].HeaderText = "Firma";
        }

        int sayac = 0;
        bool varmi = false;
        int indis;
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

                if (listView1.Items.Count == 0)//atılan ilk ürünse
                {
                    int secilenurun = dataGridView1.SelectedCells[0].RowIndex;
                    sayac = listView1.Items.Count;
                    listView1.Items.Add(dataGridView1.Rows[secilenurun].Cells[1].Value.ToString()); //ürünadı
                    listView1.Items[sayac].SubItems.Add(dataGridView1.Rows[secilenurun].Cells[2].Value.ToString());//fiyat
                    listView1.Items[sayac].SubItems.Add(dataGridView1.Rows[secilenurun].Cells[0].Value.ToString());//id

                    listView1.Items[sayac].SubItems.Add("1");//1
                    sayac++;


                }
                else //adisyondaki ilk ürün değilse atılan ürün kontrol edilecek
                {
                    int secilen = dataGridView1.SelectedCells[0].RowIndex;
                    int secilenurunID = Convert.ToInt32(dataGridView1.Rows[secilen].Cells[0].Value.ToString());

                    //bu ürün daha önce eklenmiş mi
                    for (int i = 0; i < listView1.Items.Count; i++)
                    {
                        if (Convert.ToInt32(listView1.Items[i].SubItems[2].Text) == secilenurunID)
                        {
                            varmi = true;
                            indis = i;
                            break;
                        }
                        else
                        {
                            varmi = false;
                        }
                    }

                    if (varmi == true) //olan üründen eklendiyse adeti 1 arttır
                    {
                        int adet = int.Parse(listView1.Items[indis].SubItems[3].Text);
                        listView1.Items[indis].SubItems[3].Text = "" + (adet + 1);
                    }
                    else //eğer ilk defa ekleniyorsa
                    {
                        sayac = listView1.Items.Count;

                        listView1.Items.Add(dataGridView1.Rows[secilen].Cells[1].Value.ToString()); //ürünadı
                        listView1.Items[sayac].SubItems.Add(dataGridView1.Rows[secilen].Cells[2].Value.ToString());//fiyat
                        listView1.Items[sayac].SubItems.Add(dataGridView1.Rows[secilen].Cells[0].Value.ToString());//id

                        listView1.Items[sayac].SubItems.Add("1");//1
                        sayac++;
                    }
                }
            
        }

        private void btnsipariskaydet_Click(object sender, EventArgs e)
        {
                TBLADISYON ya = new TBLADISYON();
                ya.SERVISTURNO = 2;
                ya.PERSONELID = 5;
                ya.MUSTERIID = AktifID;
                ya.TARIH = Convert.ToDateTime(DateTime.Now.ToShortDateString());
                ya.DURUM = false;
                db.TBLADISYON.Add(ya);
                db.SaveChanges();

                // bu adisyondaki ürünler satış tablosuna kaydedilmeli. bunun için son adisyon kaydının id sine ihtiyaç var

                var sonadisyon = db.TBLADISYON.OrderByDescending(x => x.ADISYONID).FirstOrDefault();

                int sonadisyonID = sonadisyon.ADISYONID;

                //şimdi listviewdekiler satış tablosuna kaydedelim

                if (listView1.Items.Count > 0) //sipariş verildiyse
                {
                    for (int i = 0; i < listView1.Items.Count; i++)
                    {
                        TBLSATIS ys = new TBLSATIS();
                        ys.ADISYON = sonadisyonID;
                        ys.URUNID = int.Parse(listView1.Items[i].SubItems[2].Text);
                        ys.ADET = int.Parse(listView1.Items[i].SubItems[3].Text);
                        ys.DURUM = false;
                        db.TBLSATIS.Add(ys);
                        db.SaveChanges();
                    }
                    MessageBox.Show("Paket siparişiniz kaydedildi. lütfen ödemeye geçiniz");
                    listView1.Items.Clear();
                    //3- bu paket sipariş özeti listelensin

                    var bupakettekisiparisler = (from x in db.TBLSATIS
                                                 where x.ADISYON == sonadisyonID
                                                 select new
                                                 {
                                                     x.ID,
                                                     x.URUNLER.URUNADI,
                                                     fiyat = x.URUNLER.SATISFIYATI,
                                                     x.ADET,
                                                     x.ADISYON,
                                                     Ara_Toplam = x.URUNLER.SATISFIYATI * x.ADET
                                                 });
                    dataGridView3.DataSource = bupakettekisiparisler.ToList();
                    dataGridView3.Columns[0].Visible = false;
                    dataGridView3.Columns[1].HeaderText = "Ürün";
                    dataGridView3.Columns[2].HeaderText = "Fiyat";
                    dataGridView3.Columns[3].HeaderText = "Adet";
                    dataGridView3.Columns[4].HeaderText = "Adisyon";
                    dataGridView3.Columns[5].HeaderText = "Toplam";

                // Kayıt varsa, toplam fiyatı hesapla
                if (bupakettekisiparisler.Any()) // Kayıt varsa
                {
                    lblaratoplam.Text = bupakettekisiparisler.Sum(x => x.Ara_Toplam).ToString();
                    lbltoplamfiyat.Text = (Convert.ToDecimal(lblaratoplam.Text) - Convert.ToDecimal(textBox1.Text)).ToString();
                }
                else // Kayıt yoksa
                {
                    lblaratoplam.Text = "0"; // veya istediğiniz bir varsayılan değer
                    lbltoplamfiyat.Text = (0 - Convert.ToDecimal(textBox1.Text)).ToString(); // veya istediğiniz bir varsayılan değer
                }
                lbladisyonID.Text = sonadisyonID.ToString();
                }/*
            }*/
        }

       
        
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (textBox1.Text != "") //ödenmemiş adisyon var ise
            {
                lbltoplamfiyat.Text = (Convert.ToDecimal(lblaratoplam.Text) - Convert.ToDecimal(textBox1.Text)).ToString();
            }
        }

        public void hesapode(int odemeturno)
        {
            //1-hesapödeme tablosuna kaydedilecek
            TBLHESAPODEME yh = new TBLHESAPODEME();
            yh.ADISYONID = null; //int.Parse(lbladisyonID.Text);
            yh.ODEMETURID = odemeturno;
            yh.ARATOPLAM = Convert.ToDecimal(lblaratoplam.Text);
            yh.KDVTUTAR = 0;
            yh.INDIRIM = Convert.ToDecimal(textBox1.Text);
            yh.TOPLAMTUTAR = Convert.ToDecimal(lbltoplamfiyat.Text);
            yh.TARIH = Convert.ToDateTime(DateTime.Now.ToShortDateString());
            yh.MUSTERIID = int.Parse(lblmusterino.Text);
            yh.DURUM = true;
            db.TBLHESAPODEME.Add(yh);
            db.SaveChanges();

            TBLKASA yg = new TBLKASA();
            yg.ACIKLAMA = "Müşteriye " + lbltoplamfiyat.Text + " tutarında satış yapıldı";
            yg.TUR = true;
            yg.TARIH = Convert.ToDateTime(DateTime.Now.ToShortDateString());
            yg.TUTAR = Convert.ToDecimal(lblaratoplam.Text);
            yg.GELIRGIDERTURU = 6;
            db.TBLKASA.Add(yg);
            db.SaveChanges();

        }

        private void btnnakit_Click(object sender, EventArgs e)
        {
            /*//eğer masa sipariş ödeniyorsa
            if (lblsiparistur.Text != "Market") //o zaman masa siparişidir
            {
                //1-hesap ödeme tablosuna kaydet
                hesapode(1);

                //2-masanın durumu b olarak değişmeli
                int masano = int.Parse(lblmasano.Text);
                var masabul = db.TBLMASA.Where(x => x.MASAID == masano).FirstOrDefault();
                masabul.DURUM = "B";
                db.SaveChanges();
                int adisyonid = int.Parse(lbladisyonID.Text);
                //3-adisyonun durumu true olarak değişmeli (ödendi)
                var adisyonbul = db.TBLADISYON.Where(x => x.ADISYONID == adisyonid).FirstOrDefault();
                adisyonbul.DURUM = true;
                db.SaveChanges();
                MessageBox.Show(lblmasano.Text + ". Masanın Ödemesi Yapıldı!");
            }
            else //paket sipariş ise
            {*/
                //1-hesap ödeme tablosuna kaydet
                hesapode(1);
            //2-adisyonun durumu true olarak değişmeli (ödendi)
            try
            {  int adisyonidd = int.Parse(lbladisyonID.Text);
                var adisyonbul = db.TBLADISYON.Where(x => x.ADISYONID == adisyonidd).FirstOrDefault();
                adisyonbul.DURUM = true;
                db.SaveChanges();
                MessageBox.Show("Sipariş Ödemesi Yapıldı!");

            }
            catch (Exception)
            {
                 int musiddd = int.Parse(lblmusterino.Text);
                var adisyonbul = db.TBLADISYON.Where(x => x.MUSTERIID == musiddd && x.DURUM==false).FirstOrDefault();
                adisyonbul.DURUM = true;
                db.SaveChanges();
                MessageBox.Show("Sipariş Ödemesi Yapıldı!");
            }
              
            /* }*//*
            //3- bu paket sipariş özeti listelensin
            var bupakettekisiparisler = (from x in db.TBLSATIS
                                         where x.ADISYON == int.Parse(lbladisyonID.Text)
                                         select new
                                         {
                                             x.ID,
                                             x.URUNLER.URUNADI,
                                             fiyat = x.URUNLER.SATISFIYATI,
                                             x.ADET,
                                             x.ADISYON,
                                             Ara_Toplam = x.URUNLER.SATISFIYATI * x.ADET
                                         });
            dataGridView3.DataSource = bupakettekisiparisler.ToList();
            lblaratoplam.Text = bupakettekisiparisler.Sum(x => x.Ara_Toplam).ToString();
            lbltoplamfiyat.Text = (Convert.ToDecimal(lblaratoplam.Text) - Convert.ToDecimal(textBox1.Text)).ToString();
            lbladisyonID.Text = int.Parse(lbladisyonID.Text).ToString();*/
        }

        private void dataGridView3_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                if (e.Button == MouseButtons.Right)
                {//bu siparişin tbl satışlar tablosundan silinmesi gerekir
                    var secilensatirid = dataGridView3.Rows[e.RowIndex].Cells[0].Value;
                    if (secilensatirid != null)
                    {
                        int id = Convert.ToInt32(secilensatirid);

                        var bulkayit = db.TBLSATIS.Find(id);

                        DialogResult cevap = MessageBox.Show("Bu kayıt silinsinsin mi", "SİPARİŞ SİL", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (cevap == DialogResult.Yes)
                        {
                            db.TBLSATIS.Remove(bulkayit);
                            db.SaveChanges();
                            MessageBox.Show("Kayıt Silindi");

                            masasiparisgetir(Convert.ToInt32(lblmusterino.Text));
                        }

                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        public void masasiparisgetir(int masano)
        {
            //bu masanın ödenmemiş adisyonu var mı
            var adisyonbul = db.TBLADISYON.Where(x => x.MUSTERIID == masano && x.DURUM == false).FirstOrDefault();

            int buadisyonID = adisyonbul.ADISYONID;
            if (adisyonbul != null) //ödenmemiş adisyon var ise
            {
                //o zaman bu adisyondaki ürünleri listele
                var dahaoncekisiparisleri = from x in db.TBLSATIS
                                            where x.ADISYON == buadisyonID
                                            select new
                                            {
                                                x.ID,
                                                x.URUNLER.URUNADI,
                                                fiyat = x.URUNLER.SATISFIYATI,
                                                x.ADET,
                                                x.ADISYON,
                                                Ara_Toplam = x.URUNLER.SATISFIYATI * x.ADET
                                            };
                dataGridView3.DataSource = dahaoncekisiparisleri.ToList();
                dataGridView3.Columns[0].Visible = false;
                dataGridView3.Columns[1].HeaderText = "Ürün";
                dataGridView3.Columns[2].HeaderText = "Fiyat";
                dataGridView3.Columns[3].HeaderText = "Adet";
                dataGridView3.Columns[4].HeaderText = "Adisyon";
                dataGridView3.Columns[5].HeaderText = "Toplam";

                // Kayıt varsa, toplam fiyatı hesapla
                if (dahaoncekisiparisleri.Any()) // Kayıt varsa
            {
                lblaratoplam.Text = dahaoncekisiparisleri.Sum(x => x.Ara_Toplam).ToString();
                lbltoplamfiyat.Text = (Convert.ToDecimal(lblaratoplam.Text) - Convert.ToDecimal(textBox1.Text)).ToString();
            }
            else // Kayıt yoksa
            {
                lblaratoplam.Text = "0"; // veya istediğiniz bir varsayılan değer
                lbltoplamfiyat.Text = (0 - Convert.ToDecimal(textBox1.Text)).ToString(); // veya istediğiniz bir varsayılan değer
            }
                dataGridView3.Columns[0].Width = 70;
                dataGridView3.Columns[1].Width = 120;
                lbladisyonID.Text = buadisyonID.ToString();
            }
        }

        private void btnnakitkart(object sender, EventArgs e)
        {

            //eğer masa sipariş ödeniyorsa
            if (lblmusterino.Text != "999") //masa sipariş
            {
                //1-hesap ödeme tablosuna kaydet

                decimal odeneceknakit = Convert.ToDecimal(Microsoft.VisualBasic.Interaction.InputBox("Ödenecek Nakit Miktarı Gir"));


                //1-hesapödeme tablosuna kaydedilecek
                TBLHESAPODEME yh = new TBLHESAPODEME();
                yh.ADISYONID = int.Parse(lbladisyonID.Text);
                yh.ODEMETURID = 3;
                yh.ARATOPLAM = Convert.ToDecimal(lblaratoplam.Text);
                yh.KDVTUTAR = 0;
                yh.INDIRIM = Convert.ToDecimal(textBox1.Text);
                yh.TOPLAMTUTAR = odeneceknakit;
                yh.TARIH = Convert.ToDateTime(DateTime.Now.ToShortDateString());
                yh.MUSTERIID = int.Parse(lblmusterino.Text);
                yh.DURUM = true;
                db.TBLHESAPODEME.Add(yh);
                db.SaveChanges();

                //1-hesapödeme tablosuna kaydedilecek
                TBLHESAPODEME yh2 = new TBLHESAPODEME();
                yh2.ADISYONID = int.Parse(lbladisyonID.Text);
                yh2.ODEMETURID = 3;
                yh2.ARATOPLAM = Convert.ToDecimal(lblaratoplam.Text);
                yh2.KDVTUTAR = 0;
                yh2.INDIRIM = Convert.ToDecimal(textBox1.Text);
                yh2.TOPLAMTUTAR = Convert.ToDecimal(lbltoplamfiyat.Text) - odeneceknakit;
                yh2.TARIH = Convert.ToDateTime(DateTime.Now.ToShortDateString());
                yh2.MUSTERIID = int.Parse(lblmusterino.Text);
                yh2.DURUM = true;
                db.TBLHESAPODEME.Add(yh2);
                db.SaveChanges();

                int adisyonid = int.Parse(lbladisyonID.Text);
                //3-adisyonun durumu true olarak değişmeli (ödendi)
                var adisyonbul = db.TBLADISYON.Where(x => x.ADISYONID == adisyonid).FirstOrDefault();
                adisyonbul.DURUM = true;
                db.SaveChanges();
                MessageBox.Show(lblmusterino.Text + ". Ödemesi Yapıldı!");
            }
            else //paket sipariş ise
            {
                //1-hesap ödeme tablosuna kaydet

                decimal odeneceknakit = Convert.ToDecimal(Microsoft.VisualBasic.Interaction.InputBox("Ödenecek Nakit Miktarı Gir"));


                //1-hesapödeme tablosuna kaydedilecek
                TBLHESAPODEME yh = new TBLHESAPODEME();
                yh.ADISYONID = int.Parse(lbladisyonID.Text);
                yh.ODEMETURID = 3;
                yh.ARATOPLAM = Convert.ToDecimal(lblaratoplam.Text);
                yh.KDVTUTAR = 0;
                yh.INDIRIM = Convert.ToDecimal(textBox1.Text);
                yh.TOPLAMTUTAR = odeneceknakit;
                yh.TARIH = Convert.ToDateTime(DateTime.Now.ToShortDateString());
                yh.MUSTERIID = int.Parse(lblmusterino.Text);
                yh.DURUM = true;
                db.TBLHESAPODEME.Add(yh);
                db.SaveChanges();

                //1-hesapödeme tablosuna kaydedilecek
                TBLHESAPODEME yh2 = new TBLHESAPODEME();
                yh2.ADISYONID = int.Parse(lbladisyonID.Text);
                yh2.ODEMETURID = 3;
                yh2.ARATOPLAM = Convert.ToDecimal(lblaratoplam.Text);
                yh2.KDVTUTAR = 0;
                yh2.INDIRIM = Convert.ToDecimal(textBox1.Text);
                yh2.TOPLAMTUTAR = Convert.ToDecimal(lbltoplamfiyat.Text) - odeneceknakit;
                yh2.TARIH = Convert.ToDateTime(DateTime.Now.ToShortDateString());
                yh2.MUSTERIID = int.Parse(lblmusterino.Text);
                yh2.DURUM = true;
                db.TBLHESAPODEME.Add(yh2);
                db.SaveChanges();

                //2-adisyonun durumu true olarak değişmeli (ödendi)
                int adisyonidd = int.Parse(lbladisyonID.Text);
                var adisyonbul = db.TBLADISYON.Where(x => x.ADISYONID == adisyonidd).FirstOrDefault();
                adisyonbul.DURUM = true;
                db.SaveChanges();
                MessageBox.Show(lblmusterino.Text + ".Sipariş Ödemesi Yapıldı!");
            }

            /*
            FormOdeme f = new FormOdeme();
            f.gelenmasano = Convert.ToInt32(lblmasano.Text);
            f.gelenadisyonid = Convert.ToInt32(lbladisyonID.Text);
            f.gelentutar = Convert.ToInt32(lbltoplamfiyat.Text);
            f.ShowDialog();*/
        }
        int UluslararasiDepID;
        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            int satirno = dataGridView2.SelectedCells[0].RowIndex;

            int DepID = int.Parse(dataGridView2.Rows[satirno].Cells[0].Value.ToString());
            UluslararasiDepID = int.Parse(dataGridView2.Rows[satirno].Cells[0].Value.ToString());
            lblmusterino.Text = DepID.ToString();


            var hangimusteri = db.TBLMUSTERI.Find(DepID);
            AktifID = DepID;

            //bu masanın ödenmemiş adisyonu var mı
            var adisyonbul = db.TBLADISYON.Where(x => x.MUSTERIID == AktifID && x.DURUM==false).FirstOrDefault();

            
            if (adisyonbul != null) //ödenmemiş adisyon var ise
            {/*int buadisyonID = adisyonbul.ADISYONID;
                //o zaman bu adisyondaki ürünleri listele
                var dahaoncekisiparisleri = from x in db.TBLSATIS
                                            where x.ADISYON == buadisyonID
                                            select new
                                            {
                                                x.ID,
                                                x.URUNLER.URUNADI,
                                                fiyat = x.URUNLER.SATISFIYATI,
                                                x.ADET,
                                                x.ADISYON,
                                                Ara_Toplam = x.URUNLER.SATISFIYATI * x.ADET
                                            };
                dataGridView3.DataSource = dahaoncekisiparisleri.ToList();

                if (dahaoncekisiparisleri.Count() > 0)
                {
                    lblaratoplam.Text = dahaoncekisiparisleri.Sum(x => x.Ara_Toplam).ToString();
                    lbltoplamfiyat.Text = (Convert.ToDecimal(lblaratoplam.Text) - Convert.ToDecimal(textBox1.Text)).ToString();
                }
                        dataGridView3.Columns[0].Width = 70;
                dataGridView3.Columns[1].Width = 120;
                lbladisyonID.Text = buadisyonID.ToString();*/
                var bupakettekisiparisler = (from x in db.TBLSATIS
                                             where x.TBLADISYON.MUSTERIID == DepID && x.TBLADISYON.DURUM == false
                                             select new
                                             {
                                                 x.ID,
                                                 x.URUNLER.URUNADI,
                                                 fiyat = x.URUNLER.SATISFIYATI,
                                                 x.ADET,
                                                 x.ADISYON,
                                                 Ara_Toplam = x.URUNLER.SATISFIYATI * x.ADET,
                                                  DURUM = x.DURUM == false ? "Ödenmedi" : "Ödendi"
                                             });
                dataGridView3.DataSource = bupakettekisiparisler.ToList();
                dataGridView3.Columns[0].Visible = false;
                dataGridView3.Columns[1].HeaderText = "Ürün";
                dataGridView3.Columns[2].HeaderText = "Fiyat";
                dataGridView3.Columns[3].HeaderText = "Adet";
                dataGridView3.Columns[4].HeaderText = "Adisyon";
                dataGridView3.Columns[5].HeaderText = "Toplam";
                if (bupakettekisiparisler.Count() > 0)
                {
                    lblaratoplam.Text = bupakettekisiparisler.Sum(x => x.Ara_Toplam).ToString();
                    lbltoplamfiyat.Text = (Convert.ToDecimal(lblaratoplam.Text) - Convert.ToDecimal(textBox1.Text)).ToString();
                }
            }
            else
            {
                var bupakettekisiparisler = (from x in db.TBLSATIS
                                             where x.TBLADISYON.MUSTERIID == DepID && x.TBLADISYON.DURUM == false
                                             select new
                                             {
                                                 x.ID,
                                                 x.URUNLER.URUNADI,
                                                 fiyat = x.URUNLER.SATISFIYATI,
                                                 x.ADET,
                                                 x.ADISYON,
                                                 Ara_Toplam = x.URUNLER.SATISFIYATI * x.ADET,
                                                  DURUM = x.DURUM == false ? "Ödenmedi" : "Ödendi"
                                             });
                dataGridView3.DataSource = bupakettekisiparisler.ToList();
                dataGridView3.Columns[0].Visible = false;
                dataGridView3.Columns[1].HeaderText = "Ürün";
                dataGridView3.Columns[2].HeaderText = "Fiyat";
                dataGridView3.Columns[3].HeaderText = "Adet";
                dataGridView3.Columns[4].HeaderText = "Adisyon";
                dataGridView3.Columns[5].HeaderText = "Toplam";
                if (bupakettekisiparisler.Count() > 0)
                {
                    lblaratoplam.Text = bupakettekisiparisler.Sum(x => x.Ara_Toplam).ToString();
                    lbltoplamfiyat.Text = (Convert.ToDecimal(lblaratoplam.Text) - Convert.ToDecimal(textBox1.Text)).ToString();
                }
            }

            
            //lbladisyonID.Text = sonadisyonID.ToString();
            // odemearaID = DepID;
            // borcodemegetir(AktifID);
        }


        private void urunsilToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //seçilen satır var mı
            if (listView1.SelectedItems.Count > 0)
            {
                //seçili öğeyi al
                ListViewItem secilen = listView1.SelectedItems[0];

                //seçilen öğeyi sil
                listView1.Items.Remove(secilen);
            }
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            var bupakettekisiparisler = (from x in db.TBLSATIS
                                         where x.TBLADISYON.MUSTERIID == UluslararasiDepID && x.TBLADISYON.DURUM == true
                                         select new
                                         {
                                             x.ID,
                                             x.URUNLER.URUNADI,
                                             fiyat = x.URUNLER.SATISFIYATI,
                                             x.ADET,
                                             x.ADISYON,
                                             Ara_Toplam = x.URUNLER.SATISFIYATI * x.ADET,
                                            // DURUM = x.DURUM == false ? "Ödenmedi" : "Ödendi"
                                         });
            dataGridView3.DataSource = bupakettekisiparisler.ToList();
            dataGridView3.Columns[0].Visible = false;
            dataGridView3.Columns[1].HeaderText = "Ürün";
            dataGridView3.Columns[2].HeaderText = "Fiyat";
            dataGridView3.Columns[3].HeaderText = "Adet";
            dataGridView3.Columns[4].HeaderText = "Adisyon";
            dataGridView3.Columns[5].HeaderText = "Toplam";
            // Kayıt varsa, toplam fiyatı hesapla
            if (bupakettekisiparisler.Any()) // Kayıt varsa
            {
                lblaratoplam.Text = bupakettekisiparisler.Sum(x => x.Ara_Toplam).ToString();
                lbltoplamfiyat.Text = (Convert.ToDecimal(lblaratoplam.Text) - Convert.ToDecimal(textBox1.Text)).ToString();
            }
            else // Kayıt yoksa
            {
                lblaratoplam.Text = "0"; // veya istediğiniz bir varsayılan değer
                lbltoplamfiyat.Text = (0 - Convert.ToDecimal(textBox1.Text)).ToString(); // veya istediğiniz bir varsayılan değer
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            if (textBox2.Text != "")
            {
                var ceksenet = from x in db.TBLMUSTERI
                               where x.MUSTERIADI.Contains(textBox2.Text) || x.MUSTERISOYADI.Contains(textBox2.Text)
                               //where x.DURUM == true
                               select new
                               {
                                   x.MUSTERIID,
                                   x.MUSTERIADI,
                                   x.MUSTERISOYADI,
                                   x.TELEFON,
                                   x.ADRES,
                                   /*  DURUM = */
                                  // x.DURUM /*== false ? "Ödenmedi" : "Ödendi"*/
                               };

                dataGridView2.DataSource = ceksenet.OrderByDescending(x => x.MUSTERIID).ToList();

                dataGridView2.Font = new Font("verdana", 12, FontStyle.Bold);

                dataGridView2.Columns[0].Width = 75;

                dataGridView2.Columns[0].HeaderText = "ID";
            }
            else
            {
                musterigetir();
            }
        }
        private void urunara_TextChanged(object sender, EventArgs e)
        {
            if (urunara.Text != "")
            {
                var personeller = from x in db.URUNLER
                                  where x.URUNADI.Contains(urunara.Text) || x.MARKA.Contains(urunara.Text)
                                  select new
                                  {
                                      x.URUNID,
                                      x.URUNADI,
                                      x.SATISFIYATI,
                                      x.MIKTAR,
                                      x.MARKA,
                                      x.FIRMA

                                  };

                dataGridView1.DataSource = personeller.OrderByDescending(x => x.URUNID).ToList();

                dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

                dataGridView1.Columns[0].Width = 75;

                dataGridView1.Columns[0].HeaderText = "ID";
            }
            else
            {
                urungetir();
            }
        }

        private void radioButton6_CheckedChanged(object sender, EventArgs e)
        {
            var bupakettekisiparisler = (from x in db.TBLSATIS
                                         where x.TBLADISYON.MUSTERIID == UluslararasiDepID && x.TBLADISYON.DURUM == false
                                         select new
                                         {
                                             x.ID,
                                             x.URUNLER.URUNADI,
                                             fiyat = x.URUNLER.SATISFIYATI,
                                             x.ADET,
                                             x.ADISYON,
                                             Ara_Toplam = x.URUNLER.SATISFIYATI * x.ADET,
                                            // DURUM = x.DURUM == false ? "Ödenmedi" : "Ödendi"
                                         });
            dataGridView3.DataSource = bupakettekisiparisler.ToList();
            dataGridView3.Columns[0].Visible = false;
            dataGridView3.Columns[1].HeaderText = "Ürün";
            dataGridView3.Columns[2].HeaderText = "Fiyat";
            dataGridView3.Columns[3].HeaderText = "Adet";
            dataGridView3.Columns[4].HeaderText = "Adisyon";
            dataGridView3.Columns[5].HeaderText = "Toplam";
            // Kayıt varsa, toplam fiyatı hesapla
            if (bupakettekisiparisler.Any()) // Kayıt varsa
            {
                lblaratoplam.Text = bupakettekisiparisler.Sum(x => x.Ara_Toplam).ToString();
                lbltoplamfiyat.Text = (Convert.ToDecimal(lblaratoplam.Text) - Convert.ToDecimal(textBox1.Text)).ToString();
            }
            else // Kayıt yoksa
            {
                lblaratoplam.Text = "0"; // veya istediğiniz bir varsayılan değer
                lbltoplamfiyat.Text = (0 - Convert.ToDecimal(textBox1.Text)).ToString(); // veya istediğiniz bir varsayılan değer
            }

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            var bupakettekisiparisler = (from x in db.TBLSATIS
                                         where x.TBLADISYON.MUSTERIID == UluslararasiDepID
                                         select new 
                                         {
                                             x.ID,
                                             x.URUNLER.URUNADI,
                                             fiyat = x.URUNLER.SATISFIYATI,
                                             x.ADET,
                                             x.ADISYON,
                                             Ara_Toplam = x.URUNLER.SATISFIYATI * x.ADET,
                                           //  DURUM = x.DURUM == false ? "Ödenmedi" : "Ödendi"
                                         });
            dataGridView3.DataSource = bupakettekisiparisler.ToList();
            dataGridView3.Columns[0].Visible = false;
            dataGridView3.Columns[1].HeaderText = "Ürün";
            dataGridView3.Columns[2].HeaderText = "Fiyat";
            dataGridView3.Columns[3].HeaderText = "Adet";
            dataGridView3.Columns[4].HeaderText = "Adisyon";
            dataGridView3.Columns[5].HeaderText = "Toplam";

            // Kayıt varsa, toplam fiyatı hesapla
            if (bupakettekisiparisler.Any()) // Kayıt varsa
            {
                lblaratoplam.Text = bupakettekisiparisler.Sum(x => x.Ara_Toplam).ToString();
                lbltoplamfiyat.Text = (Convert.ToDecimal(lblaratoplam.Text) - Convert.ToDecimal(textBox1.Text)).ToString();
            }
            else // Kayıt yoksa
            {
                lblaratoplam.Text = "0"; // veya istediğiniz bir varsayılan değer
                lbltoplamfiyat.Text = (0 - Convert.ToDecimal(textBox1.Text)).ToString(); // veya istediğiniz bir varsayılan değer
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            //1-hesap ödeme tablosuna kaydet
            hesapodeborcayansit(4);
            //2-adisyonun durumu true olarak değişmeli (ödendi)
            try
            {
                int adisyonidd = int.Parse(lbladisyonID.Text);
                var adisyonbul = db.TBLADISYON.Where(x => x.ADISYONID == adisyonidd).FirstOrDefault();
                adisyonbul.DURUM = true;
                db.SaveChanges();
                MessageBox.Show("Sipariş Ödemesi Yapıldı!");

            }
            catch (Exception)
            {
                int musiddd = int.Parse(lblmusterino.Text);
                var adisyonbul = db.TBLADISYON.Where(x => x.MUSTERIID == musiddd && x.DURUM == false).FirstOrDefault();
                adisyonbul.DURUM = true;
                db.SaveChanges();
                MessageBox.Show("Sipariş Ödemesi Yapıldı!");
            }
        }

      

        public void hesapodeborcayansit(int odemeturnoo)
        {
            // 1-hesapödeme tablosuna kaydedilecek
            TBLHESAPODEME yh = new TBLHESAPODEME();
            yh.ADISYONID = null; //int.Parse(lbladisyonID.Text);
            yh.ODEMETURID = odemeturnoo;
            yh.ARATOPLAM = Convert.ToDecimal(lblaratoplam.Text);
            yh.KDVTUTAR = 0;
            yh.INDIRIM = Convert.ToDecimal(textBox1.Text);
            yh.TOPLAMTUTAR = Convert.ToDecimal(lbltoplamfiyat.Text);
            yh.TARIH = Convert.ToDateTime(DateTime.Now.ToShortDateString());
            yh.MUSTERIID = int.Parse(lblmusterino.Text);
            yh.DURUM = true;
            db.TBLHESAPODEME.Add(yh);
            db.SaveChanges();

            // Yeni tabloya kaydedilecek bilgiler
            var tarih = yh.TARIH;
            var toplamTutar = yh.TOPLAMTUTAR;
            var musteriId = yh.MUSTERIID;
            var odemeTurId = yh.ODEMETURID; // Ödeme türü
            var urun = "Ürün Adı"; // Ürün adını buraya ekleyin

            // Açıklama oluşturma
            string aciklama = $"{musteriId} kişisine {tarih} 'inde {toplamTutar} fiyatı tutan {urun} {odemeTurId} türünde satılmış ve borç olarak eklenmiştir.";

            // Yeni tabloya kaydetme
            var yeniKayit = new TBLMUSTERIBORC(); // YeniTablo, kaydedilecek tablonun modelidir
            yeniKayit.TARIH = tarih;
            yeniKayit.TUTAR = toplamTutar;
            yeniKayit.MUSTERI = musteriId;
            yeniKayit.ACIKLAMA = aciklama;

            db.TBLMUSTERIBORC.Add(yeniKayit); // Yeni tabloya ekleme
            db.SaveChanges(); // Değişiklikleri kaydetme

            TBLKASA yg = new TBLKASA();
            yg.ACIKLAMA = "Müşteriye " + lbltoplamfiyat.Text + " tutarında satış yapıldı. Ancak borç olarak kayeddildi.";
            yg.TUR = true;
            yg.TARIH = Convert.ToDateTime(DateTime.Now.ToShortDateString());
            yg.TUTAR = Convert.ToDecimal(lblaratoplam.Text);
            yg.GELIRGIDERTURU = 6;
            db.TBLKASA.Add(yg);
            db.SaveChanges();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            hesapode(2);
            //2-adisyonun durumu true olarak değişmeli (ödendi)
            try
            {
                int adisyonidd = int.Parse(lbladisyonID.Text);
                var adisyonbul = db.TBLADISYON.Where(x => x.ADISYONID == adisyonidd).FirstOrDefault();
                adisyonbul.DURUM = true;
                db.SaveChanges();
                MessageBox.Show("Sipariş Ödemesi Yapıldı!");

            }
            catch (Exception)
            {
                int musiddd = int.Parse(lblmusterino.Text);
                var adisyonbul = db.TBLADISYON.Where(x => x.MUSTERIID == musiddd && x.DURUM == false).FirstOrDefault();
                adisyonbul.DURUM = true;
                db.SaveChanges();
                MessageBox.Show("Sipariş Ödemesi Yapıldı!");
            }

        }
    }
}
