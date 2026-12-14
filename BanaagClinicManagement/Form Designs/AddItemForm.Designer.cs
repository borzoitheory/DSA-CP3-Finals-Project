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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddItemForm));
            addBtn = new Button();
            itemNameTxBx = new TextBox();
            itemPriceTxBx = new TextBox();
            itemTresholdTxBx = new TextBox();
            itemNameLabel = new Label();
            priceLabel = new Label();
            stockQuantityForReorderLabel = new Label();
            itemQuantityTxBx = new TextBox();
            initialStockLabel = new Label();
            categoryCmBx = new ComboBox();
            supplierCmBx = new ComboBox();
            categoryLabel = new Label();
            supplierLabel = new Label();
            otherSupplierTxBx = new TextBox();
            enterOtherSupplierLabel = new Label();
            otherCategoryTxBx = new TextBox();
            otherCategoryLabel = new Label();
            wholePanel = new Panel();
            bodyPanel = new Panel();
            previewPanel = new Panel();
            inputCategoryPreviewLabel = new Label();
            inputSupplierPreviewLabel = new Label();
            inputQuantityForReorderPreviewLabel = new Label();
            inputPricePreviewLabel = new Label();
            inputToStockPreviewLabel = new Label();
            categoryPreviewLabel = new Label();
            supplierPreviewLabel = new Label();
            quantityForReorderLabel = new Label();
            pricePreviewLabel = new Label();
            toStockPreviewLabel = new Label();
            inputNamePreviewLabel = new Label();
            namePreviewLabel = new Label();
            itemDetailPreviewLabel = new Label();
            titlePanel = new Panel();
            titleLabel = new Label();
            btnBack = new Button();
            label6 = new Label();
            label1 = new Label();
            label4 = new Label();
            label5 = new Label();
            wholePanel.SuspendLayout();
            bodyPanel.SuspendLayout();
            previewPanel.SuspendLayout();
            titlePanel.SuspendLayout();
            SuspendLayout();
            // 
            // addBtn
            // 
            addBtn.BackColor = Color.FromArgb(255, 255, 192);
            addBtn.CausesValidation = false;
            addBtn.Font = new Font("Montserrat SemiBold", 14F, FontStyle.Bold);
            addBtn.Location = new Point(1000, 376);
            addBtn.Name = "addBtn";
            addBtn.Size = new Size(152, 56);
            addBtn.TabIndex = 1;
            addBtn.Text = "ADD";
            addBtn.UseVisualStyleBackColor = false;
            addBtn.Click += btnAddItem_Click;
            // 
            // itemNameTxBx
            // 
            itemNameTxBx.Font = new Font("Montserrat SemiBold", 11F, FontStyle.Bold);
            itemNameTxBx.Location = new Point(32, 72);
            itemNameTxBx.Name = "itemNameTxBx";
            itemNameTxBx.Size = new Size(312, 25);
            itemNameTxBx.TabIndex = 2;
            // 
            // itemPriceTxBx
            // 
            itemPriceTxBx.Font = new Font("Montserrat SemiBold", 11F, FontStyle.Bold);
            itemPriceTxBx.Location = new Point(376, 72);
            itemPriceTxBx.Name = "itemPriceTxBx";
            itemPriceTxBx.Size = new Size(320, 25);
            itemPriceTxBx.TabIndex = 2;
            // 
            // itemTresholdTxBx
            // 
            itemTresholdTxBx.Font = new Font("Montserrat SemiBold", 11F, FontStyle.Bold);
            itemTresholdTxBx.Location = new Point(376, 168);
            itemTresholdTxBx.Name = "itemTresholdTxBx";
            itemTresholdTxBx.Size = new Size(320, 25);
            itemTresholdTxBx.TabIndex = 2;
            // 
            // itemNameLabel
            // 
            itemNameLabel.AutoSize = true;
            itemNameLabel.Font = new Font("Montserrat SemiBold", 12F, FontStyle.Bold);
            itemNameLabel.ForeColor = Color.White;
            itemNameLabel.Location = new Point(32, 40);
            itemNameLabel.Name = "itemNameLabel";
            itemNameLabel.Size = new Size(103, 22);
            itemNameLabel.TabIndex = 3;
            itemNameLabel.Text = "Item Name";
            // 
            // priceLabel
            // 
            priceLabel.AutoSize = true;
            priceLabel.Font = new Font("Montserrat SemiBold", 12F, FontStyle.Bold);
            priceLabel.ForeColor = Color.White;
            priceLabel.Location = new Point(376, 40);
            priceLabel.Name = "priceLabel";
            priceLabel.Size = new Size(53, 22);
            priceLabel.TabIndex = 3;
            priceLabel.Text = "Price";
            // 
            // stockQuantityForReorderLabel
            // 
            stockQuantityForReorderLabel.AutoSize = true;
            stockQuantityForReorderLabel.Font = new Font("Montserrat SemiBold", 12F, FontStyle.Bold);
            stockQuantityForReorderLabel.ForeColor = Color.White;
            stockQuantityForReorderLabel.Location = new Point(376, 136);
            stockQuantityForReorderLabel.Name = "stockQuantityForReorderLabel";
            stockQuantityForReorderLabel.Size = new Size(231, 22);
            stockQuantityForReorderLabel.TabIndex = 3;
            stockQuantityForReorderLabel.Text = "Stock Quantity for Reorder";
            // 
            // itemQuantityTxBx
            // 
            itemQuantityTxBx.Font = new Font("Montserrat SemiBold", 11F, FontStyle.Bold);
            itemQuantityTxBx.Location = new Point(32, 168);
            itemQuantityTxBx.Name = "itemQuantityTxBx";
            itemQuantityTxBx.Size = new Size(312, 25);
            itemQuantityTxBx.TabIndex = 2;
            // 
            // initialStockLabel
            // 
            initialStockLabel.AutoSize = true;
            initialStockLabel.Font = new Font("Montserrat SemiBold", 12F, FontStyle.Bold);
            initialStockLabel.ForeColor = Color.White;
            initialStockLabel.Location = new Point(32, 136);
            initialStockLabel.Name = "initialStockLabel";
            initialStockLabel.Size = new Size(108, 22);
            initialStockLabel.TabIndex = 3;
            initialStockLabel.Text = "Initial Stock";
            // 
            // categoryCmBx
            // 
            categoryCmBx.Font = new Font("Montserrat SemiBold", 11F, FontStyle.Bold);
            categoryCmBx.FormattingEnabled = true;
            categoryCmBx.Location = new Point(32, 344);
            categoryCmBx.Name = "categoryCmBx";
            categoryCmBx.Size = new Size(312, 29);
            categoryCmBx.TabIndex = 4;
            // 
            // supplierCmBx
            // 
            supplierCmBx.Font = new Font("Montserrat SemiBold", 11F, FontStyle.Bold);
            supplierCmBx.FormattingEnabled = true;
            supplierCmBx.Location = new Point(32, 256);
            supplierCmBx.Name = "supplierCmBx";
            supplierCmBx.Size = new Size(312, 29);
            supplierCmBx.TabIndex = 4;
            // 
            // categoryLabel
            // 
            categoryLabel.AutoSize = true;
            categoryLabel.Font = new Font("Montserrat SemiBold", 12F, FontStyle.Bold);
            categoryLabel.ForeColor = Color.White;
            categoryLabel.Location = new Point(32, 312);
            categoryLabel.Name = "categoryLabel";
            categoryLabel.Size = new Size(86, 22);
            categoryLabel.TabIndex = 3;
            categoryLabel.Text = "Category";
            // 
            // supplierLabel
            // 
            supplierLabel.AutoSize = true;
            supplierLabel.Font = new Font("Montserrat SemiBold", 12F, FontStyle.Bold);
            supplierLabel.ForeColor = Color.White;
            supplierLabel.Location = new Point(32, 224);
            supplierLabel.Name = "supplierLabel";
            supplierLabel.Size = new Size(80, 22);
            supplierLabel.TabIndex = 3;
            supplierLabel.Text = "Supplier";
            // 
            // otherSupplierTxBx
            // 
            otherSupplierTxBx.Font = new Font("Montserrat SemiBold", 11F, FontStyle.Bold);
            otherSupplierTxBx.Location = new Point(376, 256);
            otherSupplierTxBx.Name = "otherSupplierTxBx";
            otherSupplierTxBx.Size = new Size(320, 25);
            otherSupplierTxBx.TabIndex = 2;
            // 
            // enterOtherSupplierLabel
            // 
            enterOtherSupplierLabel.AutoSize = true;
            enterOtherSupplierLabel.Font = new Font("Montserrat SemiBold", 12F, FontStyle.Bold);
            enterOtherSupplierLabel.ForeColor = Color.White;
            enterOtherSupplierLabel.Location = new Point(376, 224);
            enterOtherSupplierLabel.Name = "enterOtherSupplierLabel";
            enterOtherSupplierLabel.Size = new Size(183, 22);
            enterOtherSupplierLabel.TabIndex = 3;
            enterOtherSupplierLabel.Text = "Enter other Supplier:";
            // 
            // otherCategoryTxBx
            // 
            otherCategoryTxBx.Font = new Font("Montserrat SemiBold", 11F, FontStyle.Bold);
            otherCategoryTxBx.Location = new Point(376, 344);
            otherCategoryTxBx.Name = "otherCategoryTxBx";
            otherCategoryTxBx.Size = new Size(320, 25);
            otherCategoryTxBx.TabIndex = 2;
            // 
            // otherCategoryLabel
            // 
            otherCategoryLabel.AutoSize = true;
            otherCategoryLabel.Font = new Font("Montserrat SemiBold", 12F, FontStyle.Bold);
            otherCategoryLabel.ForeColor = Color.White;
            otherCategoryLabel.Location = new Point(376, 312);
            otherCategoryLabel.Name = "otherCategoryLabel";
            otherCategoryLabel.Size = new Size(189, 22);
            otherCategoryLabel.TabIndex = 3;
            otherCategoryLabel.Text = "Enter other Category:";
            // 
            // wholePanel
            // 
            wholePanel.Controls.Add(bodyPanel);
            wholePanel.Controls.Add(titlePanel);
            wholePanel.Location = new Point(5, 5);
            wholePanel.Name = "wholePanel";
            wholePanel.Size = new Size(1192, 568);
            wholePanel.TabIndex = 5;
            // 
            // bodyPanel
            // 
            bodyPanel.BackColor = Color.FromArgb(7, 122, 125);
            bodyPanel.Controls.Add(label5);
            bodyPanel.Controls.Add(label1);
            bodyPanel.Controls.Add(label4);
            bodyPanel.Controls.Add(label6);
            bodyPanel.Controls.Add(previewPanel);
            bodyPanel.Controls.Add(itemNameLabel);
            bodyPanel.Controls.Add(stockQuantityForReorderLabel);
            bodyPanel.Controls.Add(priceLabel);
            bodyPanel.Controls.Add(initialStockLabel);
            bodyPanel.Controls.Add(addBtn);
            bodyPanel.Controls.Add(itemQuantityTxBx);
            bodyPanel.Controls.Add(supplierCmBx);
            bodyPanel.Controls.Add(categoryLabel);
            bodyPanel.Controls.Add(itemNameTxBx);
            bodyPanel.Controls.Add(otherCategoryTxBx);
            bodyPanel.Controls.Add(categoryCmBx);
            bodyPanel.Controls.Add(supplierLabel);
            bodyPanel.Controls.Add(itemPriceTxBx);
            bodyPanel.Controls.Add(otherSupplierTxBx);
            bodyPanel.Controls.Add(otherCategoryLabel);
            bodyPanel.Controls.Add(enterOtherSupplierLabel);
            bodyPanel.Controls.Add(itemTresholdTxBx);
            bodyPanel.Location = new Point(0, 96);
            bodyPanel.Name = "bodyPanel";
            bodyPanel.Size = new Size(1192, 472);
            bodyPanel.TabIndex = 5;
            // 
            // previewPanel
            // 
            previewPanel.BackColor = Color.WhiteSmoke;
            previewPanel.Controls.Add(inputCategoryPreviewLabel);
            previewPanel.Controls.Add(inputSupplierPreviewLabel);
            previewPanel.Controls.Add(inputQuantityForReorderPreviewLabel);
            previewPanel.Controls.Add(inputPricePreviewLabel);
            previewPanel.Controls.Add(inputToStockPreviewLabel);
            previewPanel.Controls.Add(categoryPreviewLabel);
            previewPanel.Controls.Add(supplierPreviewLabel);
            previewPanel.Controls.Add(quantityForReorderLabel);
            previewPanel.Controls.Add(pricePreviewLabel);
            previewPanel.Controls.Add(toStockPreviewLabel);
            previewPanel.Controls.Add(inputNamePreviewLabel);
            previewPanel.Controls.Add(namePreviewLabel);
            previewPanel.Controls.Add(itemDetailPreviewLabel);
            previewPanel.Location = new Point(736, 16);
            previewPanel.Name = "previewPanel";
            previewPanel.Size = new Size(408, 352);
            previewPanel.TabIndex = 5;
            // 
            // inputCategoryPreviewLabel
            // 
            inputCategoryPreviewLabel.AutoSize = true;
            inputCategoryPreviewLabel.Font = new Font("Montserrat SemiBold", 10F, FontStyle.Bold);
            inputCategoryPreviewLabel.Location = new Point(232, 240);
            inputCategoryPreviewLabel.Name = "inputCategoryPreviewLabel";
            inputCategoryPreviewLabel.Size = new Size(24, 20);
            inputCategoryPreviewLabel.TabIndex = 0;
            inputCategoryPreviewLabel.Text = "---";
            // 
            // inputSupplierPreviewLabel
            // 
            inputSupplierPreviewLabel.AutoSize = true;
            inputSupplierPreviewLabel.Font = new Font("Montserrat SemiBold", 10F, FontStyle.Bold);
            inputSupplierPreviewLabel.Location = new Point(232, 208);
            inputSupplierPreviewLabel.Name = "inputSupplierPreviewLabel";
            inputSupplierPreviewLabel.Size = new Size(24, 20);
            inputSupplierPreviewLabel.TabIndex = 0;
            inputSupplierPreviewLabel.Text = "---";
            // 
            // inputQuantityForReorderPreviewLabel
            // 
            inputQuantityForReorderPreviewLabel.AutoSize = true;
            inputQuantityForReorderPreviewLabel.Font = new Font("Montserrat SemiBold", 10F, FontStyle.Bold);
            inputQuantityForReorderPreviewLabel.Location = new Point(232, 176);
            inputQuantityForReorderPreviewLabel.Name = "inputQuantityForReorderPreviewLabel";
            inputQuantityForReorderPreviewLabel.Size = new Size(24, 20);
            inputQuantityForReorderPreviewLabel.TabIndex = 0;
            inputQuantityForReorderPreviewLabel.Text = "---";
            // 
            // inputPricePreviewLabel
            // 
            inputPricePreviewLabel.AutoSize = true;
            inputPricePreviewLabel.Font = new Font("Montserrat SemiBold", 10F, FontStyle.Bold);
            inputPricePreviewLabel.Location = new Point(232, 144);
            inputPricePreviewLabel.Name = "inputPricePreviewLabel";
            inputPricePreviewLabel.Size = new Size(24, 20);
            inputPricePreviewLabel.TabIndex = 0;
            inputPricePreviewLabel.Text = "---";
            // 
            // inputToStockPreviewLabel
            // 
            inputToStockPreviewLabel.AutoSize = true;
            inputToStockPreviewLabel.Font = new Font("Montserrat SemiBold", 10F, FontStyle.Bold);
            inputToStockPreviewLabel.Location = new Point(232, 112);
            inputToStockPreviewLabel.Name = "inputToStockPreviewLabel";
            inputToStockPreviewLabel.Size = new Size(24, 20);
            inputToStockPreviewLabel.TabIndex = 0;
            inputToStockPreviewLabel.Text = "---";
            // 
            // categoryPreviewLabel
            // 
            categoryPreviewLabel.AutoSize = true;
            categoryPreviewLabel.Font = new Font("Montserrat SemiBold", 10F, FontStyle.Bold);
            categoryPreviewLabel.Location = new Point(48, 240);
            categoryPreviewLabel.Name = "categoryPreviewLabel";
            categoryPreviewLabel.Size = new Size(76, 20);
            categoryPreviewLabel.TabIndex = 0;
            categoryPreviewLabel.Text = "Category";
            // 
            // supplierPreviewLabel
            // 
            supplierPreviewLabel.AutoSize = true;
            supplierPreviewLabel.Font = new Font("Montserrat SemiBold", 10F, FontStyle.Bold);
            supplierPreviewLabel.Location = new Point(48, 208);
            supplierPreviewLabel.Name = "supplierPreviewLabel";
            supplierPreviewLabel.Size = new Size(71, 20);
            supplierPreviewLabel.TabIndex = 0;
            supplierPreviewLabel.Text = "Supplier";
            // 
            // quantityForReorderLabel
            // 
            quantityForReorderLabel.AutoSize = true;
            quantityForReorderLabel.Font = new Font("Montserrat SemiBold", 10F, FontStyle.Bold);
            quantityForReorderLabel.Location = new Point(48, 176);
            quantityForReorderLabel.Name = "quantityForReorderLabel";
            quantityForReorderLabel.Size = new Size(161, 20);
            quantityForReorderLabel.TabIndex = 0;
            quantityForReorderLabel.Text = "Quantity for Reorder";
            // 
            // pricePreviewLabel
            // 
            pricePreviewLabel.AutoSize = true;
            pricePreviewLabel.Font = new Font("Montserrat SemiBold", 10F, FontStyle.Bold);
            pricePreviewLabel.Location = new Point(48, 144);
            pricePreviewLabel.Name = "pricePreviewLabel";
            pricePreviewLabel.Size = new Size(46, 20);
            pricePreviewLabel.TabIndex = 0;
            pricePreviewLabel.Text = "Price";
            // 
            // toStockPreviewLabel
            // 
            toStockPreviewLabel.AutoSize = true;
            toStockPreviewLabel.Font = new Font("Montserrat SemiBold", 10F, FontStyle.Bold);
            toStockPreviewLabel.Location = new Point(48, 112);
            toStockPreviewLabel.Name = "toStockPreviewLabel";
            toStockPreviewLabel.Size = new Size(70, 20);
            toStockPreviewLabel.TabIndex = 0;
            toStockPreviewLabel.Text = "To Stock";
            // 
            // inputNamePreviewLabel
            // 
            inputNamePreviewLabel.AutoSize = true;
            inputNamePreviewLabel.Font = new Font("Montserrat SemiBold", 10F, FontStyle.Bold);
            inputNamePreviewLabel.Location = new Point(232, 80);
            inputNamePreviewLabel.Name = "inputNamePreviewLabel";
            inputNamePreviewLabel.Size = new Size(24, 20);
            inputNamePreviewLabel.TabIndex = 0;
            inputNamePreviewLabel.Text = "---";
            // 
            // namePreviewLabel
            // 
            namePreviewLabel.AutoSize = true;
            namePreviewLabel.Font = new Font("Montserrat SemiBold", 10F, FontStyle.Bold);
            namePreviewLabel.Location = new Point(48, 80);
            namePreviewLabel.Name = "namePreviewLabel";
            namePreviewLabel.Size = new Size(53, 20);
            namePreviewLabel.TabIndex = 0;
            namePreviewLabel.Text = "Name";
            // 
            // itemDetailPreviewLabel
            // 
            itemDetailPreviewLabel.AutoSize = true;
            itemDetailPreviewLabel.Font = new Font("Montserrat SemiBold", 14F, FontStyle.Bold);
            itemDetailPreviewLabel.Location = new Point(16, 16);
            itemDetailPreviewLabel.Name = "itemDetailPreviewLabel";
            itemDetailPreviewLabel.Size = new Size(218, 26);
            itemDetailPreviewLabel.TabIndex = 0;
            itemDetailPreviewLabel.Text = "Item's Detail Preview";
            // 
            // titlePanel
            // 
            titlePanel.BackColor = Color.FromArgb(6, 32, 43);
            titlePanel.Controls.Add(titleLabel);
            titlePanel.Controls.Add(btnBack);
            titlePanel.Location = new Point(0, 0);
            titlePanel.Name = "titlePanel";
            titlePanel.Size = new Size(1208, 98);
            titlePanel.TabIndex = 5;
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.BackColor = Color.FromArgb(6, 32, 43);
            titleLabel.Font = new Font("Montserrat Black", 27.7499962F, FontStyle.Bold);
            titleLabel.ForeColor = SystemColors.ButtonFace;
            titleLabel.Location = new Point(103, 18);
            titleLabel.Margin = new Padding(4, 0, 4, 0);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(206, 51);
            titleLabel.TabIndex = 7;
            titleLabel.Text = "Add Item";
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(122, 226, 207);
            btnBack.BackgroundImageLayout = ImageLayout.None;
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Font = new Font("Montserrat", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.FromArgb(6, 32, 43);
            btnBack.Location = new Point(37, 18);
            btnBack.Margin = new Padding(4, 3, 4, 3);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(56, 55);
            btnBack.TabIndex = 6;
            btnBack.Text = "<";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Montserrat Medium", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(224, 0, 0);
            label6.Location = new Point(128, 40);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(16, 22);
            label6.TabIndex = 35;
            label6.Text = "*";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Montserrat Medium", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(224, 0, 0);
            label1.Location = new Point(136, 136);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(16, 22);
            label1.TabIndex = 35;
            label1.Text = "*";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Montserrat Medium", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(224, 0, 0);
            label4.Location = new Point(432, 40);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(16, 22);
            label4.TabIndex = 35;
            label4.Text = "*";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Montserrat Medium", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(224, 0, 0);
            label5.Location = new Point(608, 136);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(16, 22);
            label5.TabIndex = 35;
            label5.Text = "*";
            // 
            // AddItemForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1205, 582);
            Controls.Add(wholePanel);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "AddItemForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Add an Item";
            wholePanel.ResumeLayout(false);
            bodyPanel.ResumeLayout(false);
            bodyPanel.PerformLayout();
            previewPanel.ResumeLayout(false);
            previewPanel.PerformLayout();
            titlePanel.ResumeLayout(false);
            titlePanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Button addBtn;
        private TextBox itemNameTxBx;
        private TextBox itemPriceTxBx;
        private TextBox itemTresholdTxBx;
        private Label itemNameLabel;
        private Label priceLabel;
        private Label stockQuantityForReorderLabel;
        private TextBox itemQuantityTxBx;
        private Label initialStockLabel;
        private ComboBox categoryCmBx;
        private ComboBox supplierCmBx;
        private Label categoryLabel;
        private Label supplierLabel;
        private TextBox otherSupplierTxBx;
        private Label enterOtherSupplierLabel;
        private TextBox otherCategoryTxBx;
        private Label otherCategoryLabel;
        private Panel wholePanel;
        private Panel titlePanel;
        private Panel bodyPanel;
        private Button btnBack;
        private Label titleLabel;
        private Panel previewPanel;
        private Label itemDetailPreviewLabel;
        private Label inputQuantityForReorderPreviewLabel;
        private Label inputPricePreviewLabel;
        private Label inputToStockPreviewLabel;
        private Label quantityForReorderLabel;
        private Label pricePreviewLabel;
        private Label toStockPreviewLabel;
        private Label inputNamePreviewLabel;
        private Label namePreviewLabel;
        private Label inputCategoryPreviewLabel;
        private Label inputSupplierPreviewLabel;
        private Label categoryPreviewLabel;
        private Label supplierPreviewLabel;
        private Label label5;
        private Label label1;
        private Label label4;
        private Label label6;
    }
}