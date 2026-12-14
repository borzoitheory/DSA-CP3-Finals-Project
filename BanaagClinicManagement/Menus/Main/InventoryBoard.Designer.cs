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
            button1 = new Button();
            panel2 = new Panel();
            searchTxBx = new TextBox();
            d = new Panel();
            dataGridView1 = new DataGridView();
            panel7 = new Panel();
            removeItemBtn = new Button();
            button3 = new Button();
            button2 = new Button();
            panel14 = new Panel();
            selectStatusCmBx = new ComboBox();
            label6 = new Label();
            panel15 = new Panel();
            panel12 = new Panel();
            selectSupplierCmBx = new ComboBox();
            label5 = new Label();
            panel13 = new Panel();
            panel10 = new Panel();
            selectCategoryCmBx = new ComboBox();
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
            label1.Font = new Font("Montserrat Black", 27.7499962F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(28, 24);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(217, 51);
            label1.TabIndex = 2;
            label1.Text = "Inventory";
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = Color.White;
            flowLayoutPanel1.Controls.Add(panel1);
            flowLayoutPanel1.Controls.Add(d);
            flowLayoutPanel1.Location = new Point(8, 8);
            flowLayoutPanel1.Margin = new Padding(4, 3, 4, 3);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(1376, 880);
            flowLayoutPanel1.TabIndex = 3;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(6, 32, 43);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(4, 3);
            panel1.Margin = new Padding(4, 3, 4, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(1368, 98);
            panel1.TabIndex = 3;
            // 
            // button1
            // 
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Montserrat SemiBold", 8.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(1232, 32);
            button1.Margin = new Padding(5);
            button1.Name = "button1";
            button1.Size = new Size(75, 43);
            button1.TabIndex = 9;
            button1.Text = "Search";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(searchTxBx);
            panel2.Location = new Point(784, 28);
            panel2.Margin = new Padding(5);
            panel2.Name = "panel2";
            panel2.Size = new Size(441, 53);
            panel2.TabIndex = 8;
            // 
            // searchTxBx
            // 
            searchTxBx.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            searchTxBx.Location = new Point(9, 12);
            searchTxBx.Margin = new Padding(5);
            searchTxBx.Name = "searchTxBx";
            searchTxBx.Size = new Size(419, 26);
            searchTxBx.TabIndex = 0;
            searchTxBx.Text = "Search by name or ID no.";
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
            d.Location = new Point(4, 107);
            d.Margin = new Padding(4, 3, 4, 3);
            d.Name = "d";
            d.Size = new Size(1372, 805);
            d.TabIndex = 4;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = SystemColors.ButtonHighlight;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(16, 263);
            dataGridView1.Margin = new Padding(2);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.RowTemplate.Height = 24;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(1344, 497);
            dataGridView1.TabIndex = 6;
            dataGridView1.RowPostPaint += dgvInventory_RowPostPaint;
            // 
            // panel7
            // 
            panel7.BackColor = Color.FromArgb(242, 247, 255);
            panel7.Controls.Add(removeItemBtn);
            panel7.Controls.Add(button3);
            panel7.Controls.Add(button2);
            panel7.Controls.Add(panel14);
            panel7.Controls.Add(panel12);
            panel7.Controls.Add(panel10);
            panel7.Controls.Add(panel9);
            panel7.Location = new Point(32, 136);
            panel7.Margin = new Padding(4, 3, 4, 3);
            panel7.Name = "panel7";
            panel7.Size = new Size(1312, 112);
            panel7.TabIndex = 5;
            // 
            // removeItemBtn
            // 
            removeItemBtn.BackColor = Color.FromArgb(255, 255, 192);
            removeItemBtn.FlatStyle = FlatStyle.Popup;
            removeItemBtn.Font = new Font("Microsoft Sans Serif", 34F, FontStyle.Bold);
            removeItemBtn.Location = new Point(1224, 22);
            removeItemBtn.Margin = new Padding(2);
            removeItemBtn.Name = "removeItemBtn";
            removeItemBtn.Size = new Size(72, 64);
            removeItemBtn.TabIndex = 8;
            removeItemBtn.Text = "-";
            removeItemBtn.UseVisualStyleBackColor = false;
            removeItemBtn.Click += removeItemBtn_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(255, 255, 192);
            button3.FlatStyle = FlatStyle.Popup;
            button3.Font = new Font("Microsoft Sans Serif", 32F, FontStyle.Bold);
            button3.Location = new Point(1144, 22);
            button3.Margin = new Padding(2);
            button3.Name = "button3";
            button3.Size = new Size(72, 64);
            button3.TabIndex = 8;
            button3.Text = "+";
            button3.UseVisualStyleBackColor = false;
            button3.Click += addItemBtn_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(255, 255, 192);
            button2.FlatStyle = FlatStyle.Popup;
            button2.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Bold);
            button2.Location = new Point(1008, 16);
            button2.Margin = new Padding(2);
            button2.Name = "button2";
            button2.Size = new Size(121, 75);
            button2.TabIndex = 7;
            button2.Text = "Refresh";
            button2.UseVisualStyleBackColor = false;
            button2.Click += dgvRefreshBtn_Click;
            // 
            // panel14
            // 
            panel14.BackColor = Color.FromArgb(255, 255, 192);
            panel14.Controls.Add(selectStatusCmBx);
            panel14.Controls.Add(label6);
            panel14.Controls.Add(panel15);
            panel14.Location = new Point(672, 12);
            panel14.Margin = new Padding(4, 3, 4, 3);
            panel14.Name = "panel14";
            panel14.Size = new Size(321, 84);
            panel14.TabIndex = 6;
            // 
            // selectStatusCmBx
            // 
            selectStatusCmBx.Font = new Font("Montserrat SemiBold", 11.25F, FontStyle.Bold);
            selectStatusCmBx.FormattingEnabled = true;
            selectStatusCmBx.IntegralHeight = false;
            selectStatusCmBx.ItemHeight = 21;
            selectStatusCmBx.Location = new Point(16, 40);
            selectStatusCmBx.Margin = new Padding(2);
            selectStatusCmBx.Name = "selectStatusCmBx";
            selectStatusCmBx.Size = new Size(288, 29);
            selectStatusCmBx.TabIndex = 4;
            selectStatusCmBx.Text = "Select status";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(6, 32, 43);
            label6.Location = new Point(104, 16);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(113, 20);
            label6.TabIndex = 4;
            label6.Text = "Stock Status";
            // 
            // panel15
            // 
            panel15.BackColor = Color.LightGray;
            panel15.Location = new Point(4, 1122);
            panel15.Margin = new Padding(4, 3, 4, 3);
            panel15.Name = "panel15";
            panel15.Size = new Size(261, 222);
            panel15.TabIndex = 3;
            // 
            // panel12
            // 
            panel12.BackColor = Color.FromArgb(255, 255, 192);
            panel12.Controls.Add(selectSupplierCmBx);
            panel12.Controls.Add(label5);
            panel12.Controls.Add(panel13);
            panel12.Location = new Point(345, 12);
            panel12.Margin = new Padding(4, 3, 4, 3);
            panel12.Name = "panel12";
            panel12.Size = new Size(321, 84);
            panel12.TabIndex = 6;
            // 
            // selectSupplierCmBx
            // 
            selectSupplierCmBx.Font = new Font("Montserrat SemiBold", 11.25F, FontStyle.Bold);
            selectSupplierCmBx.FormattingEnabled = true;
            selectSupplierCmBx.IntegralHeight = false;
            selectSupplierCmBx.ItemHeight = 21;
            selectSupplierCmBx.Location = new Point(16, 40);
            selectSupplierCmBx.Margin = new Padding(2);
            selectSupplierCmBx.Name = "selectSupplierCmBx";
            selectSupplierCmBx.Size = new Size(289, 29);
            selectSupplierCmBx.TabIndex = 4;
            selectSupplierCmBx.Text = "Select supplier";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(6, 32, 43);
            label5.Location = new Point(120, 16);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(75, 20);
            label5.TabIndex = 4;
            label5.Text = "Supplier";
            // 
            // panel13
            // 
            panel13.BackColor = Color.LightGray;
            panel13.Location = new Point(4, 1122);
            panel13.Margin = new Padding(4, 3, 4, 3);
            panel13.Name = "panel13";
            panel13.Size = new Size(261, 222);
            panel13.TabIndex = 3;
            // 
            // panel10
            // 
            panel10.BackColor = Color.FromArgb(255, 255, 192);
            panel10.Controls.Add(selectCategoryCmBx);
            panel10.Controls.Add(label4);
            panel10.Controls.Add(panel11);
            panel10.Location = new Point(19, 12);
            panel10.Margin = new Padding(4, 3, 4, 3);
            panel10.Name = "panel10";
            panel10.Size = new Size(321, 84);
            panel10.TabIndex = 5;
            // 
            // selectCategoryCmBx
            // 
            selectCategoryCmBx.Font = new Font("Montserrat SemiBold", 11.25F, FontStyle.Bold);
            selectCategoryCmBx.FormattingEnabled = true;
            selectCategoryCmBx.IntegralHeight = false;
            selectCategoryCmBx.ItemHeight = 21;
            selectCategoryCmBx.Location = new Point(16, 40);
            selectCategoryCmBx.Margin = new Padding(2);
            selectCategoryCmBx.Name = "selectCategoryCmBx";
            selectCategoryCmBx.Size = new Size(296, 29);
            selectCategoryCmBx.TabIndex = 4;
            selectCategoryCmBx.Text = "Select category";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(6, 32, 43);
            label4.Location = new Point(112, 16);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(81, 20);
            label4.TabIndex = 4;
            label4.Text = "Category";
            // 
            // panel11
            // 
            panel11.BackColor = Color.LightGray;
            panel11.Location = new Point(4, 1122);
            panel11.Margin = new Padding(4, 3, 4, 3);
            panel11.Name = "panel11";
            panel11.Size = new Size(261, 222);
            panel11.TabIndex = 3;
            // 
            // panel9
            // 
            panel9.BackColor = Color.LightGray;
            panel9.Location = new Point(4, 1122);
            panel9.Margin = new Padding(4, 3, 4, 3);
            panel9.Name = "panel9";
            panel9.Size = new Size(261, 222);
            panel9.TabIndex = 3;
            // 
            // panel5
            // 
            panel5.BackColor = Color.FromArgb(242, 247, 255);
            panel5.Controls.Add(lblOutofStock);
            panel5.Controls.Add(label3);
            panel5.Controls.Add(panel6);
            panel5.Location = new Point(934, 32);
            panel5.Margin = new Padding(4, 3, 4, 3);
            panel5.Name = "panel5";
            panel5.Size = new Size(321, 84);
            panel5.TabIndex = 5;
            // 
            // lblOutofStock
            // 
            lblOutofStock.AutoSize = true;
            lblOutofStock.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Bold);
            lblOutofStock.ForeColor = Color.FromArgb(6, 32, 43);
            lblOutofStock.Location = new Point(187, 32);
            lblOutofStock.Margin = new Padding(4, 0, 4, 0);
            lblOutofStock.Name = "lblOutofStock";
            lblOutofStock.Size = new Size(25, 26);
            lblOutofStock.TabIndex = 7;
            lblOutofStock.Text = "0";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(6, 32, 43);
            label3.Location = new Point(23, 28);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(135, 24);
            label3.TabIndex = 4;
            label3.Text = "Out of Stock: ";
            // 
            // panel6
            // 
            panel6.BackColor = Color.LightGray;
            panel6.Location = new Point(4, 1122);
            panel6.Margin = new Padding(4, 3, 4, 3);
            panel6.Name = "panel6";
            panel6.Size = new Size(261, 222);
            panel6.TabIndex = 3;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(242, 247, 255);
            panel3.Controls.Add(lblLowStockItems);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(panel4);
            panel3.Location = new Point(529, 32);
            panel3.Margin = new Padding(4, 3, 4, 3);
            panel3.Name = "panel3";
            panel3.Size = new Size(321, 84);
            panel3.TabIndex = 5;
            // 
            // lblLowStockItems
            // 
            lblLowStockItems.AutoSize = true;
            lblLowStockItems.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Bold);
            lblLowStockItems.ForeColor = Color.FromArgb(6, 32, 43);
            lblLowStockItems.Location = new Point(216, 32);
            lblLowStockItems.Margin = new Padding(4, 0, 4, 0);
            lblLowStockItems.Name = "lblLowStockItems";
            lblLowStockItems.Size = new Size(25, 26);
            lblLowStockItems.TabIndex = 6;
            lblLowStockItems.Text = "0";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(6, 32, 43);
            label2.Location = new Point(23, 28);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(166, 24);
            label2.TabIndex = 4;
            label2.Text = "Low Stock Items:";
            // 
            // panel4
            // 
            panel4.BackColor = Color.LightGray;
            panel4.Location = new Point(4, 1122);
            panel4.Margin = new Padding(4, 3, 4, 3);
            panel4.Name = "panel4";
            panel4.Size = new Size(261, 222);
            panel4.TabIndex = 3;
            // 
            // enrolledStudentsLabelWidget
            // 
            enrolledStudentsLabelWidget.BackColor = Color.FromArgb(242, 247, 255);
            enrolledStudentsLabelWidget.Controls.Add(lblTotalItems);
            enrolledStudentsLabelWidget.Controls.Add(label7);
            enrolledStudentsLabelWidget.Controls.Add(panel8);
            enrolledStudentsLabelWidget.Location = new Point(118, 32);
            enrolledStudentsLabelWidget.Margin = new Padding(4, 3, 4, 3);
            enrolledStudentsLabelWidget.Name = "enrolledStudentsLabelWidget";
            enrolledStudentsLabelWidget.Size = new Size(321, 84);
            enrolledStudentsLabelWidget.TabIndex = 4;
            // 
            // lblTotalItems
            // 
            lblTotalItems.AutoSize = true;
            lblTotalItems.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Bold);
            lblTotalItems.ForeColor = Color.FromArgb(6, 32, 43);
            lblTotalItems.Location = new Point(171, 32);
            lblTotalItems.Margin = new Padding(4, 0, 4, 0);
            lblTotalItems.Name = "lblTotalItems";
            lblTotalItems.Size = new Size(25, 26);
            lblTotalItems.TabIndex = 5;
            lblTotalItems.Text = "0";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
            label7.ForeColor = Color.FromArgb(6, 32, 43);
            label7.Location = new Point(20, 28);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(117, 24);
            label7.TabIndex = 4;
            label7.Text = "Total Items:";
            // 
            // panel8
            // 
            panel8.BackColor = Color.LightGray;
            panel8.Location = new Point(4, 1122);
            panel8.Margin = new Padding(4, 3, 4, 3);
            panel8.Name = "panel8";
            panel8.Size = new Size(261, 222);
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
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            Controls.Add(flowLayoutPanel1);
            Margin = new Padding(4, 3, 4, 3);
            Name = "InventoryBoard";
            Size = new Size(1409, 899);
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
        private System.Windows.Forms.ComboBox selectCategoryCmBx;
        private System.Windows.Forms.Panel panel10;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel11;
        private System.Windows.Forms.Panel panel12;
        private System.Windows.Forms.ComboBox selectSupplierCmBx;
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
        private TextBox searchTxBx;
        private Panel panel14;
        private ComboBox selectStatusCmBx;
        private Label label6;
        private Panel panel15;
        private Button removeItemBtn;
        private Button button1;
    }
}
