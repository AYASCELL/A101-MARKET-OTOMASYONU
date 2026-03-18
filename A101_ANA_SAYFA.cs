//CHAT GPT TARAFINDAN SADECE RENKLENDİRME YAPAN KOMUTLARIN KALDIRILMIŞ HALİDİR

using A101.Forms;
using System;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace A101
{
    public partial class A101_ANA_SAYFA : Form
    {
        private bool isDragging = false;
        private Point lastCursor;
        private Point lastForm;
        private bool isResizing = false;
        private const int resizeAreaSize = 10;

        // Alanlar
        private Button currentButton;
        private Form activeForm;

        A101VTEntities db=new A101VTEntities(); 
       

        public A101_ANA_SAYFA()
        {
           InitializeComponent();

            btnCloseChildForm.Visible = false;
            this.Text = string.Empty;
            this.ControlBox = false;
            this.MaximizedBounds = Screen.FromHandle(this.Handle).WorkingArea;

            timer1.Interval = 1000; // 1 saniye
            timer1.Tick += timer1_Tick; // Timer Tick olayına metot ekle
            timer1.Start(); // Timer'ı başlat
            /*
              InitializeComponent();
              this.FormBorderStyle = FormBorderStyle.None;
              this.MouseDown += new MouseEventHandler(A101_ANA_SAYFA_MouseDown);
              this.MouseMove += new MouseEventHandler(A101_ANA_SAYFA_MouseMove);
              this.MouseUp += new MouseEventHandler(A101_ANA_SAYFA_MouseUp);*/

            // ChangeButtonIconColor(btnProducts, Color.FromArgb(0, 171, 200));
        }
        ////////
        ///
      //butondaki ikonun rengini değiştir usta
        private void ChangeButtonIconColor(Button button, Color newColor)
        {
            // İkonu Bitmap'e dönüştür
            Bitmap bitmap = new Bitmap(button.Image);

            // Her pikseli dolaşarak rengini değiştir
            for (int x = 0; x < bitmap.Width; x++)
            {
                for (int y = 0; y < bitmap.Height; y++)
                {
                    Color originalColor = bitmap.GetPixel(x, y);
                    // Eğer pikselin rengi şeffaf değilse, yeni rengi uygula
                    if (originalColor.A != 0)
                    {
                        bitmap.SetPixel(x, y, newColor);
                    }
                }
            }

            // Değiştirilmiş resmi butona uygula
            button.Image = bitmap;
        }
        ///////////
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")] //fare ile formu kontrol et sürükle falan fistan
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);

        // Metot
        private void ActivateButton(object btnSender)
        {
            if (btnSender != null)
            {
                if (currentButton != (Button)btnSender)
                {
                    DisableButton();
                    currentButton = (Button)btnSender;
                    currentButton.ForeColor = System.Drawing.Color.White;
                    btnCloseChildForm.Visible = true;
                }
            }
        }

        private void DisableButton()
        {
            foreach (Control previousBtn in panelMenu.Controls)
            {
                if (previousBtn.GetType() == typeof(Button))
                {
                  //  previousBtn.BackColor = System.Drawing.Color.FromArgb(51, 51, 76);
                    previousBtn.ForeColor = System.Drawing.Color.Gainsboro;
                }
            }
        }

        private void OpenChildForm(Form childForm, object btnSender)
        {
            if (activeForm != null)
                activeForm.Close();
            ActivateButton(btnSender);
            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            this.panelDestkopPane.Controls.Add(childForm);
            this.panelDestkopPane.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        private void satis_Click(object sender, EventArgs e)
        {
            butonvarsayılan();
            OpenChildForm(new Forms.SATIS(), sender);
            lblTitle.Text = "Satış";
            panel1.BackColor = Color.FromArgb(0, 171, 200);
            satis.ForeColor = Color.FromArgb(0, 171, 200);

            ChangeButtonIconColor(satis, Color.FromArgb(0, 171, 200));
            //   btnProducts.BackColor = Color.FromArgb(48, 52, 107);
        }


        private void stoktakip_Click(object sender, EventArgs e)
        {
            butonvarsayılan();
            OpenChildForm(new Forms.STOK(), sender);
            lblTitle.Text = "Ürünler";
            panel2.BackColor = Color.FromArgb(0, 171, 200);
            ÜrünTakip.ForeColor = Color.FromArgb(0, 171, 200);

            ChangeButtonIconColor(ÜrünTakip, Color.FromArgb(0, 171, 200));
            // btnOrders.BackColor = Color.FromArgb(48, 52, 107);
            
        }

        private void SetupPanel(Panel panel, Button button)
        {
            panel.BackColor = Color.FromArgb(31, 32, 69);
            button.ForeColor = Color.Gainsboro;
            ChangeButtonIconColor(button, Color.White);
        }

        private void personel_Click(object sender, EventArgs e)
        {
            butonvarsayılan(); 
            OpenChildForm(new Forms.PERSONEL_GORUNTULE(), sender);
            lblTitle.Text = "Personel";
            panel3.BackColor = Color.FromArgb(0, 171, 200);
            personel.ForeColor = Color.FromArgb(0, 171, 200);
            ChangeButtonIconColor(personel, Color.FromArgb(0, 171, 200));
            //  btnCustomer.BackColor = Color.FromArgb(48, 52, 107);
        }

        private void muhasebe_Click(object sender, EventArgs e)
        {
            butonvarsayılan();
            OpenChildForm(new Forms.CEKSENET(), sender);
            lblTitle.Text = "Çek / Senet";
            panel4.BackColor = Color.FromArgb(0, 171, 200);
            muhasebe.ForeColor = Color.FromArgb(0, 171, 200);

            ChangeButtonIconColor(muhasebe, Color.FromArgb(0, 171, 200));
            // btnReporting.BackColor = Color.FromArgb(48, 52, 107);
        }

        private void bildirimler_Click(object sender, EventArgs e)
        {
            butonvarsayılan();
            OpenChildForm(new Forms.BILDIRIM(), sender);
            lblTitle.Text = "Bildirimler";
            panel5.BackColor = Color.FromArgb(0, 171, 200);
            bildirimler.ForeColor = Color.FromArgb(0, 171, 200);

            ChangeButtonIconColor(bildirimler, Color.FromArgb(0, 171, 200));
            // btnNotifications.BackColor = Color.FromArgb(48, 52, 107);
        }


        public void butonvarsayılan()
        {
            //buton arkaplan  31, 32, 69

            panel1.BackColor = Color.FromArgb(31, 32, 69);
            satis.ForeColor = Color.Gainsboro;
            ChangeButtonIconColor(satis, Color.White);

            panel2.BackColor = Color.FromArgb(31, 32, 69);
            ÜrünTakip.ForeColor = Color.Gainsboro;
            ChangeButtonIconColor(ÜrünTakip, Color.White);

            panel3.BackColor = Color.FromArgb(31, 32, 69);
            personel.ForeColor = Color.Gainsboro;
            ChangeButtonIconColor(personel, Color.White);

            panel4.BackColor = Color.FromArgb(31, 32, 69);
            muhasebe.ForeColor = Color.Gainsboro;
            ChangeButtonIconColor(muhasebe, Color.White);

            panel5.BackColor = Color.FromArgb(31, 32, 69);
            bildirimler.ForeColor = Color.Gainsboro;
            ChangeButtonIconColor(bildirimler, Color.White);

            panel6.BackColor = Color.FromArgb(31, 32, 69);
            ayarlar.ForeColor = Color.Gainsboro;
            ChangeButtonIconColor(ayarlar, Color.White);

            panel7.BackColor = Color.FromArgb(31, 32, 69);
            departman.ForeColor = Color.Gainsboro;
            ChangeButtonIconColor(departman, Color.White);

            panel8.BackColor = Color.FromArgb(31, 32, 69);
            button1.ForeColor = Color.Gainsboro;
            ChangeButtonIconColor(button1, Color.White);

            panel9.BackColor = Color.FromArgb(31, 32, 69);
            firmalar.ForeColor = Color.Gainsboro;
            ChangeButtonIconColor(firmalar, Color.White);

            panel10.BackColor = Color.FromArgb(31, 32, 69);
            kasa.ForeColor = Color.Gainsboro;
            ChangeButtonIconColor(kasa, Color.White);

            panel11.BackColor = Color.FromArgb(31, 32, 69);
            gunluk.ForeColor = Color.Gainsboro;
            ChangeButtonIconColor(gunluk, Color.White);

            panel12.BackColor = Color.FromArgb(31, 32, 69);
            stokbakis.ForeColor = Color.Gainsboro;
            ChangeButtonIconColor(stokbakis, Color.White);

            panel13.BackColor = Color.FromArgb(31, 32, 69);
            btnmuhasebe.ForeColor = Color.Gainsboro;
            ChangeButtonIconColor(btnmuhasebe, Color.White);
            


        }

        private void btnCloseChildForm_Click(object sender, EventArgs e)
        {
            butonvarsayılan();
            if (activeForm != null)
                activeForm.Close();
            Reset();
            lblTitle.Text = "ANA SAYFA";
        }

        private void Reset()
        {
            DisableButton();
            currentButton = null;
            btnCloseChildForm.Visible = false;
        }

        private void panelTitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);  //fare ile formu sürükleme komutu
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnMaximize_Click(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Normal)
                this.WindowState = FormWindowState.Maximized;
            else
                this.WindowState = FormWindowState.Normal;
        }

        private void bntMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void panelDestkopPane_Paint(object sender, PaintEventArgs e)
        {
        }
      
    private void lblTitle_Click(object sender, EventArgs e)
        {
        }

        private void A101_ANA_SAYFA_MouseDown(object sender, MouseEventArgs e)
        {


            /*if (e.Button == MouseButtons.Left)
            {
                if (IsInResizeArea(e.Location))
                {
                    isResizing = true;
                }
                else
                {
                    isDragging = true;
                    lastCursor = Cursor.Position;
                    lastForm = this.Location;
                }
            }
            */
        }

        private void A101_ANA_SAYFA_MouseMove(object sender, MouseEventArgs e)
        {
            
            /*
            if (isDragging)
            {
                this.Location = new Point(
                    lastForm.X + Cursor.Position.X - lastCursor.X,
                    lastForm.Y + Cursor.Position.Y - lastCursor.Y);
            }
            else if (isResizing)
            {
                this.Size = new Size(
                    Cursor.Position.X - this.Location.X,
                    Cursor.Position.Y - this.Location.Y);
            }
            else
            {
                if (IsInResizeArea(e.Location))
                {
                    this.Cursor = Cursors.SizeNWSE;
                }
                else
                {
                    this.Cursor = Cursors.Default;
                }
            }
            */
        }

        private void A101_ANA_SAYFA_MouseUp(object sender, MouseEventArgs e)
        {

            /*isDragging = false;
            isResizing = false;*/

        }
        /*
        private bool IsInResizeArea(Point location)
        {
            return location.X >= this.ClientSize.Width - resizeAreaSize &&
                   location.Y >= this.ClientSize.Height - resizeAreaSize;
        }*/


        private void A101_ANA_SAYFA_Load(object sender, EventArgs e)
        {
            CheckDate();
        }

        private void btnCloseChildForm_MouseEnter(object sender, EventArgs e)
        {
            ToolTip toolTip = new ToolTip();

            // Butonun üzerine gelindiğinde gösterilecek açıklama
            toolTip.SetToolTip(btnCloseChildForm, "Ana Sayfaya Dön");
        }

        private void A101_ANA_SAYFA_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ayarlar_Click(object sender, EventArgs e)
        {
            butonvarsayılan();
            OpenChildForm(new Forms.AYARLAR(), sender);
            lblTitle.Text = "Ayarlar";
            panel6.BackColor = Color.FromArgb(0, 171, 200);
            ayarlar.ForeColor = Color.FromArgb(0, 171, 200);

            ChangeButtonIconColor(ayarlar, Color.FromArgb(0, 171, 200));
            // btnSetting.BackColor = Color.FromArgb(48, 52, 107);
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            butonvarsayılan();
            if (activeForm != null)
                activeForm.Close();
            Reset();
            lblTitle.Text = "ANA SAYFA";
        }

        private void panelTitleBar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void departman_Click(object sender, EventArgs e)
        {
            butonvarsayılan();
            OpenChildForm(new Forms.DEPARTMAN(), sender);
            lblTitle.Text = "Departman";
            panel7.BackColor = Color.FromArgb(0, 171, 200);
            departman.ForeColor = Color.FromArgb(0, 171, 200);

            ChangeButtonIconColor(departman, Color.FromArgb(0, 171, 200));
            // btnSetting.BackColor = Color.FromArgb(48, 52, 107);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            butonvarsayılan();
            OpenChildForm(new Forms.MUSTERI(), sender);
            lblTitle.Text = "Müşteri";
            panel8.BackColor = Color.FromArgb(0, 171, 200);
            button1.ForeColor = Color.FromArgb(0, 171, 200);

            ChangeButtonIconColor(button1, Color.FromArgb(0, 171, 200));
            // btnSetting.BackColor = Color.FromArgb(48, 52, 107);
        }

        private void firmalar_Click(object sender, EventArgs e)
        {
            //firmalar

                 butonvarsayılan();
            OpenChildForm(new Forms.FIRMALAR(), sender);
            lblTitle.Text = "Firmalar";
            panel9.BackColor = Color.FromArgb(0, 171, 200);
            firmalar.ForeColor = Color.FromArgb(0, 171, 200);

            ChangeButtonIconColor(firmalar, Color.FromArgb(0, 171, 200));
            // btnSetting.BackColor = Color.FromArgb(48, 52, 107);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // Bugünün tarihini ve saatini al
            DateTime now = DateTime.Now;
            // Label kontrolüne yazdır
            zaman.Text = now.ToString("dd.MM.yyyy HH:mm:ss");

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void kasa_Click(object sender, EventArgs e)
        {
            //kasa

            butonvarsayılan();
            OpenChildForm(new Forms.KASA(), sender);
            lblTitle.Text = "Kasa";
            panel10.BackColor = Color.FromArgb(0, 171, 200);
            kasa.ForeColor = Color.FromArgb(0, 171, 200);

            ChangeButtonIconColor(kasa, Color.FromArgb(0, 171, 200));
            // btnSetting.BackColor = Color.FromArgb(48, 52, 107);
        }

        private void gunluk_Click(object sender, EventArgs e)
        {
            //gunluk

            butonvarsayılan();
            OpenChildForm(new Forms.GUNLUK_HARCAMA(), sender);
            lblTitle.Text = "Günlük Harcamalar";
            panel11.BackColor = Color.FromArgb(0, 171, 200);
            gunluk.ForeColor = Color.FromArgb(0, 171, 200);

            ChangeButtonIconColor(gunluk, Color.FromArgb(0, 171, 200));
            // btnSetting.BackColor = Color.FromArgb(48, 52, 107);
        }

        private void panelMenu_Paint(object sender, PaintEventArgs e)
        {

        }

        private void stokbakis_Click(object sender, EventArgs e)
        {
            //gunluk

            butonvarsayılan();
            OpenChildForm(new Forms.STOK_TAKİP(), sender);
            lblTitle.Text = "Stok Takip";
            panel12.BackColor = Color.FromArgb(0, 171, 200);
            stokbakis.ForeColor = Color.FromArgb(0, 171, 200);

            ChangeButtonIconColor(stokbakis, Color.FromArgb(0, 171, 200));
        }


        private void CheckDate()
        {

            DateTime currentDateTime = DateTime.Now;

            // Tarih sütununun adını ve tablonun adını kendi veritabanınıza göre değiştirin
            //   var isDateMatch = 

            if (db.TBLHATIRLAT.Any(x => DbFunctions.TruncateTime(x.TARIH) <= DbFunctions.TruncateTime(currentDateTime)))
            {
               

                panel5.BackColor = Color.Red;
                bildirimler.ForeColor = Color.Red;
                ChangeButtonIconColor(bildirimler, Color.Red);
               
            }

        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            timer1.Stop(); // Form kapanırken timer'ı durdur
            base.OnFormClosing(e);
        }

        private void btnmuhasebe_Click(object sender, EventArgs e)
        {
            butonvarsayılan();
            OpenChildForm(new Forms.MUHASEBE(), sender);
            lblTitle.Text = "Muhasebe";
            panel13.BackColor = Color.FromArgb(0, 171, 200);
            btnmuhasebe.ForeColor = Color.FromArgb(0, 171, 200);

            ChangeButtonIconColor(btnmuhasebe, Color.FromArgb(0, 171, 200));
        }
    }
}
//int satirno = dataGridView1.SelectedCells[0].RowIndex;
//int KayitID = int.Parse(dataGridView1.Rows[satirno].Cells[0].Value.ToString()); id bul

//int kayitbul = int.Parse( dgvEmanet.CurrentRow.Cells[0].Value.ToString());  id bul

