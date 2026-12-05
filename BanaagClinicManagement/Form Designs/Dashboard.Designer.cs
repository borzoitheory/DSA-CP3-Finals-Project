namespace BanaagClinicManagement.Form_Designs
{
    partial class Dashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Dashboard));
            sideBarPanel = new Panel();
            label1 = new Label();
            logOut = new Button();
            adminName = new Button();
            helpAndSupport = new Button();
            label2 = new Label();
            settings = new Button();
            calendarTrackerDashboard = new Button();
            inventoryDashboard = new Button();
            emergencyPlanDashboard = new Button();
            oPRDashboard = new Button();
            eHRDashboard = new Button();
            mainPanel = new Panel();
            homePage1 = new BanaagClinicManagement.Menus.HomePage();
            sideBarPanel.SuspendLayout();
            mainPanel.SuspendLayout();
            SuspendLayout();
            // 
            // sideBarPanel
            // 
            sideBarPanel.BackColor = Color.FromArgb(6, 32, 43);
            sideBarPanel.Controls.Add(label1);
            sideBarPanel.Controls.Add(logOut);
            sideBarPanel.Controls.Add(adminName);
            sideBarPanel.Controls.Add(helpAndSupport);
            sideBarPanel.Controls.Add(label2);
            sideBarPanel.Controls.Add(settings);
            sideBarPanel.Controls.Add(calendarTrackerDashboard);
            sideBarPanel.Controls.Add(inventoryDashboard);
            sideBarPanel.Controls.Add(emergencyPlanDashboard);
            sideBarPanel.Controls.Add(oPRDashboard);
            sideBarPanel.Controls.Add(eHRDashboard);
            sideBarPanel.Dock = DockStyle.Left;
            sideBarPanel.Location = new Point(0, 0);
            sideBarPanel.Margin = new Padding(4, 3, 4, 3);
            sideBarPanel.Name = "sideBarPanel";
            sideBarPanel.Size = new Size(299, 899);
            sideBarPanel.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Montserrat Medium", 8.249999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(19, 175);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(38, 15);
            label1.TabIndex = 9;
            label1.Text = "MAIN";
            // 
            // logOut
            // 
            logOut.FlatStyle = FlatStyle.Popup;
            logOut.Font = new Font("Montserrat", 8.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            logOut.ForeColor = Color.White;
            logOut.Location = new Point(28, 618);
            logOut.Margin = new Padding(6, 6, 6, 6);
            logOut.Name = "logOut";
            logOut.Size = new Size(271, 55);
            logOut.TabIndex = 8;
            logOut.Text = "Log Out";
            logOut.TextAlign = ContentAlignment.MiddleLeft;
            logOut.UseVisualStyleBackColor = true;
            logOut.Click += LogOut_Click;
            // 
            // adminName
            // 
            adminName.FlatStyle = FlatStyle.Popup;
            adminName.Font = new Font("Montserrat ExtraBold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            adminName.ForeColor = Color.White;
            adminName.Location = new Point(28, 83);
            adminName.Margin = new Padding(4, 3, 4, 3);
            adminName.Name = "adminName";
            adminName.Size = new Size(271, 55);
            adminName.TabIndex = 0;
            adminName.Text = "Home Page";
            adminName.TextAlign = ContentAlignment.MiddleLeft;
            adminName.UseVisualStyleBackColor = true;
            adminName.Click += HomePage_Click;
            // 
            // helpAndSupport
            // 
            helpAndSupport.FlatStyle = FlatStyle.Popup;
            helpAndSupport.Font = new Font("Montserrat", 8.5F, FontStyle.Bold);
            helpAndSupport.ForeColor = Color.White;
            helpAndSupport.Location = new Point(28, 563);
            helpAndSupport.Margin = new Padding(6, 6, 6, 6);
            helpAndSupport.Name = "helpAndSupport";
            helpAndSupport.Size = new Size(271, 55);
            helpAndSupport.TabIndex = 7;
            helpAndSupport.Text = "Help & Support";
            helpAndSupport.TextAlign = ContentAlignment.MiddleLeft;
            helpAndSupport.UseVisualStyleBackColor = true;
            helpAndSupport.Click += HelpAndSupport_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Montserrat Medium", 8.249999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(19, 489);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(60, 15);
            label2.TabIndex = 7;
            label2.Text = "SETTINGS";
            // 
            // settings
            // 
            settings.FlatStyle = FlatStyle.Popup;
            settings.Font = new Font("Montserrat", 8.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            settings.ForeColor = Color.White;
            settings.Location = new Point(28, 508);
            settings.Margin = new Padding(6, 6, 6, 6);
            settings.Name = "settings";
            settings.Size = new Size(271, 55);
            settings.TabIndex = 6;
            settings.Text = "Settings";
            settings.TextAlign = ContentAlignment.MiddleLeft;
            settings.UseVisualStyleBackColor = true;
            settings.Click += DashboardSettings;
            // 
            // calendarTrackerDashboard
            // 
            calendarTrackerDashboard.FlatStyle = FlatStyle.Popup;
            calendarTrackerDashboard.Font = new Font("Montserrat", 8.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            calendarTrackerDashboard.ForeColor = Color.White;
            calendarTrackerDashboard.Location = new Point(28, 415);
            calendarTrackerDashboard.Margin = new Padding(6, 6, 6, 6);
            calendarTrackerDashboard.Name = "calendarTrackerDashboard";
            calendarTrackerDashboard.Size = new Size(271, 55);
            calendarTrackerDashboard.TabIndex = 5;
            calendarTrackerDashboard.Text = "Calendar";
            calendarTrackerDashboard.TextAlign = ContentAlignment.MiddleLeft;
            calendarTrackerDashboard.UseVisualStyleBackColor = true;
            calendarTrackerDashboard.Click += CalendarTrackerDashboard_Click;
            // 
            // inventoryDashboard
            // 
            inventoryDashboard.FlatStyle = FlatStyle.Popup;
            inventoryDashboard.Font = new Font("Montserrat", 8.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            inventoryDashboard.ForeColor = Color.White;
            inventoryDashboard.Location = new Point(28, 360);
            inventoryDashboard.Margin = new Padding(6, 6, 6, 6);
            inventoryDashboard.Name = "inventoryDashboard";
            inventoryDashboard.Size = new Size(271, 55);
            inventoryDashboard.TabIndex = 4;
            inventoryDashboard.Text = "Inventory";
            inventoryDashboard.TextAlign = ContentAlignment.MiddleLeft;
            inventoryDashboard.UseVisualStyleBackColor = true;
            inventoryDashboard.Click += InventoryDashboard_Click;
            // 
            // emergencyPlanDashboard
            // 
            emergencyPlanDashboard.FlatStyle = FlatStyle.Popup;
            emergencyPlanDashboard.Font = new Font("Montserrat", 8.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            emergencyPlanDashboard.ForeColor = Color.White;
            emergencyPlanDashboard.Location = new Point(28, 305);
            emergencyPlanDashboard.Margin = new Padding(6, 6, 6, 6);
            emergencyPlanDashboard.Name = "emergencyPlanDashboard";
            emergencyPlanDashboard.Size = new Size(271, 55);
            emergencyPlanDashboard.TabIndex = 3;
            emergencyPlanDashboard.Text = "Emergency Plans";
            emergencyPlanDashboard.TextAlign = ContentAlignment.MiddleLeft;
            emergencyPlanDashboard.UseVisualStyleBackColor = true;
            emergencyPlanDashboard.Click += EmergencyPlanDashboard_Click;
            // 
            // oPRDashboard
            // 
            oPRDashboard.FlatStyle = FlatStyle.Popup;
            oPRDashboard.Font = new Font("Montserrat", 8.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            oPRDashboard.ForeColor = Color.White;
            oPRDashboard.Location = new Point(28, 249);
            oPRDashboard.Margin = new Padding(6, 6, 6, 6);
            oPRDashboard.Name = "oPRDashboard";
            oPRDashboard.Size = new Size(271, 55);
            oPRDashboard.TabIndex = 2;
            oPRDashboard.Text = "Out Patient Records";
            oPRDashboard.TextAlign = ContentAlignment.MiddleLeft;
            oPRDashboard.UseVisualStyleBackColor = true;
            oPRDashboard.Click += OPRDashboard_Click;
            // 
            // eHRDashboard
            // 
            eHRDashboard.FlatStyle = FlatStyle.Popup;
            eHRDashboard.Font = new Font("Montserrat", 8.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            eHRDashboard.ForeColor = Color.White;
            eHRDashboard.Location = new Point(28, 194);
            eHRDashboard.Margin = new Padding(6, 6, 6, 6);
            eHRDashboard.Name = "eHRDashboard";
            eHRDashboard.Size = new Size(271, 55);
            eHRDashboard.TabIndex = 1;
            eHRDashboard.Text = "Electronic Health Records";
            eHRDashboard.TextAlign = ContentAlignment.MiddleLeft;
            eHRDashboard.UseVisualStyleBackColor = false;
            eHRDashboard.Click += EHRDashboard_Click;
            // 
            // mainPanel
            // 
            mainPanel.AutoScroll = true;
            mainPanel.Controls.Add(homePage1);
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.Location = new Point(299, 0);
            mainPanel.Margin = new Padding(4, 3, 4, 3);
            mainPanel.Name = "mainPanel";
            mainPanel.Size = new Size(1416, 899);
            mainPanel.TabIndex = 3;
            // 
            // homePage1
            // 
            homePage1.AutoScroll = true;
            homePage1.BackColor = Color.FromArgb(242, 247, 255);
            homePage1.Location = new Point(0, 0);
            homePage1.Margin = new Padding(5, 3, 5, 3);
            homePage1.Name = "homePage1";
            homePage1.Size = new Size(1409, 899);
            homePage1.TabIndex = 0;
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1715, 899);
            Controls.Add(mainPanel);
            Controls.Add(sideBarPanel);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 3, 4, 3);
            Name = "Dashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dashboard";
            sideBarPanel.ResumeLayout(false);
            sideBarPanel.PerformLayout();
            mainPanel.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel sideBarPanel;
        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.Button eHRDashboard;
        private System.Windows.Forms.Button helpAndSupport;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button settings;
        private System.Windows.Forms.Button calendarTrackerDashboard;
        private System.Windows.Forms.Button inventoryDashboard;
        private System.Windows.Forms.Button emergencyPlanDashboard;
        private System.Windows.Forms.Button oPRDashboard;
        private System.Windows.Forms.Button adminName;
        private System.Windows.Forms.Button logOut;
        private System.Windows.Forms.Label label1;
        private Menus.HomePage homePage1;
    }
}