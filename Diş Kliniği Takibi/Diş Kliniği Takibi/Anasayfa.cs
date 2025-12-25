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
    public partial class Anasayfa : Form
    {
        public Anasayfa()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

       

        private void guna2GradientButton4_Click(object sender, EventArgs e)
        {
            CalismaSaatleri cs = new CalismaSaatleri();
            cs.Show();
            this.Hide();
        }

        private void Anasayfa_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void guna2DateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {
            Hasta hasta = new Hasta();
            hasta.Show();
            this.Hide();
        }

        private void guna2GradientButton3_Click(object sender, EventArgs e)
        {
            Randevu randevu = new Randevu();
            this.Hide();
            randevu.Show();
        }

        private void guna2GradientButton2_Click(object sender, EventArgs e)
        {
            Tedavi tedavi = new Tedavi();
            tedavi.Show();
            this.Hide();
        }

        private void guna2GradientButton5_Click(object sender, EventArgs e)
        {
            Receteler recete = new Receteler();
            recete.Show();
            this.Hide();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void guna2GradientButton6_Click(object sender, EventArgs e)
        {
            MesajBox msg = new MesajBox();
            msg.ShowDialog();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            DialogResult cevap = new DialogResult();
           cevap=MessageBox.Show("Programı Yeniden Yüklemek İstediğinize Emin Misiniz?", "Uyarı!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap == DialogResult.Yes)
            {
                Form2Load load = new Form2Load();
                load.Show();
                this.Close();
            }
            
        }

        private void lblSurum_Click(object sender, EventArgs e)
        {
            /*System.Diagnostics.Process.Start("file:///E:/di%C5%9F%20polikinlik%20video/web/versiyon.html"); //dosya yolu yanlış ayarlanacak.*/
            MessageBox.Show("Şuanki sürümünüz: 1.0.20 Güncellemeler için Takipte Kalın!", "Sürüm Notu", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
