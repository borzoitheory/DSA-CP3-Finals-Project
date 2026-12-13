using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BanaagClinicManagement.DatabaseSyst.Services.OPRServicesDataBase
{
    public sealed class OutpatientRecordLogic
    {
        private readonly ErrorProvider _errorProvider;
        private readonly TextBox _patientName;
        private readonly DateTimePicker _recordDate;
        private readonly TextBox _description;
        private readonly TextBox _diagnosis;
        private readonly TextBox _medication;

        public OutpatientRecordLogic(
            ContainerControl container,
            TextBox patientName,
            DateTimePicker recordDate,
            TextBox description,
            TextBox diagnosis,
            TextBox medication)
        {
            _patientName = patientName ?? throw new ArgumentNullException(nameof(patientName));
            _recordDate = recordDate ?? throw new ArgumentNullException(nameof(recordDate));
            _description = description ?? throw new ArgumentNullException(nameof(description));
            _diagnosis = diagnosis ?? throw new ArgumentNullException(nameof(diagnosis));
            _medication = medication ?? throw new ArgumentNullException(nameof(medication));

            _errorProvider = new ErrorProvider
            {
                ContainerControl = container
            };

            Configure();
        }

        private void Configure()
        {
            _patientName.MaxLength = 120;
            _description.MaxLength = 500;
            _diagnosis.MaxLength = 250;
            _medication.MaxLength = 250;

            foreach (TextBox box in new[] { _patientName, _description, _diagnosis, _medication })
            {
                box.TextChanged += (_, _) => _errorProvider.SetError(box, string.Empty);
            }

            _recordDate.ValueChanged += (_, _) => _errorProvider.SetError(_recordDate, string.Empty);
        }

        public bool ValidateAll()
        {
            _errorProvider.Clear();
            Control? firstInvalid = null;

            void MarkInvalid(Control control, string message)
            {
                _errorProvider.SetError(control, message);
                firstInvalid ??= control;
            }

            if (string.IsNullOrWhiteSpace(_patientName.Text))
                MarkInvalid(_patientName, "Patient name is required.");

            if (_recordDate.Value.Date > DateTime.Today)
                MarkInvalid(_recordDate, "Record date cannot be in the future.");

            if (string.IsNullOrWhiteSpace(_description.Text))
                MarkInvalid(_description, "Description is required.");

            if (string.IsNullOrWhiteSpace(_diagnosis.Text))
                MarkInvalid(_diagnosis, "Diagnosis is required.");

            if (firstInvalid != null)
            {
                firstInvalid.Focus();
                MessageBox.Show(
                    "Please fill out all required fields before submitting.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
    }
}
