using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using BanaagClinicManagement.DatabaseSyst.AppDbContextClasses;
using Microsoft.EntityFrameworkCore;
using Entity = BanaagClinicManagement.DatabaseSyst.Entity_Classes;

namespace BanaagClinicManagement.Menus
{
    public partial class EmergencyPlanBoard : UserControl
    {
        private const string SearchPlaceholder = "Search by name or ID no.";
        private bool _isBusy;
        private bool _isUpdatingSearchUi;
        private int? _selectedPlanId;
        private int? _activeStudentEhrId;
        private bool _isBindingGrid;
        private bool _isDeletingPlan;

        // Map to the two new TextBoxes in EmergencyPlanBoard.Designer.cs
        // (Update textBox7 / textBox8 if your Designer generated different names)
        private TextBox StudentNameBox => textBox7;
        private TextBox StudentNumberBox => textBox8;

        private sealed class EmergencyPlanGridRow
        {
            public int PlanId { get; set; }
            public int? StudentEhrId { get; set; }
            public string PatientName { get; set; } = string.Empty;
            public string EmergencyContact { get; set; } = string.Empty;
            public string PhoneNumber { get; set; } = string.Empty;
            public string EmergencyDescription { get; set; } = string.Empty;
            public string InitialAssessment { get; set; } = string.Empty;
            public string CaseList { get; set; } = string.Empty;
            public DateTime DateLogged { get; set; }
        }

        public EmergencyPlanBoard()
        {
            InitializeComponent();
            ApplyBoardGridStyle(dataGridView1);
            ConfigureSearchBox();
            ConfigureGrid();
            WireEvents();
            ClearFormInputs();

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
                textBox1.Text = SearchPlaceholder;
                textBox1.ForeColor = SystemColors.GrayText;
            }
            finally
            {
                _isUpdatingSearchUi = false;
            }

            textBox1.Enter += (_, _) =>
            {
                if (_isUpdatingSearchUi) return;
                if (string.Equals(textBox1.Text.Trim(), SearchPlaceholder, StringComparison.OrdinalIgnoreCase))
                {
                    _isUpdatingSearchUi = true;
                    try
                    {
                        textBox1.Text = string.Empty;
                        textBox1.ForeColor = Color.Black;
                    }
                    finally
                    {
                        _isUpdatingSearchUi = false;
                    }
                }
            };

            textBox1.Leave += async (_, _) =>
            {
                if (_isUpdatingSearchUi) return;
                if (string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    _isUpdatingSearchUi = true;
                    try
                    {
                        textBox1.Text = SearchPlaceholder;
                        textBox1.ForeColor = SystemColors.GrayText;
                    }
                    finally
                    {
                        _isUpdatingSearchUi = false;
                    }
                }

                await LoadBoardAsync();
            };
        }

        private void ConfigureGrid()
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;

            if (dataGridView1.Columns["patient_name"] == null)
            {
                var patientNameCol = new DataGridViewTextBoxColumn
                {
                    Name = "patient_name",
                    HeaderText = "Patient Name",
                    DataPropertyName = nameof(EmergencyPlanGridRow.PatientName),
                    DisplayIndex = 0,
                    FillWeight = 120
                };
                dataGridView1.Columns.Insert(0, patientNameCol);
            }
            else
            {
                dataGridView1.Columns["patient_name"].DataPropertyName = nameof(EmergencyPlanGridRow.PatientName);
                dataGridView1.Columns["patient_name"].HeaderText = "Patient Name";
                dataGridView1.Columns["patient_name"].DisplayIndex = 0;
            }

            emergency_contact.DataPropertyName = nameof(EmergencyPlanGridRow.EmergencyContact);
            emergency_description.DataPropertyName = nameof(EmergencyPlanGridRow.EmergencyDescription);
            initial_assessment.DataPropertyName = nameof(EmergencyPlanGridRow.InitialAssessment);

