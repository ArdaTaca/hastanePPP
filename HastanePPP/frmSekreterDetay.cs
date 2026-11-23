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
using System.Security.Cryptography;

namespace HastanePPP
{
    public partial class frmSekreterDetay : Form
    {
        public frmSekreterDetay()
        {
            InitializeComponent();
        }
        public string Tc; 
        sqlbaglantisi bgl = new sqlbaglantisi();

        private void frmSekreterDetay_Load(object sender, EventArgs e)
        {
            lblTC.Text = Tc;
            // Ad Soyad Çekme
            SqlCommand komut = new SqlCommand("Select SekreterAdSoyad from Tbl_Sekreter where SekreterTc = @p1", bgl.baglanti());
            komut.Parameters.AddWithValue("@p1", lblTC.Text);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                lblAdSoyad.Text = dr[0].ToString();
            }
            bgl.baglanti().Close();


            // Branşları Datagride aktrarma
            DataTable dt1 = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("Select * from Tbl_Branslar", bgl.baglanti());
            da.Fill(dt1);
            dataGridView1.DataSource = dt1;

            // Doktorları Datagride aktarma
            DataTable dt2 = new DataTable();
            SqlDataAdapter da2 = new SqlDataAdapter("Select (DoktorAd + ' ' + DoktorSoyad), DoktorBrans from Tbl_Doktorlar", bgl.baglanti());
            da2.Fill(dt2);  
            dataGridView2.DataSource = dt2;
            // branş combo boxa akatarma
            SqlCommand komut2 = new SqlCommand("Select BransAd from Tbl_Branslar" , bgl.baglanti()) ;
            SqlDataReader dr2 = komut2.ExecuteReader();
            while (dr2.Read())
            {
               cmbBrans.Items.Add(dr2[0]);
            }

            bgl.baglanti().Close();




        }

        private bool TcTamam
        {
            get { string d = msktc.Text.Trim(); return d.Length == 11 && d.All(char.IsDigit); }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            SqlCommand komutkaydet = new SqlCommand("insert into Tbl_Randevular (RandevuTarih , RandevuSaat , RandevuBrans,RandevuDoktor,RandevDurum,HastaTc) values (@p1,@p2,@p3,@p4,@p5,@p6)" , bgl.baglanti());
            komutkaydet.Parameters.AddWithValue("@p5", chkDurum.Checked || TcTamam);
            komutkaydet.Parameters.Add("@p6", SqlDbType.Char, 11).Value = TcTamam ? (object)msktc.Text : DBNull.Value;
            komutkaydet.Parameters.AddWithValue("@p1", msktarih.Text);
            komutkaydet.Parameters.AddWithValue("@p2", mskSaat.Text);
            komutkaydet.Parameters.AddWithValue("@p3", cmbBrans.Text);
            komutkaydet.Parameters.AddWithValue("@p4" , cmbDoktor.Text);
            komutkaydet.ExecuteNonQuery();
            bgl.baglanti() .Close();
            MessageBox.Show("Randevu Oluşturuldu");

        }

        private void cmbBrans_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbDoktor.Items.Clear();
            SqlCommand komut = new SqlCommand("Select DoktorAd , DoktorSoyad from Tbl_Doktorlar where DoktorBrans = @p1" , bgl.baglanti());
            komut.Parameters.AddWithValue("@p1" , cmbBrans.Text);
            SqlDataReader dr = komut.ExecuteReader();
            while(dr.Read())

            {
                cmbDoktor.Items.Add(dr[0] + " " + dr[1]);
            }
            bgl.baglanti().Close();
            

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlCommand komut = new SqlCommand("insert into Tbl_Duyurular (Duyuru) values (@d1)" , bgl.baglanti());
            komut.Parameters.AddWithValue("@d1" , rchduyuru.Text);
            komut.ExecuteNonQuery ();
            bgl.baglanti().Close();
            MessageBox.Show("Duyuru Oluşturuldu");

        }

        private void btnDoktor_Click(object sender, EventArgs e)
        {
            frmDoktorPaneli drp = new frmDoktorPaneli();
            drp.Show();
        }

        private void btnPanel_Click(object sender, EventArgs e)
        {
            FrmBrans frb = new FrmBrans();
            frb.Show();
        }

        // ID girilince randevunun mevcut bilgileri kutulara gelir
        private void txtİd_Leave(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtİd.Text.Trim(), out id)) return;

            string tarih = null, saat = "", brans = "", doktor = "", hastaTc = "";
            bool durum = false;
            using (SqlConnection baglanti = bgl.baglanti())
            {
                SqlCommand komut = new SqlCommand("Select RandevuTarih, RandevuSaat, RandevuBrans, Randevudoktor, RandevDurum, HastaTc from Tbl_Randevular where Randevuid = @id", baglanti);
                komut.Parameters.AddWithValue("@id", id);
                using (SqlDataReader dr = komut.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        tarih = dr[0].ToString();
                        saat = dr[1].ToString();
                        brans = dr[2].ToString().Trim();
                        doktor = dr[3].ToString().Trim();
                        durum = dr[4] != DBNull.Value && Convert.ToBoolean(dr[4]);
                        hastaTc = dr[5].ToString().Trim();
                    }
                }
            }
            if (tarih == null) return;

            msktarih.Text = tarih;
            mskSaat.Text = saat;
            cmbBrans.Text = brans;
            cmbDoktor.Text = doktor;
            chkDurum.Checked = durum;
            msktc.Text = hastaTc;
        }

        private void btnGunc_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtİd.Text.Trim(), out id))
            {
                MessageBox.Show("Lütfen geçerli bir randevu ID girin.");
                return;
            }

            using (SqlConnection baglanti = bgl.baglanti())
            {
                SqlCommand kontrol = new SqlCommand("Select Count(*) from Tbl_Randevular where Randevuid = @id", baglanti);
                kontrol.Parameters.AddWithValue("@id", id);
                int adet = (int)kontrol.ExecuteScalar();
                if (adet == 0)
                {
                    MessageBox.Show("Bu ID ile randevu bulunamadı.");
                    return;
                }
                if (adet > 1)
                {
                    MessageBox.Show("Bu ID birden fazla randevuda var, güncelleme yapılmadı.");
                    return;
                }

                SqlCommand komut = new SqlCommand("Update Tbl_Randevular set RandevuTarih = @p1, RandevuSaat = @p2, RandevuBrans = @p3, Randevudoktor = @p4, RandevDurum = @p5, HastaTc = @p6, HastaSikayet = CASE WHEN @p6 IS NULL THEN NULL ELSE HastaSikayet END where Randevuid = @id", baglanti);
                komut.Parameters.Add("@p6", SqlDbType.Char, 11).Value = TcTamam ? (object)msktc.Text : DBNull.Value;
                komut.Parameters.AddWithValue("@p1", msktarih.Text);
                komut.Parameters.AddWithValue("@p2", mskSaat.Text);
                komut.Parameters.AddWithValue("@p3", cmbBrans.Text);
                komut.Parameters.AddWithValue("@p4", cmbDoktor.Text);
                komut.Parameters.AddWithValue("@p5", chkDurum.Checked || TcTamam);
                komut.Parameters.AddWithValue("@id", id);
                komut.ExecuteNonQuery();
            }
            MessageBox.Show("Randevu Güncellendi");
        }

        private void btnList_Click(object sender, EventArgs e)
        {
            FrmRandevuListesi frl = new FrmRandevuListesi();
            frl.Show();
        }
    }
}
