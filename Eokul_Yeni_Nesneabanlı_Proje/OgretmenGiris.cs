using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Eokul_Yeni_Nesneabanlı_Proje
{
    public partial class OgretmenGiris : Form
    {
        public OgretmenGiris()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-EL49VF8\\ZEYNEP;Initial Catalog=Eokul_Yeni;Integrated Security=True;TrustServerCertificate=True");

        private void button1_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("Select * from Ogretmen where tc=@p1 and sifre=@p2", baglanti);
            komut.Parameters.AddWithValue("@p1", maskedTextBox3.Text);
            komut.Parameters.AddWithValue("@p2", textBox3.Text);
            SqlDataReader dr = komut.ExecuteReader();
            if (dr.Read())
            {
                OgretmenSayfa sayfa = new OgretmenSayfa();
                sayfa.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("TC Kimlik veya şifreniz hatalı,Kayıt paneline yönlendiriliyorsunuz.", "Hatalı", MessageBoxButtons.OK, MessageBoxIcon.Error);
                OgretmenKayit kayit = new OgretmenKayit();
                kayit.Show();
            }
            baglanti.Close();
        }

        private void OgretmenGiris_Load(object sender, EventArgs e)
        {
           

        }
    }
}
