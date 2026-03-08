using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;

namespace ApprealEye2
{
    public partial class AnaEkran : Form
    {
        private string _folderPath;
        private Color _selectedColor;
        private int _tolerance;
        private VideoCapture _camera;
        private CascadeClassifier _faceDetector;
        private string _kayitKlasoru;
        private Image<Bgr, byte> _kkdHelmet;
        private Image<Bgr, byte> _kkdVest;

        public AnaEkran(string folderPath)
        {
            InitializeComponent();
            _folderPath = Yuzler.selectedFolderPath;
        
            _faceDetector = new CascadeClassifier(@"C:\Users\Yavuz\Desktop\ApprealEye2\haarcascade_frontalface_alt2.xml");
        }
        private Image LoadImageAsClone(string filePath)
        {
            using (Image original = Image.FromFile(filePath))
            {
                return new Bitmap(original);
            }
        }
        private void DisplayImages(List<string> imagePaths)
        {
            flowLayoutPanel1.Controls.Clear();
            foreach (string imagePath in imagePaths)
            {
                PictureBox pb = new PictureBox
                {
                    Image = LoadImageAsClone(imagePath),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Width = 100,
                    Height = 100,
                    Margin = new Padding(0)
                };
                flowLayoutPanel1.Controls.Add(pb);
            }
        }
        private void FiltrenilenResimler_Load(object sender, EventArgs e)
        {
            List<string> filteredImages = FilterImagesByColor(_folderPath, _selectedColor, _tolerance);
            if (filteredImages.Count > 0)
            {
                DisplayImages(filteredImages);
            }
            else
            {
                MessageBox.Show("Seçtiğiniz renge uygun resim bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private List<Color> ExtractDominantColors(Image img, int numColors)
        {
            // Hız ve performans için resmi küçük bir boyuta indiriyoruz.
            Bitmap smallBmp = new Bitmap(img, new Size(50, 50));
            Dictionary<Color, int> colorFrequency = new Dictionary<Color, int>();

            for (int x = 0; x < smallBmp.Width; x++)
            {
                for (int y = 0; y < smallBmp.Height; y++)
                {
                    Color pixel = smallBmp.GetPixel(x, y);
                    // Renk değerlerini 32’lik aralıklara yuvarlayarak benzer renkleri gruplandırıyoruz.
                    int r = (pixel.R / 32) * 32;
                    int g = (pixel.G / 32) * 32;
                    int b = (pixel.B / 32) * 32;
                    Color approx = Color.FromArgb(r, g, b);

                    if (colorFrequency.ContainsKey(approx))
                        colorFrequency[approx]++;
                    else
                        colorFrequency[approx] = 1;
                }
            }

            // En sık bulunan renkleri azalan sırada alıyoruz.
            List<Color> dominantColors = colorFrequency
                .OrderByDescending(kvp => kvp.Value)
                .Select(kvp => kvp.Key)
                .Take(numColors)
                .ToList();

            return dominantColors;
        }
        private List<string> FilterImagesByColor(string folderPath, Color targetColor, int tolerance)
        {
            List<string> matchingFiles = new List<string>();
            string[] supportedExtensions = new string[] { ".jpg", ".jpeg", ".png", ".bmp", ".gif" };

            string[] files = Directory.GetFiles(folderPath, "*.*", SearchOption.TopDirectoryOnly)
                .Where(file => supportedExtensions.Contains(Path.GetExtension(file).ToLower()))
                .ToArray();

            foreach (string file in files)
            {
                try
                {
                    using (Bitmap bmp = new Bitmap(file))
                    {
                        if (ImageContainsColor(bmp, targetColor, tolerance))
                            matchingFiles.Add(file);
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Hata: {ex.Message} -- Dosya: {file}");
                }
            }
            return matchingFiles;
        }
        private bool ImageContainsColor(Bitmap bmp, Color target, int tolerance)
        {
            // Örnekleme adımı: her 5 pikselde 5’er adım atıyoruz.
            for (int x = 0; x < bmp.Width; x += 5)
            {
                for (int y = 0; y < bmp.Height; y += 5)
                {
                    Color pixel = bmp.GetPixel(x, y);
                    // Basit fark ölçüsü: her renk bileşeni arasındaki farkın toplamı
                    int diff = Math.Abs(pixel.R - target.R) +
                               Math.Abs(pixel.G - target.G) +
                               Math.Abs(pixel.B - target.B);
                    if (diff < tolerance)
                        return true;
                }
            }
            return false;
        }
        private void AnaEkran_Load(object sender, EventArgs e)
        {
            btnDevamEt.Enabled = false;

            try
            {
                _kkdHelmet = new Image<Bgr, byte>("ornek_kask.jpg");
                _kkdVest = new Image<Bgr, byte>("ornek_ust.jpg");
            }
            catch { }

            btnDevamEt.Click += KameraBaslat;
            button1.Click += KlasorSec;
        }
        private void KameraBaslat(object sender, EventArgs e)
        {
            _camera = new VideoCapture();
            _camera.ImageGrabbed += Camera_ImageGrabbed;
            _camera.Start();
        }

        private void Camera_ImageGrabbed(object sender, EventArgs e)
        {
            Mat frame = new Mat();
            _camera.Retrieve(frame);
            var img = frame.ToImage<Bgr, byte>();

            var gray = img.Convert<Gray, byte>();
            var faces = _faceDetector.DetectMultiScale(gray, 1.1, 4);

            foreach (var face in faces)
            {
                img.Draw(face, new Bgr(Color.Red), 2);

                // Burada KKD karşılaştırması yapılır (sadece şablon bazlı kontrol örneği)
                if (!KkdUygunMu(img.Copy(face)))
                {
                    string path = Path.Combine(_kayitKlasoru, $"eksik_{DateTime.Now.Ticks}.jpg");
                    img.ToBitmap().Save(path);
                }
            }

            pictureBox4.Image = img.ToBitmap();
        }

        private bool KkdUygunMu(Image<Bgr, byte> yuz)
        {
            // Basit karşılaştırma (histogram, template matching vb. entegre edebilirsin)
            // Bu örnekte sadece false döner. Gerçek karşılaştırma metodu buraya yazılır.
            return false;
        }

        private void KlasorSec(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            button1.Enabled = false;
            btnDevamEt.Enabled = true;
            pictureBox4.Enabled = false;
            pictureBox4.Visible = false;
            flowLayoutPanel1.Enabled = true;
            flowLayoutPanel1.Visible = true;

        }

        private void btnDevamEt_Click(object sender, EventArgs e)
        {
            button1.Enabled = true;
            btnDevamEt.Enabled = false;
            flowLayoutPanel1.Enabled = false;
            flowLayoutPanel1.Visible = false;
            pictureBox4.Enabled = true;
            pictureBox4.Visible = true;  
        }
    }
}
