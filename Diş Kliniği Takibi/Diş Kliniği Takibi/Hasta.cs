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
using System.Data.SqlClient;


namespace Diş_Kliniği_Takibi
{
    public partial class Hasta : Form
    {
        public Hasta()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        void listele()
        {
            Hastalar hs = new Hastalar();
            string query = "select * from HastaTbl";
            DataSet ds = hs.HastaGoster(query);
            HastaDGV.DataSource = ds.Tables[0];
        }
        public void resetle()
        {
            HAdresTb.Text = "";
            HAdSoyadTb.Text = "";
            HDogumTarih.Text = "";
            HTelefonTb.Text = "";
            HCinsiyetCb.Text = "";
            AlerjiTb.Text = "";
        }
        private void Hasta_Load(object sender, EventArgs e)
        {
            listele();
        }

        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {
            string query = "insert into HastaTbl values('" + HAdSoyadTb.Text + "','" + HTelefonTb.Text + "','" + HAdresTb.Text + "','" + HDogumTarih.Text + "', '" + HCinsiyetCb.SelectedItem.ToString() + "','" + AlerjiTb.Text + "')";
            Hastalar hs = new Hastalar();
            
            try
            {
                hs.HastaEkle(query);
                MessageBox.Show("Hasta Başarıyla Eklendi");
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            listele();
           
        }
        int key = 0;
        private void HastaDGV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            HAdSoyadTb.Text = HastaDGV.SelectedRows[0].Cells[1].Value.ToString();
            HTelefonTb.Text = HastaDGV.SelectedRows[0].Cells[2].Value.ToString();
            HAdresTb.Text = HastaDGV.SelectedRows[0].Cells[3].Value.ToString();
            HDogumTarih.Text = HastaDGV.SelectedRows[0].Cells[4].Value.ToString();
            HCinsiyetCb.SelectedItem = HastaDGV.SelectedRows[0].Cells[5].Value.ToString();
            AlerjiTb.Text = HastaDGV.SelectedRows[0].Cells[6].Value.ToString();
            if (HAdSoyadTb.Text=="")
            {
                key = 0;
            }
            else
            {
                key = Convert.ToInt32(HastaDGV.SelectedRows[0].Cells[0].Value.ToString());
            }
        }

