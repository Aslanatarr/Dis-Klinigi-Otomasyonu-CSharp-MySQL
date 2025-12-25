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
    public partial class Randevu : Form
    {
        public Randevu()
        {
            InitializeComponent();
        }
        

        void listele()
        {
            randevular rand = new randevular();
            string query = "select * from RandevuTbl";
            DataSet ds = rand.RandGoster(query);
            RandevuDGV.DataSource = ds.Tables[0];
        }
        public void resetle()
        {
            cbAdSoyad.Text = "";
            cbSaat.Text = "";
            cbTedavi.Text = "";
            dtTarih.Text = "";

        }
        ConnectionString MyCon = new ConnectionString();
        private void HastaDoldur()
        {
            SqlConnection baglanti = MyCon.GetCon();
            baglanti.Open();
            SqlCommand komut = new SqlCommand("select HAd from HastaTbl", baglanti);
            SqlDataReader rdr;
            rdr = komut.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("HAd", typeof(string));
            dt.Load(rdr);
            cbAdSoyad.ValueMember = "HAd";
            cbAdSoyad.DataSource = dt;
            baglanti.Close();
        }

        private void TedaviDoldur()
        {
            SqlConnection baglanti = MyCon.GetCon();
            baglanti.Open();
            SqlCommand komut = new SqlCommand("select TAd from TedaviTbl", baglanti);
            SqlDataReader rdr;
            rdr = komut.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("TAd", typeof(string));
            dt.Load(rdr);
            cbTedavi.ValueMember = "TAd";
            cbTedavi.DataSource = dt;
            baglanti.Close();
        }


        private void Randevu_Load(object sender, EventArgs e)
        {
            HastaDoldur();
            TedaviDoldur();
            listele();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Anasayfa ans = new Anasayfa();
            ans.Show();
            this.Hide();
        }

        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {
            SqlConnection baglanti = MyCon.GetCon();
            baglanti.Open();
            SqlCommand cmd = new SqlCommand(
    "INSERT INTO RandevuTbl (Hasta, Tedavi, RTarih, RSaat) VALUES (@hasta, @tedavi, @tarih, @saat)", baglanti);

            cmd.Parameters.AddWithValue("@hasta", cbAdSoyad.SelectedValue.ToString());
            cmd.Parameters.AddWithValue("@tedavi", cbTedavi.SelectedValue.ToString());
            cmd.Parameters.AddWithValue("@tarih", Convert.ToDateTime(dtTarih.Text));
            cmd.Parameters.AddWithValue("@saat", cbSaat.Text);
            cmd.ExecuteNonQuery();
            baglanti.Close();
            listele();
            resetle();

        }
        
        private void guna2GradientButton2_Click(object sender, EventArgs e)
        {
            using (SqlConnection baglanti = MyCon.GetCon())
            {
                try
                {
                baglanti.Open();
                string query = "UPDATE RandevuTbl SET Hasta=@hasta, Tedavi=@tedavi, RTarih=@tarih, RSaat=@saat WHERE RId=@id";
                SqlCommand cmd = new SqlCommand(query, baglanti);
                cmd.Parameters.AddWithValue("@hasta", cbAdSoyad.Text);
                cmd.Parameters.AddWithValue("@tedavi", cbTedavi.SelectedValue);
                cmd.Parameters.AddWithValue("@tarih", dtTarih.Value.Date); 
                cmd.Parameters.AddWithValue("@saat", cbSaat.Text);
                cmd.Parameters.AddWithValue("@id", key);
                cmd.ExecuteNonQuery();
                baglanti.Close();
                listele();
                resetle();
                }catch(Exception HM)
                {
                    MessageBox.Show(HM.ToString());
                }
                
            }

        }
        int key = 0;
        private void RandevuDGV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
         
                cbAdSoyad.Text = RandevuDGV.SelectedRows[0].Cells[1].Value.ToString();
                cbTedavi.Text = RandevuDGV.SelectedRows[0].Cells[2].Value.ToString();
                dtTarih.Text = RandevuDGV.SelectedRows[0].Cells[3].Value.ToString();
                cbSaat.Text = RandevuDGV.SelectedRows[0].Cells[4].Value.ToString();
                if (cbAdSoyad.Text == "")
                {
                    key = 0;
                }
                else
                {
                    key = Convert.ToInt32(RandevuDGV.SelectedRows[0].Cells[0].Value.ToString());
                }
        }
        

        private void guna2GradientButton3_Click(object sender, EventArgs e)
        {
            randevular rand = new randevular();
            if (key == 0) //eğer hasta seçili olmadan silme tuşuna tıklanırsa:
            {
                MessageBox.Show("Lütfen Silinecek Randevuyu Seçiniz", "Uyarı!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            }
            else
            {
                try
                {

                    if (MessageBox.Show("Silmek istediğinize emin misiniz?", "Uyarı!", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        string query = "delete from RandevuTbl where RId=" + key + "";
                        rand.RandSil(query);
                        MessageBox.Show("Randevu Başarıyla Silindi.", "Bilgi!", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                    else
                    {
                        MessageBox.Show("Randevu Silme İşlemi İptal Edildi.", "Bilgi!", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void guna2GradientButton5_Click(object sender, EventArgs e)
        {
            listele();
        }

        private void guna2GradientButton7_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Zaten Bu Sayfadasınız!", "Uyarı!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void guna2GradientButton10_Click(object sender, EventArgs e)
        {
            Hasta hs = new Hasta();
            hs.Show();
            this.Hide();
        }

        private void guna2GradientButton9_Click(object sender, EventArgs e)
        {
            Tedavi ted = new Tedavi();
            ted.Show();
            this.Hide();
        }

        private void guna2GradientButton6_Click(object sender, EventArgs e)
        {
            Receteler rec = new Receteler();
            rec.Show();
            this.Hide();
        }

        private void guna2GradientButton8_Click(object sender, EventArgs e)
        {
            CalismaSaatleri cs = new CalismaSaatleri();
            cs.Show();
            this.Hide();
        }

        private void cbAdSoyad_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            filter();
        }
        void filter()
        {
            randevular rct = new randevular();
            string query = "select * from HastaTbl where HAd like '%" + txtAra.Text + "%'";
            DataSet ds = rct.RandGoster(query);
            RandevuDGV.DataSource = ds.Tables[0];
        }

        private void RandevuDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
        bool km = false;
        private void pictureBox3_Click(object sender, EventArgs e)
        {
            if (km == false)
            {
                this.BackColor = Color.Black;
                label4.ForeColor = Color.White;
                RandevuDGV.BackgroundColor = Color.Black;
                cbAdSoyad.FillColor = Color.Black;
                cbAdSoyad.ForeColor = Color.LightGray;
                cbSaat.FillColor = Color.Black;
                cbSaat.ForeColor = Color.LightGray;
                cbTedavi.FillColor = Color.Black;
                cbTedavi.ForeColor = Color.LightGray;
                dtTarih.FillColor = Color.Black;
                dtTarih.ForeColor = Color.LightGray;
                panel1.BackColor = Color.FromArgb(00, 40, 80);
                txtAra.FillColor = Color.Black;
                txtAra.ForeColor = Color.LightGray;
                km = true;
            }
            else
            {
                this.BackColor = Color.White;
                label4.ForeColor = Color.Black;
                RandevuDGV.BackgroundColor = Color.White;
                cbAdSoyad.FillColor = Color.White;
                cbAdSoyad.ForeColor = Color.Black;
                cbSaat.FillColor = Color.White;
                cbSaat.ForeColor = Color.Black;
                cbTedavi.FillColor = Color.White;
                cbTedavi.ForeColor = Color.Black;
                dtTarih.FillColor = Color.White;
                dtTarih.ForeColor = Color.Black;
                panel1.BackColor = Color.CadetBlue;
                txtAra.FillColor = Color.White;
                txtAra.ForeColor = Color.Black;
                km = false;
            }
        }
    }
}
