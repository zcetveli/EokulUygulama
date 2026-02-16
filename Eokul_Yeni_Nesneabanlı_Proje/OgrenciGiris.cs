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

namespace Eokul_Yeni_Nesneabanlı_Proje
{
    public partial class OgrenciGiris : Form
    {
        public OgrenciGiris()
        {
            InitializeComponent();
        }
        SqlConnection baglanti=new SqlConnection("Data Source=DESKTOP-EL49VF8\\ZEYNEP;Initial Catalog=Eokul_Yeni;Integrated Security=True;TrustServerCertificate=True");
        
        private void button1_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("Select * from Ogrenci where ogr_no=@p1 and sifre=@p2",baglanti);
            komut.Parameters.AddWithValue("@p1", maskedTextBox2.Text);
            komut.Parameters.AddWithValue("@p2", textBox3.Text);
            SqlDataReader dr = komut.ExecuteReader();
            if (dr.Read())
            {
                OgrenciSayfa sayfa= new OgrenciSayfa();
                sayfa.numara = maskedTextBox2.Text;
                sayfa.Show();
                this.Hide();
                
            }
            else
            {
                MessageBox.Show("Öğrenci No veya şifreniz hatalı,Kayıt paneline yönlendiriliyorsunuz.", 
                    "Hatalı", MessageBoxButtons.OK, MessageBoxIcon.Error);
                OgrenciKayit kayit = new OgrenciKayit();
                kayit.Show();
            }
            baglanti.Close();
        }

        private void OgrenciGiris_Load(object sender, EventArgs e)
        {

        }

        
    }
}
