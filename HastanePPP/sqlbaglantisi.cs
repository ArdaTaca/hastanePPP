using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient; 
namespace HastanePPP
{
    internal class sqlbaglantisi
    {
        public SqlConnection baglanti()
        {
            SqlConnection baglan = new SqlConnection("Data Source=DESKTOP-RNELQQI\\SQL2025;Initial Catalog=Hastane_Proje;Integrated Security=True;TrustServerCertificate=True");
            baglan.Open();
            return baglan;

        }
    }
}
