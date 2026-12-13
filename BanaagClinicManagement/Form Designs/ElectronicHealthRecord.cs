using BanaagClinicManagement.DatabaseSyst.AppDbContextClasses;
using BanaagClinicManagement.DatabaseSyst.Services.EHRServicesDataBase;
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
using Entity = BanaagClinicManagement.DatabaseSyst.Entity_Classes;

namespace BanaagClinicManagement
{
    public partial class ElectronicHealthRecord : Form
    {
        private readonly EHRServiceDB _ehrService;
        private readonly Entity.StudentEHR? _editingRecord;

        private bool _isPopulating;
        private bool _isSubmitting;

        public bool goingBack { get; private set; }
        public bool IsEditMode => _editingRecord != null;

        public ElectronicHealthRecord()
            : this(new EHRServiceDB(() => new AppDbContext(), descending: true), null)
        {
        }

        public ElectronicHealthRecord(EHRServiceDB ehrService, Entity.StudentEHR? recordToEdit = null)
        {
            InitializeComponent();
            RoundButtons.RoundButton(btnBack, 40);

            _ehrService = ehrService ?? throw new ArgumentNullException(nameof(ehrService));
            _editingRecord = recordToEdit;

            WireLiveCalculations();
            PopulateComboBoxOptions();
            WireConditionalSectionControls();

            if (_editingRecord != null)
            {
                PopulateFieldsFromRecord(_editingRecord);
            }
            else
            {
                RefreshAllConditionalStates();
            }

            UpdateLiveAge();
            UpdateLiveBmi();
        }

        private void WireLiveCalculations()
        {
            dateBirthday.ValueChanged -= LiveInputsChanged;
            dateBirthday.ValueChanged += LiveInputsChanged;

            textBox2.TextChanged -= LiveInputsChanged;
            textBox2.TextChanged += LiveInputsChanged;

            textBox3.TextChanged -= LiveInputsChanged;
            textBox3.TextChanged += LiveInputsChanged;
        }

        private void LiveInputsChanged(object? sender, EventArgs e)
        {
            if (_isPopulating)
            {
                return;
            }

            UpdateLiveAge();
            UpdateLiveBmi();
        }

        private void UpdateLiveAge()
        {
            DateTime dob = dateBirthday.Value.Date;
            DateTime today = DateTime.Today;

            if (dob > today)
            {
                label11.Text = "[AGE]";
                return;
            }

            int age = today.Year - dob.Year;
            if (dob.Date > today.AddYears(-age))
            {
                age--;
            }

            label11.Text = Math.Max(0, age).ToString(CultureInfo.InvariantCulture);
        }

        private void UpdateLiveBmi()
        {
            bool hasHeight = double.TryParse(
                textBox2.Text.Trim(),
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out double rawHeight);

            bool hasWeight = double.TryParse(
                textBox3.Text.Trim(),
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out double weightKg);

            if (!hasHeight || !hasWeight || rawHeight <= 0 || weightKg <= 0)
            {
                ResetBmiLabels();
                return;
            }

            // Convert cm to meters if entered in cm (e.g., 165 -> 1.65 m)
            double heightMeters = rawHeight > 3.0 ? rawHeight / 100.0 : rawHeight;
            if (heightMeters <= 0)
            {
                ResetBmiLabels();
                return;
            }

            double bmi = weightKg / (heightMeters * heightMeters);
            label38.Text = bmi.ToString("0.0", CultureInfo.InvariantCulture);
            label55.Text = GetBmiSpectrum(bmi);
        }

        private void ResetBmiLabels()
        {
            label38.Text = "[BMI Result]";
            label55.Text = "[BMI Result]";
        }

        private static string GetBmiSpectrum(double bmi)
        {
            if (bmi < 18.5) return "Underweight";
            if (bmi < 25.0) return "Normal";
            if (bmi < 30.0) return "Overweight";
            return "Obese";
        }

        private void WireConditionalSectionControls()
        {
            radioButton4.CheckedChanged += (_, _) => { if (!_isPopulating) UpdateSmokingControlsState(); };
            radioButton3.CheckedChanged += (_, _) => { if (!_isPopulating) UpdateSmokingControlsState(); };

            radioButton6.CheckedChanged += (_, _) => { if (!_isPopulating) UpdateAlcoholControlsState(); };
            radioButton5.CheckedChanged += (_, _) => { if (!_isPopulating) UpdateAlcoholControlsState(); };

            radioButton1.CheckedChanged += (_, _) => { if (!_isPopulating) UpdateWomensSectionState(); };
            radioButton2.CheckedChanged += (_, _) => { if (!_isPopulating) UpdateWomensSectionState(); };

            radioButton8.CheckedChanged += (_, _) => { if (!_isPopulating) UpdatePeriodIrregularState(); };
            radioButton7.CheckedChanged += (_, _) => { if (!_isPopulating) UpdatePeriodIrregularState(); };

            RefreshAllConditionalStates();
        }

