using BanaagClinicManagement.Menus;
using BanaagClinicManagement.Menus.Setting;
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

        private void AdminName_Click(object sender, EventArgs e)
        {
            AdminBoard adminBoard = new AdminBoard();
            LoadPage(adminBoard);
        }

        private void eHRDashboard_Click(object sender, EventArgs e)
        {
            EHRBoard eHRBoard = new EHRBoard();
            LoadPage(eHRBoard);
        }

        private void oPRDashboard_Click(object sender, EventArgs e)
        {
            OPRBoard oPRBoard = new OPRBoard();
            LoadPage(oPRBoard);
        }

        private void emergencyPlanDashboard_Click(object sender, EventArgs e)
        {
            EmergencyPlanBoard emergencyPlanBoard = new EmergencyPlanBoard();
            LoadPage(emergencyPlanBoard);
        }

        private void inventoryDashboard_Click(object sender, EventArgs e)
        {
            InventoryBoard inventoryBoard = new InventoryBoard();
            LoadPage(inventoryBoard);
        }

        private void calendarTrackerDashboard_Click(object sender, EventArgs e)
        {
            CalendarTrackerBoard calendarTrackerBoard = new CalendarTrackerBoard();
            LoadPage(calendarTrackerBoard);
        }

        private void dashboardSettings(object sender, EventArgs e)
        {
            Settings settingsBoard = new Settings();
            LoadPage(settingsBoard);
        }

        private void logOut_Click(object sender, EventArgs e)
        {
            LandingPage landingPage = new LandingPage();
            this.Hide();
            landingPage.Show();
        }

        private void helpAndSupport_Click(object sender, EventArgs e)
        {
            Help___Support helpAndSupportBoard = new Help___Support();
            LoadPage(helpAndSupportBoard);
        }
    }
}
