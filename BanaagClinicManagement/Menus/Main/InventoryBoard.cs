using BanaagClinicManagement.DatabaseSyst.AppDbContextClasses;
using BanaagClinicManagement.DatabaseSyst.Services;
using BanaagClinicManagement.Menus.Main;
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

namespace BanaagClinicManagement.Menus
{
    public partial class InventoryBoard : UserControl
    {
        private const string SearchPlaceholderText = "Search by name or ID no.";
        private readonly ItemServiceDB _itemService = new ItemServiceDB();
        private bool _isPopulatingFilters;
        private bool _isBusy;
        private bool _hasLoadedOnce;

        private sealed class InventoryFilterRow
        {
            public int ItemId { get; init; }
            public string ItemName { get; init; } = string.Empty;
            public string CategoryName { get; init; } = "Uncategorized";
            public string SupplierName { get; init; } = "No Supplier";
            public int Quantity { get; init; }
            public int ReorderThreshold { get; init; }
            public string Status { get; init; } = string.Empty;
            public decimal UnitPrice { get; init; }
            public DateTime DateLogged { get; init; }
        }

        public InventoryBoard()
        {
            InitializeComponent();
            ApplyBoardGridStyle(dataGridView1);
            ConfigureSearchBox();
            WireFilterAndSearchEvents();
            this.VisibleChanged += InventoryBoard_VisibleChanged;
        }

        private void ConfigureSearchBox()
        {
            _isPopulatingFilters = true;
            try
            {
                searchTxBx.Text = SearchPlaceholderText;
                searchTxBx.ForeColor = SystemColors.GrayText;
            }
            finally
            {
                _isPopulatingFilters = false;
            }
        }

        private async void InventoryBoard_VisibleChanged(object? sender, EventArgs e)
        {
            if (this.Visible && !_isBusy)
            {
                _hasLoadedOnce = true;
                await RefreshInventorySafeAsync();
            }
        }

        private void WireFilterAndSearchEvents()
        {
            selectCategoryCmBx.SelectedIndexChanged += async (_, _) =>
            {
                if (_isPopulatingFilters) return;
                await ApplyFiltersAndStatsAsync();
            };

            selectSupplierCmBx.SelectedIndexChanged += async (_, _) =>
            {
                if (_isPopulatingFilters) return;
                await ApplyFiltersAndStatsAsync();
            };

            selectStatusCmBx.SelectedIndexChanged += async (_, _) =>
            {
                if (_isPopulatingFilters) return;
                await ApplyFiltersAndStatsAsync();
            };

            searchTxBx.Enter += (_, _) =>
            {
                if (_isPopulatingFilters) return;

                if (string.Equals(searchTxBx.Text.Trim(), SearchPlaceholderText, StringComparison.OrdinalIgnoreCase))
                {
                    _isPopulatingFilters = true;
                    try
                    {
                        searchTxBx.Text = string.Empty;
                        searchTxBx.ForeColor = Color.Black;
                    }
                    finally
                    {
                        _isPopulatingFilters = false;
                    }
                }
            };

            searchTxBx.Leave += async (_, _) =>
            {
                if (_isPopulatingFilters) return;

                if (string.IsNullOrWhiteSpace(searchTxBx.Text))
                {
                    _isPopulatingFilters = true;
                    try
                    {
                        searchTxBx.Text = SearchPlaceholderText;
                        searchTxBx.ForeColor = SystemColors.GrayText;
                    }
                    finally
                    {
                        _isPopulatingFilters = false;
                    }
                }

                await ApplyFiltersAndStatsAsync();
            };

            searchTxBx.TextChanged += async (_, _) =>
            {
                if (_isPopulatingFilters) return;
                searchTxBx.ForeColor = string.IsNullOrWhiteSpace(searchTxBx.Text)
                    || string.Equals(searchTxBx.Text.Trim(), SearchPlaceholderText, StringComparison.OrdinalIgnoreCase)
                    ? SystemColors.GrayText
                    : Color.Black;
                await ApplyFiltersAndStatsAsync();
            };

            button1.Click += async (_, _) =>
            {
                await ApplyFiltersAndStatsAsync();
            };
        }

        private void dgvInventory_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            string rowNumber = (e.RowIndex + 1).ToString(CultureInfo.InvariantCulture);

            using SolidBrush brush = new SolidBrush(Color.Black);
            e.Graphics.DrawString(
                rowNumber,
                this.Font,
                brush,
                e.RowBounds.Left + 10,
                e.RowBounds.Top + 4);
        }

