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

            usernameTextBox.Enter += new EventHandler(usernameTextBox_Enter);
            usernameTextBox.Leave += new EventHandler(usernameTextBox_Leave);
            usernameTextBox.KeyDown += usernameTextBox_KeyPress;
            passwordTextBox.KeyDown += passwordTextBox_KeyPress;
            this.usernameTextBox.KeyDown += new KeyEventHandler(usernameTextBox_KeyPress);
            this.passwordTextBox.KeyDown += new KeyEventHandler(passwordTextBox_KeyPress);
            passwordTextBox.TextChanged += new EventHandler(passwordTextBox_TextChanged);
        }

        private void LandingpageBtn(object sender, EventArgs e)
        {
            LandingPage landingPage = new LandingPage();
            this.Hide();
            landingPage.Show();
        }

        private void DashboardBtn(object sender, EventArgs e)
        {
            txtUsername = usernameTextBox.Text;
            txtPassword = passwordTextBox.Text;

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

        private void usernameTextBox_Enter(object sender, EventArgs e)
        {
            if (usernameTextBox.Text == "Username")
            {
                usernameTextBox.Text = "";
                usernameTextBox.ForeColor = Color.Black;
            }
        }

        private void usernameTextBox_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(usernameTextBox.Text))
            {
                usernameTextBox.Text = "Username";
                usernameTextBox.ForeColor = Color.Gray;
            }
        }

        private void passwordTextBox_KeyPress(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                DashboardBtn(sender, e);
                e.SuppressKeyPress = true; 
            }
        }

        private void passwordTextBox_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(passwordTextBox.Text))
            {
                passwordTextBox.PasswordChar = '*';
            }
            else
            {
                passwordTextBox.PasswordChar = '\0';
            }
        }  
        private void usernameTextBox_KeyPress(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                passwordTextBox.Focus();
                e.SuppressKeyPress = true; // Prevent the beep sound when pressing Enter
            }
        }
    }
}