        private void RefreshAllConditionalStates()
        {
            UpdateSmokingControlsState();
            UpdateAlcoholControlsState();
            UpdateWomensSectionState();
            UpdatePeriodIrregularState();
        }

        private void UpdateSmokingControlsState()
        {
            bool smokeYes = radioButton4.Checked;

            textBox16.Enabled = smokeYes;
            textBox17.Enabled = smokeYes;

            if (!smokeYes)
            {
                textBox16.Clear();
                textBox17.Clear();
            }
        }

        private void UpdateAlcoholControlsState()
        {
            bool alcoholYes = radioButton6.Checked;

            comboBox2.Enabled = alcoholYes;

            if (!alcoholYes)
            {
                comboBox2.SelectedIndex = -1;
                comboBox2.Text = string.Empty;
            }
        }

        private void UpdateWomensSectionState()
        {
            bool isFemale = radioButton2.Checked;

            textBox20.Enabled = isFemale;
            radioButton8.Enabled = isFemale;
            radioButton7.Enabled = isFemale;
            textBox22.Enabled = isFemale;
            textBox23.Enabled = isFemale;
            textBox19.Enabled = isFemale;
            dateTimePicker1.Enabled = isFemale;
            textBox24.Enabled = isFemale;
            textBox26.Enabled = isFemale;
            textBox25.Enabled = isFemale;

            if (!isFemale)
            {
                textBox20.Clear();
                radioButton8.Checked = false;
                radioButton7.Checked = false;
                textBox21.Clear();
                textBox22.Clear();
                textBox23.Clear();
                textBox19.Clear();
                textBox24.Clear();
                textBox26.Clear();
                textBox25.Clear();

                if (dateTimePicker1.ShowCheckBox)
                {
                    dateTimePicker1.Checked = false;
                }
            }

            UpdatePeriodIrregularState();
        }

