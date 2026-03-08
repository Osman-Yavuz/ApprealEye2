namespace ApprealEye2
{
    partial class HosGeldinEkrani
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HosGeldinEkrani));
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            btnDevamEt = new Button();
            btnKapatma = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.logoGri;
            pictureBox1.Location = new Point(127, -43);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(350, 335);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(451, 298);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(150, 602);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(0, 298);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(150, 602);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 2;
            pictureBox3.TabStop = false;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 25.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(96, 151, 180);
            label1.Location = new Point(74, 298);
            label1.Name = "label1";
            label1.Size = new Size(452, 49);
            label1.TabIndex = 3;
            label1.Text = "ApprealEye'a Hoş Geldiniz";
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(96, 151, 180);
            label2.Location = new Point(156, 381);
            label2.Name = "label2";
            label2.Size = new Size(289, 389);
            label2.TabIndex = 4;
            label2.Text = resources.GetString("label2.Text");
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnDevamEt
            // 
            btnDevamEt.BackgroundImage = Properties.Resources.terslenmiş;
            btnDevamEt.BackgroundImageLayout = ImageLayout.None;
            btnDevamEt.FlatStyle = FlatStyle.Flat;
            btnDevamEt.Font = new Font("Segoe UI", 19.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDevamEt.ForeColor = Color.White;
            btnDevamEt.Image = Properties.Resources.terslenmiş;
            btnDevamEt.Location = new Point(156, 791);
            btnDevamEt.Name = "btnDevamEt";
            btnDevamEt.Size = new Size(288, 47);
            btnDevamEt.TabIndex = 5;
            btnDevamEt.Text = "Devam Et";
            btnDevamEt.UseVisualStyleBackColor = true;
            btnDevamEt.Click += btnDevamEt_Click;
            // 
            // btnKapatma
            // 
            btnKapatma.FlatStyle = FlatStyle.Flat;
            btnKapatma.Font = new Font("Segoe UI", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnKapatma.ForeColor = Color.FromArgb(96, 151, 180);
            btnKapatma.Location = new Point(566, 0);
            btnKapatma.Name = "btnKapatma";
            btnKapatma.Size = new Size(35, 35);
            btnKapatma.TabIndex = 6;
            btnKapatma.Text = "X";
            btnKapatma.TextAlign = ContentAlignment.MiddleLeft;
            btnKapatma.UseVisualStyleBackColor = true;
            btnKapatma.Click += btnKapatma_Click;
            // 
            // HosGeldinEkrani
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(600, 900);
            Controls.Add(btnKapatma);
            Controls.Add(btnDevamEt);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "HosGeldinEkrani";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private Label label1;
        private Label label2;
        private Button btnDevamEt;
        private Button btnKapatma;
    }
}
