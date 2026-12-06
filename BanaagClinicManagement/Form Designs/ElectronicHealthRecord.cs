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
        public bool goingBack { get; private set; }
        private void btnBack_Click(object sender, EventArgs e)
        {
            goingBack = true;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}

