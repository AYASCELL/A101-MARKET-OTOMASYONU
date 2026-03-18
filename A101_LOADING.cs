using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace A101
{
    public partial class A101 : Form
    {
        public A101()
        {
            InitializeComponent();
        }
        Timer t = new Timer();
        private void Form1_Load(object sender, EventArgs e)
        {
            t.Interval = 7600;
            t.Tick += new EventHandler(OnTimerTicked);
            t.Start();// zaman ayarlı geçiş

            axWindowsMediaPlayer1.URL = "videos/Giris_Video.mp4";
            axWindowsMediaPlayer1.Ctlcontrols.play();
            axWindowsMediaPlayer1.uiMode = "None";
        }

        public void OnTimerTicked(object sender, EventArgs e)// zamanlayıcı methodu
        {
            t.Stop();
            A101_LOGIN logingecis = new A101_LOGIN();
            logingecis.Show();
            this.Hide(); //sayfalar arası geçiş metodu


        }

        private void axWindowsMediaPlayer1_Enter(object sender, EventArgs e)
        {
        
        }
    }
}
