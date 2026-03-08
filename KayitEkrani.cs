using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ApprealEye2
{
    public partial class KayitEkrani : Form
    {
        public KayitEkrani()
        {
            InitializeComponent();
        }
        private bool IsValidEmail(string email)
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }
        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text) ||
               string.IsNullOrEmpty(textBox4.Text) || string.IsNullOrEmpty(maskedTextBox1.Text) || string.IsNullOrEmpty(maskedTextBox2.Text))
            {
                HataEkrani hataEkrani = new HataEkrani();
                hataEkrani.ShowDialog();
            }
            else
            {
                KameraSec kamera = new KameraSec();
                kamera.FormClosed += (s, arg) => { this.Close(); };
                kamera.Show();
                this.Hide();
            }
        }

        private void btnKapatma_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                textBox4.PasswordChar = '\0';
            }
            else
            {
                textBox4.PasswordChar = '*';
            }
        }

        private void KayitEkrani_Load(object sender, EventArgs e)
        {
            textBox5.Text = "Zorunlu Değil";
        }

        private void textBox5_Enter(object sender, EventArgs e)
        {
            if (textBox5.Text == "Zorunlu Değil")
            {
                textBox5.Text = "";
            }
        }

        private void textBox5_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox5.Text))
            {
                textBox5.Text = "Zorunlu Değil";
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            string email = textBox2.Text;
            if (!IsValidEmail(email))
            {
                MessageBox.Show("Geçerli bir e-posta adresi girin!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            GirisEkrani girisEkrani = new GirisEkrani();
            girisEkrani.FormClosed += (s, arg) => { this.Close(); };
            girisEkrani.Show();
            this.Hide();
        }
    }
}
