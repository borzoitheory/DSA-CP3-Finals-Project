using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BanaagClinicManagement.Main_Classes.Student_Electronic_Health_Record
{
    public class EhrTextBoxLogic
    {
        private readonly ErrorProvider _errorProvider;
        private readonly Func<bool> _isPopulating;

        private readonly TextBox _lastName;
        private readonly TextBox _firstName;
        private readonly TextBox _middleName;
        private readonly TextBox _address;

        private readonly TextBox _phone;
        private readonly TextBox _guardianName;
        private readonly TextBox _guardianPhone;
        private readonly TextBox _bloodPressure;
        private readonly TextBox _height;
        private readonly TextBox _weight;

        private readonly TextBox _medicalOther;
        private readonly TextBox _hospReason;
        private readonly TextBox _hospHospital;
        private readonly TextBox _opPerformed;
        private readonly TextBox _opHospital;
        private readonly TextBox _opYear;
        private readonly TextBox _medStatus;
        private readonly TextBox _medAllergy;

        private readonly TextBox _sticksPerDay;
        private readonly TextBox _yearsSmoked;

        private readonly TextBox _menarcheAge;
        private readonly TextBox _irregularFreq;
        private readonly TextBox _periodDays;
        private readonly TextBox _pregnancies;
        private readonly TextBox _liveChildren;
        private readonly TextBox _physicianName;
        private readonly TextBox _primaryPhysicianName;
        private readonly TextBox _primaryPhysicianContact;

        private readonly Func<bool> _isSmokeYes;
        private readonly Func<bool> _isFemale;

        public EhrTextBoxLogic(
            ContainerControl container,
            Func<bool> isPopulating,
            TextBox lastName,
            TextBox firstName,
            TextBox middleName,
            TextBox address,
            TextBox phone,
            TextBox guardianName,
            TextBox guardianPhone,
            TextBox bloodPressure,
            TextBox height,
            TextBox weight,
            TextBox medicalOther,
            TextBox hospReason,
            TextBox hospHospital,
            TextBox opPerformed,
            TextBox opHospital,
            TextBox opYear,
            TextBox medStatus,
            TextBox medAllergy,
            TextBox sticksPerDay,
            TextBox yearsSmoked,
            TextBox menarcheAge,
            TextBox irregularFreq,
            TextBox periodDays,
            TextBox pregnancies,
            TextBox liveChildren,
            TextBox physicianName,
            TextBox primaryPhysicianName,
            TextBox primaryPhysicianContact,
            Func<bool> isSmokeYes,
            Func<bool> isFemale)
        {
            _isPopulating = isPopulating ?? throw new ArgumentNullException(nameof(isPopulating));

            _lastName = lastName;
            _firstName = firstName;
            _middleName = middleName;
            _address = address;

            _phone = phone;
            _guardianName = guardianName;
            _guardianPhone = guardianPhone;
            _bloodPressure = bloodPressure;
            _height = height;
            _weight = weight;

            _medicalOther = medicalOther;
            _hospReason = hospReason;
            _hospHospital = hospHospital;
            _opPerformed = opPerformed;
            _opHospital = opHospital;
            _opYear = opYear;
            _medStatus = medStatus;
            _medAllergy = medAllergy;

            _sticksPerDay = sticksPerDay;
            _yearsSmoked = yearsSmoked;

            _menarcheAge = menarcheAge;
            _irregularFreq = irregularFreq;
            _periodDays = periodDays;
            _pregnancies = pregnancies;
            _liveChildren = liveChildren;
            _physicianName = physicianName;
            _primaryPhysicianName = primaryPhysicianName;
            _primaryPhysicianContact = primaryPhysicianContact;

            _isSmokeYes = isSmokeYes;
            _isFemale = isFemale;

            _errorProvider = new ErrorProvider
            {
                ContainerControl = container
            };

            Configure();
        }

        public void ClearAllErrors()
        {
            _errorProvider.Clear();
        }

        private void Configure()
        {
            _lastName.MaxLength = 100;
            _firstName.MaxLength = 100;
            _middleName.MaxLength = 100;
            _address.MaxLength = 250;

            _phone.MaxLength = 20;
            _guardianName.MaxLength = 120;
            _guardianPhone.MaxLength = 20;
            _bloodPressure.MaxLength = 15;
            _height.MaxLength = 10;
            _weight.MaxLength = 10;

            _medicalOther.MaxLength = 250;
            _hospReason.MaxLength = 200;
            _hospHospital.MaxLength = 150;
            _opPerformed.MaxLength = 200;
            _opHospital.MaxLength = 150;
            _opYear.MaxLength = 4;
            _medStatus.MaxLength = 200;
            _medAllergy.MaxLength = 200;

            _sticksPerDay.MaxLength = 4;
            _yearsSmoked.MaxLength = 4;

            _menarcheAge.MaxLength = 3;
            _irregularFreq.MaxLength = 100;
            _periodDays.MaxLength = 3;
            _pregnancies.MaxLength = 3;
            _liveChildren.MaxLength = 3;
            _physicianName.MaxLength = 120;
            _primaryPhysicianName.MaxLength = 120;
            _primaryPhysicianContact.MaxLength = 20;

            foreach (TextBox digitsBox in new[]
            {
                _sticksPerDay, _yearsSmoked, _opYear,
                _menarcheAge, _periodDays, _pregnancies, _liveChildren
            })
            {
                digitsBox.KeyPress += DigitsOnly_KeyPress;
                digitsBox.TextChanged += ClearErrorOnInput;
            }

            foreach (TextBox decimalBox in new[] { _height, _weight })
            {
                decimalBox.KeyPress += DecimalOnly_KeyPress;
                decimalBox.TextChanged += ClearErrorOnInput;
            }

            foreach (TextBox phoneBox in new[] { _phone, _guardianPhone, _primaryPhysicianContact })
            {
                phoneBox.KeyPress += PhoneInput_KeyPress;
                phoneBox.TextChanged += ClearErrorOnInput;
            }

            _bloodPressure.KeyPress += BloodPressure_KeyPress;
            _bloodPressure.TextChanged += ClearErrorOnInput;

            foreach (TextBox textBox in new[]
            {
                _lastName, _firstName, _middleName, _address,
                _guardianName, _medicalOther, _hospReason, _hospHospital,
                _opPerformed, _opHospital, _medStatus, _medAllergy,
                _irregularFreq, _physicianName, _primaryPhysicianName
            })
            {
                textBox.TextChanged += ClearErrorOnInput;
            }
        }

        private void ClearErrorOnInput(object? sender, EventArgs e)
        {
            if (_isPopulating())
                return;

            if (sender is Control control)
            {
                _errorProvider.SetError(control, string.Empty);
            }
        }

        private static void DigitsOnly_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;

            if (!char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private static void DecimalOnly_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar) || char.IsDigit(e.KeyChar))
                return;

            if (e.KeyChar == '.' && sender is TextBox tb && !tb.Text.Contains('.'))
                return;

            e.Handled = true;
        }

        private static void PhoneInput_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;

            bool allowed = char.IsDigit(e.KeyChar)
                || e.KeyChar == ' '
                || e.KeyChar == '+'
                || e.KeyChar == '-'
                || e.KeyChar == '('
                || e.KeyChar == ')';

            if (!allowed)
            {
                e.Handled = true;
            }
        }

        private static void BloodPressure_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar) || char.IsDigit(e.KeyChar))
                return;

            if (e.KeyChar == '/' && sender is TextBox tb && !tb.Text.Contains('/'))
                return;

            e.Handled = true;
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

            if (string.IsNullOrWhiteSpace(_lastName.Text))
                MarkInvalid(_lastName, "Last name is required.");

            if (string.IsNullOrWhiteSpace(_firstName.Text))
                MarkInvalid(_firstName, "First name is required.");

            if (!string.IsNullOrWhiteSpace(_height.Text))
            {
                if (!double.TryParse(_height.Text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double h) || h <= 0)
                    MarkInvalid(_height, "Enter a valid positive height.");
            }

            if (!string.IsNullOrWhiteSpace(_weight.Text))
            {
                if (!double.TryParse(_weight.Text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double w) || w <= 0)
                    MarkInvalid(_weight, "Enter a valid positive weight.");
            }

            if (!string.IsNullOrWhiteSpace(_bloodPressure.Text))
            {
                string[] parts = _bloodPressure.Text.Trim().Split('/');
                if (parts.Length != 2
                    || !int.TryParse(parts[0], out int sys) || sys < 50 || sys > 260
                    || !int.TryParse(parts[1], out int dia) || dia < 30 || dia > 160)
                {
                    MarkInvalid(_bloodPressure, "Enter blood pressure in systolic/diastolic format (e.g., 120/80).");
                }
            }

            foreach (TextBox phoneBox in new[] { _phone, _guardianPhone, _primaryPhysicianContact })
            {
                string raw = phoneBox.Text.Trim();
                if (!string.IsNullOrWhiteSpace(raw) && raw.Count(char.IsDigit) < 7)
                {
                    MarkInvalid(phoneBox, "Enter a valid contact number.");
                }
            }

            if (!string.IsNullOrWhiteSpace(_opYear.Text))
            {
                if (!int.TryParse(_opYear.Text.Trim(), out int year) || year < 1900 || year > DateTime.Today.Year + 1)
                    MarkInvalid(_opYear, "Enter a valid 4-digit year.");
            }

            if (_isSmokeYes())
            {
                if (!string.IsNullOrWhiteSpace(_sticksPerDay.Text)
                    && (!int.TryParse(_sticksPerDay.Text.Trim(), out int sticks) || sticks < 0))
                {
                    MarkInvalid(_sticksPerDay, "Enter a valid non-negative number.");
                }

                if (!string.IsNullOrWhiteSpace(_yearsSmoked.Text)
                    && (!int.TryParse(_yearsSmoked.Text.Trim(), out int yrs) || yrs < 0))
                {
                    MarkInvalid(_yearsSmoked, "Enter a valid non-negative number.");
                }
            }

            if (_isFemale())
            {
                foreach (TextBox femaleNumBox in new[] { _menarcheAge, _periodDays, _pregnancies, _liveChildren })
                {
                    if (!string.IsNullOrWhiteSpace(femaleNumBox.Text)
                        && (!int.TryParse(femaleNumBox.Text.Trim(), out int val) || val < 0))
                    {
                        MarkInvalid(femaleNumBox, "Enter a valid non-negative number.");
                    }
                }
            }

            if (firstInvalid != null)
            {
                firstInvalid.Focus();
                MessageBox.Show(
                    "Please fix the highlighted fields before submitting.",
                    "Invalid Input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
    }
}
