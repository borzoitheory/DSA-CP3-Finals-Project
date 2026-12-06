namespace BanaagClinicManagement
{
    partial class LogIn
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LogIn));
            usernameTextBox = new TextBox();
            label1 = new Label();
            dashBoardBtn = new Button();
            label2 = new Label();
            passwordTextBox = new TextBox();
            btnBack = new Button();
            label3 = new Label();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            falseInputsLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // usernameTextBox
            // 
            usernameTextBox.Font = new Font("Montserrat", 12F);
            usernameTextBox.Location = new Point(224, 222);
            usernameTextBox.Margin = new Padding(4, 3, 4, 3);
            usernameTextBox.Name = "usernameTextBox";
            usernameTextBox.Size = new Size(429, 27);
            usernameTextBox.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Montserrat SemiBold", 12.25F, FontStyle.Bold);
            label1.Location = new Point(224, 185);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(101, 24);
            label1.TabIndex = 1;
            label1.Text = "Username";
            // 
            // dashBoardBtn
            // 
            dashBoardBtn.BackColor = Color.FromArgb(122, 226, 207);
            dashBoardBtn.Font = new Font("Montserrat", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dashBoardBtn.ForeColor = Color.FromArgb(6, 32, 43);
            dashBoardBtn.Location = new Point(532, 388);
            dashBoardBtn.Margin = new Padding(4, 3, 4, 3);
            dashBoardBtn.Name = "dashBoardBtn";
            dashBoardBtn.Size = new Size(121, 55);
            dashBoardBtn.TabIndex = 2;
            dashBoardBtn.Text = "Enter";
            dashBoardBtn.UseVisualStyleBackColor = false;
            dashBoardBtn.Click += DashboardBtn;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Montserrat SemiBold", 12.25F, FontStyle.Bold);
            label2.Location = new Point(224, 286);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(96, 24);
            label2.TabIndex = 4;
            label2.Text = "Password";
            // 
            // passwordTextBox
            // 
            passwordTextBox.Font = new Font("Montserrat", 12F);
            passwordTextBox.Location = new Point(224, 323);
            passwordTextBox.Margin = new Padding(4, 3, 4, 3);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.Size = new Size(429, 27);
            passwordTextBox.TabIndex = 3;
            passwordTextBox.KeyDown += passwordTextBox_Keydown;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(122, 226, 207);
            btnBack.BackgroundImageLayout = ImageLayout.None;
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Font = new Font("Montserrat", 21.75F, FontStyle.Bold);
            btnBack.ForeColor = Color.FromArgb(6, 32, 43);
            btnBack.Location = new Point(37, 18);
            btnBack.Margin = new Padding(4, 3, 4, 3);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(56, 55);
            btnBack.TabIndex = 7;
            btnBack.Text = "<";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += LandingpageBtn;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.FromArgb(6, 32, 43);
            label3.Font = new Font("Montserrat SemiBold", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ButtonFace;
            label3.Location = new Point(103, 18);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(141, 51);
            label3.TabIndex = 6;
            label3.Text = "Log In";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.FromArgb(6, 32, 43);
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Margin = new Padding(4, 3, 4, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(933, 92);
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.FromArgb(6, 32, 43);
            pictureBox2.Location = new Point(0, 563);
            pictureBox2.Margin = new Padding(4, 3, 4, 3);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(933, 74);
            pictureBox2.TabIndex = 8;
            pictureBox2.TabStop = false;
            // 
            // falseInputsLabel
            // 
            falseInputsLabel.AutoSize = true;
            falseInputsLabel.Font = new Font("Montserrat SemiBold", 9F, FontStyle.Bold);
            falseInputsLabel.ForeColor = Color.Tomato;
            falseInputsLabel.Location = new Point(232, 368);
            falseInputsLabel.Margin = new Padding(4, 0, 4, 0);
            falseInputsLabel.Name = "falseInputsLabel";
            falseInputsLabel.Size = new Size(0, 16);
            falseInputsLabel.TabIndex = 9;
            // 
            // LogIn
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(933, 629);
            Controls.Add(falseInputsLabel);
            Controls.Add(pictureBox2);
            Controls.Add(btnBack);
            Controls.Add(label3);
            Controls.Add(pictureBox1);
            Controls.Add(label2);
            Controls.Add(passwordTextBox);
            Controls.Add(dashBoardBtn);
            Controls.Add(label1);
            Controls.Add(usernameTextBox);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 3, 4, 3);
            Name = "LogIn";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Log In";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox usernameTextBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button dashBoardBtn;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox passwordTextBox;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label falseInputsLabel;
    }
}