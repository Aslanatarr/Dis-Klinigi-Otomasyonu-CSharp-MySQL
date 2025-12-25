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
    public partial class Form2Load : Form
    {
        int sayac = 0;
        public Form2Load()
        {
            InitializeComponent();
            
            timer1.Interval = 1000; //1 saniye bekleme süresi
            timer1.Start(); //timer başlat
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            sayac++; //timer değerini arttır
           
            if (sayac == 2) //2 saniye olduğunda labela şunları yazdır:
            {
                label3.Text = "Aktarılıyorsunuz.";
                label1.Text = "";
                label2.Text = "";
            }
            if (sayac == 3) //3 saniye olduğunda labela şunları yazdır:
            {
                label3.Text = "Aktarılıyorsunuz..";
                label1.Text = "";
                label2.Text = "";
            }
            if (sayac == 4) //4 saniye olduğunda labela şunları yazdır:
            {
                label3.Text = "Aktarılıyorsunuz...";
                label1.Text = "";
                label2.Text = "";
            }
            if (sayac == 5) //6 saniye olduğunda labela şunları yazdır:
            {
                label3.Text = "Aktarma Başarılı!";
                label1.Text = "";
                label2.Text = "";
            }
            if (sayac == 6)  //6 saniye olduğunda anasayfayı yükle
            {
                Anasayfa FrmAS = new Anasayfa();
                FrmAS.Show();
                this.Hide();
                timer1.Stop();
            }
        }

        private void Form2Load_Load(object sender, EventArgs e)
        {
           
        }

        private void guna2CirclePictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
