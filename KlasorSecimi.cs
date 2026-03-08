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
    public partial class KlasorSecimi : Form
    {
        public KlasorSecimi()
        {
            InitializeComponent();
            button1.Click += Button1_Click;
        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            Yuzler yuzler = new Yuzler();
            yuzler.FormClosed += (s, arg) => { this.Close(); };
            yuzler.Show();
            this.Hide();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
        }
        private void button1_Click(object sender, EventArgs e)
        {
            using (var dlg = new FolderBrowserDialog())
            {
                dlg.Description = "Bir klasör seçin";
                if (dlg.ShowDialog() != DialogResult.OK) return;

                // Seçilen yol
                string folderPath = dlg.SelectedPath;

                // 1) Label’a klasör adını yaz
                label1.Text = Path.GetFileName(folderPath);

                // 2) Klasör ikonunu çek ve PictureBox’a at
                
            }
        }

        private void button1_MouseClick(object sender, MouseEventArgs e)
        {

        }
    }
}
