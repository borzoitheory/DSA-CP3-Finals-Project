using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BanaagClinicManagement
{
    public class DashboardButtons
    {
        public static void ButtonStyle(System.Windows.Forms.Button button)
        {
            button.Dock = System.Windows.Forms.DockStyle.None;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 60, 80); 
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 50, 70);
            button.BackColor = Color.FromArgb(6, 32, 43);
            button.ForeColor = Color.White;
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Cursor = Cursors.Hand;
        }
    }
}
