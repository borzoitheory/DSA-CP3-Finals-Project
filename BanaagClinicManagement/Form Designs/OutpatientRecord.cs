using BanaagClinicManagement.Menus;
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
            RoundButtons.RoundButton(btnBack, 45);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            OPRBoard opr = new OPRBoard();
            opr.ResumeLayout();
        }
    }
}
