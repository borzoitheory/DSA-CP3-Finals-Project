using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using BanaagClinicManagement.DatabaseSyst.AppDbContextClasses;
using BanaagClinicManagement.DatabaseSyst.Services;
using BanaagClinicManagement.DatabaseSyst.Services.EHRServicesDataBase;
using BanaagClinicManagement.DatabaseSyst.Services.OPRServicesDataBase;
using BanaagClinicManagement.Event;
using BanaagClinicManagement.UI_Classes;
using Microsoft.EntityFrameworkCore;
using Entity = BanaagClinicManagement.DatabaseSyst.Entity_Classes;
using EventEntity = BanaagClinicManagement.DatabaseSyst.Entity_Classes.Event;

namespace BanaagClinicManagement.Menus
{
    public partial class HomePage : UserControl
    {
        private readonly int _nurseId;
        private readonly EHRServiceDB _ehrService = new EHRServiceDB(() => new AppDbContext(), descending: true);
        private readonly OutpatientRecordServiceDB _oprService = new OutpatientRecordServiceDB();
        private readonly ItemServiceDB _itemService = new ItemServiceDB();

        private bool _isLoadingHome;
        private bool _isLoadingRecordPreview;
        private string _currentUserName = "User";
        private string _activeRecordTab = "EHR";
        private DataGridView? _recordPreviewGrid;

        public enum HomeNavigateTarget
        {
            CalendarOrTasks,
            AuditLogs
        }

        private sealed class AuditPreviewRow
        {
            public string Source { get; set; } = string.Empty;
            public string PatientOrItem { get; set; } = string.Empty;
            public DateTime? RemovedAt { get; set; }
        }

        private sealed class EhrHomePreviewRow
        {
            public int ID { get; set; }
            public string FullName { get; set; } = string.Empty;
            public string ContactNumber { get; set; } = string.Empty;
            public DateTime DateLogged { get; set; }
        }

        private sealed class OprHomePreviewRow
        {
            public int ID { get; set; }
            public string PatientName { get; set; } = string.Empty;
            public string StudentNumber { get; set; } = string.Empty;
            public string Program { get; set; } = string.Empty;
            public DateTime VisitDate { get; set; }
            public string Diagnosis { get; set; } = string.Empty;
            public string Medication { get; set; } = string.Empty;
        }

        private sealed class EmpHomePreviewRow
        {
            public int PlanId { get; set; }
            public string PatientName { get; set; } = string.Empty;
            public string EmergencyContact { get; set; } = string.Empty;
            public string PhoneNumber { get; set; } = string.Empty;
            public string EmergencyDescription { get; set; } = string.Empty;
            public string InitialAssessment { get; set; } = string.Empty;
            public string CaseList { get; set; } = string.Empty;
        }

        private sealed class InventoryHomePreviewRow
        {
            public int ItemId { get; set; }
            public string ItemName { get; set; } = string.Empty;
            public string Category { get; set; } = string.Empty;
            public string Supplier { get; set; } = string.Empty;
            public int Quantity { get; set; }
            public string Status { get; set; } = string.Empty;
            public decimal UnitPrice { get; set; }
        }

        public event Action<HomeNavigateTarget>? NavigateRequested;

        public string CurrentUserName
        {
            get => _currentUserName;
            set
            {
                _currentUserName = string.IsNullOrWhiteSpace(value) ? "User" : value.Trim();
                UpdateGreetingLabel();
            }
        }

        public HomePage() : this(0) { }

        public HomePage(int nurseId)
        {
            InitializeComponent();
            _nurseId = nurseId;

            flowLayoutPanel1.AutoScroll = false;
            flowLayoutPanel2.AutoScroll = false;

            flowLayoutPanel1.AutoSize = false;
            flowLayoutPanel2.AutoSize = false;

            RoundCards.RoundCard(enrolledStudentsLabelWidget, 30);
            RoundCards.RoundCard(loggedStudentsLabelWidget, 30);
            RoundCards.RoundCard(tasksLabelWidget, 30);
            RoundCards.RoundCard(dataTablePanel, 30);
            RoundCards.RoundCard(panel1, 30);
            RoundCards.RoundCard(panel5, 30);
            RoundCards.RoundCard(panel4, 30);
            RoundCards.RoundCard(panel6, 30);
            RoundCards.RoundCard(panel2, 20);
            RoundCards.RoundCard(panel26, 20);
            RoundCards.RoundCard(panelForEventPreview1, 20);

            InitializeRecordPreviewGrid();
            UpdateGreetingLabel();
            WireViewAllLinks();
            WireMyActivityResponsiveness();
            WireRecordMenuStrip();
            WireLifecycleEvents();
        }

