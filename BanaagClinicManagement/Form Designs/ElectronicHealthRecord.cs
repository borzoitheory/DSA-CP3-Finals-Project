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
    public partial class ElectronicHealthRecord : Form
    {
        public ElectronicHealthRecord()
        {
            InitializeComponent();
            RoundButtons.RoundButton(btnBack, 40);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            LandingPage landingPage = new LandingPage();
            this.Hide();
            landingPage.Show();

        }

        private void label22_Click(object sender, EventArgs e)
        {

        }

        private void textBox10_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
