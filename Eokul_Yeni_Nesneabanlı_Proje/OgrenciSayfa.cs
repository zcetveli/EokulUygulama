using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Eokul_Yeni_Nesneabanlı_Proje
{
    public partial class OgrenciSayfa : Form
    {
        public OgrenciSayfa()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-EL49VF8\\ZEYNEP;Initial Catalog=Eokul_Yeni;Integrated Security=True;TrustServerCertificate=True");
        public string numara;
   
        private void OgrenciSayfa_Load(object sender, EventArgs e)
        {
            this.Text = numara+" numaralı öğrenci";//Formun textine yazı yazar.
            baglanti.Open();
            SqlCommand komut=new SqlCommand("Select * from Ogrenci where ogr_no=@p1",baglanti);
            komut.Parameters.AddWithValue("@p1",numara);
            SqlDataReader dr=komut.ExecuteReader();
            while (dr.Read())
            {
                textBox1.Text = dr[1].ToString();
                textBox2.Text = dr[2].ToString();
                maskedTextBox2.Text = dr[3].ToString();
                textBox3.Text = dr[4].ToString();
                textBox4.Text = dr[5].ToString();
                maskedTextBox1.Text = dr[6].ToString();
                maskedTextBox3.Text = dr[7].ToString();
                textBox11.Text = dr[8].ToString();
                textBox5.Text = dr[9].ToString();
                textBox6.Text = dr[10].ToString();
                textBox7.Text = dr[11].ToString();
                textBox8.Text = dr[12].ToString();
                textBox9.Text = dr[13].ToString();
                textBox10.Text = dr[14].ToString();
            }
            baglanti.Close();
        }

        
    }
}
