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
using MySql.Data;
using MySql.Data.MySqlClient;

namespace Diş_Kliniği_Takibi
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            
        }
        

        private void label1_Click(object sender, EventArgs e)
        {

        }
       
        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {
            if (txtKadi.Text == "Admin" && txtSifre.Text == "Admin") 
            {
                this.Hide();
                Form2Load FrmLoad = new Form2Load();
                FrmLoad.Show();
                
            }
            if (txtKadi.Text == "Admin" && txtSifre.Text != "Admin")
            {
                LoginSifreHata sy = new LoginSifreHata();
                sy.ShowDialog();
                txtSifre.Select();
                txtSifre.BorderColor = Color.Red;
                txtKadi.BorderColor = Color.Green;
            }
            if (txtKadi.Text != "Admin" && txtSifre.Text == "Admin")
            {
                LoginKullaniciAdiHata ky = new LoginKullaniciAdiHata();
                ky.ShowDialog();
                txtKadi.Select();
                txtKadi.BorderColor = Color.Red;
                txtSifre.BorderColor = Color.Green;
            }
            if (txtKadi.Text != "Admin" && txtSifre.Text != "Admin")
            {
                KadiveSifLogin svky = new KadiveSifLogin();
                svky.ShowDialog();
                txtKadi.Select();
                txtKadi.BorderColor = Color.Red;
                txtSifre.BorderColor = Color.Red;
            }
            
        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        

        

        private void guna2GradientButton1_MouseEnter(object sender, EventArgs e)
        {
            guna2GradientButton1.FillColor = Color.Cyan;
            guna2GradientButton1.FillColor2 = Color.Magenta;
        }

        private void guna2GradientButton1_MouseLeave(object sender, EventArgs e)
        {
            guna2GradientButton1.FillColor = Color.CadetBlue;
            guna2GradientButton1.FillColor2 = Color.FromArgb(128,128,255);
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            
            txtKadi.Select();
            

        }

        private void LoginForm_Enter(object sender, EventArgs e)
        {
            this.BackColor = Color.Red; 
        }

        private void guna2GradientButton1_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }

        private void LoginForm_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter) // veya (char)13
            {
                e.Handled = true;              // sistem bip'ini engelle
                guna2GradientButton1.PerformClick();    // Giriş butonunu tetikle
            }
        }

        private void LoginForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // bip'i engelle
                guna2GradientButton1.PerformClick();
            }
        }
        bool karanlikMod = false;
        private void pictureBox5_Click(object sender, EventArgs e)
        {
            if (karanlikMod == false)
            {
                this.BackColor = Color.FromArgb(88,88,88);
                panel1.BackColor = Color.FromArgb(00, 40, 80);
                label1.ForeColor = Color.White;
                label2.ForeColor = Color.White;
                label3.ForeColor = Color.White;
                label4.ForeColor = Color.White;
                txtKadi.FillColor = Color.Black;
                txtKadi.ForeColor = Color.LightGray;
                txtSifre.FillColor = Color.Black;
                txtSifre.ForeColor = Color.LightGray;
                lblSurum.ForeColor = Color.White;
                karanlikMod = true;
            }
            else
            {
                this.BackColor = Color.White;
                panel1.BackColor = Color.CadetBlue;
                label1.ForeColor = Color.Black;
                label2.ForeColor = Color.Black;
                label3.ForeColor = Color.Black;
                label4.ForeColor = Color.Black;
                txtKadi.FillColor = Color.White;
                txtKadi.ForeColor = Color.Black;
                txtSifre.FillColor = Color.White;
                txtSifre.ForeColor = Color.Black;
                lblSurum.ForeColor = Color.Black;
                karanlikMod = false;
            }
        }

        bool passwordchar = false;
        
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            
        }

        private void guna2ImageCheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (guna2ImageCheckBox1.Checked)
            {
                txtSifre.UseSystemPasswordChar = false;
            }
            else
            {
                txtSifre.UseSystemPasswordChar = true;
            }
        }
        bool showhide = false;
        private void guna2ImageCheckBox1_Click(object sender, EventArgs e)
        {
            if (showhide == false)
            {
                guna2ImageCheckBox1.Image = Image.FromFile(@"E:\diş polikinlik video\Diş Kliniği Takibi\images\password-hide.png");
                showhide = true;
            }
            else
            {
                guna2ImageCheckBox1.Image = Image.FromFile(@"E:\diş polikinlik video\Diş Kliniği Takibi\images\password-show.png");
                showhide = false;
            }
        }

        private void lblSurum_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("file:///E:/di%C5%9F%20polikinlik%20video/web/versiyon.html"); //belirtilen dosya yok
        }
    }
}
