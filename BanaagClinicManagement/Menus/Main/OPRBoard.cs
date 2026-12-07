using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static BanaagClinicManagement.LandingPage;
using BanaagClinicManagement.Form_Designs;
using BanaagClinicManagement.Main_Classes;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using BanaagClinicManagement.Menus.Main;

namespace BanaagClinicManagement.Menus
{
    public partial class OPRBoard : UserControl
    {
        public OPRBoard()
        {
            InitializeComponent();
        }
        private OutpatientRecord? _outpatientRecord;

        private void addOPR_Click(object sender, EventArgs e)
        {
            if (_outpatientRecord == null || _outpatientRecord.IsDisposed)
            {
                _outpatientRecord = new OutpatientRecord();
            }

            if (_outpatientRecord.WindowState == FormWindowState.Minimized)
            {
                _outpatientRecord.WindowState = FormWindowState.Normal;
            }

            _outpatientRecord.Show();
            _outpatientRecord.BringToFront();
            _outpatientRecord.Focus();
        }
    }
}
