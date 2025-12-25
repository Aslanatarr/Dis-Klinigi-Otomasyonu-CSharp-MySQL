using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Guna.UI2.WinForms;


namespace Diş_Kliniği_Takibi
{
    public partial class CalismaSaatleri : Form
    {
        public CalismaSaatleri()
        {
            InitializeComponent();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            Anasayfa asay = new Anasayfa();
            asay.Show();
            this.Hide();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {
            Hasta hs = new Hasta();
            hs.Show();
            this.Hide();
        }

        private void guna2GradientButton3_Click(object sender, EventArgs e)
        {
            Randevu rand = new Randevu();
            rand.Show();
            this.Hide();
        }

        private void guna2GradientButton2_Click(object sender, EventArgs e)
        {
            Tedavi ted = new Tedavi();
            ted.Show();
            this.Hide();
        }

        private void guna2GradientButton5_Click(object sender, EventArgs e)
        {
            Receteler rec = new Receteler();
            rec.Show();
            this.Hide();
        }

        private void guna2GradientButton4_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Zaten Bu Sayfadasınız!", "Uyarı!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void zamanGostergesi_ValueChanged(object sender, EventArgs e)
        {

        }

        private void CalismaSaatleri_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {

        }

        private void timer1_Tick_1(object sender, EventArgs e)
        {
            zamanGostergesi.Text = DateTime.Now.ToString("HH:mm:ss");
        }
        bool karanlikMod = false;
        private void pictureBox5_Click(object sender, EventArgs e)
        {
            if (karanlikMod == false)
            {
                // 🌙
                this.BackColor = Color.FromArgb(18, 18, 18);
                zamanGostergesi.ForeColor = Color.White;
                panel2.BackColor = Color.FromArgb(00, 40, 80);
                pictureBox2.Image = Image.FromFile(@"E:\diş polikinlik video\Diş Kliniği Takibi\images\CalismaSaatleriDark.png");
                TemaKontrolu.karanlikMod = true;
            }
            else
            {
                // ☀️
                this.BackColor = Color.White;
                zamanGostergesi.ForeColor = Color.Black;
                panel2.BackColor = Color.CadetBlue;
                pictureBox2.Image = Image.FromFile(@"E:\diş polikinlik video\Diş Kliniği Takibi\images\CalismaSaatleriLight.png");
                TemaKontrolu.karanlikMod = false;
            }
        }
    }
}
