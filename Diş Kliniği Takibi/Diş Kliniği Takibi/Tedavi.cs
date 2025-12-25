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
    public partial class Tedavi : Form
    {
        public Tedavi()
        {
            InitializeComponent();
        }

        private void Tedavi_Load(object sender, EventArgs e)
        {
            listele();
        }
        


        private void pictureBox4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        void listele()
        {
            Tedaviler ted = new Tedaviler();
            string query = "select * from TedaviTbl";
            DataSet ds = ted.TedaviGoster(query);
            TedaviDGV.DataSource = ds.Tables[0];
        }
        public void resetle()
        {
            txtTutar.Text = "";
            txtAciklama.Text = "";
            tedAdi.Text = "";
            
        }
        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {
            string query = "insert into TedaviTbl values('" + tedAdi.Text + "','" + txtTutar.Text + "','" + txtAciklama.Text+"')";
            Tedaviler ted = new Tedaviler();

            try
            {
                ted.TedaviEkle(query);
                MessageBox.Show("Tedavi Başarıyla Eklendi");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            listele();
            resetle();

        }

        private void guna2GradientButton5_Click(object sender, EventArgs e)
        {
            listele();
        }
        int key = 0;
        private void guna2GradientButton3_Click(object sender, EventArgs e)
        {
            Tedaviler ted = new Tedaviler();
            if (key == 0) //eğer hasta seçili olmadan silme tuşuna tıklanırsa:
            {
                MessageBox.Show("Lütfen Silinecek Tedaviyi Seçiniz", "Uyarı!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            }
            else
            {
                try
                {

                    if (MessageBox.Show("Silmek istediğinize emin misiniz?", "Uyarı!", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        string query = "delete from TedaviTbl where TId=" + key + "";
                        ted.TedaviSil(query);
                        MessageBox.Show("Tedavi Başarıyla Silindi.", "Bilgi!", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                    else
                    {
                        MessageBox.Show("Silme İşlemi İptal Edildi.", "Bilgi!", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void guna2GradientButton2_Click(object sender, EventArgs e)
        {
            Tedaviler ted = new Tedaviler();
            if (key == 0) //eğer tedavi seçili olmadan silme tuşuna tıklanırsa:
            {
                MessageBox.Show("Lütfen Güncellenecek Tedaviyi Seçiniz", "Uyarı!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                try
                {

                    if (MessageBox.Show("Bu Tedavinin Bilgilerini Güncellemek İstediğinize Emin Misiniz?", "Uyarı!", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        string query = "update TedaviTbl set TAd='" + tedAdi.Text + "',TUcret='" + txtTutar.Text + "',TAciklama='" + txtAciklama.Text +"' where TId=" + key + ";";
                        ted.TedaviGuncelle(query);
                        MessageBox.Show("Tedavi Bilgileri Başarıyla Güncellendi.", "Bilgi!", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                    else
                    {
                        MessageBox.Show("Tedavi Güncelleme İşlemi İptal Edildi.", "Bilgi!", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void TedaviDGV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            tedAdi.Text = TedaviDGV.SelectedRows[0].Cells[1].Value.ToString();
            txtTutar.Text = TedaviDGV.SelectedRows[0].Cells[2].Value.ToString();
            txtAciklama.Text = TedaviDGV.SelectedRows[0].Cells[3].Value.ToString();
            if (tedAdi.Text == "")
            {
                key = 0;
            }
            else
            {
                key = Convert.ToInt32(TedaviDGV.SelectedRows[0].Cells[0].Value.ToString());
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Anasayfa ans = new Anasayfa();
            ans.Show();
            this.Hide();
        }

        private void guna2GradientButton10_Click(object sender, EventArgs e)
        {
            Hasta hs = new Hasta();
            hs.Show();
            this.Hide();
        }

        private void guna2GradientButton7_Click(object sender, EventArgs e)
        {
            Randevu r = new Randevu();
            r.Show();
            this.Hide();
        }

        private void guna2GradientButton9_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Zaten Bu Sayfadasınız!", "Uyarı!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            filter();
        }
        void filter()
        {
            Tedaviler ted = new Tedaviler();
            string query = "select * from HastaTbl where HAd like '%" + txtAra.Text + "%'";
            DataSet ds = ted.TedaviGoster(query);
            TedaviDGV.DataSource = ds.Tables[0];
        }
        bool karanlikMod = false;
        private void pictureBox3_Click(object sender, EventArgs e)
        {
            if (karanlikMod == false)
            {
                this.BackColor = Color.Black;
                txtAra.FillColor = Color.Black;
                txtTutar.FillColor = Color.Black;
                txtAciklama.FillColor = Color.Black;
                tedAdi.FillColor = Color.Black;
                txtAra.ForeColor = Color.LightGray;
                txtAciklama.ForeColor = Color.LightGray;
                txtTutar.ForeColor = Color.LightGray;
                tedAdi.ForeColor = Color.LightGray;
                panel1.BackColor = Color.FromArgb(00, 40, 80);
                label2.ForeColor = Color.LightGray;
                label3.ForeColor = Color.LightGray;
                label5.ForeColor = Color.LightGray;
                label4.ForeColor = Color.White;
                TedaviDGV.BackgroundColor = Color.Black;
                karanlikMod = true;
            }
            else
            {
                this.BackColor = Color.White;
                txtAra.FillColor = Color.White;
                txtTutar.FillColor = Color.White;
                txtAciklama.FillColor = Color.White;
                tedAdi.FillColor = Color.White;
                txtAra.ForeColor = Color.Black;
                txtAciklama.ForeColor = Color.Black;
                txtTutar.ForeColor = Color.Black;
                tedAdi.ForeColor = Color.Black;
                panel1.BackColor = Color.CadetBlue;
                label2.ForeColor = Color.Black;
                label3.ForeColor = Color.Black;
                label5.ForeColor = Color.Black;
                label4.ForeColor = Color.Black;
                TedaviDGV.BackgroundColor = Color.White;
        
                karanlikMod = false;
            }
        }
    }
}
