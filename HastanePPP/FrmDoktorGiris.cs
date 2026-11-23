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
    public partial class frmDoktorGiris : Form
    {
        sqlbaglantisi bgl = new sqlbaglantisi();

        private void btnGiris_Click(object sender, EventArgs e)
        {
            bool girisBasarili;
            using (SqlConnection baglanti = bgl.baglanti())
            {
                SqlCommand komut = new SqlCommand("Select Count(*) from Tbl_Doktorlar where DoktorTC = @p1 and DoktorSifre = @p2", baglanti);
                komut.Parameters.AddWithValue("@p1", mskTc.Text);
                komut.Parameters.AddWithValue("@p2", txtSifre.Text);
                girisBasarili = (int)komut.ExecuteScalar() > 0;
            }

            if (girisBasarili)
            {
                FrmDoktorDetay fr = new FrmDoktorDetay();
                fr.Tc = mskTc.Text;
                fr.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Hatalı TC veya Şifre");
            }
        }

        public frmDoktorGiris()
        {
            InitializeComponent();
        }
    }
}
