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
    public partial class GuvenlikEsyaSecimi : Form
    {
        public GuvenlikEsyaSecimi()
        {
            InitializeComponent();
        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            KlasorSecimi klasorSecimi = new KlasorSecimi();
            klasorSecimi.FormClosed += (s, arg) => { this.Close(); };
            klasorSecimi.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                // Açılacak dosyanın filtre ayarları; sadece resim dosyalarını göstermek için
                openFileDialog.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

                // Kullanıcı dosya seçtiyse
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Seçilen resim dosyasını PictureBox'a yükle
                        Image selectedImage = Image.FromFile(openFileDialog.FileName);

                        // Eğer önceki bir görüntü varsa, bellekten atın (opsiyonel)
                        if (pictureBox4.Image != null)
                        {
                            pictureBox4.Image.Dispose();
                        }

                        pictureBox4.Image = selectedImage;

                        // Resmin PictureBox içinde uygun şekilde görüntülenmesi için SizeMode ayarlanabilir.
                        // SizeMode: PictureBoxSizeMode.StretchImage resmi alanın içine sığdırır.
                        pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
                    }
                    catch (Exception ex)
                    {
                        // Hata olması durumunda kullanıcı bilgilendirilir.
                        MessageBox.Show("Resim yüklenirken bir hata oluştu: " + ex.Message);
                    }
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                // Açılacak dosyanın filtre ayarları; sadece resim dosyalarını göstermek için
                openFileDialog.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

                // Kullanıcı dosya seçtiyse
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Seçilen resim dosyasını PictureBox'a yükle
                        Image selectedImage = Image.FromFile(openFileDialog.FileName);

                        // Eğer önceki bir görüntü varsa, bellekten atın (opsiyonel)
                        if (pictureBox5.Image != null)
                        {
                            pictureBox5.Image.Dispose();
                        }

                        pictureBox5.Image = selectedImage;

                        // Resmin PictureBox içinde uygun şekilde görüntülenmesi için SizeMode ayarlanabilir.
                        // SizeMode: PictureBoxSizeMode.StretchImage resmi alanın içine sığdırır.
                        pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
                    }
                    catch (Exception ex)
                    {
                        // Hata olması durumunda kullanıcı bilgilendirilir.
                        MessageBox.Show("Resim yüklenirken bir hata oluştu: " + ex.Message);
                    }
                }
            }
        }

        private void btnKapatma_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
