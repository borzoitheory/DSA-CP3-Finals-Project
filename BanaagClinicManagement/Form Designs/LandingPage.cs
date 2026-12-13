using BanaagClinicManagement.DatabaseSyst.AppDbContextClasses;
using BanaagClinicManagement.UI_Classes;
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
            RoundCards.RoundCardPB(pictureBox6, 10);
            RoundButtons.RoundButton(button1, 15);
            this.Resize += new EventHandler(Form1_Resize);
        }


        // Inside LandingPage.cs
        public enum LandingAction { None, GoToLogIn, GoToStudentEHR }
        public LandingAction SelectedAction { get; private set; } = LandingAction.None;

        private void OpenLogIn()
        {
            SelectedAction = LandingAction.GoToLogIn;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void OpenStudentEhr()
        {
            SelectedAction = LandingAction.GoToStudentEHR;
            this.DialogResult = DialogResult.Yes;
            this.Close();
        }

        //private void panel6_Paint_1(object sender, PaintEventArgs e) => OpenStudentEhr();
        private void nursePictureBox_Click(object sender, EventArgs e) => OpenLogIn();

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

        private void button1_Click(object sender, EventArgs e) => OpenStudentEhr();
    }
}
