using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using BanaagClinicManagement.DatabaseSyst.AppDbContextClasses;
using Microsoft.EntityFrameworkCore;
using Entity = BanaagClinicManagement.DatabaseSyst.Entity_Classes;

namespace BanaagClinicManagement.Menus.Main
{
    public partial class AuditLogBoard : UserControl
    {
        private const string SearchPlaceholder = "Search by name or ID no.";
        private const string DefaultCategoryOption = "Select category";

        private bool _isBusy;
        private bool _isUpdatingSearchUi;
        private bool _isBindingGrid;
        private bool _isDeletingPermanent;

        // Map to controls inside AuditLogBoard.Designer.cs
        // (Adjust names if your Designer uses custom control names)
        private ComboBox CategoryComboBox => comboBox1;
        private TextBox SearchBox => textBox1;
        private Button SearchButton => button1;
        private Button RefreshButton => button2;
        private Button PermanentDeleteButton => button4;
        private DataGridView Grid => dataGridView1;

        private enum RecordSourceKind
        {
            OutpatientRemoved,
            EmergencyPlanRemoved
        }

        private sealed class AuditBinGridRow
        {
            public RecordSourceKind SourceKind { get; set; }
            public int RecordId { get; set; }
            public string Category { get; set; } = string.Empty;
            public string RecordOrId { get; set; } = string.Empty;
            public string NameOrItem { get; set; } = string.Empty;
            public string ActionOrStatus { get; set; } = string.Empty;
            public string Details { get; set; } = string.Empty;
            public DateTime Timestamp { get; set; }
        }

        public AuditLogBoard()
        {
            InitializeComponent();
            ApplyBoardGridStyle(Grid);
            ConfigureSearchBox();
            ConfigureCategoryFilter();
            ConfigureGrid();
            WireEvents();

            this.Load += async (_, _) => await LoadBoardAsync();
            this.VisibleChanged += async (_, _) =>
            {
                if (this.Visible && !_isBusy)
                {
                    await LoadBoardAsync();
                }
            };
        }

        private void ConfigureSearchBox()
        {
            _isUpdatingSearchUi = true;
            try
            {
                SearchBox.Text = SearchPlaceholder;
                SearchBox.ForeColor = SystemColors.GrayText;
            }
            finally
            {
                _isUpdatingSearchUi = false;
            }

            SearchBox.Enter += (_, _) =>
            {
                if (_isUpdatingSearchUi) return;
                if (string.Equals(SearchBox.Text.Trim(), SearchPlaceholder, StringComparison.OrdinalIgnoreCase))
                {
                    _isUpdatingSearchUi = true;
                    try
                    {
                        SearchBox.Text = string.Empty;
                        SearchBox.ForeColor = Color.Black;
                    }
                    finally
                    {
                        _isUpdatingSearchUi = false;
                    }
                }
            };

            SearchBox.Leave += async (_, _) =>
            {
                if (_isUpdatingSearchUi) return;
                if (string.IsNullOrWhiteSpace(SearchBox.Text))
                {
                    _isUpdatingSearchUi = true;
                    try
                    {
                        SearchBox.Text = SearchPlaceholder;
                        SearchBox.ForeColor = SystemColors.GrayText;
                    }
                    finally
                    {
                        _isUpdatingSearchUi = false;
                    }
                }

                await LoadBoardAsync();
            };

            SearchBox.TextChanged += async (_, _) =>
            {
                if (_isUpdatingSearchUi || _isBusy) return;
                await LoadBoardAsync();
            };
        }

        private void ConfigureCategoryFilter()
        {
            CategoryComboBox.Items.Clear();
            CategoryComboBox.Items.AddRange(new object[]
            {
                DefaultCategoryOption,
                "All",
                "Removed - Outpatient Records",
                "Removed - Emergency Plans"
            });
            CategoryComboBox.SelectedIndex = 0;
        }

        private void ConfigureGrid()
        {
            Grid.AutoGenerateColumns = true;
            Grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Grid.MultiSelect = false;
            Grid.ReadOnly = true;
            Grid.AllowUserToAddRows = false;
            Grid.AllowUserToDeleteRows = false;
            Grid.RowHeadersVisible = false;
        }

