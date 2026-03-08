using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AForge.Video;
using AForge.Video.DirectShow;
namespace ApprealEye2
{
    public partial class KameraSec : Form
    {
        private FilterInfoCollection videoDevices;
        // Seçilen kameradan gelen görüntüyü temsil eden nesne
        private VideoCaptureDevice videoSource;
        public KameraSec()
        {
            InitializeComponent();
            videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);
            if (videoDevices.Count == 0)
            {
                MessageBox.Show("Bilgisayarınızda kamera bulunamadı!");
                return;
            }


            foreach (FilterInfo device in videoDevices)
            {
                comboBox1.Items.Add(device.Name);
            }

            // İlk cihazı varsayılan olarak seçin
            if (comboBox1.Items.Count > 0)
            {
                comboBox1.SelectedIndex = 0;
            }
        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            if (videoSource != null && videoSource.IsRunning)
            {
                videoSource.SignalToStop();
                videoSource.WaitForStop();
            }
            var next = new GuvenlikEsyaSecimi();
            next.FormClosed += (s, args) => this.Close();
            next.Show();
            this.Hide();
        }
        private void VideoSource_NewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            Bitmap frame = (Bitmap)eventArgs.Frame.Clone();
            if (pictureBox4.InvokeRequired)
            {
                pictureBox4.Invoke(new Action(() => { pictureBox4.Image = frame; }));
            }
            else
            {
                pictureBox4.Image = frame;
            }
        }

        private void KameraSec_Load(object sender, EventArgs e)
        {
            if (videoDevices.Count > 0)
            {
                // Kullanıcının seçtiği kamera
                videoSource = new VideoCaptureDevice(videoDevices[comboBox1.SelectedIndex].MonikerString);
                videoSource.NewFrame += new NewFrameEventHandler(VideoSource_NewFrame);
                videoSource.Start();
            }
        }
    }
}
