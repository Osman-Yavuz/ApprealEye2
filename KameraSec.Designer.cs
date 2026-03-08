namespace ApprealEye2
{
    partial class KameraSec
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(KameraSec));
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            label2 = new Label();
            comboBox1 = new ComboBox();
            label1 = new Label();
            pictureBox4 = new PictureBox();
            btnKapatma = new Button();
            btnKayitOl = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(135, -1);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(330, 330);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(384, 298);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(216, 712);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 3;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(-2, 298);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(229, 712);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 4;
            pictureBox3.TabStop = false;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(39, 195, 174);
            label2.Location = new Point(131, 327);
            label2.Name = "label2";
            label2.Size = new Size(143, 32);
            label2.TabIndex = 10;
            label2.Text = "Kamera Seçin";
            // 
            // comboBox1
            // 
            comboBox1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBox1.ForeColor = Color.FromArgb(39, 195, 174);
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(280, 327);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(185, 29);
            comboBox1.TabIndex = 11;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 25.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(39, 195, 174);
            label1.Location = new Point(158, 415);
            label1.Name = "label1";
            label1.Size = new Size(273, 48);
            label1.TabIndex = 12;
            label1.Text = "Seçilen Kamera";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pictureBox4
            // 
            pictureBox4.Location = new Point(135, 466);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(330, 326);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 13;
            pictureBox4.TabStop = false;
            // 
            // btnKapatma
            // 
            btnKapatma.FlatStyle = FlatStyle.Flat;
            btnKapatma.Font = new Font("Segoe UI", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnKapatma.ForeColor = Color.FromArgb(39, 195, 174);
            btnKapatma.Location = new Point(565, -1);
            btnKapatma.Name = "btnKapatma";
            btnKapatma.Size = new Size(35, 35);
            btnKapatma.TabIndex = 14;
            btnKapatma.Text = "X";
            btnKapatma.TextAlign = ContentAlignment.MiddleLeft;
            btnKapatma.UseVisualStyleBackColor = true;
            // 
            // btnKayitOl
            // 
            btnKayitOl.FlatStyle = FlatStyle.Flat;
            btnKayitOl.Font = new Font("Segoe UI", 22.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnKayitOl.ForeColor = Color.White;
            btnKayitOl.Image = (Image)resources.GetObject("btnKayitOl.Image");
            btnKayitOl.Location = new Point(166, 798);
            btnKayitOl.Name = "btnKayitOl";
            btnKayitOl.Size = new Size(269, 46);
            btnKayitOl.TabIndex = 25;
            btnKayitOl.Text = "DEVAM ET";
            btnKayitOl.TextAlign = ContentAlignment.TopCenter;
            btnKayitOl.UseVisualStyleBackColor = true;
            btnKayitOl.Click += btnKayitOl_Click;
            // 
            // KameraSec
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(600, 900);
            Controls.Add(btnKayitOl);
            Controls.Add(btnKapatma);
            Controls.Add(pictureBox4);
            Controls.Add(label1);
            Controls.Add(comboBox1);
            Controls.Add(label2);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "KameraSec";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "KameraSec";
            Load += KameraSec_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private Label label2;
        private ComboBox comboBox1;
        private Label label1;
        private PictureBox pictureBox4;
        private Button btnKapatma;
        private Button btnKayitOl;
    }
}