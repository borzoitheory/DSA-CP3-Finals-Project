using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BanaagClinicManagement.Menus
{
    public partial class EmergencyPlanBoard : UserControl
    {
        public EmergencyPlanBoard()
        {
            InitializeComponent();
        }

        private void dtvEmergencyPlan_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            string rowNumber = (e.RowIndex + 1).ToString();
            using (SolidBrush brush = new SolidBrush(Color.Black))
            {
                e.Graphics.DrawString(
                    rowNumber,
                    this.Font,
                    brush,
                    e.RowBounds.Left + 10,
                    e.RowBounds.Top + 4
                );
            }
        }
    }
}
