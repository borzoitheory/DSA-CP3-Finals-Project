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
            label6 = new Label();
            pictureBox8 = new PictureBox();
            pictureBox9 = new PictureBox();
            panel7 = new Panel();
            label4 = new Label();
            label5 = new Label();
            panel8 = new Panel();
            pictureBox5 = new PictureBox();
            btnStudent = new Button();
            panel9 = new Panel();
            pictureBox6 = new PictureBox();
            btnNurse = new Button();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).BeginInit();
            panel7.SuspendLayout();
            panel8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            panel9.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            SuspendLayout();
            // 
            // panel6
            // 
            panel6.Controls.Add(label6);
            panel6.Controls.Add(pictureBox8);
            panel6.Controls.Add(pictureBox9);
            panel6.Controls.Add(panel7);
            panel6.Controls.Add(panel8);
            panel6.Controls.Add(panel9);
            panel6.Dock = DockStyle.Fill;
            panel6.Location = new Point(0, 0);
            panel6.Margin = new Padding(4, 3, 4, 3);
            panel6.Name = "panel6";
            panel6.Size = new Size(933, 629);
            panel6.TabIndex = 21;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.FromArgb(6, 32, 43);
            label6.Font = new Font("Montserrat", 56F, FontStyle.Bold);
            label6.ForeColor = SystemColors.Control;
            label6.Location = new Point(376, 24);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(343, 103);
            label6.TabIndex = 24;
            label6.Text = "Banaag";
            // 
            // pictureBox8
            // 
            pictureBox8.BackColor = Color.FromArgb(6, 32, 43);
            pictureBox8.Image = (Image)resources.GetObject("pictureBox8.Image");
            pictureBox8.Location = new Point(160, 0);
            pictureBox8.Margin = new Padding(4, 3, 4, 3);
            pictureBox8.Name = "pictureBox8";
            pictureBox8.Size = new Size(400, 136);
            pictureBox8.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox8.TabIndex = 25;
            pictureBox8.TabStop = false;
            // 
            // pictureBox9
            // 
            pictureBox9.BackColor = Color.FromArgb(6, 32, 43);
            pictureBox9.Location = new Point(0, -8);
            pictureBox9.Margin = new Padding(4, 3, 4, 3);
            pictureBox9.Name = "pictureBox9";
            pictureBox9.Size = new Size(933, 144);
            pictureBox9.TabIndex = 26;
            pictureBox9.TabStop = false;
            // 
            // panel7
            // 
            panel7.Controls.Add(label4);
            panel7.Controls.Add(label5);
            panel7.Location = new Point(304, 160);
            panel7.Margin = new Padding(4, 3, 4, 3);
            panel7.Name = "panel7";
            panel7.Size = new Size(303, 129);
            panel7.TabIndex = 16;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Montserrat ExtraBold", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(9, 9);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(284, 66);
            label4.TabIndex = 5;
            label4.Text = "Welcome!";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Montserrat SemiBold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(19, 92);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(267, 22);
            label5.TabIndex = 2;
            label5.Text = "Please select a role to continue";
            // 
            // panel8
            // 
            panel8.Controls.Add(pictureBox5);
            panel8.Controls.Add(btnStudent);
            panel8.Location = new Point(541, 307);
            panel8.Margin = new Padding(4, 3, 4, 3);
            panel8.Name = "panel8";
            panel8.Size = new Size(168, 240);
            panel8.TabIndex = 15;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(9, 9);
            pictureBox5.Margin = new Padding(4, 3, 4, 3);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(149, 143);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 7;
            pictureBox5.TabStop = false;
            pictureBox5.Click += studentPictureBox_Click;
            // 
            // btnStudent
            // 
            btnStudent.BackColor = Color.FromArgb(122, 226, 207);
            btnStudent.BackgroundImageLayout = ImageLayout.None;
            btnStudent.FlatAppearance.BorderSize = 0;
            btnStudent.FlatStyle = FlatStyle.Flat;
            btnStudent.Font = new Font("Montserrat SemiBold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnStudent.ForeColor = Color.FromArgb(6, 32, 43);
            btnStudent.Location = new Point(9, 165);
            btnStudent.Margin = new Padding(0);
            btnStudent.Name = "btnStudent";
            btnStudent.Size = new Size(149, 63);
            btnStudent.TabIndex = 3;
            btnStudent.Text = "Student";
            btnStudent.UseVisualStyleBackColor = false;
            btnStudent.Click += btnStudent_Click;
            // 
            // panel9
            // 
            panel9.Controls.Add(pictureBox6);
            panel9.Controls.Add(btnNurse);
            panel9.Location = new Point(215, 307);
            panel9.Margin = new Padding(4, 3, 4, 3);
            panel9.Name = "panel9";
            panel9.Size = new Size(168, 240);
            panel9.TabIndex = 14;
            // 
            // pictureBox6
            // 
            pictureBox6.Image = (Image)resources.GetObject("pictureBox6.Image");
            pictureBox6.InitialImage = null;
            pictureBox6.Location = new Point(9, 9);
            pictureBox6.Margin = new Padding(4, 3, 4, 3);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(152, 143);
            pictureBox6.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox6.TabIndex = 6;
            pictureBox6.TabStop = false;
            pictureBox6.Click += nursePictureBox_Click;
            // 
            // btnNurse
            // 
            btnNurse.BackColor = Color.FromArgb(122, 226, 207);
            btnNurse.BackgroundImageLayout = ImageLayout.None;
            btnNurse.FlatAppearance.BorderSize = 0;
            btnNurse.FlatStyle = FlatStyle.Flat;
            btnNurse.Font = new Font("Montserrat SemiBold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNurse.ForeColor = Color.FromArgb(6, 32, 43);
            btnNurse.Location = new Point(9, 165);
            btnNurse.Margin = new Padding(4, 3, 4, 3);
            btnNurse.Name = "btnNurse";
            btnNurse.Size = new Size(152, 63);
            btnNurse.TabIndex = 1;
            btnNurse.Text = "Nurse";
            btnNurse.UseVisualStyleBackColor = false;
            btnNurse.Click += btnNurse_Click;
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
            ((System.ComponentModel.ISupportInitialize)pictureBox8).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).EndInit();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            panel8.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            panel9.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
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
        private Panel panel8;
        private PictureBox pictureBox5;
        private Button btnStudent;
        private Panel panel9;
        private PictureBox pictureBox6;
        private Button btnNurse;
    }
}

