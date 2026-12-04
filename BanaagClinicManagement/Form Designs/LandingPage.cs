using BanaagClinicManagement.DatabaseSyst.AppDbContext;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BanaagClinicManagement
{
    public partial class LandingPage : Form
    {
        public LandingPage()
        {
            InitializeComponent();
            RoundButtons.RoundButton(btnNurse, 30);
            RoundButtons.RoundButton(btnStudent, 30);
            this.Resize += new EventHandler(Form1_Resize);
        }


        private void btnStudent_Click(object sender, EventArgs e)
        {
            ElectronicHealthRecord ehrForm = new ElectronicHealthRecord();
            this.Hide();
            ehrForm.Show();
        }

        private void btnNurse_Click(object sender, EventArgs e)
        {
            LogIn logInForm = new LogIn();
            this.Hide();
            logInForm.Show();
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Maximized)
            {
                // Maximized form
                panel6.Width = this.ClientSize.Width;
                panel6.Height = this.ClientSize.Height;
            }
            else if (this.WindowState == FormWindowState.Normal)
            {
                // Normal form
                panel6.Width = 800;
                panel6.Height = 500;
            }
            else if (this.WindowState == FormWindowState.Minimized)
            {
                // Minimized form
            }
        }

        private async void LandingPage_Load(object sender, EventArgs e)
        {
            try
            {
                using var db = new AppDbContext();
                await db.Database.MigrateAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to load student records: {ex.Message}",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
