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
            RoundButtons.RoundButton(btnNurse, 17);
            RoundButtons.RoundButton(btnStudent, 17);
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

        private void LandingPage_Load(object sender, EventArgs e)
        {

        }
    }
}
