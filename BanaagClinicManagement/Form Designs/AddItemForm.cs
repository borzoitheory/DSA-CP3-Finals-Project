using BanaagClinicManagement.DatabaseSyst.AppDbContextClasses;
using BanaagClinicManagement.DatabaseSyst.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Entity = BanaagClinicManagement.DatabaseSyst.Entity_Classes;

namespace BanaagClinicManagement.Menus.Main
{
    public partial class AddItemForm : Form
    {
        private readonly ItemServiceDB _itemService;
        private bool _isPopulating;
        private bool _isSubmitting;

        public bool goingBack { get; private set; }

        private sealed class LookupOption
        {
            public int Id { get; init; }
            public string Name { get; init; } = string.Empty;
            public bool IsOther { get; init; }

            public override string ToString() => Name;
        }

        public AddItemForm()
            : this(new ItemServiceDB())
        {
        }

        public AddItemForm(ItemServiceDB itemService)
        {
            InitializeComponent();
            _itemService = itemService ?? throw new ArgumentNullException(nameof(itemService));

            ResetComboBoxesToNothing();
            WireResponsiveEvents();
            RefreshConditionalStates();
            UpdateDetailPreview();

            this.Load += async (_, _) => await LoadLookupDataAsync();
        }

        [System.Runtime.Versioning.SupportedOSPlatform("windows")]
        private void WireFormLoad()
        {
            this.Load += async (_, _) => await LoadLookupDataAsync();
        }
        private void ResetComboBoxesToNothing()
        {
            _isPopulating = true;
            try
            {
                supplierCmBx.DataSource = null;
                supplierCmBx.Items.Clear();
                supplierCmBx.SelectedIndex = -1;
                supplierCmBx.Text = string.Empty;

                categoryCmBx.DataSource = null;
                categoryCmBx.Items.Clear();
                categoryCmBx.SelectedIndex = -1;
                categoryCmBx.Text = string.Empty;
            }
            finally
            {
                _isPopulating = false;
            }
        }

        private async Task LoadLookupDataAsync()
        {
            _isPopulating = true;
            try
            {
                using var db = new AppDbContext();

                var dbSuppliers = await db.Suppliers
                    .AsNoTracking()
                    .OrderBy(s => s.SupplierName)
                    .Select(s => new LookupOption
                    {
                        Id = s.SupplierID,
                        Name = s.SupplierName ?? string.Empty,
                        IsOther = false
                    })
                    .ToListAsync();

                var dbCategories = await db.Categories
                    .AsNoTracking()
                    .OrderBy(c => c.CategoryName)
                    .Select(c => new LookupOption
                    {
                        Id = c.CategoryID,
                        Name = c.CategoryName ?? string.Empty,
                        IsOther = false
                    })
                    .ToListAsync();

                var supplierItems = new List<LookupOption>(dbSuppliers.Where(x => !string.IsNullOrWhiteSpace(x.Name)));
                supplierItems.Add(new LookupOption { Id = -1, Name = "Other", IsOther = true });

                var categoryItems = new List<LookupOption>(dbCategories.Where(x => !string.IsNullOrWhiteSpace(x.Name)));
                categoryItems.Add(new LookupOption { Id = -1, Name = "Other", IsOther = true });

                supplierCmBx.DisplayMember = nameof(LookupOption.Name);
                supplierCmBx.ValueMember = nameof(LookupOption.Id);
                supplierCmBx.DataSource = supplierItems;
                supplierCmBx.SelectedIndex = -1;
                supplierCmBx.Text = string.Empty;

                categoryCmBx.DisplayMember = nameof(LookupOption.Name);
                categoryCmBx.ValueMember = nameof(LookupOption.Id);
                categoryCmBx.DataSource = categoryItems;
                categoryCmBx.SelectedIndex = -1;
                categoryCmBx.Text = string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to load Suppliers and Categories:\n\n{GetInnermostMessage(ex)}",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                _isPopulating = false;
                RefreshConditionalStates();
                UpdateDetailPreview();
            }
        }

