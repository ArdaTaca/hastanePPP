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

        public FrmDoktorDetay()
        {
            InitializeComponent();
        }

       
    }
}
