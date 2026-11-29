using BanaagClinicManagement.Form_Designs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BanaagClinicManagement
{
    public partial class LogIn : Form
    {
        public LogIn()
        {
            InitializeComponent();
            RoundButtons.RoundButton(btnBack, 40);
        }

        private void LandingpageBtn(object sender, EventArgs e)
        {
            LandingPage landingPage = new LandingPage();
            this.Hide();
            landingPage.Show();
        }

        private void DashboardBtn(object sender, EventArgs e)
        {
            Dashboard dashBoard = new Dashboard();
            this.Hide();
            dashBoard.Show();
        }
    }
}
