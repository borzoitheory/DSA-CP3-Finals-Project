using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using BanaagClinicManagement.Event;
using BanaagClinicManagement.Form_Designs.Event;
using BanaagClinicManagement.UI_Classes;
using EventEntity = BanaagClinicManagement.DatabaseSyst.Entity_Classes.Event;

namespace BanaagClinicManagement.Menus
{
    public partial class CalendarTrackerBoard : UserControl
    {
        private readonly Label[,] _calendarLabels;
        private readonly Panel[,] _calendarWidgets;
        private readonly DateTime?[,] _cellDates = new DateTime?[6, 7];
        private readonly int _nurseId;

        private DateTime _selectedDate = DateTime.Today;
        private int _reminderRenderVersion;
        private bool _isSyncingDate;

        public CalendarTrackerBoard() : this(0) { }

        public CalendarTrackerBoard(int nurseId)
        {
            InitializeComponent();
            _nurseId = nurseId;

            _calendarLabels = new Label[,]
            {
                { sunday1, monday1, tuesday1, wednesday1, thursday1, friday1, saturday1 },
                { sunday2, monday2, tuesday2, wednesday2, thursday2, friday2, saturday2 },
                { sunday3, monday3, tuesday3, wednesday3, thursday3, friday3, saturday3 },
                { sunday4, monday4, tuesday4, wednesday4, thursday4, friday4, saturday4 },
                { sunday5, monday5, tuesday5, wednesday5, thursday5, friday5, saturday5 },
                { sunday6, monday6, tuesday6, wednesday6, thursday6, friday6, saturday6 }
            };

            if (flowLayoutPanel1 != null)
            {
                flowLayoutPanel1.Dock = DockStyle.Fill;
                flowLayoutPanel1.AutoScroll = true;
                flowLayoutPanel1.AutoSize = false;
                flowLayoutPanel1.WrapContents = true;
                flowLayoutPanel1.SizeChanged += (_, _) => OnCalendarBoardResize(this, EventArgs.Empty);
            }

            RoundButtons.RoundButton(backMonth, 20);
            RoundButtons.RoundButton(forwardMonth, 20);
            RoundButtons.RoundButton(addEventBtn, 20);

            if (panel1 != null) RoundCards.RoundCard(panel1, 24);
            if (panel2 != null) RoundCards.RoundCard(panel2, 24);
            if (panel4 != null) RoundCards.RoundCard(panel4, 20);

            _calendarWidgets = new Panel[,]
            {
                { date1, date2, date3, date4, date5, date6, date7 },
                { date8, date9, date10, date11, date12, date13, date14 },
                { date15, date16, date17, date18, date19, date20, date21 },
                { date22, date23, date24, date25, date26, date27, date28 },
                { date29, date30, date31, date32, date33, date34, date35 },
                { date36, date37, null, null, null, null, null }
            };

            WireDayPanels();
            WireActions();

            this.SizeChanged += OnCalendarBoardResize;
            this.VisibleChanged += (_, _) =>
            {
                if (this.Visible && !IsDisposed)
                {
                    OnCalendarBoardResize(this, EventArgs.Empty);
                }
            };

            OnCalendarBoardResize(this, EventArgs.Empty);
            SetDate(DateTime.Today);
        }

        private void OnCalendarBoardResize(object? sender, EventArgs e)
        {
            if (IsDisposed || flowLayoutPanel1 == null || panel1 == null || panel2 == null)
                return;

            int w = flowLayoutPanel1.ClientSize.Width;
            int h = flowLayoutPanel1.ClientSize.Height;
            if (w <= 0 || h <= 0)
                return;

            int margin = 8;
            int contentWidth = Math.Max(600, w - (margin * 2));

            panel1.Location = new Point(margin, margin);
            panel1.Width = contentWidth;

            if (addEventBtn != null)
                addEventBtn.Left = Math.Max(120, panel1.ClientSize.Width - addEventBtn.Width - 20);
            if (forwardMonth != null && addEventBtn != null)
                forwardMonth.Left = Math.Max(100, addEventBtn.Left - forwardMonth.Width - 14);
            if (backMonth != null && forwardMonth != null)
                backMonth.Left = Math.Max(80, forwardMonth.Left - backMonth.Width - 14);

            int bodyTop = panel1.Bottom + 6;
            int bodyHeight = Math.Max(420, h - bodyTop - margin);

            panel2.Location = new Point(margin, bodyTop);
            panel2.Size = new Size(contentWidth, bodyHeight);

            if (panel4 != null)
            {
                int reminderWidth = Math.Clamp((int)(panel2.ClientSize.Width * 0.28), 260, 420);
                panel4.Location = new Point(panel2.ClientSize.Width - reminderWidth - 16, 16);
                panel4.Size = new Size(reminderWidth, Math.Max(260, panel2.ClientSize.Height - 32));
                RoundCards.RoundCard(panel4, 20);
            }

            ResizeReminderCards();
        }

