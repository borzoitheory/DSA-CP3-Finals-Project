using BanaagClinicManagement.UI_Classes;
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
    public partial class HomePage : UserControl
    {
        public HomePage()
        {
            InitializeComponent();
            RoundCards.RoundCard(widget1, 30);
            RoundCards.RoundCard(widget2, 30);
            RoundCards.RoundCard(widget3, 30);
            RoundCards.RoundCard(DataTable, 30);
            RoundCards.RoundCard(panel2, 30);
        }
    }
}
