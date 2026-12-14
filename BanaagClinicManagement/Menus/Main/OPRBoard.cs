using BanaagClinicManagement.DatabaseSyst.AppDbContextClasses;
using BanaagClinicManagement.DatabaseSyst.Services.OPRServicesDataBase;
using BanaagClinicManagement.Form_Designs;
using Entity = BanaagClinicManagement.DatabaseSyst.Entity_Classes;
using BanaagClinicManagement.Main_Classes;
using BanaagClinicManagement.Menus.Main;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static BanaagClinicManagement.LandingPage;
using Microsoft.EntityFrameworkCore;

namespace BanaagClinicManagement.Menus
{
    public partial class OPRBoard : UserControl
    {
        private const string SearchPlaceholder = "Search by name or ID no.";
        private readonly OutpatientRecordServiceDB _service = new OutpatientRecordServiceDB();
        private bool _isBusy;
        private bool _isPopulatingFilters;
        private bool _descending = true;

        public OPRBoard()
        {
            InitializeComponent();
            ApplyBoardGridStyle(dataGridView1);
            ConfigureSearchBox();
            ConfigureDateRangeOptions();
            WireEvents();
            ConfigureGrid();

            this.Load += OPRBoard_Load;
            this.VisibleChanged += async (_, _) =>
            {
                if (!this.Visible || _isBusy)
                    return;

                try
                {
                    await RefreshBoardAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Failed to refresh Outpatient Records:\n{ex.Message}",
                        "Refresh Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            };
        }

        private void ConfigureSearchBox()
        {
            _isPopulatingFilters = true;
            try
            {
                textBox1.Text = SearchPlaceholder;
                textBox1.ForeColor = SystemColors.GrayText;
            }
            finally
            {
                _isPopulatingFilters = false;
            }

            textBox1.Enter += (_, _) =>
            {
                if (_isPopulatingFilters) return;
                if (string.Equals(textBox1.Text.Trim(), SearchPlaceholder, StringComparison.OrdinalIgnoreCase))
                {
                    _isPopulatingFilters = true;
                    try
                    {
                        textBox1.Text = string.Empty;
                        textBox1.ForeColor = Color.Black;
                    }
                    finally
                    {
                        _isPopulatingFilters = false;
                    }
                }
            };

            textBox1.Leave += async (_, _) =>
            {
                if (_isPopulatingFilters) return;
                if (string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    _isPopulatingFilters = true;
                    try
                    {
                        textBox1.Text = SearchPlaceholder;
                        textBox1.ForeColor = SystemColors.GrayText;
                    }
                    finally
                    {
                        _isPopulatingFilters = false;
                    }
                }

                await ApplyFiltersAsync();
            };

            textBox1.TextChanged += async (_, _) =>
            {
                if (_isPopulatingFilters) return;
                await ApplyFiltersAsync();
            };
        }

        private void ConfigureDateRangeOptions()
        {
            _isPopulatingFilters = true;
            try
            {
                recentsCmBx.Items.Clear();
                recentsCmBx.Items.AddRange(new object[]
                {
                    "All Dates",
                    "last 7 days",
                    "last 30 days",
                    "last 90 days"
                });
                recentsCmBx.SelectedItem = "last 30 days";
            }
            finally
            {
                _isPopulatingFilters = false;
            }
        }

        private void WireEvents()
        {
            programsCmBx.SelectedIndexChanged += async (_, _) =>
            {
                if (_isPopulatingFilters) return;
                await ApplyFiltersAsync();
            };

            recentsCmBx.SelectedIndexChanged += async (_, _) =>
            {
                if (_isPopulatingFilters) return;
                await ApplyFiltersAsync();
            };

            button1.Click += async (_, _) => await ApplyFiltersAsync();
            button4.Click += async (_, _) => await RefreshBoardAsync();

            ascendingOrderBtn.Click += async (_, _) =>
            {
                _descending = !_descending;
                ascendingOrderBtn.Text = _descending ? "Descending" : "Ascending";
                await ApplyFiltersAsync();
            };

            button2.Click += async (_, _) => await AddRecordAsync();
            button3.Click += async (_, _) => await UpdateSelectedRecordAsync();
            button5.Click += async (_, _) => await RemoveSelectedRecordAsync();
        }

        private async Task RefreshBoardAsync()
        {
            if (_isBusy) return;
            _isBusy = true;

            try
            {
                await LoadProgramFilterOptionsAsync();
                await ApplyFiltersCoreAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load outpatient records:\n\n{GetInnermostMessage(ex)}",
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

        private async Task LoadProgramFilterOptionsAsync()
        {
            _isPopulatingFilters = true;
            try
            {
                string? previousProgram = programsCmBx.SelectedItem?.ToString();

                await using var db = new AppDbContext();
                var programs = await db.OutpatientRecords
                    .AsNoTracking()
                    .Where(r => r.DateRemove == null
                        && r.StudentEHR != null
                        && !string.IsNullOrWhiteSpace(r.StudentEHR.StudentProgram))
                    .Select(r => r.StudentEHR!.StudentProgram!)
                    .Distinct()
                    .OrderBy(p => p)
                    .ToListAsync();

                programsCmBx.Items.Clear();
                programsCmBx.Items.Add("All Programs");
                foreach (string prog in programs)
                {
                    programsCmBx.Items.Add(prog);
                }

                if (!string.IsNullOrWhiteSpace(previousProgram) && programsCmBx.Items.Contains(previousProgram))
                {
                    programsCmBx.SelectedItem = previousProgram;
                }
                else
                {
                    programsCmBx.SelectedIndex = 0;
                }
            }
            finally
            {
                _isPopulatingFilters = false;
            }
        }

        private async Task ApplyFiltersAsync()
        {
            if (_isBusy) return;
            _isBusy = true;

            try
            {
                await ApplyFiltersCoreAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to filter outpatient records:\n\n{GetInnermostMessage(ex)}",
                    "Filter Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!this.IsDisposed)
                {
                    _isBusy = false;
                }
            }
        }

        private async Task ApplyFiltersCoreAsync()
        {
            List<Entity.OutpatientRecord> records = await _service.GetActiveRecordsWithEhrAsync();

            string selectedProgram = programsCmBx.SelectedItem?.ToString()?.Trim() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(selectedProgram)
                && !string.Equals(selectedProgram, "All Programs", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(selectedProgram, "Select program", StringComparison.OrdinalIgnoreCase))
            {
                records = records
                    .Where(r => string.Equals(r.StudentEHR.StudentProgram?.Trim(), selectedProgram, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            string dateRange = recentsCmBx.SelectedItem?.ToString()?.Trim() ?? string.Empty;
            DateTime? cutoffDate = dateRange switch
            {
                "last 7 days" => DateTime.Today.AddDays(-7),
                "last 30 days" => DateTime.Today.AddDays(-30),
                "last 90 days" => DateTime.Today.AddDays(-90),
                _ => null
            };

            if (cutoffDate.HasValue)
            {
                records = records
                    .Where(r => r.LogAt.Date >= cutoffDate.Value.Date)
                    .ToList();
            }

            string query = GetSearchQuery();
            if (!string.IsNullOrWhiteSpace(query))
            {
                records = records
                    .Where(r =>
                    {
                        string fullName = FormatStudentName(r.StudentEHR);
                        string ehrIdText = r.StudentEHRID?.ToString() ?? string.Empty;
                        string studentNoText = r.StudentNumber ?? string.Empty;

                        return (!string.IsNullOrWhiteSpace(fullName) &&
                                fullName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
                            || (!string.IsNullOrWhiteSpace(ehrIdText) &&
                                ehrIdText.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
                            || (!string.IsNullOrWhiteSpace(studentNoText) &&
                                studentNoText.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
                            || (!string.IsNullOrWhiteSpace(r.Diagnosis) &&
                                r.Diagnosis.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0);
                    })
                    .ToList();
            }

            IEnumerable<Entity.OutpatientRecord> ordered = _descending
                ? records.OrderByDescending(r => r.LogAt).ThenByDescending(r => r.OutpatientRecordID)
                : records.OrderBy(r => r.LogAt).ThenBy(r => r.OutpatientRecordID);

            List<OutpatientGridRow> gridRows = ordered.Select(r => new OutpatientGridRow
            {
                ID = r.OutpatientRecordID,
                PatientName = FormatStudentName(r.StudentEHR),
                IdNumber = r.StudentEHRID?.ToString() ?? "N/A",
                StudentNumber = string.IsNullOrWhiteSpace(r.StudentNumber) ? "N/A" : r.StudentNumber,
                Program = r.StudentEHR?.StudentProgram ?? string.Empty,
                RecordDate = r.LogAt,
                DateLogged = r.DateLogged,
                Diagnosis = r.Diagnosis ?? string.Empty,
                Medication = r.Medication ?? string.Empty,
                Description = r.Description ?? string.Empty
            }).ToList();

            dataGridView1.DataSource = gridRows;
            FormatGridColumns(dataGridView1);
        }

        private static void FormatGridColumns(DataGridView grid)
        {
            if (grid.Columns["ID"] != null)
                grid.Columns["ID"].Visible = false;

            SetHeader(grid, nameof(OutpatientGridRow.PatientName), "Patient Name", displayIndex: 0);
            SetHeader(grid, nameof(OutpatientGridRow.IdNumber), "EHR ID", displayIndex: 1);
            SetHeader(grid, nameof(OutpatientGridRow.StudentNumber), "Student / Employee ID", displayIndex: 2);
            SetHeader(grid, nameof(OutpatientGridRow.Program), "Program", displayIndex: 3);

            if (grid.Columns[nameof(OutpatientGridRow.RecordDate)] != null)
            {
                SetHeader(grid, nameof(OutpatientGridRow.RecordDate), "Visit Date", displayIndex: 4);
                grid.Columns[nameof(OutpatientGridRow.RecordDate)].DefaultCellStyle.Format = "yyyy-MM-dd";
            }

            if (grid.Columns[nameof(OutpatientGridRow.DateLogged)] != null)
            {
                SetHeader(grid, nameof(OutpatientGridRow.DateLogged), "Date Logged", displayIndex: 5);
                grid.Columns[nameof(OutpatientGridRow.DateLogged)].DefaultCellStyle.Format = "yyyy-MM-dd hh:mm tt";
            }

            SetHeader(grid, nameof(OutpatientGridRow.Diagnosis), "Diagnosis", displayIndex: 6);
            SetHeader(grid, nameof(OutpatientGridRow.Medication), "Medication", displayIndex: 7);
            SetHeader(grid, nameof(OutpatientGridRow.Description), "Description", displayIndex: 8);
        }

        private static void SetHeader(DataGridView grid, string columnName, string headerText, int displayIndex)
        {
            if (grid.Columns[columnName] is DataGridViewColumn col)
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

        private string GetSearchQuery()
        {
            string text = textBox1.Text.Trim();
            if (string.IsNullOrWhiteSpace(text)
                || string.Equals(text, SearchPlaceholder, StringComparison.OrdinalIgnoreCase))
            {
                return string.Empty;
            }

            return text;
        }

        private async Task AddRecordAsync()
        {
            using var form = new OutpatientRecord(_service);
            if (form.ShowDialog(this) == DialogResult.OK && !form.goingBack)
            {
                await RefreshBoardAsync();
            }
        }

        private async Task UpdateSelectedRecordAsync()
        {
            OutpatientGridRow? selected = GetSelectedGridRow();
            if (selected is null)
            {
                MessageBox.Show("Select an outpatient record first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            await using var db = new AppDbContext();
            Entity.OutpatientRecord? record = await db.OutpatientRecords
                .Include(r => r.StudentEHR)
                .FirstOrDefaultAsync(r => r.OutpatientRecordID == selected.ID && r.DateRemove == null);

            if (record is null)
            {
                MessageBox.Show("Selected record could not be found.", "Not Found",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var editForm = new OutpatientRecord(_service, record);
            if (editForm.ShowDialog(this) == DialogResult.OK && !editForm.goingBack)
            {
                await RefreshBoardAsync();
            }
        }

        private async Task RemoveSelectedRecordAsync()
        {
            OutpatientGridRow? selected = GetSelectedGridRow();
            if (selected is null)
            {
                MessageBox.Show("Select an outpatient record first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Remove outpatient record for \"{selected.PatientName}\"?",
                "Confirm Remove",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            await using var db = new AppDbContext();
            Entity.OutpatientRecord? record = await db.OutpatientRecords
                .FirstOrDefaultAsync(r => r.OutpatientRecordID == selected.ID && r.DateRemove == null);

            if (record is null)
            {
                MessageBox.Show("Selected record could not be found.", "Not Found",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            record.DateRemove = DateTime.Now;
            await _service.UpdateRecordAsync(record);
            await RefreshBoardAsync();
        }

        private static string GetInnermostMessage(Exception ex)
        {
            return ex.InnerException?.InnerException?.Message
                ?? ex.InnerException?.Message
                ?? ex.Message;
        }

        private async void OPRBoard_Load(object? sender, EventArgs e)
        {
            try
            {
                await RefreshBoardAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load Outpatient Records:\n{ex.Message}", "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void button4_Click(object sender, EventArgs e)
        {
            await RefreshBoardAsync();
        }

        private void ConfigureGrid()
        {
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.White;
        }

        private OutpatientGridRow? GetSelectedGridRow()
        {
            if (dataGridView1.SelectedRows.Count > 0 &&
                dataGridView1.SelectedRows[0].DataBoundItem is OutpatientGridRow selectedRow)
            {
                return selectedRow;
            }

            if (dataGridView1.CurrentRow?.DataBoundItem is OutpatientGridRow currentRow)
            {
                return currentRow;
            }

            return null;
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