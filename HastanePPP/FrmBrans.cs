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
    public partial class FrmBrans : Form
    {
        public FrmBrans()
        {
            InitializeComponent();
        }
        sqlbaglantisi bgl
            = new sqlbaglantisi();
        private void FrmBrans_Load(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("Select * from Tbl_Branslar", bgl.baglanti());
            da.Fill(dt);
            dataGridView1.DataSource = dt;

        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtsoyad.Text))
            {
                MessageBox.Show("Lütfen branş adını girin.");
                return;
            }
            using (SqlConnection baglanti = bgl.baglanti())
            {
                SqlCommand komut = new SqlCommand("insert into Tbl_Branslar (BransAd) values (@p1)", baglanti);
                komut.Parameters.AddWithValue("@p1", txtsoyad.Text.Trim());
                komut.ExecuteNonQuery();
            }
            Listele();
            MessageBox.Show("Branş Eklendi");

        }

        private void btnGucnelle_Click(object sender, EventArgs e)
        {
            byte id;
            if (!byte.TryParse(txtad.Text.Trim(), out id) || string.IsNullOrWhiteSpace(txtsoyad.Text))
            {
                MessageBox.Show("Lütfen listeden bir branş seçin ve adını girin.");
                return;
            }
            int etkilenen;
            using (SqlConnection baglanti = bgl.baglanti())
            {
                SqlCommand komut = new SqlCommand("update Tbl_Branslar set BransAd = @p1 where Bransid = @p2", baglanti);
                komut.Parameters.AddWithValue("@p1", txtsoyad.Text.Trim());
                komut.Parameters.AddWithValue("@p2", id);
                etkilenen = komut.ExecuteNonQuery();
            }
            Listele();
            MessageBox.Show(etkilenen > 0 ? "Branş Güncellendi" : "Bu ID ile branş bulunamadı.");
        }

        private void Listele()
        {
            using (SqlConnection baglanti = bgl.baglanti())
            {
                DataTable dt = new DataTable();
                new SqlDataAdapter("Select * from Tbl_Branslar", baglanti).Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            txtad.Text = Convert.ToString(dataGridView1.Rows[e.RowIndex].Cells[0].Value);
            txtsoyad.Text = Convert.ToString(dataGridView1.Rows[e.RowIndex].Cells[1].Value);
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            SqlCommand komut = new SqlCommand("Delete from Tbl_Branslar where Bransid=@p1", bgl.baglanti());
            komut.Parameters.AddWithValue("@p1", txtad.Text);
            komut.ExecuteNonQuery();
            komut.Connection.Close();
            Listele();
            MessageBox.Show("Branş Silindi");
        }
    }
}
