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
            RoundButtons.RoundButton(dashBoardBtn, 25);

            usernameTextBox.Text = "Username";
            passwordTextBox.Text = "Password";

            usernameTextBox.TabStop = false;
            passwordTextBox.TabStop = false;

            this.usernameTextBox.Leave += new EventHandler(usernameTextBox_Leave);
            this.usernameTextBox.Enter += new EventHandler(usernameTextBox_Enter);

            this.usernameTextBox.KeyDown += new KeyEventHandler(usernameTextBox_KeyPress);
            this.passwordTextBox.KeyDown += new KeyEventHandler(passwordTextBox_Keydown);

            this.passwordTextBox.Leave += new EventHandler(passwordTextBox_Leave);
            this.passwordTextBox.Enter += new EventHandler(passwordTextBox_Enter);

            this.passwordTextBox.TextChanged += new EventHandler(passwordTextBox_TextChanged);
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
            
            foreach (Form form in Application.OpenForms)
            {
                if (form is Dashboard)
                {
                    form.BringToFront();

                    if (account.Authenticate())
                    {
                        form.Show();
                        this.Hide();
                    }

                    else
                    {
                        falseInputsLabel.Text = "Invalid username or password. first";
                    }
                    return;
                }
            }

            if (account.Authenticate())
            {
                showForm();
            }

            else
            {
                falseInputsLabel.Text = "Invalid username or password. last";
            }
        }

        private void showForm()
        {
            Dashboard dashBoard = new Dashboard();
            this.Hide();
            dashBoard.Show();
        }

        private void initialLoad(object sender, EventArgs e)
        {
            this.ActiveControl = null;
        }

        private void usernameTextBox_Enter(object sender, EventArgs e)
        {
            if (usernameTextBox.Text == "Username")
            {
                usernameTextBox.Text = "";
                usernameTextBox.ForeColor = Color.Black;
                falseInputsLabel.Text = "";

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

        private void passwordTextBox_Enter(object sender, EventArgs e)
        {
            if (passwordTextBox.Text == "Password")
            {
                passwordTextBox.Text = "";
                passwordTextBox.ForeColor = Color.Black;
                passwordTextBox.PasswordChar = '*';
                falseInputsLabel.Text = "";
            }
        }

        private void passwordTextBox_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(passwordTextBox.Text))
            {
                passwordTextBox.Text = "Password";
                passwordTextBox.ForeColor = Color.Gray;
                passwordTextBox.PasswordChar = '\0';
            }
        }

        private void passwordTextBox_Keydown(object sender, KeyEventArgs e)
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
            txtUsername = usernameTextBox.Text;
            txtPassword = passwordTextBox.Text;

            account = new Account(txtUsername, txtPassword);
            if (e.KeyCode == Keys.Enter)
            {
                if(string.IsNullOrWhiteSpace(usernameTextBox.Text) || (account.Authenticate()))
                {
                    usernameTextBox.Focus();
                    falseInputsLabel.Text = "Please enter correct username.";
                }
                else
                {
                    passwordTextBox.Focus();
                }

                e.SuppressKeyPress = true;
            }
        }
    }
}
