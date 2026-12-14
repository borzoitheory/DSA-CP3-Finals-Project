using BanaagClinicManagement.Menus;
using BanaagClinicManagement.Menus.Main;
using BanaagClinicManagement.UI_Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BanaagClinicManagement.Form_Designs
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
            DashboardButtons.ButtonStyle(homePageBtn);
            DashboardButtons.ButtonStyle(eHRDashboardBtn);
            DashboardButtons.ButtonStyle(oPRDashboardBtn);
            DashboardButtons.ButtonStyle(emergencyPlanDashboardBtn);
            DashboardButtons.ButtonStyle(inventoryDashboardBtn);
            DashboardButtons.ButtonStyle(calendarTrackerDashboardBtn);
            DashboardButtons.ButtonStyle(logOut);

            RoundButtons.CurvedButtonOnLeft(homePageBtn, 20);
            RoundButtons.CurvedButtonOnLeft(eHRDashboardBtn, 20);
            RoundButtons.CurvedButtonOnLeft(oPRDashboardBtn, 20);
            RoundButtons.CurvedButtonOnLeft(emergencyPlanDashboardBtn, 20);
            RoundButtons.CurvedButtonOnLeft(inventoryDashboardBtn, 20);
            RoundButtons.CurvedButtonOnLeft(calendarTrackerDashboardBtn, 20);
            RoundButtons.CurvedButtonOnLeft(auditLogsBtn, 20);
            RoundButtons.CurvedButtonOnLeft(logOut, 20);
        }

        private void LoadPage(UserControl page)
        {
            mainPanel.SuspendLayout();
            mainPanel.Controls.Clear();
            mainPanel.AutoScroll = true;

            page.Dock = DockStyle.Fill;
            page.AutoSize = true;
            page.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            page.Location = new Point(0, 0);

            mainPanel.Controls.Add(page);
            page.BringToFront();
            mainPanel.ResumeLayout(true);
        }

        private void SetActiveSidebarButton(Button activeButton)
        {
            ResetButtonColors();
            activeButton.BackColor = Color.FromArgb(242, 247, 255);
            activeButton.ForeColor = Color.FromArgb(6, 32, 43);
        }

        public void ResetButtonColors()
        {
            homePageBtn.BackColor = Color.FromArgb(6, 32, 43);
            eHRDashboardBtn.BackColor = Color.FromArgb(6, 32, 43);
            oPRDashboardBtn.BackColor = Color.FromArgb(6, 32, 43);
            emergencyPlanDashboardBtn.BackColor = Color.FromArgb(6, 32, 43);
            inventoryDashboardBtn.BackColor = Color.FromArgb(6, 32, 43);
            calendarTrackerDashboardBtn.BackColor = Color.FromArgb(6, 32, 43);
            auditLogsBtn.BackColor = Color.FromArgb(6, 32, 43);

            homePageBtn.ForeColor = Color.FromArgb(242, 247, 255);
            eHRDashboardBtn.ForeColor = Color.FromArgb(242, 247, 255);
            oPRDashboardBtn.ForeColor = Color.FromArgb(242, 247, 255);
            emergencyPlanDashboardBtn.ForeColor = Color.FromArgb(242, 247, 255);
            inventoryDashboardBtn.ForeColor = Color.FromArgb(242, 247, 255);
            calendarTrackerDashboardBtn.ForeColor = Color.FromArgb(242, 247, 255);
            auditLogsBtn.ForeColor = Color.FromArgb(242, 247, 255);
        }

        private void HandleHomeNavigation(HomePage.HomeNavigateTarget target)
        {
            switch (target)
            {
                case HomePage.HomeNavigateTarget.CalendarOrTasks:
                    CalendarTrackerDashboard_Click(calendarTrackerDashboardBtn, EventArgs.Empty);
                    break;

                case HomePage.HomeNavigateTarget.AuditLogs:
                    AuditLogs_Click(auditLogsBtn, EventArgs.Empty);
                    break;
            }
        }
        public int CurrentNurseId { get; set; }
        private void HomePage_Click(object sender, EventArgs e)
        {
            var homePage = new HomePage(CurrentNurseId);
            LoadPage(homePage);
            SetActiveSidebarButton(homePageBtn);
        }

        private void EHRDashboard_Click(object sender, EventArgs e)
        {
            EHRBoard eHRBoard = new EHRBoard();
            LoadPage(eHRBoard);
            SetActiveSidebarButton(eHRDashboardBtn);
        }

        private void OPRDashboard_Click(object sender, EventArgs e)
        {
            OPRBoard oPRBoard = new OPRBoard();
            LoadPage(oPRBoard);
            SetActiveSidebarButton(oPRDashboardBtn);
        }

        private void EmergencyPlanDashboard_Click(object sender, EventArgs e)
        {
            EmergencyPlanBoard emergencyPlanBoard = new EmergencyPlanBoard();
            LoadPage(emergencyPlanBoard);
            SetActiveSidebarButton(emergencyPlanDashboardBtn);
        }

        private void InventoryDashboard_Click(object sender, EventArgs e)
        {
            InventoryBoard inventoryBoard = new InventoryBoard();
            LoadPage(inventoryBoard);
            SetActiveSidebarButton(inventoryDashboardBtn);
        }

        private void CalendarTrackerDashboard_Click(object sender, EventArgs e)
        {
            var calendarBoard = new CalendarTrackerBoard(CurrentNurseId);
            LoadPage(calendarBoard);
            SetActiveSidebarButton(calendarTrackerDashboardBtn);
        }

        private void AuditLogs_Click(object sender, EventArgs e)
        {
            AuditLogBoard auditLogsBoard = new AuditLogBoard();
            LoadPage(auditLogsBoard);
            SetActiveSidebarButton(auditLogsBtn);
        }

        public bool LoggingOut { get; private set; }
        private void LogOut_Click(object sender, EventArgs e)
        {
            LoggingOut = true;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}