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
        }
        private void LoadPage(UserControl page)
        {
            mainPanel.Controls.Clear();
            page.Dock = DockStyle.Fill;
            mainPanel.Controls.Add(page);
        }

        public void ResetButtonColors()
        {
            adminName.BackColor = Color.FromArgb(24, 59, 86);
            eHRDashboard.BackColor = Color.FromArgb(24, 59, 86);
            oPRDashboard.BackColor = Color.FromArgb(24, 59, 86);
            emergencyPlanDashboard.BackColor = Color.FromArgb(24, 59, 86);
            inventoryDashboard.BackColor = Color.FromArgb(24, 59, 86);
            calendarTrackerDashboard.BackColor = Color.FromArgb(24, 59, 86);
            settings.BackColor = Color.FromArgb(24, 59, 86);
            helpAndSupport.BackColor = Color.FromArgb(24, 59, 86);
        }

        private void AdminName_Click(object sender, EventArgs e)
        {
            HomePage adminBoard = new HomePage();
            LoadPage(adminBoard);
            ResetButtonColors();
            adminName.BackColor = Color.FromArgb(57, 127, 168);

            if (mainPanel.Controls.Count > 0)
            {
                foreach (Control control in mainPanel.Controls)
                {
                    if (control is UserControl userControl && userControl != adminBoard)
                    {
                        userControl.Dispose();
                    }
                }
            }
        }

        private void eHRDashboard_Click(object sender, EventArgs e)
        {
            EHRBoard eHRBoard = new EHRBoard();
            LoadPage(eHRBoard);
            ResetButtonColors();
            eHRDashboard.BackColor = Color.FromArgb(57, 127, 168);

        }

        private void oPRDashboard_Click(object sender, EventArgs e)
        {
            OPRBoard oPRBoard = new OPRBoard();
            LoadPage(oPRBoard);
            ResetButtonColors();
            oPRDashboard.BackColor = Color.FromArgb(57, 127, 168);
        }

        private void emergencyPlanDashboard_Click(object sender, EventArgs e)
        {
            EmergencyPlanBoard emergencyPlanBoard = new EmergencyPlanBoard();
            LoadPage(emergencyPlanBoard);
            ResetButtonColors();
            emergencyPlanDashboard.BackColor = Color.FromArgb(57, 127, 168);
        }

        private void inventoryDashboard_Click(object sender, EventArgs e)
        {
            InventoryBoard inventoryBoard = new InventoryBoard();
            LoadPage(inventoryBoard);
            ResetButtonColors();
            inventoryDashboard.BackColor = Color.FromArgb(57, 127, 168);
        }

        private void calendarTrackerDashboard_Click(object sender, EventArgs e)
        {
            CalendarTrackerBoard calendarTrackerBoard = new CalendarTrackerBoard();
            LoadPage(calendarTrackerBoard);
            ResetButtonColors();
            calendarTrackerDashboard.BackColor = Color.FromArgb(57, 127, 168);
        }

        private void dashboardSettings(object sender, EventArgs e)
        {
            Settings settingsBoard = new Settings();
            LoadPage(settingsBoard);
            ResetButtonColors();
            settings.BackColor = Color.FromArgb(57, 127, 168);
        }
        private void helpAndSupport_Click(object sender, EventArgs e)
        {
            Help___Support helpAndSupportBoard = new Help___Support();
            LoadPage(helpAndSupportBoard);
            ResetButtonColors();
            helpAndSupport.BackColor = Color.FromArgb(57, 127, 168);
        }

        private void logOut_Click(object sender, EventArgs e)
        {
            LandingPage landingPage = new LandingPage();
            this.Hide();
            landingPage.Show();
        }
    }
}