            ApplyBoardGridStyle(dataGridView1);
        }

        private void WireEvents()
        {
            button1.Click += async (_, _) => await SearchByNameOrIdAsync();
            textBox1.KeyDown += async (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    await SearchByNameOrIdAsync();
                }
            };

            dataGridView1.SelectionChanged += (_, _) =>
            {
                if (_isBindingGrid) return;
                SyncFormFromSelectedRow();
            };

            dataGridView1.CellClick += (_, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    SyncFormFromSelectedRow();
                }
            };

            dataGridView1.DataBindingComplete += (_, _) =>
            {
                if (_selectedPlanId == null)
                {
                    _isBindingGrid = true;
                    try
                    {
                        dataGridView1.ClearSelection();
                        dataGridView1.CurrentCell = null;
                    }
                    finally
                    {
                        _isBindingGrid = false;
                    }
                }
            };

            button2.Click += async (_, _) => await AddEmergencyPlanAsync();
            button3.Click += async (_, _) => await UpdateEmergencyPlanAsync();
            button4.Click += button4_Click;
        }

        private string GetSearchText()
        {
            string trimmed = textBox1.Text.Trim();
            if (string.IsNullOrWhiteSpace(trimmed)
                || string.Equals(trimmed, SearchPlaceholder, StringComparison.OrdinalIgnoreCase))
            {
                return string.Empty;
            }

            return trimmed;
        }

        private async Task SearchByNameOrIdAsync()
        {
            string query = GetSearchText();
            await LoadBoardAsync(query);

            if (!string.IsNullOrWhiteSpace(query))
            {
                int? resolvedEhrId = await ResolveExistingStudentEhrIdAsync(query, null);
                if (resolvedEhrId.HasValue)
                {
                    await SetActiveStudentHeaderAsync(resolvedEhrId.Value);
                }
                else if (dataGridView1.Rows.Count == 0)
                {
                    _activeStudentEhrId = null;
                    _selectedPlanId = null;
                    label7.Text = "Patient Name: Not Found";
                    label8.Text = "ID: N/A";
                }
            }
        }

        private async Task LoadBoardAsync(string searchFilter = "")
        {
            if (_isBusy) return;
            _isBusy = true;

            try
            {
                await using var db = new AppDbContext();

                List<Entity.EmergencyPlan> plans = await db.EmergencyPlans
                    .AsNoTracking()
                    .Include(p => p.StudentEHR)
                    .Where(p => p.DateRemove == null)
                    .OrderByDescending(p => p.PlanID)
                    .ToListAsync();

                if (!string.IsNullOrWhiteSpace(searchFilter))
                {
                    plans = plans.Where(p =>
                    {
                        string fullName = FormatStudentName(p.StudentEHR);
                        string ehrIdText = p.StudentEHRID?.ToString() ?? string.Empty;
                        return fullName.IndexOf(searchFilter, StringComparison.OrdinalIgnoreCase) >= 0
                            || ehrIdText.IndexOf(searchFilter, StringComparison.OrdinalIgnoreCase) >= 0
                            || (!string.IsNullOrWhiteSpace(p.EmergencyContact) &&
                                p.EmergencyContact.IndexOf(searchFilter, StringComparison.OrdinalIgnoreCase) >= 0)
                            || (!string.IsNullOrWhiteSpace(p.PhoneNumber) &&
                                p.PhoneNumber.IndexOf(searchFilter, StringComparison.OrdinalIgnoreCase) >= 0)
                            || (!string.IsNullOrWhiteSpace(p.CaseList) &&
                                p.CaseList.IndexOf(searchFilter, StringComparison.OrdinalIgnoreCase) >= 0);
                    }).ToList();
                }

                List<EmergencyPlanGridRow> rows = plans.Select(p => new EmergencyPlanGridRow
                {
                    PlanId = p.PlanID,
                    StudentEhrId = p.StudentEHRID,
                    PatientName = FormatStudentName(p.StudentEHR),
                    EmergencyContact = p.EmergencyContact ?? string.Empty,
                    PhoneNumber = p.PhoneNumber ?? string.Empty,
                    EmergencyDescription = p.EmergencyDescription ?? string.Empty,
                    InitialAssessment = p.InitialAssessment ?? string.Empty,
                    CaseList = p.CaseList ?? string.Empty,
                    DateLogged = p.DateLogged
                }).ToList();

                _isBindingGrid = true;
                try
                {
                    dataGridView1.DataSource = rows;
                    ApplyBoardGridStyle(dataGridView1);
                    dataGridView1.ClearSelection();
                    if (!dataGridView1.Focused && dataGridView1.Rows.Count > 0)
                    {
                        dataGridView1.CurrentCell = null;
                    }
                }
                finally
                {
                    _isBindingGrid = false;
                }

                _selectedPlanId = null;
                _activeStudentEhrId = null;
                ClearFormInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load emergency plans:\n\n{GetInnermostMessage(ex)}",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!this.IsDisposed)
                    _isBusy = false;
            }
        }

        private void SyncFormFromSelectedRow()
        {
            if (dataGridView1.CurrentRow?.DataBoundItem is not EmergencyPlanGridRow row)
                return;

            _selectedPlanId = row.PlanId;
            _activeStudentEhrId = row.StudentEhrId;

            string idDisplay = row.StudentEhrId.HasValue ? row.StudentEhrId.Value.ToString() : "N/A";
            label7.Text = $"Patient Name: {row.PatientName}";
            label8.Text = $"ID: {idDisplay}";

            StudentNameBox.Text = row.PatientName == "Unlinked Patient" ? string.Empty : row.PatientName;
            StudentNumberBox.Text = row.StudentEhrId.HasValue ? row.StudentEhrId.Value.ToString() : string.Empty;
            textBox5.Text = row.EmergencyContact;
            textBox6.Text = row.PhoneNumber;
            textBox4.Text = row.EmergencyDescription;
            textBox3.Text = row.InitialAssessment;
            textBox2.Text = row.CaseList;
        }

        private async Task SetActiveStudentHeaderAsync(int studentEhrId)
        {
            await using var db = new AppDbContext();
            Entity.StudentEHR? student = await db.StudentEHRs
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.StudentEHRID == studentEhrId);

            if (student is null) return;

            string fullName = FormatStudentName(student);
            _activeStudentEhrId = student.StudentEHRID;
            label7.Text = $"Patient Name: {fullName}";
            label8.Text = $"ID: {student.StudentEHRID}";
            StudentNameBox.Text = fullName;
            StudentNumberBox.Text = student.StudentEHRID.ToString();
        }

        private async Task<int?> ResolveExistingStudentEhrIdAsync(string? nameInput, string? idInput)
        {
            await using var db = new AppDbContext();

            // 1. Check Student Number / EHR ID input first
            string cleanedId = idInput?.Trim() ?? string.Empty;
            if (int.TryParse(cleanedId, out int parsedId))
            {
                bool existsById = await db.StudentEHRs
                    .AsNoTracking()
                    .AnyAsync(s => s.StudentEHRID == parsedId);

                if (existsById)
                    return parsedId;
            }

            // 2. Check Student Name input against existing StudentEHR records
            string normalizedName = NormalizeName(nameInput);
            if (!string.IsNullOrWhiteSpace(normalizedName))
            {
                var students = await db.StudentEHRs
                    .AsNoTracking()
                    .Select(s => new { s.StudentEHRID, s.FirstName, s.MiddleName, s.LastName })
                    .ToListAsync();

                foreach (var s in students)
                {
                    string fullWithMiddle = NormalizeName($"{s.FirstName} {s.MiddleName} {s.LastName}");
                    string fullWithoutMiddle = NormalizeName($"{s.FirstName} {s.LastName}");

                    if (string.Equals(fullWithMiddle, normalizedName, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(fullWithoutMiddle, normalizedName, StringComparison.OrdinalIgnoreCase))
                    {
                        return s.StudentEHRID;
                    }
                }
            }

            return null;
        }

        private async Task AddEmergencyPlanAsync()
        {
            if (!ValidatePlanInputs())
                return;

            int? targetStudentEhrId = await ResolveExistingStudentEhrIdAsync(
                StudentNameBox.Text,
                StudentNumberBox.Text);

            if (!targetStudentEhrId.HasValue)
            {
                MessageBox.Show(
                    "No existing Student EHR record matched the entered Student Name or Student Number.\n\n" +
                    "Every new Emergency Plan must link to an existing Student EHR record.",
                    "Existing Student EHR Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                await using var db = new AppDbContext();
                var newPlan = new Entity.EmergencyPlan
                {
                    StudentEHRID = targetStudentEhrId.Value,
                    EmergencyContact = textBox5.Text.Trim(),
                    PhoneNumber = textBox6.Text.Trim(),
                    EmergencyDescription = textBox4.Text.Trim(),
                    InitialAssessment = textBox3.Text.Trim(),
                    CaseList = textBox2.Text.Trim(),
                    DateLogged = DateTime.Now,
                    DateRemove = null
                };

                db.EmergencyPlans.Add(newPlan);
                await db.SaveChangesAsync();

                MessageBox.Show("Emergency plan added and linked to Student EHR.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadBoardAsync(GetSearchText());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to add emergency plan:\n\n{GetInnermostMessage(ex)}",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task UpdateEmergencyPlanAsync()
        {
            if (!_selectedPlanId.HasValue)
            {
                MessageBox.Show("Select an emergency plan row from the table first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!ValidatePlanInputs())
                return;

            int? resolvedEhrId = await ResolveExistingStudentEhrIdAsync(
                StudentNameBox.Text,
                StudentNumberBox.Text);

            try
            {
                await using var db = new AppDbContext();
                Entity.EmergencyPlan? existing = await db.EmergencyPlans
                    .FirstOrDefaultAsync(p => p.PlanID == _selectedPlanId.Value && p.DateRemove == null);

                if (existing is null)
                {
                    MessageBox.Show("Selected emergency plan was not found.", "Not Found",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (resolvedEhrId.HasValue)
                {
                    existing.StudentEHRID = resolvedEhrId.Value;
                }

                existing.EmergencyContact = textBox5.Text.Trim();
                existing.PhoneNumber = textBox6.Text.Trim();
                existing.EmergencyDescription = textBox4.Text.Trim();
                existing.InitialAssessment = textBox3.Text.Trim();
                existing.CaseList = textBox2.Text.Trim();
                // DateLogged and DateRemove remain untouched on update

                await db.SaveChangesAsync();

                MessageBox.Show("Emergency plan updated successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadBoardAsync(GetSearchText());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to update emergency plan:\n\n{GetInnermostMessage(ex)}",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidatePlanInputs()
        {
            if (string.IsNullOrWhiteSpace(StudentNameBox.Text) && string.IsNullOrWhiteSpace(StudentNumberBox.Text))
            {
                MessageBox.Show("Please enter an existing Student Name or Student Number.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBox5.Text) || string.IsNullOrWhiteSpace(textBox4.Text))
            {
                MessageBox.Show("Please fill in at least Emergency Contact and Emergency Description.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        // Call this from a Remove/Delete button if you add one for soft-deleting
        private async Task SoftDeleteSelectedPlanAsync()
        {
            if (_isDeletingPlan)
                return;

            int? targetPlanId = _selectedPlanId;
            if (!targetPlanId.HasValue && dataGridView1.CurrentRow?.DataBoundItem is EmergencyPlanGridRow row)
            {
                targetPlanId = row.PlanId;
            }

            if (!targetPlanId.HasValue)
            {
                MessageBox.Show("Select an emergency plan row from the table first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Remove this emergency plan? It will be marked as removed and hidden from the active list.",
                "Confirm Soft Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (confirm != DialogResult.Yes)
                return;

            _isDeletingPlan = true;
            button4.Enabled = false;
            try
            {
                await using var db = new AppDbContext();
                Entity.EmergencyPlan? existing = await db.EmergencyPlans
                    .FirstOrDefaultAsync(p => p.PlanID == targetPlanId.Value && p.DateRemove == null);

                if (existing is null)
                {
                    MessageBox.Show("Selected emergency plan could not be found or was already removed.",
                        "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    await LoadBoardAsync(GetSearchText());
                    return;
                }

                existing.DateRemove = DateTime.Now;
                await db.SaveChangesAsync();

                _selectedPlanId = null;
                _activeStudentEhrId = null;
                ClearFormInputs();

                MessageBox.Show("Emergency plan removed successfully.", "Soft Deleted",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadBoardAsync(GetSearchText());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to remove emergency plan:\n\n{GetInnermostMessage(ex)}",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isDeletingPlan = false;
                if (!this.IsDisposed)
                    button4.Enabled = true;
            }
        }

        private void ClearFormInputs()
        {
            StudentNameBox.Clear();
            StudentNumberBox.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox4.Clear();
            textBox3.Clear();
            textBox2.Clear();
            label7.Text = "Patient Name:";
            label8.Text = "ID: ";
        }

        private static string FormatStudentName(Entity.StudentEHR? student)
        {
            if (student is null)
                return "Unlinked Patient";

            return string.Join(" ", new[] { student.FirstName, student.MiddleName, student.LastName }
                .Where(s => !string.IsNullOrWhiteSpace(s)));
        }

        private static string NormalizeName(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return string.Empty;

            return string.Join(" ", name.Split(' ', StringSplitOptions.RemoveEmptyEntries));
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

        private async void button4_Click(object sender, EventArgs e)
        {
            await SoftDeleteSelectedPlanAsync();
        }
    }
}