using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Diş_Kliniği_Takibi
{
    public partial class LoginKullaniciAdiHata : Form
    {
        public LoginKullaniciAdiHata()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            MesajKutusuHakkinda mhkk = new MesajKutusuHakkinda();
            mhkk.ShowDialog();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
