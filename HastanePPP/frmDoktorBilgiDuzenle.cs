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
    public partial class frmDoktorBilgiDuzenle : Form
    {
        public string Tc;
        string eskiAdSoyad = "";
        sqlbaglantisi bgl = new sqlbaglantisi();

        private void frmDoktorBilgiDuzenle_Load(object sender, EventArgs e)
        {
            mskTc.Text = Tc;
            mskTc.ReadOnly = true;
            txtAd.MaxLength = 10;
            txtSoyad.MaxLength = 10;
            txtSifre.MaxLength = 50;
            using (SqlConnection baglanti = bgl.baglanti())
            {
                SqlCommand branslar = new SqlCommand("Select BransAd from Tbl_Branslar", baglanti);
                using (SqlDataReader dr = branslar.ExecuteReader())
                {
                    while (dr.Read()) cmbBrans.Items.Add(dr[0].ToString());
                }
                SqlCommand komut = new SqlCommand("Select DoktorAd, DoktorSoyad, DoktorBrans, DoktorSifre from Tbl_Doktorlar where DoktorTC = @p1", baglanti);
                komut.Parameters.AddWithValue("@p1", Tc);
                using (SqlDataReader dr = komut.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        txtAd.Text = dr[0].ToString().Trim();
                        txtSoyad.Text = dr[1].ToString().Trim();
                        cmbBrans.Text = dr[2].ToString().Trim();
                        txtSifre.Text = dr[3].ToString();
                        eskiAdSoyad = txtAd.Text + " " + txtSoyad.Text;
                    }
                }
            }
        }

        private void btnBilgiGuncelle_Click(object sender, EventArgs e)
        {
            if (cmbBrans.Text.Trim().Length > 10)
            {
                MessageBox.Show("Branş adı doktor kaydı için en fazla 10 karakter olabilir.");
                return;
            }
            string yeniAdSoyad = txtAd.Text.Trim() + " " + txtSoyad.Text.Trim();
            using (SqlConnection baglanti = bgl.baglanti())
            using (SqlTransaction islem = baglanti.BeginTransaction())
            {
                SqlCommand komut = new SqlCommand("update Tbl_Doktorlar set DoktorAd = @p1, DoktorSoyad = @p2, DoktorBrans = @p3, DoktorSifre = @p4 where DoktorTC = @p5", baglanti, islem);
                komut.Parameters.AddWithValue("@p1", txtAd.Text.Trim());
                komut.Parameters.AddWithValue("@p2", txtSoyad.Text.Trim());
                komut.Parameters.AddWithValue("@p3", cmbBrans.Text.Trim());
                komut.Parameters.AddWithValue("@p4", txtSifre.Text);
                komut.Parameters.AddWithValue("@p5", Tc);
                komut.ExecuteNonQuery();

                // Randevular doktor adıyla bağlı olduğu için ad değişirse onlar da güncellenir
                SqlCommand randevu = new SqlCommand("update Tbl_Randevular set Randevudoktor = @yeni where Randevudoktor = @eski", baglanti, islem);
                randevu.Parameters.AddWithValue("@yeni", yeniAdSoyad);
                randevu.Parameters.AddWithValue("@eski", eskiAdSoyad);
                randevu.ExecuteNonQuery();
                islem.Commit();
            }
            eskiAdSoyad = yeniAdSoyad;
            MessageBox.Show("Bilgileriniz Güncellendi");
        }

        public frmDoktorBilgiDuzenle()
        {
            InitializeComponent();
        }
    }
}
