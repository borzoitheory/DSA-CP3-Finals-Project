namespace BanaagClinicManagement.Menus
{
    partial class EHRBoard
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            panel2 = new Panel();
            panel1 = new Panel();
            label3 = new Label();
            label2 = new Label();
            cmbSearchField = new ComboBox();
            searchTxBx = new TextBox();
            d = new Panel();
            dataGridView_1 = new DataGridView();
            panel10 = new Panel();
            ascendingOrderBtn = new Button();
            button4 = new Button();
            button5 = new Button();
            button3 = new Button();
            panel13 = new Panel();
            label5 = new Label();
            panel14 = new Panel();
            recentsCmBx = new ComboBox();
            panel11 = new Panel();
            programsCmBx = new ComboBox();
            label4 = new Label();
            panel12 = new Panel();
            button2 = new Button();
            label9 = new Label();
            flowLayoutPanel1.SuspendLayout();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            d.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView_1).BeginInit();
            panel10.SuspendLayout();
            panel13.SuspendLayout();
            panel11.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Montserrat Black", 27.7499962F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(28, 24);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(544, 51);
            label1.TabIndex = 2;
            label1.Text = "Electronic Health Records";
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(panel2);
            flowLayoutPanel1.Controls.Add(d);
            flowLayoutPanel1.Location = new Point(8, 8);
            flowLayoutPanel1.Margin = new Padding(4, 3, 4, 3);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(1372, 880);
            flowLayoutPanel1.TabIndex = 3;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(6, 32, 43);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(panel1);
            panel2.Location = new Point(4, 3);
            panel2.Margin = new Padding(4, 3, 4, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(1368, 98);
            panel2.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(cmbSearchField);
            panel1.Controls.Add(searchTxBx);
            panel1.Location = new Point(624, 16);
            panel1.Margin = new Padding(5);
            panel1.Name = "panel1";
            panel1.Size = new Size(729, 65);
            panel1.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Montserrat SemiBold", 8.999999F, FontStyle.Bold);
            label3.ForeColor = Color.White;
            label3.Location = new Point(280, 8);
            label3.Name = "label3";
            label3.Size = new Size(106, 16);
            label3.TabIndex = 17;
            label3.Text = "Search by Initial:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Montserrat SemiBold", 8.999999F, FontStyle.Bold);
            label2.ForeColor = Color.White;
            label2.Location = new Point(8, 8);
            label2.Name = "label2";
            label2.Size = new Size(73, 16);
            label2.TabIndex = 16;
            label2.Text = "Search by: ";
            // 
            // cmbSearchField
            // 
            cmbSearchField.Font = new Font("Montserrat SemiBold", 12F, FontStyle.Bold);
            cmbSearchField.FormattingEnabled = true;
            cmbSearchField.Location = new Point(16, 32);
            cmbSearchField.Name = "cmbSearchField";
            cmbSearchField.Size = new Size(257, 30);
            cmbSearchField.TabIndex = 15;
            // 
            // searchTxBx
            // 
            searchTxBx.Font = new Font("Montserrat SemiBold", 12F, FontStyle.Bold);
            searchTxBx.Location = new Point(296, 32);
            searchTxBx.Margin = new Padding(5);
            searchTxBx.Name = "searchTxBx";
            searchTxBx.Size = new Size(419, 27);
            searchTxBx.TabIndex = 0;
            // 
            // d
            // 
            d.BackColor = Color.FromArgb(253, 235, 158);
            d.Controls.Add(dataGridView_1);
            d.Controls.Add(panel10);
            d.Controls.Add(label9);
            d.Font = new Font("Microsoft Sans Serif", 9.749999F, FontStyle.Bold);
            d.Location = new Point(4, 107);
            d.Margin = new Padding(4, 3, 4, 3);
            d.Name = "d";
            d.Size = new Size(1368, 805);
            d.TabIndex = 1;
            // 
            // dataGridView_1
            // 
            dataGridView_1.AllowUserToAddRows = false;
            dataGridView_1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView_1.BackgroundColor = SystemColors.ButtonHighlight;
            dataGridView_1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView_1.Location = new Point(40, 200);
            dataGridView_1.Margin = new Padding(2);
            dataGridView_1.Name = "dataGridView_1";
            dataGridView_1.RowHeadersWidth = 51;
            dataGridView_1.RowTemplate.Height = 24;
            dataGridView_1.Size = new Size(1296, 560);
            dataGridView_1.TabIndex = 14;
            // 
            // panel10
            // 
            panel10.BackColor = Color.White;
            panel10.Controls.Add(ascendingOrderBtn);
            panel10.Controls.Add(button4);
            panel10.Controls.Add(button5);
            panel10.Controls.Add(button3);
            panel10.Controls.Add(panel13);
            panel10.Controls.Add(panel11);
            panel10.Controls.Add(button2);
            panel10.Location = new Point(32, 73);
            panel10.Name = "panel10";
            panel10.Size = new Size(1312, 112);
            panel10.TabIndex = 9;
            // 
            // ascendingOrderBtn
            // 
            ascendingOrderBtn.BackColor = Color.FromArgb(255, 255, 192);
            ascendingOrderBtn.FlatStyle = FlatStyle.Popup;
            ascendingOrderBtn.Font = new Font("Montserrat SemiBold", 12F, FontStyle.Bold);
            ascendingOrderBtn.Location = new Point(704, 11);
            ascendingOrderBtn.Margin = new Padding(2);
            ascendingOrderBtn.Name = "ascendingOrderBtn";
            ascendingOrderBtn.Size = new Size(120, 40);
            ascendingOrderBtn.TabIndex = 13;
            ascendingOrderBtn.Text = "Ascending";
            ascendingOrderBtn.UseVisualStyleBackColor = false;
            ascendingOrderBtn.Click += ascendingOrderBtn_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(255, 255, 192);
            button4.FlatStyle = FlatStyle.Popup;
            button4.Font = new Font("Montserrat SemiBold", 12F, FontStyle.Bold);
            button4.Location = new Point(704, 61);
            button4.Margin = new Padding(2);
            button4.Name = "button4";
            button4.Size = new Size(120, 40);
            button4.TabIndex = 12;
            button4.Text = "Refresh";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(255, 255, 192);
            button5.FlatStyle = FlatStyle.Popup;
            button5.Font = new Font("Montserrat SemiBold", 12F, FontStyle.Bold);
            button5.ForeColor = Color.FromArgb(6, 32, 43);
            button5.Location = new Point(1144, 16);
            button5.Margin = new Padding(2);
            button5.Name = "button5";
            button5.Size = new Size(152, 73);
            button5.TabIndex = 11;
            button5.Text = "Remove Selected Row";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(255, 255, 192);
            button3.FlatStyle = FlatStyle.Popup;
            button3.Font = new Font("Montserrat SemiBold", 12F, FontStyle.Bold);
            button3.ForeColor = Color.FromArgb(6, 32, 43);
            button3.Location = new Point(1016, 16);
            button3.Margin = new Padding(2);
            button3.Name = "button3";
            button3.Size = new Size(120, 73);
            button3.TabIndex = 11;
            button3.Text = "Update EHR";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // panel13
            // 
            panel13.BackColor = Color.FromArgb(255, 255, 192);
            panel13.Controls.Add(label5);
            panel13.Controls.Add(panel14);
            panel13.Controls.Add(recentsCmBx);
            panel13.Location = new Point(392, 12);
            panel13.Margin = new Padding(4, 3, 4, 3);
            panel13.Name = "panel13";
            panel13.Size = new Size(296, 84);
            panel13.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Montserrat SemiBold", 12F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(6, 32, 43);
            label5.Location = new Point(88, 16);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(121, 22);
            label5.TabIndex = 4;
            label5.Text = "Recent in the";
            // 
            // panel14
            // 
            panel14.BackColor = Color.LightGray;
            panel14.Location = new Point(4, 1122);
            panel14.Margin = new Padding(4, 3, 4, 3);
            panel14.Name = "panel14";
            panel14.Size = new Size(261, 222);
            panel14.TabIndex = 3;
            // 
            // recentsCmBx
            // 
            recentsCmBx.AccessibleRole = AccessibleRole.None;
            recentsCmBx.Font = new Font("Montserrat SemiBold", 11.25F, FontStyle.Bold);
            recentsCmBx.FormattingEnabled = true;
            recentsCmBx.Location = new Point(16, 40);
            recentsCmBx.Margin = new Padding(4, 3, 4, 3);
            recentsCmBx.Name = "recentsCmBx";
            recentsCmBx.Size = new Size(272, 29);
            recentsCmBx.TabIndex = 1;
            recentsCmBx.Text = "last 30 days";
            recentsCmBx.SelectedIndexChanged += recentsCmBx_SelectedIndexChanged;
            // 
            // panel11
            // 
            panel11.BackColor = Color.FromArgb(255, 255, 192);
            panel11.Controls.Add(programsCmBx);
            panel11.Controls.Add(label4);
            panel11.Controls.Add(panel12);
            panel11.Location = new Point(19, 12);
            panel11.Margin = new Padding(4, 3, 4, 3);
            panel11.Name = "panel11";
            panel11.Size = new Size(365, 84);
            panel11.TabIndex = 9;
            // 
            // programsCmBx
            // 
            programsCmBx.Font = new Font("Montserrat SemiBold", 11.25F, FontStyle.Bold);
            programsCmBx.FormattingEnabled = true;
            programsCmBx.IntegralHeight = false;
            programsCmBx.ItemHeight = 21;
            programsCmBx.Location = new Point(16, 40);
            programsCmBx.Margin = new Padding(2);
            programsCmBx.Name = "programsCmBx";
            programsCmBx.Size = new Size(336, 29);
            programsCmBx.TabIndex = 4;
            programsCmBx.Text = "Select program";
            programsCmBx.SelectedIndexChanged += programsCmBx_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Montserrat SemiBold", 12F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(6, 32, 43);
            label4.Location = new Point(136, 16);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(83, 22);
            label4.TabIndex = 4;
            label4.Text = "Program";
            // 
            // panel12
            // 
            panel12.BackColor = Color.LightGray;
            panel12.Location = new Point(4, 1122);
            panel12.Margin = new Padding(4, 3, 4, 3);
            panel12.Name = "panel12";
            panel12.Size = new Size(261, 222);
            panel12.TabIndex = 3;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(255, 255, 192);
            button2.FlatStyle = FlatStyle.Popup;
            button2.Font = new Font("Montserrat SemiBold", 12F, FontStyle.Bold);
            button2.ForeColor = Color.FromArgb(6, 32, 43);
            button2.Location = new Point(832, 16);
            button2.Margin = new Padding(2);
            button2.Name = "button2";
            button2.Size = new Size(177, 73);
            button2.TabIndex = 8;
            button2.Text = "Add Student EHR";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Montserrat", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.FromArgb(6, 32, 43);
            label9.Location = new Point(19, 23);
            label9.Margin = new Padding(4, 0, 4, 0);
            label9.Name = "label9";
            label9.Size = new Size(208, 44);
            label9.TabIndex = 7;
            label9.Text = "Record List";
            // 
            // EHRBoard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            Controls.Add(flowLayoutPanel1);
            Margin = new Padding(4, 3, 4, 3);
            Name = "EHRBoard";
            Size = new Size(1409, 899);
            flowLayoutPanel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            d.ResumeLayout(false);
            d.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView_1).EndInit();
            panel10.ResumeLayout(false);
            panel13.ResumeLayout(false);
            panel13.PerformLayout();
            panel11.ResumeLayout(false);
            panel11.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.TextBox searchTxBx;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel d;
        private System.Windows.Forms.ComboBox recentsCmBx;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button button2;
        private Panel panel10;
        private Panel panel11;
        private ComboBox programsCmBx;
        private Label label4;
        private Panel panel12;
        private Panel panel13;
        private Label label5;
        private Panel panel14;
        private DataGridView dataGridView_1;
        private Button button3;
        private Button button4;
        private Button ascendingOrderBtn;
        private ComboBox cmbSearchField;
        private Button button5;
        private Label label3;
        private Label label2;
    }
}
