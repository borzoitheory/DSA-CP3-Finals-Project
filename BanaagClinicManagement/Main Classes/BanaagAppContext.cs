using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BanaagClinicManagement.Form_Designs;

namespace BanaagClinicManagement.Main_Classes
{
    //This is a navigation or flow of the Application. It handles the flow of the application and the forms that are displayed to the user.
    public class BanaagAppContext : ApplicationContext
    {
        public BanaagAppContext()
        {
            /**
            initial starting form, similar to Application.Run(new LandingPage()); but it was used to handle other forms to lessen the work in each 
            file of the Main forms.
             **/
            ShowLandingPage();
        }

        // These methods are for presenting the LandingPage form, and controls the navigation for it to be disposed nang maayos, para walng running na nakahidden pala.

        public void ShowLandingPage()
        {
            var landingPage = new LandingPage();
            landingPage.FormClosed += (_, _) =>
            {
                switch (landingPage.SelectedAction)
                {
                    case LandingPage.LandingAction.GoToLogIn:
                        ShowLogIn();
                        break;
                    case LandingPage.LandingAction.GoToStudentEHR:
                        ShowStudentEHR();
                        break;
                    default:
                        ExitThread();
                        break;
                }
            };
            landingPage.Show();
        }

        public void ShowLogIn()
        {
            var logIn = new LogIn();
            logIn.FormClosed += (s, args) =>
            {
                switch (logIn.NextAction)
                {
                    case LogIn.LogInAction.GoToDashboard:
                        ShowDashboard();
                        break;
                    case LogIn.LogInAction.GoToLandingPage:
                        ShowLandingPage();
                        break;
                    default:
                        ExitThread();
                        break;
                }
            };
            logIn.Show();
        }

        public void ShowDashboard()
        {
            var dashboard = new Dashboard();
            dashboard.FormClosed += (s, args) =>
            {
                if (dashboard.DialogResult == DialogResult.OK)
                {
                    dashboard.Show();
                }

                if (dashboard.LoggingOut) // Additional logic para magkaron ng Log out option.
                {
                    ShowLandingPage();
                }
                else
                {
                    ExitThread();
                }
            };
            dashboard.Show();
        }
        
        public void ShowStudentEHR()
        {
            var studentEHR = new ElectronicHealthRecord();
            studentEHR.FormClosed += (s, args) =>
            {
                if (studentEHR.DialogResult == DialogResult.OK)
                {
                    studentEHR.Show();
                }
                if (studentEHR.goingBack)
                {
                    ShowLandingPage();
                }
                else
                {
                    ExitThread();
                }
            };
            studentEHR.Show();
        }

        public void ShowOutpatientRecord()
        {
            var oPRBoard = new OutpatientRecord();
            oPRBoard.FormClosed += (s, args) =>
            {
                if (oPRBoard.DialogResult == DialogResult.OK)
                {
                    oPRBoard.Show();
                }
                if (oPRBoard.goingBack)
                {
                    ShowDashboard();
                }
                else
                {
                    ExitThread();
                }
            };
            oPRBoard.Show();
        }

    }
}