        private async void addItemBtn_Click(object sender, EventArgs e)
        {
            if (_isBusy)
                return;

            using AddItemForm addItem = new AddItemForm(_itemService);
            if (addItem.ShowDialog(this) == DialogResult.OK && !addItem.goingBack)
            {
                await RefreshInventorySafeAsync();
            }
        }

        private async void InventoryBoard_Load(object sender, EventArgs e)
        {
            ConfigureSearchBox();
            await RefreshInventorySafeAsync();
        }

        private async void dgvRefreshBtn_Click(object sender, EventArgs e)
        {
            await RefreshInventorySafeAsync();
        }

        private async void removeItemBtn_Click(object sender, EventArgs e)
        {
            if (_isBusy)
                return;

            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please select an item row first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            object? idValue = dataGridView1.CurrentRow.Cells["ItemID"]?.Value;
            if (idValue == null || !int.TryParse(idValue.ToString(), out int itemId))
            {
                MessageBox.Show("Could not read the selected item's ID.", "Selection Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string itemName = dataGridView1.CurrentRow.Cells["ItemName"]?.Value?.ToString() ?? "this item";

            DialogResult confirm = MessageBox.Show(
                $"Delete \"{itemName}\"?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            _isBusy = true;
            removeItemBtn.Enabled = false;

            try
            {
                await _itemService.SoftDeleteItemAsync(itemId);
                await RefreshInventorySafeAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to delete item:\n\n{GetInnermostMessage(ex)}", "Delete Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!this.IsDisposed)
                {
                    _isBusy = false;
                    removeItemBtn.Enabled = true;
                }
            }
        }

        private async Task RefreshInventorySafeAsync()
        {
            if (_isBusy)
                return;

            _isBusy = true;
            try
            {
                await LoadFilterOptionsAsync();
                await ApplyFiltersAndStatsCoreAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load items:\n\n{GetInnermostMessage(ex)}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!this.IsDisposed)
                {
                    _isBusy = false;
                }
            }
        }

        private async Task LoadFilterOptionsAsync()
        {
            _isPopulatingFilters = true;
            try
            {
                string? previousCategory = selectCategoryCmBx.SelectedItem?.ToString();
                string? previousSupplier = selectSupplierCmBx.SelectedItem?.ToString();
                string? previousStatus = selectStatusCmBx.SelectedItem?.ToString();

                using var db = new AppDbContext();

                var categories = await db.Categories
                    .AsNoTracking()
                    .Where(c => c.CategoryName != null && c.CategoryName != "")
                    .Select(c => c.CategoryName!)
                    .Distinct()
                    .OrderBy(name => name)
                    .ToListAsync();

                var suppliers = await db.Suppliers
                    .AsNoTracking()
                    .Where(s => s.SupplierName != null && s.SupplierName != "")
                    .Select(s => s.SupplierName!)
                    .Distinct()
                    .OrderBy(name => name)
                    .ToListAsync();

                selectCategoryCmBx.Items.Clear();
                selectCategoryCmBx.Items.Add("All Categories");
                foreach (var cat in categories)
                    selectCategoryCmBx.Items.Add(cat);

                selectSupplierCmBx.Items.Clear();
                selectSupplierCmBx.Items.Add("All Suppliers");
                foreach (var sup in suppliers)
                    selectSupplierCmBx.Items.Add(sup);

                selectStatusCmBx.Items.Clear();
                selectStatusCmBx.Items.AddRange(new object[]
                {
                    "All Statuses",
                    "In Stock",
                    "Low Stock",
                    "Out of Stock"
                });

                RestoreOrPromptComboBox(selectCategoryCmBx, previousCategory, "Select category");
                RestoreOrPromptComboBox(selectSupplierCmBx, previousSupplier, "Select supplier");
                RestoreOrPromptComboBox(selectStatusCmBx, previousStatus, "Select status");
            }
            finally
            {
                _isPopulatingFilters = false;
            }
        }

        private static void RestoreOrPromptComboBox(System.Windows.Forms.ComboBox comboBox, string? previousValue, string promptText)
        {
            if (!string.IsNullOrWhiteSpace(previousValue) && comboBox.Items.Contains(previousValue))
            {
                comboBox.SelectedItem = previousValue;
            }
            else
            {
                comboBox.SelectedIndex = -1;
                comboBox.Text = promptText;
            }
        }

        private async Task ApplyFiltersAndStatsAsync()
        {
            if (_isBusy)
                return;

            _isBusy = true;
            try
            {
                await ApplyFiltersAndStatsCoreAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to filter items:\n\n{GetInnermostMessage(ex)}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isBusy = false;
                if (!IsDisposed && removeItemBtn != null)
                {
                    removeItemBtn.Enabled = true;
                }
            }
        }

        private async Task ApplyFiltersAndStatsCoreAsync()
        {
            List<InventoryFilterRow> allDbRows = await FetchInventoryRowsAsync();

            UpdateDatabaseSummaryLabels(allDbRows);

            string selectedCategory = GetActiveFilterValue(selectCategoryCmBx, "All Categories", "Select category");
            string selectedSupplier = GetActiveFilterValue(selectSupplierCmBx, "All Suppliers", "Select supplier");
            string selectedStatus = GetActiveStatusFilterValue(selectStatusCmBx);
            string searchQuery = GetSearchQuery();

            IEnumerable<InventoryFilterRow> filtered = allDbRows;

            if (!string.IsNullOrWhiteSpace(selectedCategory))
            {
                filtered = filtered.Where(r =>
                    string.Equals(r.CategoryName?.Trim(), selectedCategory, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(selectedSupplier))
            {
                filtered = filtered.Where(r =>
                    string.Equals(r.SupplierName?.Trim(), selectedSupplier, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(selectedStatus))
            {
                filtered = filtered.Where(r =>
                    string.Equals(r.Status?.Trim(), selectedStatus, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                filtered = filtered.Where(r =>
                    r.ItemName.IndexOf(searchQuery, StringComparison.OrdinalIgnoreCase) >= 0
                    || r.ItemId.ToString(CultureInfo.InvariantCulture)
                        .IndexOf(searchQuery, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            BindRowsToGrid(filtered.ToList());
        }

        private static string GetActiveStatusFilterValue(System.Windows.Forms.ComboBox comboBox)
        {
            if (comboBox.SelectedIndex < 0)
                return string.Empty;

            string value = (comboBox.SelectedItem?.ToString() ?? comboBox.Text ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(value)
                || string.Equals(value, "Select status", StringComparison.OrdinalIgnoreCase)
                || string.Equals(value, "All Status", StringComparison.OrdinalIgnoreCase)
                || string.Equals(value, "All Statuses", StringComparison.OrdinalIgnoreCase))
            {
                return string.Empty;
            }

            return value;
        }

        private static string GetActiveFilterValue(System.Windows.Forms.ComboBox comboBox, string allToken, string promptToken)
        {
            if (comboBox.SelectedIndex < 0)
                return string.Empty;

            string value = (comboBox.SelectedItem?.ToString() ?? comboBox.Text ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(value)
                || string.Equals(value, allToken, StringComparison.OrdinalIgnoreCase)
                || string.Equals(value, promptToken, StringComparison.OrdinalIgnoreCase))
            {
                return string.Empty;
            }

            return value;
        }

        private void UpdateDatabaseSummaryLabels(List<InventoryFilterRow> allDbRows)
        {
            int totalItems = allDbRows.Count;
            int lowStockCount = allDbRows.Count(r => string.Equals(r.Status, "Low Stock", StringComparison.OrdinalIgnoreCase));
            int outOfStockCount = allDbRows.Count(r => string.Equals(r.Status, "Out of Stock", StringComparison.OrdinalIgnoreCase));

            lblTotalItems.Text = totalItems.ToString(CultureInfo.InvariantCulture);
            lblLowStockItems.Text = lowStockCount.ToString(CultureInfo.InvariantCulture);
            lblOutofStock.Text = outOfStockCount.ToString(CultureInfo.InvariantCulture);
        }

        private string GetSearchQuery()
        {
            string text = searchTxBx.Text.Trim();
            if (string.IsNullOrWhiteSpace(text)
                || string.Equals(text, SearchPlaceholderText, StringComparison.OrdinalIgnoreCase))
            {
                return string.Empty;
            }

            return text;
        }

        private bool HasActiveFilterOrSearch()
        {
            return !string.IsNullOrWhiteSpace(GetActiveFilterValue(selectCategoryCmBx, "All Categories", "Select category"))
                || !string.IsNullOrWhiteSpace(GetActiveFilterValue(selectSupplierCmBx, "All Suppliers", "Select supplier"))
                || !string.IsNullOrWhiteSpace(GetActiveFilterValue(selectStatusCmBx, "All Statuses", "Select status"))
                || !string.IsNullOrWhiteSpace(GetSearchQuery());
        }

        private async Task<List<InventoryFilterRow>> FetchInventoryRowsAsync()
        {
            List<InventoryItemDto> dtos = await _itemService.GetActiveInventoryRowsAsync();

            return dtos.Select(x => new InventoryFilterRow
            {
                ItemId = x.ItemID,
                ItemName = x.ItemName,
                CategoryName = x.CategoryName,
                SupplierName = x.SupplierName,
                Quantity = x.Quantity,
                ReorderThreshold = x.QuantityThreshold,
                Status = x.Status,
                UnitPrice = x.UnitPrice,
                DateLogged = x.DateLogged
            }).ToList();
        }

        private static string ResolveStockStatus(int quantity, int reorderThreshold)
        {
            if (quantity <= 0)
                return "Out of Stock";

            if (reorderThreshold > 0 && quantity <= reorderThreshold)
                return "Low Stock";

            return "In Stock";
        }

        private void BindRowsToGrid(List<InventoryFilterRow> rows)
        {
            DataTable table = new DataTable();
            table.Columns.Add("ItemID", typeof(int));
            table.Columns.Add("ItemName", typeof(string));
            table.Columns.Add("Category", typeof(string));
            table.Columns.Add("Supplier", typeof(string));
            table.Columns.Add("Quantity", typeof(int));
            table.Columns.Add("Status", typeof(string));
            table.Columns.Add("UnitPrice", typeof(decimal));
            table.Columns.Add("DateLogged", typeof(string));

            foreach (var row in rows)
            {
                string formattedDate = row.DateLogged == default || row.DateLogged.Year < 2000
                    ? string.Empty
                    : row.DateLogged.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);

                table.Rows.Add(
                    row.ItemId,
                    row.ItemName,
                    row.CategoryName,
                    row.SupplierName,
                    row.Quantity,
                    row.Status,
                    row.UnitPrice,
                    formattedDate);
            }

            dataGridView1.DataSource = table;

            if (dataGridView1.Columns["ItemName"] != null)
                dataGridView1.Columns["ItemName"].HeaderText = "Item Name";

            if (dataGridView1.Columns["UnitPrice"] != null)
            {
                dataGridView1.Columns["UnitPrice"].HeaderText = "Unit Price";
                dataGridView1.Columns["UnitPrice"].DefaultCellStyle.Format = "N2";
            }

            if (dataGridView1.Columns["DateLogged"] != null)
                dataGridView1.Columns["DateLogged"].HeaderText = "Date Logged";

            ApplyBoardGridStyle(dataGridView1);
        }

        private static string GetInnermostMessage(Exception ex)
        {
            return ex.InnerException?.InnerException?.Message
                ?? ex.InnerException?.Message
                ?? ex.Message;
        }

        private static Font CreateMontserratFont(float size, FontStyle style)
        {
            using var family = new FontFamily("Montserrat");
            return new Font(family, size, style);
        }

        private static void ApplyBoardGridStyle(DataGridView grid)
        {
            Font headerFont;
            Font cellFont;
            try
            {
                headerFont = CreateMontserratFont(10.5F, FontStyle.Bold);
                cellFont = CreateMontserratFont(10F, FontStyle.Regular);
            }
            catch (ArgumentException)
            {
                headerFont = new Font("Microsoft Sans Serif", 10.5F, FontStyle.Bold);
                cellFont = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular);
            }

            grid.BackgroundColor = SystemColors.ButtonHighlight;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.GridColor = SystemColors.ControlDark;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            grid.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;

            grid.EnableHeadersVisualStyles = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grid.RowTemplate.Height = 28;
            grid.RowHeadersWidth = 42;

            grid.ColumnHeadersDefaultCellStyle.BackColor = SystemColors.ButtonHighlight;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(6, 32, 43);
            grid.ColumnHeadersDefaultCellStyle.Font = headerFont;
            grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            grid.DefaultCellStyle.BackColor = SystemColors.ButtonHighlight;
            grid.DefaultCellStyle.ForeColor = Color.FromArgb(6, 32, 43);
            grid.DefaultCellStyle.Font = cellFont;
            grid.DefaultCellStyle.SelectionBackColor = SystemColors.Highlight;
            grid.DefaultCellStyle.SelectionForeColor = SystemColors.HighlightText;
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            grid.RowHeadersDefaultCellStyle.BackColor = SystemColors.ButtonHighlight;
            grid.RowHeadersDefaultCellStyle.ForeColor = Color.FromArgb(6, 32, 43);
            grid.RowHeadersDefaultCellStyle.SelectionBackColor = SystemColors.Highlight;
            grid.RowHeadersDefaultCellStyle.SelectionForeColor = SystemColors.HighlightText;
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            string query = GetSearchQuery();
            if (string.IsNullOrWhiteSpace(query) &&
                string.Equals(searchTxBx.Text.Trim(), "Search by name or ID no.", StringComparison.OrdinalIgnoreCase))
            {
                searchTxBx.Focus();
                searchTxBx.SelectAll();
                return;
            }

            await ApplyFiltersAndStatsAsync();
        }
    }
}