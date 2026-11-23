using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace HastanePPP
{
    public partial class FrmHastaDetay : Form
    {
        public FrmHastaDetay()
        {
            InitializeComponent();
        }
        public string tc;
        sqlbaglantisi bgl = new sqlbaglantisi();
        private void FrmHastaDetay_Load(object sender, EventArgs e)
        {
            lblTc.Text = tc;
            // Ad Soyad Çekme
            SqlCommand komut = new SqlCommand("Select HastaAd , HastaSoyad from Tbl_Hastalar where HastaTc = @p1 " , bgl.baglanti());
            komut.Parameters.AddWithValue("@p1", lblTc.Text);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                LblAdSoyad.Text = dr[0] + " " + dr[1];
            }
            bgl.baglanti().Close();
            //Randevu Geçmişi
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("Select * from Tbl_Randevular where HastaTc = @p1", bgl.baglanti());
            da.SelectCommand.Parameters.AddWithValue("@p1", tc);
            da.Fill(dt);           
            dataGridView1.DataSource = dt;

            // Branşları Çekme
            SqlCommand komut2 = new SqlCommand("Select BransAd from Tbl_Branslar", bgl.baglanti());
            SqlDataReader dr2 = komut2.ExecuteReader();
            while (dr2.Read())
            {
                cmbBrans.Items.Add(dr2[0]);
            }
            bgl.baglanti().Close();
        }

        private void cmbBrans_SelectedIndexChanged(object sender, EventArgs e)
        {
            CmbDoktor.Items.Clear();
            SqlCommand komut3 = new SqlCommand("Select DoktorAd , DoktorSoyad from Tbl_Doktorlar where  DoktorBrans = @p1" , bgl.baglanti());
            komut3.Parameters.AddWithValue("@p1", cmbBrans.Text);
            SqlDataReader dr3 = komut3.ExecuteReader();
            while (dr3.Read())
            {
                CmbDoktor.Items.Add(dr3[0] + " " + dr3[1]);
            }
            bgl.baglanti().Close();
        }

        private void CmbDoktor_SelectedIndexChanged(object sender, EventArgs e)
        {
            AktifRandevulariListele();
        }

        private void AktifRandevulariListele()
        {
            using (SqlConnection baglanti = bgl.baglanti())
            {
                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter("Select * from Tbl_Randevular where RandevuBrans = @p1 and Randevudoktor = @p2 and RandevDurum = 0", baglanti);
                da.SelectCommand.Parameters.AddWithValue("@p1", cmbBrans.Text);
                da.SelectCommand.Parameters.AddWithValue("@p2", CmbDoktor.Text);
                da.Fill(dt);
                dataGridView2.DataSource = dt;
            }
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            txtId.Text = Convert.ToString(dataGridView2.Rows[e.RowIndex].Cells["Randevuid"].Value);
        }

        private void btnRandevuAl_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtId.Text.Trim(), out id))
            {
                MessageBox.Show("Lütfen Aktif Randevular listesinden bir randevu seçin.");
                return;
            }
            int etkilenen;
            using (SqlConnection baglanti = bgl.baglanti())
            {
                SqlCommand komut = new SqlCommand("update Tbl_Randevular set RandevDurum = 1, HastaTc = @p1, HastaSikayet = @p2 where Randevuid = @p3 and RandevDurum = 0", baglanti);
                komut.Parameters.AddWithValue("@p1", tc);
                komut.Parameters.AddWithValue("@p2", rchSikayet.Text.Length > 250 ? rchSikayet.Text.Substring(0, 250) : rchSikayet.Text);
                komut.Parameters.AddWithValue("@p3", id);
                etkilenen = komut.ExecuteNonQuery();

                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter("Select * from Tbl_Randevular where HastaTc = @p1", baglanti);
                da.SelectCommand.Parameters.AddWithValue("@p1", tc);
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
            AktifRandevulariListele();
            MessageBox.Show(etkilenen > 0 ? "Randevunuz Alındı" : "Bu randevu artık müsait değil.");
        }

        private void lblBilgiDÜzen_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FrmBilgiDuzen fr = new FrmBilgiDuzen();
            fr. TcNO = lblTc.Text;
            fr.Show();

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
