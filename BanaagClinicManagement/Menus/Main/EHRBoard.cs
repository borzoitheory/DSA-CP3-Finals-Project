using BanaagClinicManagement.DatabaseSyst.AppDbContextClasses;
using BanaagClinicManagement.DatabaseSyst.Services.EHRServicesDataBase;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Entity = BanaagClinicManagement.DatabaseSyst.Entity_Classes;

namespace BanaagClinicManagement.Menus
{
    public partial class EHRBoard : UserControl
    {
        private readonly EHRServiceDB _ehrService;
        private bool _isDescending = true;

        public EHRBoard()
        {
            InitializeComponent();
            ApplyBoardGridStyle(dataGridView_1);
            _ehrService = new EHRServiceDB(() => new AppDbContext(), _isDescending);
            WireEvents();
            InitializeFilterControls();
        }

        public EHRBoard(EHRServiceDB ehrService)
        {
            InitializeComponent();
            ApplyBoardGridStyle(dataGridView_1);
            _ehrService = ehrService ?? throw new ArgumentNullException(nameof(ehrService));
            WireEvents();
            InitializeFilterControls();
        }

        private void WireEvents()
        {
            this.Load -= EHRBoard_Load;
            this.Load += EHRBoard_Load;

            ascendingOrderBtn.Text = "Tap to Sort";

            dataGridView_1.DataBindingComplete -= dataGridView_1_DataBindingComplete;
            dataGridView_1.DataBindingComplete += dataGridView_1_DataBindingComplete;

            programsCmBx.SelectedIndexChanged -= programsCmBx_SelectedIndexChanged;
            programsCmBx.SelectedIndexChanged += programsCmBx_SelectedIndexChanged;

            recentsCmBx.SelectedIndexChanged -= recentsCmBx_SelectedIndexChanged;
            recentsCmBx.SelectedIndexChanged += recentsCmBx_SelectedIndexChanged;

            if (searchTxBx != null)
            {
                searchTxBx.TextChanged -= searchTxBx_TextChanged;
                searchTxBx.TextChanged += searchTxBx_TextChanged;
            }

            ascendingOrderBtn.Click -= ascendingOrderBtn_Click;
            ascendingOrderBtn.Click += ascendingOrderBtn_Click;

            button4.Click -= button4_Click;
            button4.Click += button4_Click;

            button2.Click -= button2_Click;
            button2.Click += button2_Click;

            button3.Click -= button3_Click;
            button3.Click += button3_Click;
        }

        private void InitializeFilterControls()
        {
            if (recentsCmBx.Items.Count == 0)
            {
                recentsCmBx.Items.AddRange(new object[] { "All", "Today", "Last 7 Days", "Last 30 Days" });
                recentsCmBx.SelectedIndex = 0;
            }

            if (programsCmBx.Items.Count == 0)
            {
                programsCmBx.Items.Add("All");
                programsCmBx.SelectedIndex = 0;
            }

            if (cmbSearchField != null && cmbSearchField.Items.Count == 0)
            {
                cmbSearchField.Items.AddRange(new object[]
                {
                    nameof(Entity.StudentEHR.StudentProgram),
                    nameof(Entity.StudentEHR.BloodType),
                    nameof(Entity.StudentEHR.LastName),
                    nameof(Entity.StudentEHR.PhoneNumber)
                });
                cmbSearchField.SelectedIndex = 0;
            }
        }

        private async void EHRBoard_Load(object sender, EventArgs e)
        {
            ConfigureGrid();
            await RefreshBoardAsync();
        }

