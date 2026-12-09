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

            flowLayoutPanel1.AutoScroll = false;
            flowLayoutPanel2.AutoScroll = false;

            flowLayoutPanel1.AutoSize = true;
            flowLayoutPanel2.AutoSize = true;

            flowLayoutPanel1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowLayoutPanel2.AutoSizeMode = AutoSizeMode.GrowAndShrink;

            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel2.FlowDirection = FlowDirection.TopDown;

            flowLayoutPanel1.WrapContents = true;
            flowLayoutPanel2.WrapContents = true;


            RoundCards.RoundCard(enrolledStudentsLabelWidget, 30);
            RoundCards.RoundCard(loggedStudentsLabelWidget, 30);
            RoundCards.RoundCard(tasksLabelWidget, 30);
            RoundCards.RoundCard(dataTablePanel, 30);
            RoundCards.RoundCard(panelForTaskPreview1, 30);
            RoundCards.RoundCard(panelForTaskPreview2, 30);
            RoundCards.RoundCard(panelForEventPreview1, 30);
            RoundCards.RoundCard(panelForEventPreview2, 30);
            RoundCards.RoundCard(panelForActivityPreview1, 30);
            RoundCards.RoundCard(panelForActivityPreview2, 30);
            RoundCards.RoundCard(panelForStudentLogPreview1, 30);
            RoundCards.RoundCard(panelForStudentLogPreview2, 30);
            RoundCards.RoundCard(panel1, 30);
            RoundCards.RoundCard(panel5, 30);
            RoundCards.RoundCard(panel4, 30);
            RoundCards.RoundCard(panel6, 30);
        }
    }
}
