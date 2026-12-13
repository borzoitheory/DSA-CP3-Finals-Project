using BanaagClinicManagement;
using BanaagClinicManagement.DatabaseSyst.AppDbContextClasses;
using BanaagClinicManagement.DatabaseSyst.Services.OPRServicesDataBase;
using BanaagClinicManagement.Menus;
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

namespace BanaagClinicManagement.Form_Designs
{
    public partial class OutpatientRecord : Form
    {
        private readonly OutpatientRecordServiceDB _service;
        private readonly OutpatientRecordLogic _logic;
        private readonly Entity.OutpatientRecord? _editingRecord;
        private bool _isSubmitting;

        public bool goingBack { get; private set; }
        public bool IsEditMode => _editingRecord != null;

        public OutpatientRecord()
            : this(new OutpatientRecordServiceDB(), null)
        {
        }

        public OutpatientRecord(OutpatientRecordServiceDB service, Entity.OutpatientRecord? recordToEdit = null)
        {
            InitializeComponent();
            RoundButtons.RoundButton(btnBack, 40);

            _service = service ?? throw new ArgumentNullException(nameof(service));
            _editingRecord = recordToEdit;

            _logic = new OutpatientRecordLogic(
                container: this,
                patientName: txtPatientName,
                recordDate: dateVisitLog,
                description: txtDescription,
                diagnosis: txtDiagnosis,
                medication: txtMedication);

            dateVisitLog.Value = DateTime.Today;

            if (_editingRecord != null)
            {
                PopulateFields(_editingRecord);
            }
        }

        private void PopulateFields(Entity.OutpatientRecord r)
        {
            Entity.StudentEHR? student = r.StudentEHR;

            txtPatientName.Text = student is null
                ? string.Empty
                : string.Join(" ", new[] { student.FirstName, student.MiddleName, student.LastName }
                    .Where(s => !string.IsNullOrWhiteSpace(s)));

            dateVisitLog.Value = DateTime.Today;
            txtDescription.Text = r.Description ?? string.Empty;
            txtDiagnosis.Text = r.Diagnosis ?? string.Empty;
            txtMedication.Text = r.Medication ?? string.Empty;
        }

        private async Task<Entity.OutpatientRecord> BuildEntityFromFormAsync()
        {
            Entity.OutpatientRecord target = _editingRecord ?? new Entity.OutpatientRecord();

            string enteredName = txtPatientName.Text.Trim();

            // Match r.Date / r.VisitDate to the actual DateTime property on Entity.OutpatientRecord
            target.LogAt = dateVisitLog.Value.Date;
            target.Description = txtDescription.Text.Trim();
            target.Diagnosis = txtDiagnosis.Text.Trim();
            target.Medication = string.IsNullOrWhiteSpace(txtMedication.Text)
                ? "None"
                : txtMedication.Text.Trim();

            int? matchedEhrId = await _service.FindMatchingStudentEhrIdAsync(null, enteredName);
            if (matchedEhrId.HasValue)
            {
                target.StudentEHRID = matchedEhrId.Value;
                target.StudentEHR = null;
            }
            else if (!IsEditMode)
            {
                target.StudentEHRID = null;
            }

            return target;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            goingBack = true;
            this.Hide();
            OPRBoard opr = new OPRBoard();
            opr.Show();
        }

        private async void btnSubmitOPR_Click(object sender, EventArgs e)
        {
            if (_isSubmitting)
                return;

            if (!_logic.ValidateAll())
                return;

            _isSubmitting = true;
            btnSubmitOPR.Enabled = false;

            try
            {
                Entity.OutpatientRecord entity = await BuildEntityFromFormAsync();

                if (IsEditMode)
                {
                    await _service.UpdateRecordAsync(entity);
                    MessageBox.Show("Outpatient record updated successfully.", "Updated",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    await _service.AddRecordAsync(entity);
                    MessageBox.Show("Outpatient record saved successfully.", "Saved",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                goingBack = false;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                string details = ex.InnerException?.InnerException?.Message
                    ?? ex.InnerException?.Message
                    ?? ex.Message;

                MessageBox.Show($"Failed to save outpatient record:\n\n{details}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!this.IsDisposed)
                {
                    _isSubmitting = false;
                    btnSubmitOPR.Enabled = true;
                }
            }
        }
    }
}