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
    public partial class MesajKutusuHakkinda : Form
    {
        public MesajKutusuHakkinda()
        {
            InitializeComponent();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            this.Close();
        }
            bool karanlikMod = false;
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            

            if(karanlikMod==false)
            {
                this.BackColor = Color.Black;
                label3.ForeColor = Color.Gray;
                panel1.BackColor = Color.FromArgb(00, 40, 80);
                label2.ForeColor = Color.White;
                karanlikMod = true;
            }
            else
            {
                this.BackColor = Color.White;
                label3.ForeColor = Color.Black;
                panel1.BackColor = Color.CadetBlue;
                label2.ForeColor = Color.Black;
                karanlikMod = false;
            }
        }
    }
}
