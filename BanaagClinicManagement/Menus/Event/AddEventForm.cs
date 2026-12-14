using System;
using System.Windows.Forms;
using EventEntity = BanaagClinicManagement.DatabaseSyst.Entity_Classes.Event;

namespace BanaagClinicManagement.Form_Designs.Event
{
    public partial class AddEventForm : Form
    {
        private readonly int _nurseId;
        private readonly int? _calendarId;

        public EventEntity? CreatedEvent { get; private set; }

        public AddEventForm(DateTime defaultDate, int nurseId, int? calendarId = null)
        {
            InitializeComponent();

            _nurseId = nurseId;
            _calendarId = calendarId;

            dtpEventDate.Value = defaultDate.Date;
            dtpStartTime.Value = DateTime.Today.AddHours(9);
            dtpEndTime.Value = DateTime.Today.AddHours(10);

            btnSave.Click += (_, _) => SaveEvent();
            btnCancel.Click += (_, _) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };
        }

        private void SaveEvent()
        {
            string title = txtTitle.Text.Trim();
            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Please enter an event or task title.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return;
            }

            TimeSpan start = dtpStartTime.Value.TimeOfDay;
            TimeSpan end = dtpEndTime.Value.TimeOfDay;
            if (end <= start)
            {
                MessageBox.Show("End time must be later than start time.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime date = dtpEventDate.Value.Date;
            DateTime now = DateTime.Now;

            CreatedEvent = new EventEntity
            {
                CalendarID = _calendarId,
                Title = title,
                EventDescription = txtNotes.Text.Trim(),
                Location = string.Empty,
                IsRecurring = false,
                RecurrenceRule = string.Empty,
                EventType = "Reminder",
                StartAt = date.Add(start),
                EndAt = date.Add(end),
                Status = "Scheduled",
                CreatedAt = now,
                UpdatedAt = now
            };

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}