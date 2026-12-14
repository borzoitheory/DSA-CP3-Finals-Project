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

            txtID.Text = r.StudentNumber ?? string.Empty;

            dateVisitLog.Value = r.LogAt == default ? DateTime.Today : r.LogAt;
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
            target.StudentNumber = string.IsNullOrWhiteSpace(txtID.Text) ? null : txtID.Text.Trim();
            target.Description = txtDescription.Text.Trim();
            target.Diagnosis = txtDiagnosis.Text.Trim();
            target.Medication = string.IsNullOrWhiteSpace(txtMedication.Text)
                ? "None"
                : txtMedication.Text.Trim();

            string? enteredStudentNo = string.IsNullOrWhiteSpace(txtID.Text) ? null : txtID.Text.Trim();
            target.StudentNumber = enteredStudentNo;

            int? matchedEhrId = await _service.FindMatchingStudentEhrIdAsync(enteredStudentNo, enteredName);

            if (matchedEhrId.HasValue)
            {
                target.StudentEHRID = matchedEhrId.Value;
                target.StudentEHR = null;
            }
            else if (IsEditMode && target.StudentEHRID.HasValue)
            {
                // Keep the existing linked StudentEHRID when updating an already-linked record
                target.StudentEHR = null;
            }
            else
            {
                DialogResult proceedUnlinked = MessageBox.Show(
                    $"No matching Student/Employee EHR record was found for \"{enteredName}\".\n\n" +
                    "This outpatient record will be saved as an Unlinked Patient.\n" +
                    "Do you still want to proceed?",
                    "Patient EHR Not Found",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);

                if (proceedUnlinked != DialogResult.Yes)
                {
                    return null;
                }

                target.StudentEHRID = null;
                target.StudentEHR = null;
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
            btnSubmitOPR.Enabled = false;
            try
            {
                Entity.OutpatientRecord? entity = await BuildEntityFromFormAsync();
                if (entity is null)
                    return;

                if (IsEditMode)
                {
                    await _service.UpdateRecordAsync(entity);
                    MessageBox.Show("Outpatient record updated successfully.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                else
                {
                    await _service.AddRecordAsync(entity);
                    MessageBox.Show("Outpatient record saved successfully.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                goingBack = false;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                string msg = ex.InnerException?.InnerException?.Message
                    ?? ex.InnerException?.Message
                    ?? ex.Message;
                MessageBox.Show($"Failed to save outpatient record:\n\n{msg}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!this.IsDisposed)
                    btnSubmitOPR.Enabled = true;
            }
        }
    }
}