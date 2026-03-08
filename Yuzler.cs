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
    public partial class Yuzler : Form
    {
        public static string selectedFolderPath;
        private string[] _imageFiles;
        public Yuzler()
        {
            InitializeComponent();


        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            AnaEkran anaEkran = new AnaEkran(selectedFolderPath);
            anaEkran.FormClosed += (s, arg) => { this.Close(); };
            anaEkran.Show();
            this.Hide();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }
        private void LoadImagesToFlow(string folder)
        {
            flowLayoutPanel1.Controls.Clear();

            var exts = new[] { ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".tif", ".tiff" };
            _imageFiles = Directory
                .GetFiles(folder)
                .Where(f => exts.Contains(Path.GetExtension(f).ToLower()))
                .ToArray();

            foreach (var filePath in _imageFiles)
            {
                var pb = new PictureBox
                {
                    Width = 100,
                    Height = 100,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Image = Image.FromFile(filePath),
                    Tag = filePath,
                    Cursor = Cursors.Hand,
                    Margin = new Padding(5),
                    BorderStyle = BorderStyle.FixedSingle
                };
                pb.Click += PictureBox_Click;    // 3) Tıklanınca tek tek kopyala
                flowLayoutPanel1.Controls.Add(pb);
            }
        }
        private void PictureBox_Click(object sender, EventArgs e)
        {
            var pb = (PictureBox)sender;
            var src = pb.Tag as string;

            using (var dlg = new FolderBrowserDialog { Description = "Bu resmi kopyalamak için hedef klasör seçin" })
            {
                if (dlg.ShowDialog() != DialogResult.OK)
                    return;

                var dest = Path.Combine(dlg.SelectedPath, Path.GetFileName(src));
                File.Copy(src, dest, overwrite: true);
                MessageBox.Show($"Resim kopyalandı:\n{dest}", "Başarılı",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void Yuzler_Load(object sender, EventArgs e)
        {
            using (var dlg = new FolderBrowserDialog { Description = "Resimlerin olduğu klasörü seçin" })
            {
                if (dlg.ShowDialog() != DialogResult.OK)
                {
                    Close();
                    return;
                }

                selectedFolderPath = dlg.SelectedPath;
                LoadImagesToFlow(selectedFolderPath);
            }
        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            if (_imageFiles == null || _imageFiles.Length == 0)
            {
                MessageBox.Show("Önce bir klasör seçip resimleri yükleyin.", "Uyarı",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (var img in _imageFiles)
            {
                var nameOnly = Path.GetFileNameWithoutExtension(img);
                var subDir = Path.Combine(selectedFolderPath, nameOnly);
                Directory.CreateDirectory(subDir);

                var destFile = Path.Combine(subDir, Path.GetFileName(img));
                File.Copy(img, destFile, overwrite: true);
            }

            MessageBox.Show("Tüm resimler alt klasörlere kopyalandı.", "Tamam",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Yuzler_FormClosing(object sender, FormClosingEventArgs e)
        {
            foreach (Control ctl in flowLayoutPanel1.Controls)
                if (ctl is PictureBox p && p.Image != null)
                    p.Image.Dispose();
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnKapatma_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