        private void UpdateGreetingLabel()
        {
            label1.Text = $"Hi {_currentUserName}!";
        }

        private void WireViewAllLinks()
        {
            label5.Cursor = Cursors.Hand;
            label5.Click -= OnCalendarViewAllClicked;
            label5.Click += OnCalendarViewAllClicked;

            label6.Cursor = Cursors.Hand;
            label6.Click -= OnAuditViewAllClicked;
            label6.Click += OnAuditViewAllClicked;
        }

        private void OnCalendarViewAllClicked(object? sender, EventArgs e)
        {
            NavigateRequested?.Invoke(HomeNavigateTarget.CalendarOrTasks);
        }

        private void OnAuditViewAllClicked(object? sender, EventArgs e)
        {
            NavigateRequested?.Invoke(HomeNavigateTarget.AuditLogs);
        }

        private void WireMyActivityResponsiveness()
        {
            this.SizeChanged -= OnHomePageResize;
            this.SizeChanged += OnHomePageResize;
            panel4.SizeChanged -= OnHomePageResize;
            panel4.SizeChanged += OnHomePageResize;
            OnHomePageResize(this, EventArgs.Empty);
        }

        private void OnHomePageResize(object? sender, EventArgs e)
        {
            if (IsDisposed)
                return;

            int clientWidth = this.ClientSize.Width;
            int clientHeight = this.ClientSize.Height;
            if (clientWidth <= 0 || clientHeight <= 0)
                return;

            int margin = 12;
            int rightPanelWidth = Math.Clamp((int)(clientWidth * 0.31), 340, 460);
            int leftPanelWidth = Math.Max(480, clientWidth - rightPanelWidth - (margin * 3));
            int sectionHeight = Math.Max(420, clientHeight - (margin * 2));

            flowLayoutPanel1.Location = new Point(margin, margin);
            flowLayoutPanel1.Size = new Size(leftPanelWidth, sectionHeight);

            flowLayoutPanel2.Location = new Point(flowLayoutPanel1.Right + margin, margin);
            flowLayoutPanel2.Size = new Size(rightPanelWidth, sectionHeight);

            panel4.Location = new Point(0, 0);
            panel4.Size = new Size(Math.Max(300, flowLayoutPanel2.ClientSize.Width - 6), Math.Max(520, flowLayoutPanel2.ClientSize.Height - 6));

            // Keep View All labels aligned to the right edge of panel4
            int rightEdge = panel4.ClientSize.Width - 20;
            label5.Left = Math.Max(150, rightEdge - label5.Width);
            label6.Left = Math.Max(150, rightEdge - label6.Width);

            // Resize the 3 Remember Me! cards cleanly inside panel4
            int cardWidth = Math.Max(240, panel4.ClientSize.Width - 44);
            Panel[] cards = { panelForEventPreview1, panel2, panel26 };
            foreach (Panel card in cards)
            {
                card.Left = 20;
                card.Width = cardWidth;

                Panel? rightGroup = card.Controls.OfType<Panel>().FirstOrDefault(p => p.Left > 90);
                if (rightGroup != null)
                {
                    rightGroup.Width = Math.Max(120, card.ClientSize.Width - rightGroup.Left - 12);
                }
            }

            // Resize Audit Logs grid inside panel4
            if (dataGridView1 != null)
            {
                dataGridView1.Left = 20;
                dataGridView1.Width = Math.Max(240, panel4.ClientSize.Width - 44);
                int topGrid = dataGridView1.Top;
                dataGridView1.Height = Math.Max(120, panel4.ClientSize.Height - topGrid - 20);
            }

            // Resize left column panels
            int innerLeftWidth = Math.Max(320, flowLayoutPanel1.ClientSize.Width - 12);
            panel1.Width = innerLeftWidth;
            panel5.Width = innerLeftWidth;
            panel6.Width = innerLeftWidth;
            panel6.Height = Math.Max(260, flowLayoutPanel1.ClientSize.Height - panel1.Height - panel5.Height - 24);

            dataTablePanel.Width = Math.Max(280, panel6.ClientSize.Width - 40);
            dataTablePanel.Height = Math.Max(210, panel6.ClientSize.Height - 32);

            LayoutRecordPreviewGrid();
        }

