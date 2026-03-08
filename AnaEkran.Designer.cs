namespace ApprealEye2
{
    partial class AnaEkran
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
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox3 = new PictureBox();
            btnDevamEt = new Button();
            button1 = new Button();
            flowLayoutPanel1 = new FlowLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.logoGri;
            pictureBox1.Location = new Point(-2, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(300, 300);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.FromArgb(96, 151, 180);
            pictureBox2.Location = new Point(-2, 297);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(300, 601);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 2;
            pictureBox2.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.Location = new Point(304, 306);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(1284, 582);
            pictureBox4.TabIndex = 4;
            pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.FromArgb(96, 151, 180);
            pictureBox3.Location = new Point(297, 0);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(1304, 300);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 3;
            pictureBox3.TabStop = false;
            // 
            // btnDevamEt
            // 
            btnDevamEt.BackgroundImage = Properties.Resources.terslenmiş;
            btnDevamEt.BackgroundImageLayout = ImageLayout.None;
            btnDevamEt.FlatStyle = FlatStyle.Flat;
            btnDevamEt.Font = new Font("Segoe UI", 19.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDevamEt.ForeColor = Color.White;
            btnDevamEt.Image = Properties.Resources.terslenmiş;
            btnDevamEt.Location = new Point(12, 328);
            btnDevamEt.Name = "btnDevamEt";
            btnDevamEt.Size = new Size(266, 47);
            btnDevamEt.TabIndex = 6;
            btnDevamEt.Text = "Kamera";
            btnDevamEt.UseVisualStyleBackColor = true;
            btnDevamEt.Click += btnDevamEt_Click;
            // 
            // button1
            // 
            button1.BackgroundImage = Properties.Resources.terslenmiş;
            button1.BackgroundImageLayout = ImageLayout.None;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 19.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Image = Properties.Resources.terslenmiş;
            button1.Location = new Point(12, 429);
            button1.Name = "button1";
            button1.Size = new Size(266, 47);
            button1.TabIndex = 7;
            button1.Text = "Klasör";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Location = new Point(304, 306);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(1284, 582);
            flowLayoutPanel1.TabIndex = 8;
            // 
            // AnaEkran
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1600, 900);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(button1);
            Controls.Add(btnDevamEt);
            Controls.Add(pictureBox4);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "AnaEkran";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AnaEkran";
            Load += AnaEkran_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox4;
        private PictureBox pictureBox3;
        private Button btnDevamEt;
        private Button button1;
        private FlowLayoutPanel flowLayoutPanel1;
    }
}