        private void WireEvents()
        {
            SearchButton.Click += async (_, _) => await LoadBoardAsync();
            SearchBox.KeyDown += async (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    await LoadBoardAsync();
                }
            };

            CategoryComboBox.SelectedIndexChanged += async (_, _) =>
            {
                if (!_isBusy)
                {
                    await LoadBoardAsync();
                }
            };

            RefreshButton.Click += async (_, _) => await LoadBoardAsync();
            PermanentDeleteButton.Click += async (_, _) => await PermanentlyDeleteSelectedAsync();

            Grid.DataBindingComplete += (_, _) =>
            {
                _isBindingGrid = true;
                try
                {
                    FormatGridColumns(Grid);
                    Grid.ClearSelection();
                    if (!Grid.Focused && Grid.Rows.Count > 0)
                    {
                        Grid.CurrentCell = null;
                    }
                }
                finally
                {
                    _isBindingGrid = false;
                }
            };
        }

        private string GetSearchText()
        {
            string trimmed = SearchBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(trimmed)
                || string.Equals(trimmed, SearchPlaceholder, StringComparison.OrdinalIgnoreCase))
            {
                return string.Empty;
            }

            return trimmed;
        }

        private string GetSelectedCategory()
        {
            string selected = CategoryComboBox.SelectedItem?.ToString()?.Trim() ?? DefaultCategoryOption;
            if (string.IsNullOrWhiteSpace(selected)
                || string.Equals(selected, DefaultCategoryOption, StringComparison.OrdinalIgnoreCase)
                || string.Equals(selected, "All", StringComparison.OrdinalIgnoreCase))
            {
                return "All";
            }

            return selected;
        }

        private async Task LoadBoardAsync()
        {
            if (_isBusy) return;
            _isBusy = true;

            try
            {
                string category = GetSelectedCategory();
                string query = GetSearchText();
                var combinedRows = new List<AuditBinGridRow>();

                await using var db = new AppDbContext();

                if (category is "All" or "Removed - Outpatient Records")
                {
                    var removedOprs = await db.OutpatientRecords
                        .AsNoTracking()
                        .Include(r => r.StudentEHR)
                        .Where(r => r.DateRemove != null)
                        .ToListAsync();

                    foreach (var r in removedOprs)
                    {
                        combinedRows.Add(new AuditBinGridRow
                        {
                            SourceKind = RecordSourceKind.OutpatientRemoved,
                            RecordId = r.OutpatientRecordID,
                            Category = "Outpatient Record",
                            RecordOrId = r.StudentEHRID?.ToString() ?? r.OutpatientRecordID.ToString(),
                            NameOrItem = FormatStudentName(r.StudentEHR),
                            ActionOrStatus = "Removed",
                            Details = $"Diagnosis: {r.Diagnosis ?? "N/A"}",
                            Timestamp = r.DateRemove ?? DateTime.MinValue
                        });
                    }
                }

                if (category is "All" or "Removed - Emergency Plans")
                {
                    var removedPlans = await db.EmergencyPlans
                        .AsNoTracking()
                        .Include(p => p.StudentEHR)
                        .Where(p => p.DateRemove != null)
                        .ToListAsync();

                    foreach (var p in removedPlans)
                    {
                        combinedRows.Add(new AuditBinGridRow
                        {
                            SourceKind = RecordSourceKind.EmergencyPlanRemoved,
                            RecordId = p.PlanID,
                            Category = "Emergency Plan",
                            RecordOrId = p.StudentEHRID?.ToString() ?? p.PlanID.ToString(),
                            NameOrItem = FormatStudentName(p.StudentEHR),
                            ActionOrStatus = "Removed",
                            Details = $"Contact: {p.EmergencyContact ?? "N/A"} ({p.PhoneNumber ?? "No Phone"})",
                            Timestamp = p.DateRemove ?? DateTime.MinValue
                        });
                    }
                }

                if (!string.IsNullOrWhiteSpace(query))
                {
                    combinedRows = combinedRows
                        .Where(row =>
                            row.Category.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0
                            || row.RecordOrId.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0
                            || row.NameOrItem.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0
                            || row.ActionOrStatus.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0
                            || row.Details.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
                        .ToList();
                }

                List<AuditBinGridRow> orderedRows = combinedRows
                    .OrderByDescending(r => r.Timestamp)
                    .ThenByDescending(r => r.RecordId)
                    .ToList();

                _isBindingGrid = true;
                try
                {
                    Grid.DataSource = orderedRows;
                    Grid.ClearSelection();
                    if (!Grid.Focused && Grid.Rows.Count > 0)
                    {
                        Grid.CurrentCell = null;
                    }
                }
                finally
                {
                    _isBindingGrid = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load audit logs and bin items:\n\n{GetInnermostMessage(ex)}",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!this.IsDisposed)
                {
                    _isBusy = false;
                }
            }
        }

        private async Task PermanentlyDeleteSelectedAsync()
        {
            if (_isDeletingPermanent) return;

            if (Grid.CurrentRow?.DataBoundItem is not AuditBinGridRow selected)
            {
                MessageBox.Show("Select a row from the table first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Permanently delete {selected.Category} item \"{selected.NameOrItem}\"?\n\nThis action cannot be undone.",
                "Confirm Permanent Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (confirm != DialogResult.Yes)
                return;

            _isDeletingPermanent = true;
            PermanentDeleteButton.Enabled = false;

            try
            {
                await using var db = new AppDbContext();

                switch (selected.SourceKind)
                {
                    case RecordSourceKind.OutpatientRemoved:
                        var opr = await db.OutpatientRecords.FirstOrDefaultAsync(x => x.OutpatientRecordID == selected.RecordId);
                        if (opr != null) db.OutpatientRecords.Remove(opr);
                        break;

                    case RecordSourceKind.EmergencyPlanRemoved:
                        var plan = await db.EmergencyPlans.FirstOrDefaultAsync(x => x.PlanID == selected.RecordId);
                        if (plan != null) db.EmergencyPlans.Remove(plan);
                        break;
                }

                await db.SaveChangesAsync();
                await LoadBoardAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to permanently delete item:\n\n{GetInnermostMessage(ex)}",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isDeletingPermanent = false;
                if (!this.IsDisposed)
                {
                    PermanentDeleteButton.Enabled = true;
                }
            }
        }

        private static void FormatGridColumns(DataGridView grid)
        {
            if (grid.Columns[nameof(AuditBinGridRow.SourceKind)] != null)
                grid.Columns[nameof(AuditBinGridRow.SourceKind)].Visible = false;

            if (grid.Columns[nameof(AuditBinGridRow.RecordId)] != null)
                grid.Columns[nameof(AuditBinGridRow.RecordId)].Visible = false;

            SetHeader(grid, nameof(AuditBinGridRow.Category), "Category", 0);
            SetHeader(grid, nameof(AuditBinGridRow.RecordOrId), "ID No.", 1);
            SetHeader(grid, nameof(AuditBinGridRow.NameOrItem), "Name / Item", 2);
            SetHeader(grid, nameof(AuditBinGridRow.ActionOrStatus), "Action / Status", 3);
            SetHeader(grid, nameof(AuditBinGridRow.Details), "Details", 4);

            if (grid.Columns[nameof(AuditBinGridRow.Timestamp)] is DataGridViewColumn tsCol)
            {
                tsCol.HeaderText = "Date / Time";
                tsCol.DisplayIndex = 5;
                tsCol.DefaultCellStyle.Format = "yyyy-MM-dd hh:mm tt";
            }
        }

        private static void SetHeader(DataGridView grid, string propName, string headerText, int displayIndex)
        {
            if (grid.Columns[propName] is DataGridViewColumn col)
            {
                col.HeaderText = headerText;
                col.DisplayIndex = displayIndex;
            }
        }

        private static string FormatStudentName(Entity.StudentEHR? student)
        {
            if (student is null)
                return "Unlinked Patient";

            return string.Join(" ", new[] { student.FirstName, student.MiddleName, student.LastName }
                .Where(part => !string.IsNullOrWhiteSpace(part)));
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
    }
}