        private void WireRecordMenuStrip()
        {
            if (menuStrip1 == null)
                return;

            menuStrip1.Dock = DockStyle.Top;
            menuStrip1.Resize -= (_, _) => LayoutRecordPreviewGrid();
            menuStrip1.Resize += (_, _) => LayoutRecordPreviewGrid();

            eHRToolStripMenuItem.Click -= OnEhrTabClick;
            eHRToolStripMenuItem.Click += OnEhrTabClick;

            oPRToolStripMenuItem.Click -= OnOprTabClick;
            oPRToolStripMenuItem.Click += OnOprTabClick;

            emergencyPlanRecordToolStripMenuItem.Click -= OnEmpTabClick;
            emergencyPlanRecordToolStripMenuItem.Click += OnEmpTabClick;

            inventoryRecordPreview.Click -= OnInvTabClick;
            inventoryRecordPreview.Click += OnInvTabClick;

            UpdateMenuStripSelectionVisuals();
        }

        private async void OnEhrTabClick(object? sender, EventArgs e) => await SelectRecordTabAsync("EHR");
        private async void OnOprTabClick(object? sender, EventArgs e) => await SelectRecordTabAsync("OPR");
        private async void OnEmpTabClick(object? sender, EventArgs e) => await SelectRecordTabAsync("EMP");
        private async void OnInvTabClick(object? sender, EventArgs e) => await SelectRecordTabAsync("INV");

        private async Task SelectRecordTabAsync(string tab)
        {
            _activeRecordTab = tab;
            UpdateMenuStripSelectionVisuals();
            await RefreshRecordPreviewAsync();
        }

        private void UpdateMenuStripSelectionVisuals()
        {
            SetMenuItemStyle(eHRToolStripMenuItem, _activeRecordTab == "EHR");
            SetMenuItemStyle(oPRToolStripMenuItem, _activeRecordTab == "OPR");
            SetMenuItemStyle(emergencyPlanRecordToolStripMenuItem, _activeRecordTab == "EMP");
            SetMenuItemStyle(inventoryRecordPreview, _activeRecordTab == "INV");
        }

        private static void SetMenuItemStyle(ToolStripMenuItem item, bool isSelected)
        {
            item.Font = new Font("Montserrat SemiBold", 11F, isSelected ? FontStyle.Bold | FontStyle.Underline : FontStyle.Regular);
            item.ForeColor = isSelected ? Color.FromArgb(6, 32, 43) : Color.FromArgb(95, 107, 115);
        }

        private void InitializeRecordPreviewGrid()
        {
            if (dataTablePanel == null)
                return;

            _recordPreviewGrid = new DataGridView
            {
                Name = "recordPreviewGrid",
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                GridColor = SystemColors.ControlDark,
                EnableHeadersVisualStyles = false
            };

            _recordPreviewGrid.ColumnHeadersDefaultCellStyle.BackColor = SystemColors.ButtonHighlight;
            _recordPreviewGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(6, 32, 43);
            _recordPreviewGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Montserrat", 9.5F, FontStyle.Bold);

            _recordPreviewGrid.DefaultCellStyle.BackColor = Color.White;
            _recordPreviewGrid.DefaultCellStyle.ForeColor = Color.FromArgb(6, 32, 43);
            _recordPreviewGrid.DefaultCellStyle.Font = new Font("Montserrat", 9F, FontStyle.Regular);
            _recordPreviewGrid.DefaultCellStyle.SelectionBackColor = SystemColors.Highlight;
            _recordPreviewGrid.DefaultCellStyle.SelectionForeColor = SystemColors.HighlightText;

            dataTablePanel.Controls.Add(_recordPreviewGrid);
            _recordPreviewGrid.BringToFront();

            dataTablePanel.SizeChanged += (_, _) => LayoutRecordPreviewGrid();
            LayoutRecordPreviewGrid();
        }