        private void guna2GradientButton3_Click(object sender, EventArgs e)
        {
            Hastalar hs = new Hastalar();
            if (key == 0) //eğer hasta seçili olmadan silme tuşuna tıklanırsa:
            {
                MessageBox.Show("Lütfen Silinecek Hastayı Seçiniz", "Uyarı!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            }
            else
            {
                try
                { 
                    
                    if (MessageBox.Show("Silmek istediğinize emin misiniz?", "Uyarı!", MessageBoxButtons.YesNo, MessageBoxIcon.Question) ==  DialogResult.Yes)
                    {
                        string query = "delete from HastaTbl where HId=" + key + "";
                        hs.HastaSil(query);
                        MessageBox.Show("Hasta Başarıyla Silindi.", "Bilgi!", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                    else
                    {
                        MessageBox.Show("Silme İşlemi İptal Edildi.", "Bilgi!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                }catch(Exception HM)
                {
                    MessageBox.Show(HM.Message);
                }
               
            }
            listele();
            resetle();
        }

        private void guna2GradientButton2_Click(object sender, EventArgs e)
        {
            Hastalar hs = new Hastalar();
            if (key == 0) //eğer hasta seçili olmadan silme tuşuna tıklanırsa:
            {
                MessageBox.Show("Lütfen Güncellenecek Hastayı Seçiniz", "Uyarı!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                try
                {

                    if (MessageBox.Show("Bu Hastanın Bilgilerini Güncellemek İstediğinize Emin Misiniz?", "Uyarı!", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        string query = "update HastaTbl set HAd='" + HAdSoyadTb.Text + "',HTelefon='" + HTelefonTb.Text + "',HAdres='" + HAdresTb.Text + "',HDTarih='" + HDogumTarih.Text + "',HCinsiyet='" + HCinsiyetCb.SelectedItem.ToString()+ "',HAlerji='" + AlerjiTb.Text + "' where HId=" + key + ";";
                        hs.HastaSil(query);
                        MessageBox.Show("Hasta Başarıyla Güncellendi.", "Bilgi!", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                    else
                    {
                        MessageBox.Show("Güncelleme İşlemi İptal Edildi.", "Bilgi!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                }
                catch (Exception HM)
                {
                    MessageBox.Show(HM.Message);
                }

            }
            listele();
            resetle();
        }

        private void guna2GradientButton5_Click_1(object sender, EventArgs e)
        {
            listele();
        }

        private void guna2GradientButton6_Click(object sender, EventArgs e)
        {
            resetle();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Anasayfa ans = new Anasayfa();
            ans.Show();
            this.Hide();
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void guna2GradientButton11_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Zaten Bu Sayfadasınız!", "Uyarı!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void guna2GradientButton8_Click(object sender, EventArgs e)
        {
            Randevu ran = new Randevu();
            ran.Show();
            this.Hide();
        }

        private void guna2GradientButton10_Click(object sender, EventArgs e)
        {
            Tedavi ted = new Tedavi();
            ted.Show();
            this.Hide();
        }

        private void guna2GradientButton7_Click(object sender, EventArgs e)
        {
            Receteler rec = new Receteler();
            rec.Show();
            this.Hide();
        }

        private void guna2GradientButton9_Click(object sender, EventArgs e)
        {
            CalismaSaatleri cs = new CalismaSaatleri();
            cs.Show();
            this.Hide();
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            filter();
        }
        void filter()
        {
            Hastalar rct = new Hastalar();
            string query = "select * from HastaTbl where HAd like '%" + txtAra.Text + "%'";
            DataSet ds = rct.HastaGoster(query);
            HastaDGV.DataSource = ds.Tables[0];
        }
        bool karanlikMod = false;
        private void pictureBox3_Click(object sender, EventArgs e)
        {
            if (karanlikMod == false)
            {
                this.BackColor = Color.Black;
                guna2Panel1.BackColor = Color.FromArgb(00, 40, 80);
                label9.ForeColor = Color.White;
                HastaDGV.BackgroundColor = Color.Black;
                label2.ForeColor = Color.White;
                label3.ForeColor = Color.White;
                label5.ForeColor = Color.White;
                label6.ForeColor = Color.White;
                label7.ForeColor = Color.White;
                label8.ForeColor = Color.White;
                //
                HAdSoyadTb.FillColor = Color.Black;
                HAdresTb.FillColor = Color.Black;
                HDogumTarih.FillColor = Color.Black;
                AlerjiTb.FillColor = Color.Black;
                HCinsiyetCb.FillColor = Color.Black;
                HTelefonTb.FillColor = Color.Black;
                txtAra.FillColor = Color.Black;
                //
                HAdSoyadTb.ForeColor = Color.LightGray;
                HAdresTb.ForeColor = Color.LightGray;
                HDogumTarih.ForeColor = Color.LightGray;
                AlerjiTb.ForeColor = Color.LightGray;
                HCinsiyetCb.ForeColor = Color.LightGray;
                HTelefonTb.ForeColor = Color.LightGray;
                txtAra.ForeColor = Color.LightGray;
                karanlikMod = true;
            }
            else
            {
                this.BackColor = Color.White;
                guna2Panel1.BackColor = Color.CadetBlue;
                label9.ForeColor = Color.Black;
                HastaDGV.BackgroundColor = Color.White;
                label2.ForeColor = Color.Black;
                label3.ForeColor = Color.Black;
                label5.ForeColor = Color.Black;
                label6.ForeColor = Color.Black;
                label7.ForeColor = Color.Black;
                label8.ForeColor = Color.Black;
                //
                HAdSoyadTb.FillColor = Color.White;
                HAdresTb.FillColor = Color.White;
                HDogumTarih.FillColor = Color.White;
                AlerjiTb.FillColor = Color.White;
                HCinsiyetCb.FillColor = Color.White;
                HTelefonTb.FillColor = Color.White;
                txtAra.FillColor = Color.White;
                //
                HAdSoyadTb.ForeColor = Color.Black;
                HAdresTb.ForeColor = Color.Black;
                HDogumTarih.ForeColor = Color.Black;
                AlerjiTb.ForeColor = Color.Black;
                HCinsiyetCb.ForeColor = Color.Black;
                HTelefonTb.ForeColor = Color.Black;
                txtAra.ForeColor = Color.Black;

                karanlikMod = false;
            }
        }
    }
}
