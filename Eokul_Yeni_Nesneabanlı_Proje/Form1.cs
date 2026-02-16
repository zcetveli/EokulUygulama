using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Eokul_Yeni_Nesneabanlı_Proje
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OgrenciKayit kayit=new OgrenciKayit();
            kayit.Show();
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OgretmenKayit kayit=new OgretmenKayit();
            kayit.Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OgrenciGiris giris =new OgrenciGiris();
            giris.Show();
            this.Hide();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            OgretmenGiris giris = new OgretmenGiris();
            giris.Show();
            this.Hide();
        }
    }
}