        private void LayoutRecordPreviewGrid()
        {
            if (dataTablePanel == null || _recordPreviewGrid == null || IsDisposed)
                return;

            int topOffset = (menuStrip1 != null && menuStrip1.Visible ? menuStrip1.Bottom : 29) + 6;
            int width = Math.Max(180, dataTablePanel.ClientSize.Width - 20);
            int height = Math.Max(100, dataTablePanel.ClientSize.Height - topOffset - 12);

            _recordPreviewGrid.Location = new Point(10, topOffset);
            _recordPreviewGrid.Size = new Size(width, height);
        }

        private void WireLifecycleEvents()
        {
            this.Load += async (_, _) => await RefreshHomeAsync();
            this.VisibleChanged += async (_, _) =>
            {
                if (this.Visible && !_isLoadingHome)
                {
                    OnHomePageResize(this, EventArgs.Empty);
                    await RefreshHomeAsync();
                }
            };

            CalendarEventStore.EventsChanged += OnEventsChanged;
            this.Disposed += (_, _) => CalendarEventStore.EventsChanged -= OnEventsChanged;
        }

        private async void OnEventsChanged()
        {
            if (IsDisposed)
                return;

            if (InvokeRequired)
            {
                BeginInvoke(new Func<Task>(async () =>
                {
                    if (!IsDisposed && Visible && !_isLoadingHome)
                        await RefreshHomeAsync();
                }));
            }
            else if (Visible && !_isLoadingHome)
            {
                await RefreshHomeAsync();
            }
        }

        public async Task RefreshHomeAsync()
        {
            if (_isLoadingHome || IsDisposed)
                return;

            _isLoadingHome = true;
            try
            {
                UpdateGreetingLabel();
                OnHomePageResize(this, EventArgs.Empty);

                await using var db = new AppDbContext();

                int enrolledStudents = await db.StudentEHRs
                    .AsNoTracking()
                    .CountAsync(s => s.DateRemoved == null);

                int loggedStudents = await db.OutpatientRecords
                    .AsNoTracking()
                    .Where(r => r.DateRemove == null && r.LogAt.Date == DateTime.Today)
                    .Select(r => r.StudentEHRID)
                    .Distinct()
                    .CountAsync();

                int taskCount = await CalendarEventStore.GetActiveEventCountAsync(_nurseId);
                List<EventEntity> upcomingEvents = await CalendarEventStore.GetUpcomingEventsAsync(_nurseId, 3);

                label15.Text = enrolledStudents.ToString();
                label14.Text = loggedStudents.ToString();
                label16.Text = taskCount.ToString();

                BindRememberMeCards(upcomingEvents);
                await RefreshRecordPreviewAsync(db);
                await RefreshAuditPreviewAsync(db);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to load Home Page summary:\n\n{GetInnermostMessage(ex)}",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (!this.IsDisposed)
                {
                    _isLoadingHome = false;
                }
            }
        }

