using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ApprealEye2
{
    public partial class GirisEkrani : Form
    {
        public GirisEkrani()
        {
            InitializeComponent();
        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox4.Text) || string.IsNullOrEmpty(textBox1.Text))
            {
                HataEkrani2 hataEkrani2 = new HataEkrani2();
                hataEkrani2.ShowDialog();
            }
            else
            {
                KameraSec kamera = new KameraSec();
                kamera.FormClosed += (s, arg) => { this.Close(); };
                kamera.Show();
                this.Hide();
            }
        }
    }
}