        public async Task RefreshBoardAsync()
        {
            try
            {
                await _ehrService.RefreshFromDatabaseAsync(_isDescending);
                PopulateProgramComboBox();
                ApplyFiltersAndSort();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load EHR records: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulateProgramComboBox()
        {
            string previousSelection = programsCmBx.SelectedItem?.ToString() ?? "All";

            programsCmBx.SelectedIndexChanged -= programsCmBx_SelectedIndexChanged;
            programsCmBx.Items.Clear();
            programsCmBx.Items.Add("All");

            foreach (string program in _ehrService.GetDistinctPrograms())
            {
                programsCmBx.Items.Add(program);
            }

            int idx = programsCmBx.Items.IndexOf(previousSelection);
            programsCmBx.SelectedIndex = idx >= 0 ? idx : 0;
            programsCmBx.SelectedIndexChanged += programsCmBx_SelectedIndexChanged;
        }

        private void ApplyFiltersAndSort()
        {
            string program = programsCmBx.SelectedItem?.ToString() ?? "All";
            string recents = recentsCmBx.SelectedItem?.ToString() ?? "All";
            string search = searchTxBx?.Text ?? string.Empty;
            string field = cmbSearchField?.SelectedItem?.ToString() ?? nameof(Entity.StudentEHR.StudentProgram);

            List<EhrGridRow> rows = _ehrService.QueryGridRows(
                descending: _isDescending,
                programFilter: program,
                recentsFilter: recents,
                similarValue: search,
                similarField: field);

            BindGrid(rows);
        }

        private void BindGrid(List<EhrGridRow> rows)
        {
            dataGridView_1.DataSource = null;
            dataGridView_1.DataSource = rows;
            ApplyBoardGridStyle(dataGridView_1);
        }

        private void ConfigureGrid()
        {
            dataGridView_1.AutoGenerateColumns = true;
            dataGridView_1.ReadOnly = true;
            dataGridView_1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView_1.MultiSelect = false;
            dataGridView_1.AllowUserToAddRows = false;
            dataGridView_1.AllowUserToDeleteRows = false;
            dataGridView_1.RowHeadersVisible = false;
            ApplyBoardGridStyle(dataGridView_1);
        }

        private void dataGridView_1_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dataGridView_1.Columns[nameof(EhrGridRow.FullName)] is DataGridViewColumn fullNameCol)
                fullNameCol.HeaderText = "Full Name";

            if (dataGridView_1.Columns[nameof(EhrGridRow.ID)] is DataGridViewColumn idCol)
                idCol.HeaderText = "ID";

            if (dataGridView_1.Columns[nameof(EhrGridRow.ContactNumber)] is DataGridViewColumn contactCol)
                contactCol.HeaderText = "Contact Number";

            if (dataGridView_1.Columns[nameof(EhrGridRow.DateLogged)] is DataGridViewColumn dateCol)
            {
                dateCol.HeaderText = "Date Logged";
                dateCol.DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";
            }
        }

        private void programsCmBx_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFiltersAndSort();
        }

        private void recentsCmBx_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFiltersAndSort();
        }

        private void searchTxBx_TextChanged(object sender, EventArgs e)
        {
            ApplyFiltersAndSort();
        }

        private void ascendingOrderBtn_Click(object sender, EventArgs e)
        {
            _isDescending = !_isDescending;
            ascendingOrderBtn.Text = _isDescending ? "Newest" : "Oldest";
            ApplyFiltersAndSort();
        }

        private async void button4_Click(object sender, EventArgs e)
        {
            await RefreshBoardAsync();
        }

        // Opens ElectronicHealthRecord fill-up form as a popup dialog
        private async void button2_Click(object sender, EventArgs e)
        {
            using var form = new ElectronicHealthRecord(_ehrService);
            form.ShowDialog(this);
            await RefreshBoardAsync();
        }

        // Edits selected record values
        private async void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView_1.CurrentRow?.DataBoundItem is not EhrGridRow selectedRow)
            {
                MessageBox.Show("Select a student record in the grid first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await using var db = new AppDbContext();

            var record = await db.StudentEHRs
                .Include(ehr => ehr.MedicalHistories)
                .Include(ehr => ehr.FamilyHistories)
                .Include(ehr => ehr.HospitalizationRecords)
                .Include(ehr => ehr.OperationRecords)
                .Include(ehr => ehr.MedicationBackgrounds)
                .FirstOrDefaultAsync(ehr => ehr.StudentEHRID == selectedRow.ID);

            if (record is null)
            {
                MessageBox.Show("Record could not be found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using var editForm = new ElectronicHealthRecord(_ehrService, record);
            if (editForm.ShowDialog(this) != DialogResult.OK || editForm.goingBack)
            {
                return;
            }

            DialogResult markRemoved = MessageBox.Show(
                "Do you want to mark this record as Removed?",
                "Soft Delete Option",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (markRemoved == DialogResult.Yes && record.DateRemoved == null)
            {
                record.DateRemoved = DateTime.Now;
                await _ehrService.UpdateRecordAsync(record);
            }

            await RefreshBoardAsync();
        }

        private async void button5_Click(object sender, EventArgs e)
        {
            await SoftDeleteSelectedRowAsync();
        }

        private async Task SoftDeleteSelectedRowAsync()
        {
            if (dataGridView_1.CurrentRow?.DataBoundItem is not EhrGridRow selectedRow)
            {
                MessageBox.Show("Select a student record in the grid first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Remove record for {selectedRow.FullName} (ID: {selectedRow.ID})? It will be hidden from the board.",
                "Confirm Remove",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            bool removed = await _ehrService.SoftDeleteRecordAsync(selectedRow.ID);
            if (removed)
            {
                PopulateProgramComboBox();
                ApplyFiltersAndSort();
                MessageBox.Show("Record marked as removed.", "Removed", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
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