        private async Task RefreshRecordPreviewAsync(AppDbContext? existingDb = null)
        {
            if (_recordPreviewGrid == null || IsDisposed || _isLoadingRecordPreview)
                return;

            _isLoadingRecordPreview = true;
            bool ownsContext = existingDb == null;
            AppDbContext db = existingDb ?? new AppDbContext();

            try
            {
                LayoutRecordPreviewGrid();

                switch (_activeRecordTab)
                {
                    case "OPR":
                        List<Entity.OutpatientRecord> oprRecords = await _oprService.GetActiveRecordsWithEhrAsync();
                        List<OprHomePreviewRow> oprRows = oprRecords
                            .OrderByDescending(r => r.LogAt)
                            .ThenByDescending(r => r.OutpatientRecordID)
                            .Take(8)
                            .Select(r => new OprHomePreviewRow
                            {
                                ID = r.OutpatientRecordID,
                                PatientName = FormatStudentName(r.StudentEHR?.FirstName, r.StudentEHR?.MiddleName, r.StudentEHR?.LastName),
                                StudentNumber = string.IsNullOrWhiteSpace(r.StudentNumber) ? "N/A" : r.StudentNumber,
                                Program = r.StudentEHR?.StudentProgram ?? string.Empty,
                                VisitDate = r.LogAt,
                                Diagnosis = r.Diagnosis ?? string.Empty,
                                Medication = r.Medication ?? string.Empty
                            })
                            .ToList();

                        _recordPreviewGrid.DataSource = oprRows;
                        if (_recordPreviewGrid.Columns[nameof(OprHomePreviewRow.ID)] != null)
                            _recordPreviewGrid.Columns[nameof(OprHomePreviewRow.ID)].Visible = false;
                        if (_recordPreviewGrid.Columns[nameof(OprHomePreviewRow.PatientName)] != null)
                            _recordPreviewGrid.Columns[nameof(OprHomePreviewRow.PatientName)].HeaderText = "Patient Name";
                        if (_recordPreviewGrid.Columns[nameof(OprHomePreviewRow.StudentNumber)] != null)
                            _recordPreviewGrid.Columns[nameof(OprHomePreviewRow.StudentNumber)].HeaderText = "Student / Employee ID";
                        if (_recordPreviewGrid.Columns[nameof(OprHomePreviewRow.VisitDate)] != null)
                        {
                            _recordPreviewGrid.Columns[nameof(OprHomePreviewRow.VisitDate)].HeaderText = "Visit Date";
                            _recordPreviewGrid.Columns[nameof(OprHomePreviewRow.VisitDate)].DefaultCellStyle.Format = "yyyy-MM-dd";
                        }
                        break;

                    case "EMP":
                        List<Entity.EmergencyPlan> plans = await db.EmergencyPlans
                            .AsNoTracking()
                            .Include(p => p.StudentEHR)
                            .Where(p => p.DateRemove == null)
                            .OrderByDescending(p => p.PlanID)
                            .Take(8)
                            .ToListAsync();

                        List<EmpHomePreviewRow> empRows = plans.Select(p => new EmpHomePreviewRow
                        {
                            PlanId = p.PlanID,
                            PatientName = FormatStudentName(p.StudentEHR?.FirstName, p.StudentEHR?.MiddleName, p.StudentEHR?.LastName),
                            EmergencyContact = p.EmergencyContact ?? string.Empty,
                            PhoneNumber = p.PhoneNumber ?? string.Empty,
                            EmergencyDescription = p.EmergencyDescription ?? string.Empty,
                            InitialAssessment = p.InitialAssessment ?? string.Empty,
                            CaseList = p.CaseList ?? string.Empty
                        }).ToList();

                        _recordPreviewGrid.DataSource = empRows;
                        if (_recordPreviewGrid.Columns[nameof(EmpHomePreviewRow.PlanId)] != null)
                            _recordPreviewGrid.Columns[nameof(EmpHomePreviewRow.PlanId)].Visible = false;
                        if (_recordPreviewGrid.Columns[nameof(EmpHomePreviewRow.PatientName)] != null)
                            _recordPreviewGrid.Columns[nameof(EmpHomePreviewRow.PatientName)].HeaderText = "Patient Name";
                        if (_recordPreviewGrid.Columns[nameof(EmpHomePreviewRow.EmergencyContact)] != null)
                            _recordPreviewGrid.Columns[nameof(EmpHomePreviewRow.EmergencyContact)].HeaderText = "Emergency Contact";
                        if (_recordPreviewGrid.Columns[nameof(EmpHomePreviewRow.PhoneNumber)] != null)
                            _recordPreviewGrid.Columns[nameof(EmpHomePreviewRow.PhoneNumber)].HeaderText = "Phone Number";
                        if (_recordPreviewGrid.Columns[nameof(EmpHomePreviewRow.EmergencyDescription)] != null)
                            _recordPreviewGrid.Columns[nameof(EmpHomePreviewRow.EmergencyDescription)].HeaderText = "Emergency Description";
                        if (_recordPreviewGrid.Columns[nameof(EmpHomePreviewRow.InitialAssessment)] != null)
                            _recordPreviewGrid.Columns[nameof(EmpHomePreviewRow.InitialAssessment)].HeaderText = "Initial Assessment";
                        if (_recordPreviewGrid.Columns[nameof(EmpHomePreviewRow.CaseList)] != null)
                            _recordPreviewGrid.Columns[nameof(EmpHomePreviewRow.CaseList)].HeaderText = "Case List";
                        break;

                    case "INV":
                        List<InventoryItemDto> invDtos = await _itemService.GetActiveInventoryRowsAsync();
                        List<InventoryHomePreviewRow> invRows = invDtos
                            .Take(8)
                            .Select(x => new InventoryHomePreviewRow
                            {
                                ItemId = x.ItemID,
                                ItemName = x.ItemName,
                                Category = x.CategoryName,
                                Supplier = x.SupplierName,
                                Quantity = x.Quantity,
                                Status = x.Status,
                                UnitPrice = x.UnitPrice
                            })
                            .ToList();

                        _recordPreviewGrid.DataSource = invRows;
                        if (_recordPreviewGrid.Columns[nameof(InventoryHomePreviewRow.ItemId)] != null)
                            _recordPreviewGrid.Columns[nameof(InventoryHomePreviewRow.ItemId)].Visible = false;
                        if (_recordPreviewGrid.Columns[nameof(InventoryHomePreviewRow.ItemName)] != null)
                            _recordPreviewGrid.Columns[nameof(InventoryHomePreviewRow.ItemName)].HeaderText = "Item Name";
                        if (_recordPreviewGrid.Columns[nameof(InventoryHomePreviewRow.UnitPrice)] != null)
                        {
                            _recordPreviewGrid.Columns[nameof(InventoryHomePreviewRow.UnitPrice)].HeaderText = "Unit Price";
                            _recordPreviewGrid.Columns[nameof(InventoryHomePreviewRow.UnitPrice)].DefaultCellStyle.Format = "N2";
                        }
                        break;

                    default:
                        await _ehrService.RefreshFromDatabaseAsync(descending: true);
                        List<EhrGridRow> ehrSource = _ehrService.QueryGridRows(
                            descending: true,
                            programFilter: "All",
                            recentsFilter: "All",
                            similarValue: string.Empty,
                            similarField: nameof(Entity.StudentEHR.StudentProgram));

                        List<EhrHomePreviewRow> ehrRows = ehrSource
                            .Take(8)
                            .Select(r => new EhrHomePreviewRow
                            {
                                ID = r.ID,
                                FullName = r.FullName,
                                ContactNumber = r.ContactNumber,
                                DateLogged = r.DateLogged
                            })
                            .ToList();

                        _recordPreviewGrid.DataSource = ehrRows;
                        if (_recordPreviewGrid.Columns[nameof(EhrHomePreviewRow.ID)] != null)
                            _recordPreviewGrid.Columns[nameof(EhrHomePreviewRow.ID)].HeaderText = "ID";
                        if (_recordPreviewGrid.Columns[nameof(EhrHomePreviewRow.FullName)] != null)
                            _recordPreviewGrid.Columns[nameof(EhrHomePreviewRow.FullName)].HeaderText = "Full Name";
                        if (_recordPreviewGrid.Columns[nameof(EhrHomePreviewRow.ContactNumber)] != null)
                            _recordPreviewGrid.Columns[nameof(EhrHomePreviewRow.ContactNumber)].HeaderText = "Contact Number";
                        if (_recordPreviewGrid.Columns[nameof(EhrHomePreviewRow.DateLogged)] != null)
                        {
                            _recordPreviewGrid.Columns[nameof(EhrHomePreviewRow.DateLogged)].HeaderText = "Date Logged";
                            _recordPreviewGrid.Columns[nameof(EhrHomePreviewRow.DateLogged)].DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";
                        }
                        break;
                }
            }
            finally
            {
                if (ownsContext)
                {
                    await db.DisposeAsync();
                }

                if (!IsDisposed)
                {
                    _isLoadingRecordPreview = false;
                }
            }
        }

