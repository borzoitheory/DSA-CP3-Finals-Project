using BanaagClinicManagement.Menus;
using BanaagClinicManagement.Menus.Setting;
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
            DashboardButtons.ButtonStyle(adminName);
            DashboardButtons.ButtonStyle(eHRDashboard);
            DashboardButtons.ButtonStyle(oPRDashboard);
            DashboardButtons.ButtonStyle(emergencyPlanDashboard);
            DashboardButtons.ButtonStyle(inventoryDashboard);
            DashboardButtons.ButtonStyle(calendarTrackerDashboard);
            DashboardButtons.ButtonStyle(settings);
            DashboardButtons.ButtonStyle(helpAndSupport);
            DashboardButtons.ButtonStyle(logOut);

            RoundButtons.CurvedButtonOnLeft(adminName, 20);
            RoundButtons.CurvedButtonOnLeft(eHRDashboard, 20);
            RoundButtons.CurvedButtonOnLeft(oPRDashboard, 20);
            RoundButtons.CurvedButtonOnLeft(emergencyPlanDashboard, 20);
            RoundButtons.CurvedButtonOnLeft(inventoryDashboard, 20);
            RoundButtons.CurvedButtonOnLeft(calendarTrackerDashboard, 20);
            RoundButtons.CurvedButtonOnLeft(settings, 20);
            RoundButtons.CurvedButtonOnLeft(helpAndSupport, 20);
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

        public void ResetButtonColors()
        {
            adminName.BackColor = Color.FromArgb(6, 32, 43);
            eHRDashboard.BackColor = Color.FromArgb(6, 32, 43);
            oPRDashboard.BackColor = Color.FromArgb(6, 32, 43);
            emergencyPlanDashboard.BackColor = Color.FromArgb(6, 32, 43);
            inventoryDashboard.BackColor = Color.FromArgb(6, 32, 43);
            calendarTrackerDashboard.BackColor = Color.FromArgb(6, 32, 43);
            settings.BackColor = Color.FromArgb(6, 32, 43);
            helpAndSupport.BackColor = Color.FromArgb(6, 32, 43);

            adminName.ForeColor = Color.FromArgb(242, 247, 255);
            eHRDashboard.ForeColor = Color.FromArgb(242, 247, 255);
            oPRDashboard.ForeColor = Color.FromArgb(242, 247, 255);
            emergencyPlanDashboard.ForeColor = Color.FromArgb(242, 247, 255);
            inventoryDashboard.ForeColor = Color.FromArgb(242, 247, 255);
            calendarTrackerDashboard.ForeColor = Color.FromArgb(242, 247, 255);
            settings.ForeColor = Color.FromArgb(242, 247, 255);
            helpAndSupport.ForeColor = Color.FromArgb(242, 247, 255);
        }

        private void HomePage_Click(object sender, EventArgs e)
        {
            HomePage adminBoard = new HomePage();
            LoadPage(adminBoard);
            ResetButtonColors();
            adminName.BackColor = Color.FromArgb(242, 247, 255);
            adminName.ForeColor = Color.FromArgb(6, 32, 43);
        }

        private void EHRDashboard_Click(object sender, EventArgs e)
        {
            EHRBoard eHRBoard = new EHRBoard();
            LoadPage(eHRBoard);
            ResetButtonColors();
            eHRDashboard.BackColor = Color.FromArgb(242, 247, 255);
            eHRDashboard.ForeColor = Color.FromArgb(6, 32, 43);

        }

        private void OPRDashboard_Click(object sender, EventArgs e)
        {
            OPRBoard oPRBoard = new OPRBoard();
            LoadPage(oPRBoard);
            ResetButtonColors();
            oPRDashboard.BackColor = Color.FromArgb(242, 247, 255);
            oPRDashboard.ForeColor = Color.FromArgb(6, 32, 43);
        }

        private void EmergencyPlanDashboard_Click(object sender, EventArgs e)
        {
            EmergencyPlanBoard emergencyPlanBoard = new EmergencyPlanBoard();
            LoadPage(emergencyPlanBoard);
            ResetButtonColors();
            emergencyPlanDashboard.BackColor = Color.FromArgb(242, 247, 255);
            emergencyPlanDashboard.ForeColor = Color.FromArgb(6, 32, 43);
        }

        private void InventoryDashboard_Click(object sender, EventArgs e)
        {
            InventoryBoard inventoryBoard = new InventoryBoard();
            LoadPage(inventoryBoard);
            ResetButtonColors();
            inventoryDashboard.BackColor = Color.FromArgb(242, 247, 255);
            inventoryDashboard.ForeColor = Color.FromArgb(6, 32, 43);
        }

        private void CalendarTrackerDashboard_Click(object sender, EventArgs e)
        {
            CalendarTrackerBoard calendarTrackerBoard = new CalendarTrackerBoard();
            LoadPage(calendarTrackerBoard);
            ResetButtonColors();
            calendarTrackerDashboard.BackColor = Color.FromArgb(242, 247, 255);
            calendarTrackerDashboard.ForeColor = Color.FromArgb(6, 32, 43);
        }

        private void DashboardSettings(object sender, EventArgs e)
        {
            Settings settingsBoard = new Settings();
            LoadPage(settingsBoard);
            ResetButtonColors();
            settings.BackColor = Color.FromArgb(242, 247, 255);
            settings.ForeColor = Color.FromArgb(6, 32, 43);
        }
        private void HelpAndSupport_Click(object sender, EventArgs e)
        {
            Help___Support helpAndSupportBoard = new Help___Support();
            LoadPage(helpAndSupportBoard);
            ResetButtonColors();
            helpAndSupport.BackColor = Color.FromArgb(242, 247, 255);
            helpAndSupport.ForeColor = Color.FromArgb(6, 32, 43);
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
