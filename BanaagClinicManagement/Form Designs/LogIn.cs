using BanaagClinicManagement.Form_Designs;
using BanaagClinicManagement.Main_Classes;
using BanaagClinicManagement.Main_Classes.For_Account;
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
        Account account;
        AuthenticationService authenticationService;
        private string txtUsername, txtPassword;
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
            txtUsername = textBox1.Text;
            txtPassword = textBox2.Text;

            account = new Account(txtUsername, txtPassword);

            if (account.Authenticate())
            {
                Dashboard dashBoard = new Dashboard();
                this.Hide();
                dashBoard.Show();
            }
            else
            {
                MessageBox.Show("Invalid username or password. Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