        private async Task RefreshAuditPreviewAsync(AppDbContext db)
        {
            List<AuditPreviewRow> recentActivity = new();

            var removedOprs = await db.OutpatientRecords
                .AsNoTracking()
                .Include(r => r.StudentEHR)
                .Where(r => r.DateRemove != null)
                .OrderByDescending(r => r.DateRemove)
                .Take(5)
                .ToListAsync();

            foreach (var opr in removedOprs)
            {
                recentActivity.Add(new AuditPreviewRow
                {
                    Source = "OPR Removed",
                    PatientOrItem = FormatStudentName(opr.StudentEHR?.FirstName, opr.StudentEHR?.MiddleName, opr.StudentEHR?.LastName),
                    RemovedAt = opr.DateRemove
                });
            }

            var removedPlans = await db.EmergencyPlans
                .AsNoTracking()
                .Include(p => p.StudentEHR)
                .Where(p => p.DateRemove != null)
                .OrderByDescending(p => p.DateRemove)
                .Take(5)
                .ToListAsync();

            foreach (var plan in removedPlans)
            {
                recentActivity.Add(new AuditPreviewRow
                {
                    Source = "Emergency Removed",
                    PatientOrItem = FormatStudentName(plan.StudentEHR?.FirstName, plan.StudentEHR?.MiddleName, plan.StudentEHR?.LastName),
                    RemovedAt = plan.DateRemove
                });
            }

            List<AuditPreviewRow> topFeed = recentActivity
                .OrderByDescending(x => x.RemovedAt ?? DateTime.MinValue)
                .Take(6)
                .ToList();

            if (dataGridView1 != null)
            {
                dataGridView1.DataSource = topFeed;
                if (dataGridView1.Columns[nameof(AuditPreviewRow.PatientOrItem)] is DataGridViewColumn nameCol)
                    nameCol.HeaderText = "Patient / Item";
                if (dataGridView1.Columns[nameof(AuditPreviewRow.RemovedAt)] is DataGridViewColumn dateCol)
                {
                    dateCol.HeaderText = "Date Removed";
                    dateCol.DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";
                }
            }
        }