        private void WireResponsiveEvents()
        {
            itemNameTxBx.TextChanged += (_, _) => UpdateDetailPreview();
            itemPriceTxBx.TextChanged += (_, _) => UpdateDetailPreview();
            itemQuantityTxBx.TextChanged += (_, _) => UpdateDetailPreview();
            itemTresholdTxBx.TextChanged += (_, _) => UpdateDetailPreview();

            supplierCmBx.SelectedIndexChanged += (_, _) =>
            {
                if (_isPopulating) return;
                UpdateSupplierState();
                UpdateDetailPreview();
            };

            otherSupplierTxBx.TextChanged += (_, _) =>
            {
                if (_isPopulating) return;
                UpdateDetailPreview();
            };

            categoryCmBx.SelectedIndexChanged += (_, _) =>
            {
                if (_isPopulating) return;
                UpdateCategoryState();
                UpdateDetailPreview();
            };

            otherCategoryTxBx.TextChanged += (_, _) =>
            {
                if (_isPopulating) return;
                UpdateDetailPreview();
            };
        }

        private void RefreshConditionalStates()
        {
            UpdateSupplierState();
            UpdateCategoryState();
        }

        private void UpdateSupplierState()
        {
            bool isOtherSelected = IsOtherSelected(supplierCmBx);
            otherSupplierTxBx.Enabled = isOtherSelected;

            if (!isOtherSelected)
            {
                otherSupplierTxBx.Clear();
            }
        }

        private void UpdateCategoryState()
        {
            bool isOtherSelected = IsOtherSelected(categoryCmBx);
            otherCategoryTxBx.Enabled = isOtherSelected;

            if (!isOtherSelected)
            {
                otherCategoryTxBx.Clear();
            }
        }

        private string GetEffectiveSupplierName()
        {
            if (supplierCmBx.SelectedIndex < 0 && string.IsNullOrWhiteSpace(otherSupplierTxBx.Text))
                return string.Empty;

            if (IsOtherSelected(supplierCmBx))
                return otherSupplierTxBx.Text.Trim();

            if (supplierCmBx.SelectedItem is LookupOption option)
                return option.Name.Trim();

            return supplierCmBx.Text.Trim();
        }

        private string GetEffectiveCategoryName()
        {
            if (categoryCmBx.SelectedIndex < 0 && string.IsNullOrWhiteSpace(otherCategoryTxBx.Text))
                return string.Empty;

            if (IsOtherSelected(categoryCmBx))
                return otherCategoryTxBx.Text.Trim();

            if (categoryCmBx.SelectedItem is LookupOption option)
                return option.Name.Trim();

            return categoryCmBx.Text.Trim();
        }

