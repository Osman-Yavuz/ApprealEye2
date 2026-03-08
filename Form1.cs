using Emgu.CV;
using Emgu.CV.UI;
using Emgu.CV.Face;
using Emgu.Util;
using Emgu.Util.TypeEnum;
using Emgu.CV.Text;
using Emgu.CV.Util;

namespace ApprealEye2
{
    public partial class HosGeldinEkrani : Form
    {
        public HosGeldinEkrani()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnKapatma_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDevamEt_Click(object sender, EventArgs e)
        {
            KayitEkrani girisEkrani = new KayitEkrani();
            girisEkrani.FormClosed += (s, arg) => { this.Close(); };
            girisEkrani.Show();
            this.Hide();
        }
    }
}