        private void UpdatePeriodIrregularState()
        {
            bool irregularEnabled = radioButton2.Checked && radioButton7.Checked;

            textBox21.Enabled = irregularEnabled;

            if (!irregularEnabled)
            {
                textBox21.Clear();
            }
        }
        private void PopulateComboBoxOptions()
        {
            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(new object[]
            {
            "A+",
            "A-",
            "B+",
            "B-",
            "AB+",
            "AB-",
            "O+",
            "O-"
            });

            comboBox2.Items.Clear();
            comboBox2.Items.AddRange(new object[]
            {
            "Occasional",
            "Occasionally",
            "Weekly",
            "Monthly",
            "Daily",
            "Social"
            });
        }
        private void PopulateFieldsFromRecord(Entity.StudentEHR r)
        {
            _isPopulating = true;
            try
            {
                // Section 1: Personal & Vitals
                txtLastName.Text = r.LastName;
                txtFirstName.Text = r.FirstName;
                txtMiddleName.Text = r.MiddleName;
                dateBirthday.Value = r.DateOfBirth == default ? DateTime.Today : r.DateOfBirth;
                txtAddress.Text = r.PermanentAddress;
                cbBoxCourse.Text = r.StudentProgram;

                radioButton1.Checked = string.Equals(r.Gender, "Male", StringComparison.OrdinalIgnoreCase);
                radioButton2.Checked = string.Equals(r.Gender, "Female", StringComparison.OrdinalIgnoreCase);

                textBox6.Text = r.PhoneNumber;
                textBox7.Text = r.GuardianName;
                textBox8.Text = r.GuardianContactNumber;
                SetComboBoxValue(comboBox1, r.BloodType);
                textBox2.Text = r.Height > 0 ? r.Height.ToString(CultureInfo.InvariantCulture) : string.Empty;
                textBox3.Text = r.Weight > 0 ? r.Weight.ToString(CultureInfo.InvariantCulture) : string.Empty;
                textBox1.Text = r.BloodPressure;

                // Section 2: MedicalHistory (CheckBoxes + "Other" TextBox)
                var medicalKnown = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                {
                    "Asthma", "Allergies", "Covid-19", "Chickenpox",
                    "Diabetes", "Goiter, Thyroid Disease", "Heart Disease", "High / Low Blood Pressure",
                    "Ulcer", "Seizures", "UTI", "Typhoid"
                };

                var medicalBoxes = new Dictionary<string, CheckBox>(StringComparer.OrdinalIgnoreCase)
                {
                    ["Asthma"] = checkBox1,
                    ["Allergies"] = checkBox4,
                    ["Covid-19"] = checkBox7,
                    ["Chickenpox"] = checkBox10,
                    ["Diabetes"] = checkBox2,
                    ["Goiter, Thyroid Disease"] = checkBox5,
                    ["Heart Disease"] = checkBox8,
                    ["High / Low Blood Pressure"] = checkBox11,
                    ["Ulcer"] = checkBox3,
                    ["Seizures"] = checkBox6,
                    ["UTI"] = checkBox9,
                    ["Typhoid"] = checkBox12
                };

                foreach (var box in medicalBoxes.Values)
                {
                    box.Checked = false;
                }

                var otherMedicalList = new List<string>();
                foreach (var item in r.MedicalHistories)
                {
                    if (string.IsNullOrWhiteSpace(item.IllnessName))
                        continue;

                    string illness = item.IllnessName.Trim();
                    if (medicalBoxes.TryGetValue(illness, out CheckBox? matchedBox))
                    {
                        matchedBox.Checked = true;
                    }
                    else if (!medicalKnown.Contains(illness))
                    {
                        otherMedicalList.Add(illness);
                    }
                }

                textBox10.Text = string.Join(", ", otherMedicalList);

                // Section 2: FamilyHistory (CheckBoxes + "Other serious illnesses" TextBox)
                var familyKnown = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                {
                    "Asthma", "Anemia", "Bleeding Tendencies", "Cancer",
                    "Diabetes", "Emphysema", "Eye Related Disease", "High / Low Blood Pressure",
                    "Heart Disease", "Kidney Disease", "Mental Illness", "Seizures",
                    "Stroke", "Tuberculosis", "Ulcer"
                };

                // TODO: Replace checkBox14 on Seizures with the actual Seizures CheckBox from Designer
                var familyBoxes = new Dictionary<string, CheckBox>(StringComparer.OrdinalIgnoreCase)
                {
                    ["Asthma"] = checkBox24,
                    ["Anemia"] = checkBox21,
                    ["Bleeding Tendencies"] = checkBox18,
                    ["Cancer"] = checkBox15,
                    ["Diabetes"] = checkBox25,
                    ["Emphysema"] = checkBox23,
                    ["Eye Related Disease"] = checkBox20,
                    ["High / Low Blood Pressure"] = checkBox14,
                    ["Heart Disease"] = checkBox17,
                    ["Kidney Disease"] = checkBox26,
                    ["Mental Illness"] = checkBox22,
                    ["Seizures"] = checkBox14,
                    ["Stroke"] = checkBox16,
                    ["Tuberculosis"] = checkBox13,
                    ["Ulcer"] = checkBox27
                };

                foreach (var box in familyBoxes.Values)
                {
                    box.Checked = false;
                }

                var otherFamilyList = new List<string>();
                foreach (var item in r.FamilyHistories)
                {
                    if (string.IsNullOrWhiteSpace(item.IllnessName))
                        continue;

                    string condition = item.IllnessName.Trim();
                    if (familyBoxes.TryGetValue(condition, out CheckBox? matchedBox))
                    {
                        matchedBox.Checked = true;
                    }
                    else if (!familyKnown.Contains(condition))
                    {
                        otherFamilyList.Add(condition);
                    }
                }

                // TODO: Assign string.Join(", ", otherFamilyList) to Family History "Other" TextBox (not textBox10)

                // Section 2: HospitalizationRecord
                var hosp = r.HospitalizationRecords.FirstOrDefault();
                textBox12.Text = hosp?.ReasonOfHospitalization ?? string.Empty;
                textBox5.Text = hosp?.Hospital ?? string.Empty;
                // TODO: Assign hosp?.Year > 0 ? hosp.Year.ToString(CultureInfo.InvariantCulture) : string.Empty to Hospitalization Year TextBox

                // Section 2: OperationRecord
                var op = r.OperationRecords.FirstOrDefault();
                textBox15.Text = op?.OperationPerformed ?? string.Empty;
                textBox13.Text = op?.Hospital ?? string.Empty;
                textBox14.Text = op != null && op.Year > 0
                    ? op.Year.ToString(CultureInfo.InvariantCulture)
                    : string.Empty;

                // Section 2: MedicationBackgrounds
                var med = r.MedicationBackgrounds.FirstOrDefault();
                textBox4.Text = med?.MedicationStatus ?? string.Empty;
                textBox18.Text = med?.MedicationAllergy ?? string.Empty;

                // Section 2: Smoking & Alcohol
                radioButton4.Checked = r.SmokesCigarettes == true;
                radioButton3.Checked = r.SmokesCigarettes == false;
                textBox16.Text = r.SticksPerDay > 0 ? r.SticksPerDay.Value.ToString(CultureInfo.InvariantCulture) : string.Empty;
                textBox17.Text = r.YearsSmoked > 0 ? r.YearsSmoked.Value.ToString(CultureInfo.InvariantCulture) : string.Empty;

                radioButton6.Checked = r.DrinksAlcohol == true;
                radioButton5.Checked = r.DrinksAlcohol == false;
                string? rawFrequency = string.Equals(r.AlcoholFrequency, "N/A", StringComparison.OrdinalIgnoreCase) || string.Equals(r.AlcoholFrequency, "None", StringComparison.OrdinalIgnoreCase) ? null : r.AlcoholFrequency;

                SetComboBoxValue(comboBox2, rawFrequency);
                // Section 3: For Women Only
                textBox20.Text = r.MenstrualStartAge > 0 ? r.MenstrualStartAge.Value.ToString(CultureInfo.InvariantCulture) : string.Empty;
                radioButton8.Checked = r.PeriodsRegular == true;
                radioButton7.Checked = r.PeriodsRegular == false;
                textBox21.Text = string.Equals(r.IrregularFrequency, "N/A", StringComparison.OrdinalIgnoreCase) ? string.Empty : r.IrregularFrequency ?? string.Empty;
                textBox22.Text = r.PeriodDurationDays > 0 ? r.PeriodDurationDays.Value.ToString(CultureInfo.InvariantCulture) : string.Empty;
                textBox23.Text = r.PregnanciesCount > 0 ? r.PregnanciesCount.Value.ToString(CultureInfo.InvariantCulture) : string.Empty;
                textBox19.Text = r.LiveChildrenCount > 0 ? r.LiveChildrenCount.Value.ToString(CultureInfo.InvariantCulture) : string.Empty;

                if (r.LastDoctorExamDate.HasValue && r.LastDoctorExamDate.Value > DateTime.MinValue)
                {
                    dateTimePicker1.ShowCheckBox = true;
                    dateTimePicker1.Checked = true;
                    dateTimePicker1.Value = r.LastDoctorExamDate.Value;
                }
                else if (dateTimePicker1.ShowCheckBox)
                {
                    dateTimePicker1.Checked = false;
                }

                textBox24.Text = string.Equals(r.PhysicianName, "N/A", StringComparison.OrdinalIgnoreCase) ? string.Empty : r.PhysicianName ?? string.Empty;
                textBox26.Text = string.Equals(r.PrimaryPhysicianName, "N/A", StringComparison.OrdinalIgnoreCase) ? string.Empty : r.PrimaryPhysicianName ?? string.Empty;
                textBox25.Text = string.Equals(r.PrimaryPhysicianContact, "N/A", StringComparison.OrdinalIgnoreCase) ? string.Empty : r.PrimaryPhysicianContact ?? string.Empty;
            }
            finally
            {
                _isPopulating = false;
                RefreshAllConditionalStates();
            }
        }

