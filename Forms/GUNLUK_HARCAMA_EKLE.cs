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

namespace A101.Forms
{
    
    public partial class GUNLUK_HARCAMA_EKLE : Form
    {

        public GUNLUK_HARCAMA_EKLE()
        {

            InitializeComponent();
        }
        A101VTEntities db=new A101VTEntities();
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void kaydet_Click(object sender, EventArgs e)
        {
            TBLGUNLUKHARCAMA A101HARCAHARCABITMIYOR = new TBLGUNLUKHARCAMA();
            A101HARCAHARCABITMIYOR.HARCAMATURU = Convert.ToInt32(comboBox1.SelectedValue);
            A101HARCAHARCABITMIYOR.TARIH = Convert.ToDateTime(dateTimePicker1.Value);
            A101HARCAHARCABITMIYOR.TUTAR = Convert.ToDecimal(textBox1.Text);
            A101HARCAHARCABITMIYOR.ACIKLAMA = textBox2.Text;
            db.TBLGUNLUKHARCAMA.Add(A101HARCAHARCABITMIYOR);
            db.SaveChanges();

            MessageBox.Show("Kayıt Tamamlandı");
            ((GUNLUK_HARCAMA)Application.OpenForms["GUNLUK_HARCAMA"]).Harcamagetir();
            this.Close();
        }

        private void GUNLUK_HARCAMA_EKLE_Load(object sender, EventArgs e)
        {
            var GUNLUK = from x in db.TBLHARCAMATUR
                         select x;

            comboBox1.DataSource = GUNLUK.ToList();

            comboBox1.ValueMember = "HARCATURID";
            comboBox1.DisplayMember = "HARCAMATURU";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