        private void WireDayPanels()
        {
            for (int row = 0; row < 6; row++)
            {
                for (int col = 0; col < 7; col++)
                {
                    Panel? panel = _calendarWidgets[row, col];
                    Label lbl = _calendarLabels[row, col];

                    if (panel != null)
                    {
                        panel.Cursor = Cursors.Hand;
                        RoundCards.RoundCard(panel, 20);

                        int r = row;
                        int c = col;
                        AttachDayClickRecursive(panel, () => OnDayCellClicked(r, c));

                        if (lbl != null)
                        {
                            lbl.Cursor = Cursors.Hand;
                            lbl.Click += (_, _) => OnDayCellClicked(r, c);
                        }
                    }
                }
            }
        }

        private static void AttachDayClickRecursive(Control control, Action onClick)
        {
            control.Click += (_, _) => onClick();
            foreach (Control child in control.Controls)
            {
                AttachDayClickRecursive(child, onClick);
            }
        }

        private void WireActions()
        {
            addEventBtn.Click += (_, _) => OpenAddEventDialog();

            CalendarEventStore.EventsChanged += OnEventsChanged;
            this.Disposed += (_, _) => CalendarEventStore.EventsChanged -= OnEventsChanged;
        }

        private void OnEventsChanged()
        {
            if (IsDisposed)
                return;

            if (InvokeRequired)
            {
                BeginInvoke(new Func<Task>(async () =>
                {
                    if (!IsDisposed)
                        await RenderRemindersForDateAsync(_selectedDate);
                }));
            }
            else
            {
                _ = RenderRemindersForDateAsync(_selectedDate);
            }
        }

        private async void OpenAddEventDialog()
        {
            using var form = new AddEventForm(_selectedDate, _nurseId);
            if (form.ShowDialog(this) == DialogResult.OK && form.CreatedEvent != null)
            {
                EventEntity saved = await CalendarEventStore.AddEventAsync(_nurseId, form.CreatedEvent);

                if (saved.StartAt.Year != _selectedDate.Year || saved.StartAt.Month != _selectedDate.Month)
                {
                    SetDate(saved.StartAt.Date);
                }
                else
                {
                    _selectedDate = saved.StartAt.Date;
                    SyncPickerToSelectedDate();
                    HighlightCalendarCells();
                    await RenderRemindersForDateAsync(_selectedDate);
                }
            }
        }

        public void SetDate(DateTime selectedDate)
        {
            _selectedDate = selectedDate.Date;
            lblMonthYear.Text = _selectedDate.ToString("MMMM yyyy");
            SyncPickerToSelectedDate();

            for (int r = 0; r < 6; r++)
            {
                for (int c = 0; c < 7; c++)
                {
                    _calendarLabels[r, c].Text = "";
                    _cellDates[r, c] = null;
                }
            }

            DateTime firstDay = new DateTime(_selectedDate.Year, _selectedDate.Month, 1);
            int startColumn = (int)firstDay.DayOfWeek;
            int daysInMonth = DateTime.DaysInMonth(_selectedDate.Year, _selectedDate.Month);

            for (int day = 1; day <= daysInMonth; day++)
            {
                int position = startColumn + day - 1;
                int row = position / 7;
                int column = position % 7;

                if (row >= 6 || _calendarWidgets[row, column] == null)
                    continue;

                _calendarLabels[row, column].Text = day.ToString();
                _cellDates[row, column] = new DateTime(_selectedDate.Year, _selectedDate.Month, day);
            }

            HighlightCalendarCells();
            _ = RenderRemindersForDateAsync(_selectedDate);
        }

        private void SyncPickerToSelectedDate()
        {
            if (dateTimePicker1 == null || dateTimePicker1.Value.Date == _selectedDate)
                return;

            _isSyncingDate = true;
            try
            {
                dateTimePicker1.Value = _selectedDate;
            }
            finally
            {
                _isSyncingDate = false;
            }
        }

        private void HighlightCalendarCells()
        {
            for (int r = 0; r < 6; r++)
            {
                for (int c = 0; c < 7; c++)
                {
                    DateTime? cellDate = _cellDates[r, c];
                    Label lbl = _calendarLabels[r, c];
                    Panel? panel = _calendarWidgets[r, c];

                    if (!cellDate.HasValue)
                    {
                        lbl.BackColor = Color.White;
                        lbl.ForeColor = Color.Black;
                        if (panel != null) panel.BackColor = Color.White;
                        continue;
                    }

                    bool isSelected = cellDate.Value.Date == _selectedDate.Date;
                    bool isToday = cellDate.Value.Date == DateTime.Today;

                    if (isSelected)
                    {
                        lbl.ForeColor = Color.White;
                        lbl.BackColor = Color.FromArgb(6, 32, 43);
                        if (panel != null) panel.BackColor = Color.FromArgb(6, 32, 43);
                    }
                    else if (isToday)
                    {
                        lbl.ForeColor = Color.White;
                        lbl.BackColor = Color.FromArgb(57, 127, 168);
                        if (panel != null) panel.BackColor = Color.FromArgb(57, 127, 168);
                    }
                    else
                    {
                        lbl.ForeColor = Color.Black;
                        lbl.BackColor = Color.White;
                        if (panel != null) panel.BackColor = Color.White;
                    }
                }
            }
        }

