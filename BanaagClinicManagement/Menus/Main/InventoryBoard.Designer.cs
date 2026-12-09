namespace BanaagClinicManagement.Menus
{
    partial class InventoryBoard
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
            panel1 = new Panel();
            panel2 = new Panel();
            textBox1 = new TextBox();
            button1 = new Button();
            d = new Panel();
            dataGridView1 = new DataGridView();
            panel7 = new Panel();
            button3 = new Button();
            button2 = new Button();
            panel14 = new Panel();
            comboBox3 = new ComboBox();
            label6 = new Label();
            panel15 = new Panel();
            panel12 = new Panel();
            comboBox2 = new ComboBox();
            label5 = new Label();
            panel13 = new Panel();
            panel10 = new Panel();
            comboBox1 = new ComboBox();
            label4 = new Label();
            panel11 = new Panel();
            panel9 = new Panel();
            panel5 = new Panel();
            lblOutofStock = new Label();
            label3 = new Label();
            panel6 = new Panel();
            panel3 = new Panel();
            lblLowStockItems = new Label();
            label2 = new Label();
            panel4 = new Panel();
            enrolledStudentsLabelWidget = new Panel();
            lblTotalItems = new Label();
            label7 = new Label();
            panel8 = new Panel();
            Item_name = new DataGridViewTextBoxColumn();
            Category = new DataGridViewTextBoxColumn();
            Supplier = new DataGridViewTextBoxColumn();
            Quantity = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            flowLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            d.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel7.SuspendLayout();
            panel14.SuspendLayout();
            panel12.SuspendLayout();
            panel10.SuspendLayout();
            panel5.SuspendLayout();
            panel3.SuspendLayout();
            enrolledStudentsLabelWidget.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 27.7499962F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(33, 33);
            label1.Margin = new Padding(6, 0, 6, 0);
            label1.Name = "label1";
            label1.Size = new Size(267, 64);
            label1.TabIndex = 2;
            label1.Text = "Inventory";
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = Color.White;
            flowLayoutPanel1.Controls.Add(panel1);
            flowLayoutPanel1.Controls.Add(d);
            flowLayoutPanel1.Location = new Point(11, 13);
            flowLayoutPanel1.Margin = new Padding(6, 5, 6, 5);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(1966, 1447);
            flowLayoutPanel1.TabIndex = 3;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(6, 32, 43);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(6, 5);
            panel1.Margin = new Padding(6, 5, 6, 5);
            panel1.Name = "panel1";
            panel1.Size = new Size(1960, 153);
            panel1.TabIndex = 3;
            // 
            // panel2
            // 
            panel2.Controls.Add(textBox1);
            panel2.Location = new Point(1120, 47);
            panel2.Margin = new Padding(7, 8, 7, 8);
            panel2.Name = "panel2";
            panel2.Size = new Size(630, 88);
            panel2.TabIndex = 8;
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(13, 20);
            textBox1.Margin = new Padding(7, 8, 7, 8);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(597, 35);
            textBox1.TabIndex = 0;
            textBox1.Text = "Search by name or ID no.";
            // 
            // button1
            // 
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Microsoft Sans Serif", 8.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(1783, 33);
            button1.Margin = new Padding(6, 5, 6, 5);
            button1.Name = "button1";
            button1.Size = new Size(107, 92);
            button1.TabIndex = 7;
            button1.Text = "[enterSearch]";
            button1.UseVisualStyleBackColor = true;
            // 
            // d
            // 
            d.BackColor = Color.FromArgb(253, 235, 158);
            d.Controls.Add(dataGridView1);
            d.Controls.Add(panel7);
            d.Controls.Add(panel5);
            d.Controls.Add(panel3);
            d.Controls.Add(enrolledStudentsLabelWidget);
            d.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            d.Location = new Point(6, 168);
            d.Margin = new Padding(6, 5, 6, 5);
            d.Name = "d";
            d.Size = new Size(1960, 1342);
            d.TabIndex = 4;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = SystemColors.ButtonHighlight;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(57, 438);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.RowTemplate.Height = 24;
            dataGridView1.Size = new Size(1851, 802);
            dataGridView1.TabIndex = 6;
            dataGridView1.RowPostPaint += dgvInventory_RowPostPaint;
            // 
            // panel7
            // 
            panel7.BackColor = Color.FromArgb(242, 247, 255);
            panel7.Controls.Add(button3);
            panel7.Controls.Add(button2);
            panel7.Controls.Add(panel14);
            panel7.Controls.Add(panel12);
            panel7.Controls.Add(panel10);
            panel7.Controls.Add(panel9);
            panel7.Location = new Point(46, 227);
            panel7.Margin = new Padding(6, 5, 6, 5);
            panel7.Name = "panel7";
            panel7.Size = new Size(1874, 187);
            panel7.TabIndex = 5;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(255, 255, 192);
            button3.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Bold);
            button3.Location = new Point(1634, 53);
            button3.Name = "button3";
            button3.Size = new Size(210, 78);
            button3.TabIndex = 8;
            button3.Text = "Add Item";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(255, 255, 192);
            button2.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Bold);
            button2.Location = new Point(1440, 53);
            button2.Name = "button2";
            button2.Size = new Size(173, 78);
            button2.TabIndex = 7;
            button2.Text = "Refresh";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // panel14
            // 
            panel14.BackColor = Color.FromArgb(255, 255, 192);
            panel14.Controls.Add(comboBox3);
            panel14.Controls.Add(label6);
            panel14.Controls.Add(panel15);
            panel14.Location = new Point(960, 20);
            panel14.Margin = new Padding(6, 5, 6, 5);
            panel14.Name = "panel14";
            panel14.Size = new Size(459, 140);
            panel14.TabIndex = 6;
            // 
            // comboBox3
            // 
            comboBox3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            comboBox3.FormattingEnabled = true;
            comboBox3.IntegralHeight = false;
            comboBox3.ItemHeight = 29;
            comboBox3.Location = new Point(227, 47);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(207, 37);
            comboBox3.TabIndex = 4;
            comboBox3.Text = "Select status";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(6, 32, 43);
            label6.Location = new Point(33, 52);
            label6.Margin = new Padding(6, 0, 6, 0);
            label6.Name = "label6";
            label6.Size = new Size(157, 29);
            label6.TabIndex = 4;
            label6.Text = "Stock Status";
            // 
            // panel15
            // 
            panel15.BackColor = Color.LightGray;
            panel15.Location = new Point(6, 1870);
            panel15.Margin = new Padding(6, 5, 6, 5);
            panel15.Name = "panel15";
            panel15.Size = new Size(373, 370);
            panel15.TabIndex = 3;
            // 
            // panel12
            // 
            panel12.BackColor = Color.FromArgb(255, 255, 192);
            panel12.Controls.Add(comboBox2);
            panel12.Controls.Add(label5);
            panel12.Controls.Add(panel13);
            panel12.Location = new Point(493, 20);
            panel12.Margin = new Padding(6, 5, 6, 5);
            panel12.Name = "panel12";
            panel12.Size = new Size(459, 140);
            panel12.TabIndex = 6;
            // 
            // comboBox2
            // 
            comboBox2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            comboBox2.FormattingEnabled = true;
            comboBox2.IntegralHeight = false;
            comboBox2.ItemHeight = 29;
            comboBox2.Location = new Point(193, 47);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(241, 37);
            comboBox2.TabIndex = 4;
            comboBox2.Text = "Select supplier";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(6, 32, 43);
            label5.Location = new Point(33, 52);
            label5.Margin = new Padding(6, 0, 6, 0);
            label5.Name = "label5";
            label5.Size = new Size(112, 29);
            label5.TabIndex = 4;
            label5.Text = "Supplier";
            // 
            // panel13
            // 
            panel13.BackColor = Color.LightGray;
            panel13.Location = new Point(6, 1870);
            panel13.Margin = new Padding(6, 5, 6, 5);
            panel13.Name = "panel13";
            panel13.Size = new Size(373, 370);
            panel13.TabIndex = 3;
            // 
            // panel10
            // 
            panel10.BackColor = Color.FromArgb(255, 255, 192);
            panel10.Controls.Add(comboBox1);
            panel10.Controls.Add(label4);
            panel10.Controls.Add(panel11);
            panel10.Location = new Point(27, 20);
            panel10.Margin = new Padding(6, 5, 6, 5);
            panel10.Name = "panel10";
            panel10.Size = new Size(459, 140);
            panel10.TabIndex = 5;
            // 
            // comboBox1
            // 
            comboBox1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            comboBox1.FormattingEnabled = true;
            comboBox1.IntegralHeight = false;
            comboBox1.ItemHeight = 29;
            comboBox1.Location = new Point(193, 47);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(241, 37);
            comboBox1.TabIndex = 4;
            comboBox1.Text = "Select category";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(6, 32, 43);
            label4.Location = new Point(33, 52);
            label4.Margin = new Padding(6, 0, 6, 0);
            label4.Name = "label4";
            label4.Size = new Size(118, 29);
            label4.TabIndex = 4;
            label4.Text = "Category";
            // 
            // panel11
            // 
            panel11.BackColor = Color.LightGray;
            panel11.Location = new Point(6, 1870);
            panel11.Margin = new Padding(6, 5, 6, 5);
            panel11.Name = "panel11";
            panel11.Size = new Size(373, 370);
            panel11.TabIndex = 3;
            // 
            // panel9
            // 
            panel9.BackColor = Color.LightGray;
            panel9.Location = new Point(6, 1870);
            panel9.Margin = new Padding(6, 5, 6, 5);
            panel9.Name = "panel9";
            panel9.Size = new Size(373, 370);
            panel9.TabIndex = 3;
            // 
            // panel5
            // 
            panel5.BackColor = Color.FromArgb(242, 247, 255);
            panel5.Controls.Add(lblOutofStock);
            panel5.Controls.Add(label3);
            panel5.Controls.Add(panel6);
            panel5.Location = new Point(1334, 53);
            panel5.Margin = new Padding(6, 5, 6, 5);
            panel5.Name = "panel5";
            panel5.Size = new Size(459, 140);
            panel5.TabIndex = 5;
            // 
            // lblOutofStock
            // 
            lblOutofStock.AutoSize = true;
            lblOutofStock.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Bold);
            lblOutofStock.ForeColor = Color.FromArgb(6, 32, 43);
            lblOutofStock.Location = new Point(267, 53);
            lblOutofStock.Margin = new Padding(6, 0, 6, 0);
            lblOutofStock.Name = "lblOutofStock";
            lblOutofStock.Size = new Size(36, 37);
            lblOutofStock.TabIndex = 7;
            lblOutofStock.Text = "0";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(6, 32, 43);
            label3.Location = new Point(33, 47);
            label3.Margin = new Padding(6, 0, 6, 0);
            label3.Name = "label3";
            label3.Size = new Size(198, 32);
            label3.TabIndex = 4;
            label3.Text = "Out of Stock: ";
            // 
            // panel6
            // 
            panel6.BackColor = Color.LightGray;
            panel6.Location = new Point(6, 1870);
            panel6.Margin = new Padding(6, 5, 6, 5);
            panel6.Name = "panel6";
            panel6.Size = new Size(373, 370);
            panel6.TabIndex = 3;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(242, 247, 255);
            panel3.Controls.Add(lblLowStockItems);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(panel4);
            panel3.Location = new Point(756, 53);
            panel3.Margin = new Padding(6, 5, 6, 5);
            panel3.Name = "panel3";
            panel3.Size = new Size(459, 140);
            panel3.TabIndex = 5;
            // 
            // lblLowStockItems
            // 
            lblLowStockItems.AutoSize = true;
            lblLowStockItems.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Bold);
            lblLowStockItems.ForeColor = Color.FromArgb(6, 32, 43);
            lblLowStockItems.Location = new Point(309, 53);
            lblLowStockItems.Margin = new Padding(6, 0, 6, 0);
            lblLowStockItems.Name = "lblLowStockItems";
            lblLowStockItems.Size = new Size(36, 37);
            lblLowStockItems.TabIndex = 6;
            lblLowStockItems.Text = "0";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(6, 32, 43);
            label2.Location = new Point(33, 47);
            label2.Margin = new Padding(6, 0, 6, 0);
            label2.Name = "label2";
            label2.Size = new Size(243, 32);
            label2.TabIndex = 4;
            label2.Text = "Low Stock Items:";
            // 
            // panel4
            // 
            panel4.BackColor = Color.LightGray;
            panel4.Location = new Point(6, 1870);
            panel4.Margin = new Padding(6, 5, 6, 5);
            panel4.Name = "panel4";
            panel4.Size = new Size(373, 370);
            panel4.TabIndex = 3;
            // 
            // enrolledStudentsLabelWidget
            // 
            enrolledStudentsLabelWidget.BackColor = Color.FromArgb(242, 247, 255);
            enrolledStudentsLabelWidget.Controls.Add(lblTotalItems);
            enrolledStudentsLabelWidget.Controls.Add(label7);
            enrolledStudentsLabelWidget.Controls.Add(panel8);
            enrolledStudentsLabelWidget.Location = new Point(169, 53);
            enrolledStudentsLabelWidget.Margin = new Padding(6, 5, 6, 5);
            enrolledStudentsLabelWidget.Name = "enrolledStudentsLabelWidget";
            enrolledStudentsLabelWidget.Size = new Size(459, 140);
            enrolledStudentsLabelWidget.TabIndex = 4;
            // 
            // lblTotalItems
            // 
            lblTotalItems.AutoSize = true;
            lblTotalItems.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Bold);
            lblTotalItems.ForeColor = Color.FromArgb(6, 32, 43);
            lblTotalItems.Location = new Point(244, 53);
            lblTotalItems.Margin = new Padding(6, 0, 6, 0);
            lblTotalItems.Name = "lblTotalItems";
            lblTotalItems.Size = new Size(36, 37);
            lblTotalItems.TabIndex = 5;
            lblTotalItems.Text = "0";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
            label7.ForeColor = Color.FromArgb(6, 32, 43);
            label7.Location = new Point(29, 47);
            label7.Margin = new Padding(6, 0, 6, 0);
            label7.Name = "label7";
            label7.Size = new Size(173, 32);
            label7.TabIndex = 4;
            label7.Text = "Total Items:";
            // 
            // panel8
            // 
            panel8.BackColor = Color.LightGray;
            panel8.Location = new Point(6, 1870);
            panel8.Margin = new Padding(6, 5, 6, 5);
            panel8.Name = "panel8";
            panel8.Size = new Size(373, 370);
            panel8.TabIndex = 3;
            // 
            // Item_name
            // 
            Item_name.HeaderText = "Item Name";
            Item_name.MinimumWidth = 125;
            Item_name.Name = "Item_name";
            Item_name.Width = 150;
            // 
            // Category
            // 
            Category.HeaderText = "Category";
            Category.MinimumWidth = 6;
            Category.Name = "Category";
            Category.Width = 150;
            // 
            // Supplier
            // 
            Supplier.HeaderText = "Supplier";
            Supplier.MinimumWidth = 6;
            Supplier.Name = "Supplier";
            Supplier.Width = 150;
            // 
            // Quantity
            // 
            Quantity.HeaderText = "Quantity";
            Quantity.MinimumWidth = 6;
            Quantity.Name = "Quantity";
            Quantity.Width = 150;
            // 
            // Status
            // 
            Status.HeaderText = "Status";
            Status.MinimumWidth = 6;
            Status.Name = "Status";
            Status.Width = 150;
            // 
            // InventoryBoard
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            Controls.Add(flowLayoutPanel1);
            Margin = new Padding(6, 5, 6, 5);
            Name = "InventoryBoard";
            Size = new Size(2013, 1498);
            Load += InventoryBoard_Load;
            flowLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            d.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel7.ResumeLayout(false);
            panel14.ResumeLayout(false);
            panel14.PerformLayout();
            panel12.ResumeLayout(false);
            panel12.PerformLayout();
            panel10.ResumeLayout(false);
            panel10.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            enrolledStudentsLabelWidget.ResumeLayout(false);
            enrolledStudentsLabelWidget.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel d;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Panel enrolledStudentsLabelWidget;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Panel panel9;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Panel panel10;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel11;
        private System.Windows.Forms.Panel panel12;
        private System.Windows.Forms.ComboBox comboBox2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panel13;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Item_name;
        private System.Windows.Forms.DataGridViewTextBoxColumn Category;
        private System.Windows.Forms.DataGridViewTextBoxColumn Supplier;
        private System.Windows.Forms.DataGridViewTextBoxColumn Quantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn Status;
        private System.Windows.Forms.Label lblTotalItems;
        private System.Windows.Forms.Label lblOutofStock;
        private System.Windows.Forms.Label lblLowStockItems;
        private Panel panel2;
        private TextBox textBox1;
        private Panel panel14;
        private ComboBox comboBox3;
        private Label label6;
        private Panel panel15;
    }
}
