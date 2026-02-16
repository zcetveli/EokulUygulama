using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Eokul_Yeni_Nesneabanlı_Proje
{
    public partial class OgretmenSayfa : Form
    {
        public OgretmenSayfa()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-EL49VF8\\ZEYNEP;Initial Catalog=Eokul_Yeni;Integrated Security=True;TrustServerCertificate=True");

        private void button1_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("Select ad,soyad,ogr_no,ders,sinav1,sinav2,sozlu1,sozlu2,ortalama,durum from Ogrenci", baglanti);
            SqlDataReader dr = komut.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(dr);
            dataGridView1.DataSource = dt;
            baglanti.Close();
        }

        private void OgretmenSayfa_Load(object sender, EventArgs e)
        {
           
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen = dataGridView1.SelectedCells[0].RowIndex;
            textBox1.Text = dataGridView1.Rows[secilen].Cells[0].Value.ToString();
            textBox2.Text = dataGridView1.Rows[secilen].Cells[1].Value.ToString();
            maskedTextBox2.Text = dataGridView1.Rows[secilen].Cells[2].Value.ToString();
            textBox3.Text = dataGridView1.Rows[secilen].Cells[3].Value.ToString();
            textBox5.Text = dataGridView1.Rows[secilen].Cells[4].Value.ToString();
            textBox6.Text = dataGridView1.Rows[secilen].Cells[5].Value.ToString();
            textBox7.Text = dataGridView1.Rows[secilen].Cells[6].Value.ToString();
            textBox8.Text = dataGridView1.Rows[secilen].Cells[7].Value.ToString();
            textBox9.Text = dataGridView1.Rows[secilen].Cells[8].Value.ToString();
            textBox10.Text = dataGridView1.Rows[secilen].Cells[9].Value.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            double ortalama,s1,s2,s3,s4;
            string durum,s8;
            s1=Convert.ToDouble(textBox5.Text);
            s2=Convert.ToDouble(textBox6.Text);
            s3=Convert.ToDouble(textBox7.Text);
            s4=Convert.ToDouble(textBox8.Text);
            ortalama = (s1 + s2 + s3 + s4) / 4;
            textBox9.Text=ortalama.ToString();
            s8=textBox3.Text;   
            if(ortalama>=50)
            {
                durum = "True";
            }
            else
            {
                durum = "False";
            }
            baglanti.Open();
            SqlCommand komut=new SqlCommand("update Ogrenci set sinav1=@s1,sinav2=@s2,sozlu1=@s3,sozlu2=@s4,ortalama=@s5,durum=@s6,ders=@s8 where ogr_no=@s7",baglanti);
            komut.Parameters.AddWithValue("@s7", maskedTextBox2.Text);
            komut.Parameters.AddWithValue("@s1", textBox5.Text);
            komut.Parameters.AddWithValue("@s2", textBox6.Text);
            komut.Parameters.AddWithValue("@s3", textBox7.Text);
            komut.Parameters.AddWithValue("@s4", textBox8.Text);
            komut.Parameters.AddWithValue("@s5", decimal.Parse(textBox9.Text));
            komut.Parameters.AddWithValue("@s6", durum);
            komut.Parameters.AddWithValue("@s8", textBox3.Text);
            komut.ExecuteNonQuery();
            MessageBox.Show("Bilgiler Doğru Bir Şekilde Güncellendi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            baglanti.Close();   
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Text = null;
            textBox2.Text = null;
            textBox5.Text = null;
            textBox6.Text = null;
            textBox7.Text = null;
            textBox8.Text = null;
            textBox9.Text = null;
            textBox10.Text = null;
            maskedTextBox2.Text = null; 
           textBox3.Text = null;

        }
    }
}
