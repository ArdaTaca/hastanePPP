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
    public partial class FrmDoktorDetay : Form
    {
        public string Tc;
        sqlbaglantisi bgl = new sqlbaglantisi();

        private void FrmDoktorDetay_Load(object sender, EventArgs e)
        {
            lblTc.Text = Tc;
            string adSoyad = "";
            using (SqlConnection baglanti = bgl.baglanti())
            {
                SqlCommand komut = new SqlCommand("Select DoktorAd, DoktorSoyad from Tbl_Doktorlar where DoktorTC = @p1", baglanti);
                komut.Parameters.AddWithValue("@p1", Tc);
                using (SqlDataReader dr = komut.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        adSoyad = (dr[0].ToString().Trim() + " " + dr[1].ToString().Trim()).Trim();
                    }
                }
                LblAdSoyad.Text = adSoyad;

                // Doktorun randevuları
                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter("Select * from Tbl_Randevular where Randevudoktor = @p1", baglanti);
                da.SelectCommand.Parameters.AddWithValue("@p1", adSoyad);
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            frmDoktorBilgiDuzenle fr = new frmDoktorBilgiDuzenle();
            fr.Tc = Tc;
            fr.ShowDialog();
            FrmDoktorDetay_Load(this, EventArgs.Empty);
        }

        private void btnDuyurular_Click(object sender, EventArgs e)
        {
            StringBuilder metin = new StringBuilder();
            using (SqlConnection baglanti = bgl.baglanti())
            using (SqlDataReader dr = new SqlCommand("Select Duyuru from Tbl_Duyurular order by Duyuruid desc", baglanti).ExecuteReader())
            {
                while (dr.Read()) metin.AppendLine("• " + dr[0]);
            }
            MessageBox.Show(metin.Length > 0 ? metin.ToString() : "Henüz duyuru yok.", "Duyurular");
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            rchSikayet.Text = Convert.ToString(dataGridView1.Rows[e.RowIndex].Cells["HastaSikayet"].Value);
        }

        public FrmDoktorDetay()
        {
            InitializeComponent();
        }

       
    }
}