        private void BindRememberMeCards(IReadOnlyList<EventEntity> upcomingEvents)
        {
            var slots = new[]
            {
                new { Day = label26, MonthDay = label25, Title = label28, Time = label27 },
                new { Day = label20, MonthDay = label19, Title = label18, Time = label17 },
                new { Day = label32, MonthDay = label31, Title = label30, Time = label29 }
            };

            for (int i = 0; i < slots.Length; i++)
            {
                var slot = slots[i];

                if (i < upcomingEvents.Count)
                {
                    EventEntity ev = upcomingEvents[i];
                    slot.Day.Text = ev.StartAt.Day.ToString();
                    slot.MonthDay.Text = ev.StartAt.ToString("MMM, ddd");
                    slot.Title.Text = ev.Title;
                    slot.Time.Text = $"{ev.StartAt:hh:mm tt} - {ev.EndAt:hh:mm tt}";
                }
                else
                {
                    slot.Day.Text = "0";
                    slot.MonthDay.Text = "Month, day";
                    slot.Title.Text = "Title of Task";
                    slot.Time.Text = "Time - Time";
                }
            }

            OnHomePageResize(this, EventArgs.Empty);
        }

        private static string FormatStudentName(string? first, string? middle, string? last)
        {
            string full = string.Join(" ", new[] { first, middle, last }.Where(p => !string.IsNullOrWhiteSpace(p)));
            return string.IsNullOrWhiteSpace(full) ? "Unlinked Patient" : full;
        }

        private static string GetInnermostMessage(Exception ex)
        {
            return ex.InnerException?.InnerException?.Message
                ?? ex.InnerException?.Message
                ?? ex.Message;
        }

        private void oPRToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }
    }
}