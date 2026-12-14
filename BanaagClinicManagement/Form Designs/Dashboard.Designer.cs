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
            homePageBtn = new Button();
            label2 = new Label();
            auditLogsBtn = new Button();
            calendarTrackerDashboardBtn = new Button();
            inventoryDashboardBtn = new Button();
            emergencyPlanDashboardBtn = new Button();
            oPRDashboardBtn = new Button();
            eHRDashboardBtn = new Button();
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
            sideBarPanel.Controls.Add(homePageBtn);
            sideBarPanel.Controls.Add(label2);
            sideBarPanel.Controls.Add(auditLogsBtn);
            sideBarPanel.Controls.Add(calendarTrackerDashboardBtn);
            sideBarPanel.Controls.Add(inventoryDashboardBtn);
            sideBarPanel.Controls.Add(emergencyPlanDashboardBtn);
            sideBarPanel.Controls.Add(oPRDashboardBtn);
            sideBarPanel.Controls.Add(eHRDashboardBtn);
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
            label1.Font = new Font("Montserrat Medium", 10F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(19, 175);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(47, 20);
            label1.TabIndex = 9;
            label1.Text = "MAIN";
            // 
            // logOut
            // 
            logOut.FlatStyle = FlatStyle.Popup;
            logOut.Font = new Font("Montserrat", 12F, FontStyle.Bold);
            logOut.ForeColor = Color.White;
            logOut.Location = new Point(32, 592);
            logOut.Margin = new Padding(6);
            logOut.Name = "logOut";
            logOut.Size = new Size(271, 55);
            logOut.TabIndex = 8;
            logOut.Text = "Log Out";
            logOut.TextAlign = ContentAlignment.MiddleLeft;
            logOut.UseVisualStyleBackColor = true;
            logOut.Click += LogOut_Click;
            // 
            // homePageBtn
            // 
            homePageBtn.FlatStyle = FlatStyle.Popup;
            homePageBtn.Font = new Font("Montserrat ExtraBold", 13.25F, FontStyle.Bold);
            homePageBtn.ForeColor = Color.White;
            homePageBtn.Location = new Point(28, 83);
            homePageBtn.Margin = new Padding(4, 3, 4, 3);
            homePageBtn.Name = "homePageBtn";
            homePageBtn.Size = new Size(271, 55);
            homePageBtn.TabIndex = 0;
            homePageBtn.Text = "Home Page";
            homePageBtn.TextAlign = ContentAlignment.MiddleLeft;
            homePageBtn.UseVisualStyleBackColor = true;
            homePageBtn.Click += HomePage_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Montserrat Medium", 10F, FontStyle.Bold);
            label2.ForeColor = Color.White;
            label2.Location = new Point(19, 569);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(78, 20);
            label2.TabIndex = 7;
            label2.Text = "SETTINGS";
            // 
            // auditLogsBtn
            // 
            auditLogsBtn.FlatStyle = FlatStyle.Popup;
            auditLogsBtn.Font = new Font("Montserrat", 12F, FontStyle.Bold);
            auditLogsBtn.ForeColor = Color.White;
            auditLogsBtn.Location = new Point(28, 472);
            auditLogsBtn.Margin = new Padding(6);
            auditLogsBtn.Name = "auditLogsBtn";
            auditLogsBtn.Size = new Size(271, 55);
            auditLogsBtn.TabIndex = 5;
            auditLogsBtn.Text = "Audit Logs";
            auditLogsBtn.TextAlign = ContentAlignment.MiddleLeft;
            auditLogsBtn.UseVisualStyleBackColor = true;
            auditLogsBtn.Click += AuditLogs_Click;
            // 
            // calendarTrackerDashboardBtn
            // 
            calendarTrackerDashboardBtn.FlatStyle = FlatStyle.Popup;
            calendarTrackerDashboardBtn.Font = new Font("Montserrat", 12F, FontStyle.Bold);
            calendarTrackerDashboardBtn.ForeColor = Color.White;
            calendarTrackerDashboardBtn.Location = new Point(28, 415);
            calendarTrackerDashboardBtn.Margin = new Padding(6);
            calendarTrackerDashboardBtn.Name = "calendarTrackerDashboardBtn";
            calendarTrackerDashboardBtn.Size = new Size(271, 55);
            calendarTrackerDashboardBtn.TabIndex = 5;
            calendarTrackerDashboardBtn.Text = "Calendar";
            calendarTrackerDashboardBtn.TextAlign = ContentAlignment.MiddleLeft;
            calendarTrackerDashboardBtn.UseVisualStyleBackColor = true;
            calendarTrackerDashboardBtn.Click += CalendarTrackerDashboard_Click;
            // 
            // inventoryDashboardBtn
            // 
            inventoryDashboardBtn.FlatStyle = FlatStyle.Popup;
            inventoryDashboardBtn.Font = new Font("Montserrat", 12F, FontStyle.Bold);
            inventoryDashboardBtn.ForeColor = Color.White;
            inventoryDashboardBtn.Location = new Point(28, 360);
            inventoryDashboardBtn.Margin = new Padding(6);
            inventoryDashboardBtn.Name = "inventoryDashboardBtn";
            inventoryDashboardBtn.Size = new Size(271, 55);
            inventoryDashboardBtn.TabIndex = 4;
            inventoryDashboardBtn.Text = "Inventory";
            inventoryDashboardBtn.TextAlign = ContentAlignment.MiddleLeft;
            inventoryDashboardBtn.UseVisualStyleBackColor = true;
            inventoryDashboardBtn.Click += InventoryDashboard_Click;
            // 
            // emergencyPlanDashboardBtn
            // 
            emergencyPlanDashboardBtn.FlatStyle = FlatStyle.Popup;
            emergencyPlanDashboardBtn.Font = new Font("Montserrat", 12F, FontStyle.Bold);
            emergencyPlanDashboardBtn.ForeColor = Color.White;
            emergencyPlanDashboardBtn.Location = new Point(28, 305);
            emergencyPlanDashboardBtn.Margin = new Padding(6);
            emergencyPlanDashboardBtn.Name = "emergencyPlanDashboardBtn";
            emergencyPlanDashboardBtn.Size = new Size(271, 55);
            emergencyPlanDashboardBtn.TabIndex = 3;
            emergencyPlanDashboardBtn.Text = "Emergency Plans";
            emergencyPlanDashboardBtn.TextAlign = ContentAlignment.MiddleLeft;
            emergencyPlanDashboardBtn.UseVisualStyleBackColor = true;
            emergencyPlanDashboardBtn.Click += EmergencyPlanDashboard_Click;
            // 
            // oPRDashboardBtn
            // 
            oPRDashboardBtn.FlatStyle = FlatStyle.Popup;
            oPRDashboardBtn.Font = new Font("Montserrat", 12F, FontStyle.Bold);
            oPRDashboardBtn.ForeColor = Color.White;
            oPRDashboardBtn.Location = new Point(28, 249);
            oPRDashboardBtn.Margin = new Padding(6);
            oPRDashboardBtn.Name = "oPRDashboardBtn";
            oPRDashboardBtn.Size = new Size(271, 55);
            oPRDashboardBtn.TabIndex = 2;
            oPRDashboardBtn.Text = "Out Patient Records";
            oPRDashboardBtn.TextAlign = ContentAlignment.MiddleLeft;
            oPRDashboardBtn.UseVisualStyleBackColor = true;
            oPRDashboardBtn.Click += OPRDashboard_Click;
            // 
            // eHRDashboardBtn
            // 
            eHRDashboardBtn.FlatStyle = FlatStyle.Popup;
            eHRDashboardBtn.Font = new Font("Montserrat", 12F, FontStyle.Bold);
            eHRDashboardBtn.ForeColor = Color.White;
            eHRDashboardBtn.Location = new Point(28, 194);
            eHRDashboardBtn.Margin = new Padding(6);
            eHRDashboardBtn.Name = "eHRDashboardBtn";
            eHRDashboardBtn.Size = new Size(271, 55);
            eHRDashboardBtn.TabIndex = 1;
            eHRDashboardBtn.Text = "Electronic Health Records";
            eHRDashboardBtn.TextAlign = ContentAlignment.MiddleLeft;
            eHRDashboardBtn.UseVisualStyleBackColor = false;
            eHRDashboardBtn.Click += EHRDashboard_Click;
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
            homePage1.CurrentUserName = "User";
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
        private System.Windows.Forms.Button eHRDashboardBtn;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button calendarTrackerDashboardBtn;
        private System.Windows.Forms.Button inventoryDashboardBtn;
        private System.Windows.Forms.Button emergencyPlanDashboardBtn;
        private System.Windows.Forms.Button oPRDashboardBtn;
        private System.Windows.Forms.Button homePageBtn;
        private System.Windows.Forms.Button logOut;
        private System.Windows.Forms.Label label1;
        private Menus.HomePage homePage1;
        private Button auditLogsBtn;
    }
}