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
    public partial class Receteler : Form
    {
        public Receteler()
        {
            InitializeComponent();
        }

        void listele()
        {
            Class1Recete rct = new Class1Recete();
            string query = "select * from ReceteTbl";
            DataSet ds = rct.ReceteGoster(query);
            ReceteDGV.DataSource = ds.Tables[0];
        }

        void filter()
        {
            Class1Recete rct = new Class1Recete();
            string query = "select * from HastaTbl where HAd like '%"+txtAra.Text+"%'";
            DataSet ds = rct.ReceteGoster(query);
            ReceteDGV.DataSource = ds.Tables[0];
        }

        public void resetle()
        {
            txtTtr.Text = "";
            txtTedAdi.Text = "";
            txtMiktar.Text = "";
            txtIlac.Text = "";
            cbAdSoyad.Text = "";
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
            if (cbAdSoyad.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bir isim seçin.");
                return;
            }

            using (SqlConnection baglanti = MyCon.GetCon())
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("SELECT * FROM RandevuTbl WHERE Hasta = @hasta", baglanti);
                komut.Parameters.AddWithValue("@hasta", cbAdSoyad.SelectedValue.ToString());

                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(komut);
                sda.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    // Tedavi kutusunu doldur
                    txtTedAdi.Text = dt.Rows[0]["Tedavi"].ToString();
                }
                else
                {
                    txtTedAdi.Text = ""; // kayıt yoksa temizle
                }
            }
        }

        private void TutarDoldur()
        {
            if (string.IsNullOrWhiteSpace(txtTedAdi.Text))
                return; // boşken sorgu atma

            using (SqlConnection baglanti = MyCon.GetCon())
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("SELECT TUcret FROM TedaviTbl WHERE TAd=@ad", baglanti);
                komut.Parameters.AddWithValue("@ad", txtTedAdi.Text);

                SqlDataReader dr = komut.ExecuteReader();
                if (dr.Read())
                    txtTtr.Text = dr["TUcret"].ToString();

                dr.Close();
            }
        }

        int key = 0;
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

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            Anasayfa ans = new Anasayfa();
            this.Hide();
            ans.Show();
        }

        

        private void Receteler_Load(object sender, EventArgs e)
        {   
            HastaDoldur();
            listele();
            panel1.BackColor=Color.FromArgb(90, 150, 155);
            
        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            
        }

        private void guna2GradientButton10_Click(object sender, EventArgs e)
        {
            Hasta hs = new Hasta();
            hs.Show();
            this.Hide();
        }

        private void guna2GradientButton7_Click(object sender, EventArgs e)
        {
            Randevu ran = new Randevu();
            ran.Show();
            this.Hide();
        }

        private void guna2GradientButton9_Click(object sender, EventArgs e)
        {
            Tedavi ted = new Tedavi();
            ted.Show();
            this.Hide();
        }

        private void guna2GradientButton8_Click(object sender, EventArgs e)
        {
            CalismaSaatleri cs = new CalismaSaatleri();
            cs.Show();
            this.Hide();
        }

        private void guna2GradientButton6_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Zaten Bu Sayfadasınız!", "Uyarı!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void cbAdSoyad_SelectionChangeCommitted(object sender, EventArgs e)
        {
            TedaviDoldur();
        }

        private void txtTtr_TextChanged(object sender, EventArgs e)
        {
            TutarDoldur();
        }

        private void txtTedAdi_TextChanged(object sender, EventArgs e)
        {
            TedaviDoldur();
        }

        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {

            SqlConnection baglanti = MyCon.GetCon();
            baglanti.Open();
            string query = "INSERT INTO ReceteTbl (HasAd, TedaviAd, TedaviUcret, Ilac, IlacMiktar) VALUES (@hasta, @tedavi, @tutar, @ilac, @miktar)";
            SqlCommand cmd = new SqlCommand(query, baglanti);
            cmd.Parameters.AddWithValue("@hasta", cbAdSoyad.Text);
            cmd.Parameters.AddWithValue("@tedavi", txtTedAdi.Text);
            cmd.Parameters.AddWithValue("@tutar", txtTtr.Text);
            cmd.Parameters.AddWithValue("@ilac", txtIlac.Text);
            cmd.Parameters.AddWithValue("@miktar", Convert.ToInt32(txtMiktar.Text));
            cmd.ExecuteNonQuery();
            baglanti.Close();
            listele();
        }
        
        private void guna2GradientButton3_Click(object sender, EventArgs e)
        {
            if (key == 0)
            {
                MessageBox.Show("Lütfen Silinecek Reçeteyi Seçiniz", "Uyarı!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Silmek istediğinize emin misiniz?", "Uyarı!", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                using (SqlConnection baglanti = MyCon.GetCon())
                {
                    baglanti.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM ReceteTbl WHERE RecId=@id", baglanti);
                    cmd.Parameters.AddWithValue("@id", key);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Reçete Başarıyla Silindi.", "Bilgi!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                listele();
                resetle();
            }
        }

        private void ReceteDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        int yep = 0;
        private void ReceteDGV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = ReceteDGV.Rows[e.RowIndex];
                key = Convert.ToInt32(row.Cells["RId"].Value); // ID sütunu adı RecId olmalı
                cbAdSoyad.Text = row.Cells["HasAd"].Value.ToString();
                txtTedAdi.Text = row.Cells["TedaviAd"].Value.ToString();
                txtTtr.Text = row.Cells["TedaviUcret"].Value.ToString();
                txtIlac.Text = row.Cells["Ilac"].Value.ToString();
                txtMiktar.Text = row.Cells["IlacMiktar"].Value.ToString();
            }
            else
            {
                key = 0;
            }

        }

        private void cbAdSoyad_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            filter();
        }
        Bitmap bitmap;
        private void guna2GradientButton2_Click(object sender, EventArgs e)
        {
            int height = ReceteDGV.Height;
            ReceteDGV.Height = ReceteDGV.RowCount * ReceteDGV.RowTemplate.Height * 2;
            bitmap = new Bitmap(ReceteDGV.Width, ReceteDGV.Height);
            ReceteDGV.DrawToBitmap(bitmap, new Rectangle(0, 10, ReceteDGV.Width, ReceteDGV.Height));
            ReceteDGV.Height = height;
            printPreviewDialog1.ShowDialog();
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            e.Graphics.DrawImage(bitmap, 0, 0);
        }

        bool karanlikMod = false;
        private void pictureBox2_Click_1(object sender, EventArgs e)
        {
            if (karanlikMod == false)
            {
                // Karanlık mod
                this.BackColor = Color.FromArgb(30, 30, 30);
                panel1.BackColor = Color.FromArgb(00,40,80);
                label2.ForeColor = Color.White;
                label6.ForeColor = Color.White;
                label3.ForeColor = Color.White;
                label5.ForeColor = Color.White;
                label1.ForeColor = Color.White;
                label9.ForeColor = Color.White;
                txtTedAdi.FillColor = Color.Black;
                txtTedAdi.ForeColor = Color.LightGray;
                txtIlac.FillColor = Color.Black;
                txtIlac.ForeColor = Color.LightGray;
                txtMiktar.ForeColor = Color.LightGray;
                txtMiktar.FillColor = Color.Black;
                txtAra.ForeColor = Color.LightGray;
                txtAra.FillColor = Color.Black;
                txtTtr.ForeColor = Color.LightGray;
                txtTtr.FillColor = Color.Black;
                cbAdSoyad.FillColor = Color.Black;
                cbAdSoyad.ForeColor = Color.LightGray;
                ReceteDGV.BackgroundColor = Color.Black;
                karanlikMod = true;
            }
            else
            {
                // Aydınlık mod
                this.BackColor = Color.White;
                panel1.BackColor = Color.FromArgb(90, 150, 155);
                label2.ForeColor = Color.Black;
                label6.ForeColor = Color.Black;
                label3.ForeColor = Color.Black;
                label5.ForeColor = Color.Black;
                label9.ForeColor = Color.Black;
                txtTedAdi.FillColor = Color.White;
                txtTedAdi.ForeColor = Color.Black;
                txtIlac.FillColor = Color.White;
                txtIlac.ForeColor = Color.Black;
                txtMiktar.ForeColor = Color.Black;
                txtMiktar.FillColor = Color.White;
                txtAra.ForeColor = Color.Black;
                txtAra.FillColor = Color.White;
                txtTtr.ForeColor = Color.Black;
                txtTtr.FillColor = Color.White;
                cbAdSoyad.FillColor = Color.White;
                cbAdSoyad.ForeColor = Color.Black;
                ReceteDGV.BackgroundColor = Color.White;


              karanlikMod = false;
            }
        }
    }
}
