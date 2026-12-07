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
    public partial class OutpatientRecord : Form
    {
        public OutpatientRecord()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            LandingPage landingPage = new LandingPage();
            this.Hide();
            landingPage.Show();
        }

        private void goingBack_Click(object sender, EventArgs e)
        {
            LandingPage landingPage = new LandingPage();
            this.Hide();
            landingPage.Show();
        }
    }
}