        private async Task RenderRemindersForDateAsync(DateTime targetDate)
        {
            if (IsDisposed)
                return;

            int renderId = Interlocked.Increment(ref _reminderRenderVersion);
            List<EventEntity> dayEvents = await CalendarEventStore.GetEventsForDateAsync(_nurseId, targetDate);

            if (IsDisposed || renderId != Volatile.Read(ref _reminderRenderVersion))
                return;

            Control container = GetReminderContainer();
            container.SuspendLayout();
            try
            {
                foreach (Control ctrl in container.Controls.Cast<Control>().ToList())
                {
                    if (Equals(ctrl.Tag, "DynamicReminderCard"))
                    {
                        container.Controls.Remove(ctrl);
                        ctrl.Dispose();
                    }
                    else if (!ReferenceEquals(ctrl, label9))
                    {
                        ctrl.Visible = false;
                    }
                }

                if (dayEvents.Count == 0)
                {
                    Panel emptyCard = CreateReminderCard(
                        container,
                        $"No reminders for {targetDate:MMM dd, yyyy}",
                        "Select another day or click Add Event");
                    container.Controls.Add(emptyCard);
                    return;
                }

                foreach (EventEntity ev in dayEvents)
                {
                    string timeRange = $"{ev.StartAt:hh:mm tt} - {ev.EndAt:hh:mm tt}";
                    string subtitle = string.IsNullOrWhiteSpace(ev.EventDescription)
                        ? timeRange
                        : $"{timeRange} • {ev.EventDescription}";

                    container.Controls.Add(CreateReminderCard(container, ev.Title, subtitle));
                }
            }
            finally
            {
                container.ResumeLayout(true);
            }
        }

        private Control GetReminderContainer()
        {
            if (panelForEventPreview1 != null)
            {
                if (panelForEventPreview1 is FlowLayoutPanel flp)
                {
                    flp.AutoScroll = true;
                    flp.FlowDirection = FlowDirection.TopDown;
                    flp.WrapContents = false;
                }
                return panelForEventPreview1;
            }

            return panel4 ?? (Control)this;
        }

        private void ResizeReminderCards()
        {
            if (IsDisposed)
                return;

            Control container = GetReminderContainer();
            int cardWidth = GetReminderCardWidth(container);
            foreach (Panel card in container.Controls.OfType<Panel>().Where(p => Equals(p.Tag, "DynamicReminderCard")))
            {
                card.Width = cardWidth;
                RoundCards.RoundCard(card, 14);
            }
        }

        private int GetReminderCardWidth(Control container)
        {
            int scrollbarAllowance = container is ScrollableControl sc && sc.VerticalScroll.Visible
                ? SystemInformation.VerticalScrollBarWidth + 6
                : 8;
            return Math.Max(160, container.ClientSize.Width - scrollbarAllowance - 12);
        }

        private Panel CreateReminderCard(Control container, string title, string timeOrNotes)
        {
            int cardWidth = GetReminderCardWidth(container);
            var card = new Panel
            {
                Tag = "DynamicReminderCard",
                Size = new Size(cardWidth, 68),
                BackColor = Color.White,
                Margin = new Padding(4, 4, 4, 8),
                Padding = new Padding(12, 8, 12, 8)
            };

            var lblTitle = new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 22,
                AutoEllipsis = true,
                Font = new Font("Montserrat", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(6, 32, 43)
            };

            var lblSub = new Label
            {
                Text = timeOrNotes,
                Dock = DockStyle.Fill,
                AutoEllipsis = true,
                Font = new Font("Montserrat", 8.5F, FontStyle.Regular),
                ForeColor = Color.DimGray
            };

            card.Controls.Add(lblSub);
            card.Controls.Add(lblTitle);
            RoundCards.RoundCard(card, 14);
            return card;
        }

        private async void OnDayCellClicked(int row, int col)
        {
            DateTime? clickedDate = _cellDates[row, col];
            if (!clickedDate.HasValue)
                return;

            _selectedDate = clickedDate.Value.Date;
            SyncPickerToSelectedDate();
            HighlightCalendarCells();
            await RenderRemindersForDateAsync(_selectedDate);
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            if (_isSyncingDate)
                return;

            SetDate(dateTimePicker1.Value);
        }

        private void backMonth_Click(object sender, EventArgs e)
        {
            SetDate(_selectedDate.AddMonths(-1));
        }

        private void forwardMonth_Click(object sender, EventArgs e)
        {
            SetDate(_selectedDate.AddMonths(1));
        }

        private void CalendarTrackerBoard_Click(object sender, EventArgs e)
        {
        }
    }
}