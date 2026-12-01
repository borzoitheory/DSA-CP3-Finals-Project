using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;
using BanaagClinicManagement.UI_Classes;

namespace BanaagClinicManagement.Menus
{
    public partial class CalendarTrackerBoard : UserControl
    {
        Label[,] calendarLabels;
        Panel [,] calendarWidgets;
        public CalendarTrackerBoard()
        {
            InitializeComponent();

            calendarLabels = new Label[,]
            {
            { sunday1, monday1, tuesday1, wednesday1, thursday1, friday1, saturday1 },
            { sunday2, monday2, tuesday2, wednesday2, thursday2, friday2, saturday2 },
            { sunday3, monday3, tuesday3, wednesday3, thursday3, friday3, saturday3 },
            { sunday4, monday4, tuesday4, wednesday4, thursday4, friday4, saturday4 },
            { sunday5, monday5, tuesday5, wednesday5, thursday5, friday5, saturday5 },
            { sunday6, monday6, tuesday6, wednesday6, thursday6, friday6, saturday6 }
             };


            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.AutoSize = true;
            flowLayoutPanel1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.WrapContents = true;
            RoundButtons.RoundButton(backMonth, 20);
            RoundButtons.RoundButton(forwardMonth, 20);
            RoundButtons.RoundButton(addEventBtn, 20);

            calendarWidgets = new Panel [,]
            {
            { date1, date2, date3, date4, date5, date6, date7 },
            { date8, date9, date10, date11, date12, date13, date14 },
            { date15, date16, date17, date18, date19, date20, date21 },
            { date22, date23, date24, date25, date26, date27, date28 },
            { date29, date30, date31, date32, date33, date34, date35 },
            { date36, date37, null, null, null, null, null }
            };

            foreach (Panel panel in calendarWidgets)
            {
                if (panel != null)
                {
                    RoundCards.RoundCard(panel, 20);
                }
            }

            SetDate(DateTime.Today);
        }

        public void SetDate(DateTime selectedDate)
        {
            lblMonthYear.Text = selectedDate.ToString("MMMM yyyy");

            foreach (Label lbl in calendarLabels)
            {
                lbl.Text = "";
            }

            // Get first day of selected month
            DateTime firstDay = new DateTime(
                selectedDate.Year,
                selectedDate.Month,
                1
            );

            // Get the starting column (Sunday = 0)
            int startColumn = (int) firstDay.DayOfWeek;

            // Get number of days in selected month
            int daysInMonth = DateTime.DaysInMonth(
                selectedDate.Year,
                selectedDate.Month
            );

            // Populate calendar
            for (int day = 1; day <= daysInMonth; day++)
            {
                int position = startColumn + day - 1;

                int row = position / 7;
                int column = position % 7;

                calendarLabels[row, column].Text = day.ToString();

                DateTime currentDate = new DateTime(
                selectedDate.Year,
                selectedDate.Month,
                day
                 );

                if (currentDate.Date == DateTime.Today)
                {
                    calendarLabels[row, column].ForeColor = Color.White;
                    calendarLabels[row, column].BackColor =
                        Color.FromArgb(57, 127, 168);
                }
                else
                {
                    calendarLabels[row, column].ForeColor = Color.Black;
                    calendarLabels[row, column].BackColor = Color.White;
                }
            }

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            SetDate(dateTimePicker1.Value);

        }


        private void backMonth_Click(object sender, EventArgs e)
        {
            dateTimePicker1.Value = dateTimePicker1.Value.AddMonths(-1);
        }

        private void forwardMonth_Click(object sender, EventArgs e)
        {
            dateTimePicker1.Value = dateTimePicker1.Value.AddMonths(1);
        }
    }
}