        private void UpdateDetailPreview()
        {
            string itemName = string.IsNullOrWhiteSpace(itemNameTxBx.Text) ? string.Empty : itemNameTxBx.Text.Trim();

            string stockText = int.TryParse(itemQuantityTxBx.Text.Trim(), out int stock) && stock >= 0
                ? stock.ToString(CultureInfo.InvariantCulture)
                : string.Empty;

            string priceText = decimal.TryParse(itemPriceTxBx.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out decimal price) && price >= 0
                ? price.ToString("N2", CultureInfo.CurrentCulture)
                : string.Empty;

            string reorderText = int.TryParse(itemTresholdTxBx.Text.Trim(), out int reorder) && reorder >= 0
                ? reorder.ToString(CultureInfo.InvariantCulture)
                : string.Empty;

            string supplierText = GetEffectiveSupplierName();
            string categoryText = GetEffectiveCategoryName();

            inputNamePreviewLabel.Text = itemName;
            inputToStockPreviewLabel.Text = stockText;
            inputPricePreviewLabel.Text = priceText;
            inputQuantityForReorderPreviewLabel.Text = reorderText;
            inputSupplierPreviewLabel.Text = supplierText;
            inputCategoryPreviewLabel.Text = categoryText;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            goingBack = true;
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private async void btnAddItem_Click(object sender, EventArgs e)
        {
            if (_isSubmitting)
                return;

            string itemName = itemNameTxBx.Text.Trim();
            if (string.IsNullOrWhiteSpace(itemName))
            {
                MessageBox.Show("Please enter an Item Name.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                itemNameTxBx.Focus();
                return;
            }

            if (!decimal.TryParse(itemPriceTxBx.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out decimal price) || price < 0)
            {
                MessageBox.Show("Please enter a valid non-negative Price.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                itemPriceTxBx.Focus();
                return;
            }

            if (!int.TryParse(itemQuantityTxBx.Text.Trim(), out int initialStock) || initialStock < 0)
            {
                MessageBox.Show("Please enter a valid non-negative Initial Stock.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                itemQuantityTxBx.Focus();
                return;
            }

            if (!int.TryParse(itemTresholdTxBx.Text.Trim(), out int reorderQty) || reorderQty < 0)
            {
                MessageBox.Show("Please enter a valid non-negative Reorder Quantity.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                itemTresholdTxBx.Focus();
                return;
            }

            string supplierName = GetEffectiveSupplierName();
            string categoryName = GetEffectiveCategoryName();

            _isSubmitting = true;
            addBtn.Enabled = false;

            try
            {
                int? resolvedCategoryId = await ResolveCategoryIdAsync(categoryName);
                int? resolvedSupplierId = await ResolveSupplierIdAsync(supplierName);

                await _itemService.AddItemAsync(
                    itemNameTxBx: itemName,
                    itemPriceTxBx: price.ToString("0.##", CultureInfo.InvariantCulture),
                    itemThresholdTxBx: reorderQty.ToString(CultureInfo.InvariantCulture),
                    itemQuantityTxBx: initialStock.ToString(CultureInfo.InvariantCulture),
                    categoryId: resolvedCategoryId,
                    supplierId: resolvedSupplierId,
                    inventoryId: null);

                MessageBox.Show("Item added successfully.", "Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                goingBack = false;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save item:\n\n{GetInnermostMessage(ex)}", "Save Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!this.IsDisposed)
                {
                    _isSubmitting = false;
                    addBtn.Enabled = true;
                }
            }
        }

        private async Task<int?> ResolveCategoryIdAsync(string categoryInput)
        {
            if (string.IsNullOrWhiteSpace(categoryInput))
                return null;

            if (!IsOtherSelected(categoryCmBx) && categoryCmBx.SelectedItem is LookupOption selected && !selected.IsOther && selected.Id > 0)
                return selected.Id;

            using var db = new AppDbContext();
            string trimmed = categoryInput.Trim();

            var existing = await db.Categories
                .FirstOrDefaultAsync(c => c.CategoryName != null && c.CategoryName.ToLower() == trimmed.ToLower());

            if (existing != null)
                return existing.CategoryID;

            var created = new Entity.Category { CategoryName = trimmed };
            db.Categories.Add(created);
            await db.SaveChangesAsync();
            return created.CategoryID;
        }

        private async Task<int?> ResolveSupplierIdAsync(string supplierInput)
        {
            if (string.IsNullOrWhiteSpace(supplierInput))
                return null;

            if (!IsOtherSelected(supplierCmBx) && supplierCmBx.SelectedItem is LookupOption selected && !selected.IsOther && selected.Id > 0)
                return selected.Id;

            using var db = new AppDbContext();
            string trimmed = supplierInput.Trim();

            var existing = await db.Suppliers
                .FirstOrDefaultAsync(s => s.SupplierName != null && s.SupplierName.ToLower() == trimmed.ToLower());

            if (existing != null)
                return existing.SupplierID;

            var created = new Entity.Supplier { SupplierName = trimmed };
            db.Suppliers.Add(created);
            await db.SaveChangesAsync();
            return created.SupplierID;
        }

        private static string GetInnermostMessage(Exception ex)
        {
            return ex.InnerException?.InnerException?.Message
                ?? ex.InnerException?.Message
                ?? ex.Message;
        }

        private static bool IsOtherSelected(System.Windows.Forms.ComboBox comboBox)
        {
            if (comboBox.SelectedIndex < 0)
                return false;

            if (comboBox.SelectedItem is LookupOption option)
                return option.IsOther || string.Equals(option.Name, "Other", StringComparison.OrdinalIgnoreCase);

            return string.Equals(comboBox.Text.Trim(), "Other", StringComparison.OrdinalIgnoreCase);
        }
    }
}
