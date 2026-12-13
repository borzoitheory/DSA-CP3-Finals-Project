using System.Windows.Forms;

namespace BanaagClinicManagement
{
    partial class LandingPage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LandingPage));
            panel6 = new Panel();
            button1 = new Button();
            panel7 = new Panel();
            label4 = new Label();
            label5 = new Label();
            pictureBox6 = new PictureBox();
            label6 = new Label();
            pictureBox8 = new PictureBox();
            pictureBox1 = new PictureBox();
            pictureBox9 = new PictureBox();
            panel6.SuspendLayout();
            panel7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).BeginInit();
            SuspendLayout();
            // 
            // panel6
            // 
            panel6.Controls.Add(button1);
            panel6.Controls.Add(panel7);
            panel6.Controls.Add(pictureBox6);
            panel6.Controls.Add(label6);
            panel6.Controls.Add(pictureBox8);
            panel6.Controls.Add(pictureBox1);
            panel6.Controls.Add(pictureBox9);
            panel6.Dock = DockStyle.Fill;
            panel6.Location = new Point(0, 0);
            panel6.Margin = new Padding(4, 3, 4, 3);
            panel6.Name = "panel6";
            panel6.Size = new Size(933, 629);
            panel6.TabIndex = 21;
            // 
            // button1
            // 
            button1.BackColor = Color.White;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Montserrat SemiBold", 13.35F, FontStyle.Bold);
            button1.Location = new Point(208, 424);
            button1.Name = "button1";
            button1.Size = new Size(528, 39);
            button1.TabIndex = 27;
            button1.Text = "Tap here to fill in a new Electronic Health Record . . .";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // panel7
            // 
            panel7.Controls.Add(label4);
            panel7.Controls.Add(label5);
            panel7.Location = new Point(208, 192);
            panel7.Margin = new Padding(4, 3, 4, 3);
            panel7.Name = "panel7";
            panel7.Size = new Size(528, 129);
            panel7.TabIndex = 16;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Montserrat ExtraBold", 38F, FontStyle.Bold);
            label4.Location = new Point(104, 16);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(301, 71);
            label4.TabIndex = 5;
            label4.Text = "Welcome!";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Montserrat SemiBold", 14F, FontStyle.Bold);
            label5.Location = new Point(19, 92);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(484, 26);
            label5.TabIndex = 2;
            label5.Text = "STI Balagtas College Clinic Management System";
            // 
            // pictureBox6
            // 
            pictureBox6.BackColor = SystemColors.ControlLightLight;
            pictureBox6.Image = (Image)resources.GetObject("pictureBox6.Image");
            pictureBox6.InitialImage = null;
            pictureBox6.Location = new Point(24, 568);
            pictureBox6.Margin = new Padding(4, 3, 4, 3);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(56, 48);
            pictureBox6.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox6.TabIndex = 6;
            pictureBox6.TabStop = false;
            pictureBox6.Click += nursePictureBox_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.FromArgb(6, 32, 43);
            label6.Font = new Font("Montserrat", 60F, FontStyle.Bold);
            label6.ForeColor = SystemColors.Control;
            label6.Location = new Point(360, 40);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(366, 111);
            label6.TabIndex = 24;
            label6.Text = "Banaag";
            // 
            // pictureBox8
            // 
            pictureBox8.BackColor = Color.FromArgb(6, 32, 43);
            pictureBox8.Image = (Image)resources.GetObject("pictureBox8.Image");
            pictureBox8.Location = new Point(128, 16);
            pictureBox8.Margin = new Padding(4, 3, 4, 3);
            pictureBox8.Name = "pictureBox8";
            pictureBox8.Size = new Size(432, 152);
            pictureBox8.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox8.TabIndex = 25;
            pictureBox8.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.FromArgb(6, 32, 43);
            pictureBox1.Location = new Point(0, 552);
            pictureBox1.Margin = new Padding(4, 3, 4, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(933, 80);
            pictureBox1.TabIndex = 26;
            pictureBox1.TabStop = false;
            // 
            // pictureBox9
            // 
            pictureBox9.BackColor = Color.FromArgb(6, 32, 43);
            pictureBox9.Location = new Point(0, -8);
            pictureBox9.Margin = new Padding(4, 3, 4, 3);
            pictureBox9.Name = "pictureBox9";
            pictureBox9.Size = new Size(933, 176);
            pictureBox9.TabIndex = 26;
            pictureBox9.TabStop = false;
            // 
            // LandingPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(933, 629);
            Controls.Add(panel6);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 3, 4, 3);
            Name = "LandingPage";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Banaag: Clinic Management System";
            Load += LandingPage_Load;
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private Panel panel6;
        private Label label6;
        private PictureBox pictureBox8;
        private PictureBox pictureBox9;
        private Panel panel7;
        private Label label4;
        private Label label5;
        private PictureBox pictureBox6;
        private PictureBox pictureBox1;
        private Button button1;
    }
}

