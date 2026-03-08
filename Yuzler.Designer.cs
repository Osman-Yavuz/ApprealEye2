namespace ApprealEye2
{
    partial class Yuzler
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Yuzler));
            btnKayitOl = new Button();
            btnKapatma = new Button();
            label1 = new Label();
            label2 = new Label();
            pictureBox3 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            button1 = new Button();
            flowLayoutPanel1 = new FlowLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnKayitOl
            // 
            btnKayitOl.FlatStyle = FlatStyle.Flat;
            btnKayitOl.Font = new Font("Segoe UI", 22.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnKayitOl.ForeColor = Color.White;
            btnKayitOl.Image = (Image)resources.GetObject("btnKayitOl.Image");
            btnKayitOl.Location = new Point(163, 779);
            btnKayitOl.Name = "btnKayitOl";
            btnKayitOl.Size = new Size(269, 50);
            btnKayitOl.TabIndex = 46;
            btnKayitOl.Text = "Klasörler Oluştur";
            btnKayitOl.TextAlign = ContentAlignment.TopCenter;
            btnKayitOl.UseVisualStyleBackColor = true;
            btnKayitOl.Click += btnKayitOl_Click;
            // 
            // btnKapatma
            // 
            btnKapatma.FlatStyle = FlatStyle.Flat;
            btnKapatma.Font = new Font("Segoe UI", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnKapatma.ForeColor = Color.FromArgb(39, 195, 174);
            btnKapatma.Location = new Point(565, -1);
            btnKapatma.Name = "btnKapatma";
            btnKapatma.Size = new Size(35, 35);
            btnKapatma.TabIndex = 45;
            btnKapatma.Text = "X";
            btnKapatma.TextAlign = ContentAlignment.MiddleLeft;
            btnKapatma.UseVisualStyleBackColor = true;
            btnKapatma.Click += btnKapatma_Click;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 19.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(39, 195, 174);
            label1.Location = new Point(163, 410);
            label1.Name = "label1";
            label1.Size = new Size(269, 34);
            label1.TabIndex = 43;
            label1.Text = "Klasördeki Resimler";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label2.ForeColor = Color.FromArgb(39, 195, 174);
            label2.Location = new Point(67, 264);
            label2.Name = "label2";
            label2.Size = new Size(475, 146);
            label2.TabIndex = 42;
            label2.Text = resources.GetString("label2.Text");
            label2.TextAlign = ContentAlignment.MiddleCenter;
            label2.Click += label2_Click;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(-2, 298);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(200, 712);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 41;
            pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(400, 298);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(200, 712);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 40;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(150, -1);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(300, 300);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 39;
            pictureBox1.TabStop = false;
            // 
            // button1
            // 
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 22.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Image = (Image)resources.GetObject("button1.Image");
            button1.Location = new Point(208, 850);
            button1.Name = "button1";
            button1.Size = new Size(184, 50);
            button1.TabIndex = 47;
            button1.Text = "DEVAM ET";
            button1.TextAlign = ContentAlignment.TopCenter;
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Location = new Point(163, 447);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(269, 326);
            flowLayoutPanel1.TabIndex = 48;
            flowLayoutPanel1.Paint += flowLayoutPanel1_Paint;
            // 
            // Yuzler
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(600, 900);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(button1);
            Controls.Add(btnKayitOl);
            Controls.Add(btnKapatma);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Yuzler";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Yuzler";
            FormClosing += Yuzler_FormClosing;
            Load += Yuzler_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Button btnKayitOl;
        private Button btnKapatma;
        private Label label1;
        private Label label2;
        private PictureBox pictureBox3;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
        private Button button1;
        private FlowLayoutPanel flowLayoutPanel1;
    }
}