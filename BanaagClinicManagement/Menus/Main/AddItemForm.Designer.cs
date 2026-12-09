namespace BanaagClinicManagement.Menus.Main
{
    partial class AddItemForm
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
            components = new System.ComponentModel.Container();
            button1 = new Button();
            itemNameTxBx = new TextBox();
            itemPriceTxBx = new TextBox();
            itemTresholdTxBx = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            itemQuantityTxBx = new TextBox();
            label4 = new Label();
            comboBoxCategory = new ComboBox();
            comboBoxSupplier = new ComboBox();
            label5 = new Label();
            label6 = new Label();
            contextMenuStrip1 = new ContextMenuStrip(components);
            textBox1 = new TextBox();
            label7 = new Label();
            textBox2 = new TextBox();
            label8 = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(864, 416);
            button1.Name = "button1";
            button1.Size = new Size(152, 72);
            button1.TabIndex = 1;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btnAddItem_Click;
            // 
            // itemNameTxBx
            // 
            itemNameTxBx.Location = new Point(288, 96);
            itemNameTxBx.Name = "itemNameTxBx";
            itemNameTxBx.Size = new Size(312, 23);
            itemNameTxBx.TabIndex = 2;
            // 
            // itemPriceTxBx
            // 
            itemPriceTxBx.Location = new Point(624, 96);
            itemPriceTxBx.Name = "itemPriceTxBx";
            itemPriceTxBx.Size = new Size(312, 23);
            itemPriceTxBx.TabIndex = 2;
            // 
            // itemTresholdTxBx
            // 
            itemTresholdTxBx.Location = new Point(624, 168);
            itemTresholdTxBx.Name = "itemTresholdTxBx";
            itemTresholdTxBx.Size = new Size(312, 23);
            itemTresholdTxBx.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(288, 80);
            label1.Name = "label1";
            label1.Size = new Size(66, 15);
            label1.TabIndex = 3;
            label1.Text = "Item Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(624, 80);
            label2.Name = "label2";
            label2.Size = new Size(33, 15);
            label2.TabIndex = 3;
            label2.Text = "Price";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(624, 152);
            label3.Name = "label3";
            label3.Size = new Size(147, 15);
            label3.TabIndex = 3;
            label3.Text = "Stock Quantity for Reorder";
            // 
            // itemQuantityTxBx
            // 
            itemQuantityTxBx.Location = new Point(288, 168);
            itemQuantityTxBx.Name = "itemQuantityTxBx";
            itemQuantityTxBx.Size = new Size(312, 23);
            itemQuantityTxBx.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(288, 152);
            label4.Name = "label4";
            label4.Size = new Size(68, 15);
            label4.TabIndex = 3;
            label4.Text = "Initial Stock";
            // 
            // comboBoxCategory
            // 
            comboBoxCategory.FormattingEnabled = true;
            comboBoxCategory.Location = new Point(288, 240);
            comboBoxCategory.Name = "comboBoxCategory";
            comboBoxCategory.Size = new Size(312, 23);
            comboBoxCategory.TabIndex = 4;
            // 
            // comboBoxSupplier
            // 
            comboBoxSupplier.FormattingEnabled = true;
            comboBoxSupplier.Location = new Point(624, 240);
            comboBoxSupplier.Name = "comboBoxSupplier";
            comboBoxSupplier.Size = new Size(312, 23);
            comboBoxSupplier.TabIndex = 4;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(288, 224);
            label5.Name = "label5";
            label5.Size = new Size(55, 15);
            label5.TabIndex = 3;
            label5.Text = "Category";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(624, 224);
            label6.Name = "label6";
            label6.Size = new Size(86, 15);
            label6.TabIndex = 3;
            label6.Text = "Supplier/Brand";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // textBox1
            // 
            textBox1.Location = new Point(624, 296);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(312, 23);
            textBox1.TabIndex = 2;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(624, 280);
            label7.Name = "label7";
            label7.Size = new Size(119, 15);
            label7.TabIndex = 3;
            label7.Text = "Other Supplier/Brand";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(288, 296);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(312, 23);
            textBox2.TabIndex = 2;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(288, 280);
            label8.Name = "label8";
            label8.Size = new Size(88, 15);
            label8.TabIndex = 3;
            label8.Text = "Other Category";
            // 
            // AddItemForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1205, 582);
            Controls.Add(comboBoxSupplier);
            Controls.Add(comboBoxCategory);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(itemQuantityTxBx);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(itemTresholdTxBx);
            Controls.Add(itemPriceTxBx);
            Controls.Add(itemNameTxBx);
            Controls.Add(button1);
            Name = "AddItemForm";
            Text = "AddItemForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button button1;
        private TextBox itemNameTxBx;
        private TextBox itemPriceTxBx;
        private TextBox itemTresholdTxBx;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox itemQuantityTxBx;
        private Label label4;
        private ComboBox comboBoxCategory;
        private ComboBox comboBoxSupplier;
        private Label label5;
        private Label label6;
        private ContextMenuStrip contextMenuStrip1;
        private TextBox textBox1;
        private Label label7;
        private TextBox textBox2;
        private Label label8;
    }
}