        private Entity.StudentEHR BuildRecordFromForm()
        {
            Entity.StudentEHR target = _editingRecord ?? new Entity.StudentEHR();

            // Section 1: Personal & Vitals
            target.LastName = txtLastName.Text.Trim();
            target.FirstName = txtFirstName.Text.Trim();
            target.MiddleName = txtMiddleName.Text.Trim();
            target.DateOfBirth = dateBirthday.Value.Date;
            target.PermanentAddress = txtAddress.Text.Trim();
            target.StudentProgram = cbBoxCourse.Text.Trim();
            target.Gender = radioButton1.Checked ? "Male" : (radioButton2.Checked ? "Female" : string.Empty);
            target.PhoneNumber = textBox6.Text.Trim();
            target.GuardianName = textBox7.Text.Trim();
            target.GuardianContactNumber = textBox8.Text.Trim();
            target.BloodType = comboBox1.Text.Trim();
            target.Height = double.TryParse(textBox2.Text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double h) ? h : 0;
            target.Weight = double.TryParse(textBox3.Text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double w) ? w : 0;
            target.BloodPressure = textBox1.Text.Trim();

            // Section 2: MedicalHistory (CheckBoxes + "Other" TextBox)
            target.MedicalHistories.Clear();

            var illnessCheckboxes = new (CheckBox Box, string Illness)[]
            {
                (checkBox1, "Asthma"),
                (checkBox4, "Allergies"),
                (checkBox7, "Covid-19"),
                (checkBox10, "Chickenpox"),
                (checkBox2, "Diabetes"),
                (checkBox5, "Goiter, Thyroid Disease"),
                (checkBox8, "Heart Disease"),
                (checkBox11, "High / Low Blood Pressure"),
                (checkBox3, "Ulcer"),
                (checkBox6, "Seizures"),
                (checkBox9, "UTI"),
                (checkBox12, "Typhoid")
            };

            foreach (var (box, illness) in illnessCheckboxes)
            {
                if (box.Checked)
                {
                    target.MedicalHistories.Add(new Entity.MedicalHistory
                    {
                        IllnessName = illness,
                        DiagnosedAt = DateTime.Today
                    });
                }
            }

            string otherIllnesses = textBox10.Text.Trim();
            if (!string.IsNullOrWhiteSpace(otherIllnesses))
            {
                target.MedicalHistories.Add(new Entity.MedicalHistory
                {
                    IllnessName = otherIllnesses,
                    DiagnosedAt = DateTime.Today
                });
            }

            // Section 2: FamilyHistory (CheckBoxes + "Other serious illnesses" TextBox)
            target.FamilyHistories.Clear();

            // TODO: Replace checkBox14 on Seizures with the actual Seizures CheckBox from Designer
            var familyCheckboxes = new (CheckBox Box, string Condition)[]
            {
                (checkBox24, "Asthma"),
                (checkBox21, "Anemia"),
                (checkBox18, "Bleeding Tendencies"),
                (checkBox15, "Cancer"),
                (checkBox25, "Diabetes"),
                (checkBox23, "Emphysema"),
                (checkBox20, "Eye Related Disease"),
                (checkBox14, "High / Low Blood Pressure"),
                (checkBox17, "Heart Disease"),
                (checkBox26, "Kidney Disease"),
                (checkBox22, "Mental Illness"),
                (checkBox14, "Seizures"),
                (checkBox16, "Stroke"),
                (checkBox13, "Tuberculosis"),
                (checkBox27, "Ulcer")
            };

            foreach (var (box, condition) in familyCheckboxes)
            {
                if (box.Checked)
                {
                    target.FamilyHistories.Add(new Entity.FamilyHistory
                    {
                        RelativeType = "Relative",
                        IllnessName = condition
                    });
                }
            }

            // Section 2: HospitalizationRecord
            target.HospitalizationRecords.Clear();
            string hospReason = textBox12.Text.Trim();
            string hospName = textBox5.Text.Trim();
            // TODO: Read from dedicated Hospitalization Year TextBox instead of textBox1
            string hospYearText = string.Empty;

            if (!string.IsNullOrWhiteSpace(hospReason) || !string.IsNullOrWhiteSpace(hospName) || !string.IsNullOrWhiteSpace(hospYearText))
            {
                target.HospitalizationRecords.Add(new Entity.HospitalizationRecord
                {
                    ReasonOfHospitalization = hospReason,
                    Hospital = hospName,
                    Year = int.TryParse(hospYearText, out int hospYear) ? hospYear : 0
                });
            }

            // Section 2: OperationRecord
            target.OperationRecords.Clear();
            string opPerformed = textBox15.Text.Trim();
            string opHospital = textBox13.Text.Trim();
            string opYearText = textBox14.Text.Trim();

            if (!string.IsNullOrWhiteSpace(opPerformed) || !string.IsNullOrWhiteSpace(opHospital) || !string.IsNullOrWhiteSpace(opYearText))
            {
                target.OperationRecords.Add(new Entity.OperationRecord
                {
                    OperationPerformed = opPerformed,
                    Hospital = opHospital,
                    Year = int.TryParse(opYearText, out int opYear) ? opYear : 0
                });
            }

            // Section 2: MedicationBackgrounds (collection on StudentEHR)
            target.MedicationBackgrounds.Clear();
            string? medStatus = string.IsNullOrWhiteSpace(textBox4.Text) ? null : textBox4.Text.Trim();
            string? medAllergy = string.IsNullOrWhiteSpace(textBox18.Text) ? null : textBox18.Text.Trim();

            if (medStatus != null || medAllergy != null)
            {
                target.MedicationBackgrounds.Add(new Entity.MedicationBackground
                {
                    MedicationStatus = medStatus,
                    MedicationAllergy = medAllergy
                });
            }

            if (!IsEditMode)
            {
                target.DateLogged = DateTime.Now;
            }

            // Section 2: Smoking & Alcohol (non-null fallbacks prevent SQL NOT NULL insert errors)
            bool smokes = radioButton4.Checked;
            target.SmokesCigarettes = radioButton4.Checked || radioButton3.Checked ? smokes : false;
            target.SticksPerDay = smokes && int.TryParse(textBox16.Text.Trim(), out int sticks) ? sticks : 0;
            target.YearsSmoked = smokes && int.TryParse(textBox17.Text.Trim(), out int yrsSmoked) ? yrsSmoked : 0;

            bool drinks = radioButton6.Checked;
            target.DrinksAlcohol = radioButton6.Checked || radioButton5.Checked ? drinks : false;
            target.AlcoholFrequency = drinks && !string.IsNullOrWhiteSpace(comboBox2.Text)
                ? comboBox2.Text.Trim()
                : "N/A";

            // Section 3: For Women Only
            bool isFemale = string.Equals(target.Gender, "Female", StringComparison.OrdinalIgnoreCase);

            target.MenstrualStartAge = isFemale && int.TryParse(textBox20.Text.Trim(), out int menarcheAge)
                ? menarcheAge
                : 0;

            bool periodsRegular = radioButton8.Checked;
            target.PeriodsRegular = isFemale && (radioButton8.Checked || radioButton7.Checked)
                ? periodsRegular
                : false;

            target.IrregularFrequency = isFemale && radioButton7.Checked && !string.IsNullOrWhiteSpace(textBox21.Text)
                ? textBox21.Text.Trim()
                : "N/A";

            target.PeriodDurationDays = isFemale && int.TryParse(textBox22.Text.Trim(), out int periodDays)
                ? periodDays
                : 0;

            target.PregnanciesCount = isFemale && int.TryParse(textBox23.Text.Trim(), out int pregnancies)
                ? pregnancies
                : 0;

            target.LiveChildrenCount = isFemale && int.TryParse(textBox19.Text.Trim(), out int liveChildren)
                ? liveChildren
                : 0;

            target.LastDoctorExamDate = isFemale && dateTimePicker1.Checked ? dateTimePicker1.Value.Date : DateTime.Today;
            target.PhysicianName = isFemale && !string.IsNullOrWhiteSpace(textBox24.Text) ? textBox24.Text.Trim() : "N/A";
            target.PrimaryPhysicianName = isFemale && !string.IsNullOrWhiteSpace(textBox26.Text) ? textBox26.Text.Trim() : "N/A";
            target.PrimaryPhysicianContact = isFemale && !string.IsNullOrWhiteSpace(textBox25.Text) ? textBox25.Text.Trim() : "N/A";

            return target;
        }

        private static void SetComboBoxValue(ComboBox comboBox, string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                comboBox.SelectedIndex = -1;
                comboBox.Text = string.Empty;
                return;
            }

            string trimmed = value.Trim();
            int existingIndex = comboBox.FindStringExact(trimmed);
            if (existingIndex >= 0)
            {
                comboBox.SelectedIndex = existingIndex;
            }
            else
            {
                comboBox.Text = trimmed;
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            goingBack = true;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private async void btnSubmitEHR_Click(object sender, EventArgs e)
        {
            if (_isSubmitting)
            {
                return;
            }

            _isSubmitting = true;
            btnSubmitEHR.Enabled = false;

            try
            {
                Entity.StudentEHR record = BuildRecordFromForm();

                if (IsEditMode)
                {
                    await _ehrService.UpdateRecordAsync(record);
                    MessageBox.Show("Health record updated successfully.", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    await _ehrService.SubmitFormAsync(record);
                    MessageBox.Show("Health record submitted successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

                MessageBox.Show(
                    $"Failed to save health record:\n\n{details}",
                    "Save Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (!this.IsDisposed)
                {
                    _isSubmitting = false;
                    btnSubmitEHR.Enabled = true;
                }
            }
        }
    }
}

