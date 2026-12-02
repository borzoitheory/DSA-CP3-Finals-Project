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
            this.sideBarPanel = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.logOut = new System.Windows.Forms.Button();
            this.adminName = new System.Windows.Forms.Button();
            this.helpAndSupport = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.settings = new System.Windows.Forms.Button();
            this.calendarTrackerDashboard = new System.Windows.Forms.Button();
            this.inventoryDashboard = new System.Windows.Forms.Button();
            this.emergencyPlanDashboard = new System.Windows.Forms.Button();
            this.oPRDashboard = new System.Windows.Forms.Button();
            this.eHRDashboard = new System.Windows.Forms.Button();
            this.mainPanel = new System.Windows.Forms.Panel();
            this.homePage1 = new BanaagClinicManagement.Menus.HomePage();
            this.sideBarPanel.SuspendLayout();
            this.mainPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // sideBarPanel
            // 
            this.sideBarPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(32)))), ((int)(((byte)(43)))));
            this.sideBarPanel.Controls.Add(this.label1);
            this.sideBarPanel.Controls.Add(this.logOut);
            this.sideBarPanel.Controls.Add(this.adminName);
            this.sideBarPanel.Controls.Add(this.helpAndSupport);
            this.sideBarPanel.Controls.Add(this.label2);
            this.sideBarPanel.Controls.Add(this.settings);
            this.sideBarPanel.Controls.Add(this.calendarTrackerDashboard);
            this.sideBarPanel.Controls.Add(this.inventoryDashboard);
            this.sideBarPanel.Controls.Add(this.emergencyPlanDashboard);
            this.sideBarPanel.Controls.Add(this.oPRDashboard);
            this.sideBarPanel.Controls.Add(this.eHRDashboard);
            this.sideBarPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.sideBarPanel.Location = new System.Drawing.Point(0, 0);
            this.sideBarPanel.Name = "sideBarPanel";
            this.sideBarPanel.Size = new System.Drawing.Size(256, 779);
            this.sideBarPanel.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Montserrat Medium", 8.249999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(16, 152);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(38, 15);
            this.label1.TabIndex = 9;
            this.label1.Text = "MAIN";
            // 
            // logOut
            // 
            this.logOut.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.logOut.Font = new System.Drawing.Font("Montserrat", 8.999999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.logOut.ForeColor = System.Drawing.Color.White;
            this.logOut.Location = new System.Drawing.Point(24, 536);
            this.logOut.Margin = new System.Windows.Forms.Padding(5);
            this.logOut.Name = "logOut";
            this.logOut.Size = new System.Drawing.Size(208, 48);
            this.logOut.TabIndex = 8;
            this.logOut.Text = "Log Out";
            this.logOut.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.logOut.UseVisualStyleBackColor = true;
            this.logOut.Click += new System.EventHandler(this.LogOut_Click);
            // 
            // adminName
            // 
            this.adminName.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.adminName.Font = new System.Drawing.Font("Montserrat ExtraBold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.adminName.ForeColor = System.Drawing.Color.White;
            this.adminName.Location = new System.Drawing.Point(24, 72);
            this.adminName.Name = "adminName";
            this.adminName.Size = new System.Drawing.Size(200, 48);
            this.adminName.TabIndex = 0;
            this.adminName.Text = "Home Page";
            this.adminName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.adminName.UseVisualStyleBackColor = true;
            this.adminName.Click += new System.EventHandler(this.HomePage_Click);
            // 
            // helpAndSupport
            // 
            this.helpAndSupport.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.helpAndSupport.Font = new System.Drawing.Font("Montserrat", 8.5F, System.Drawing.FontStyle.Bold);
            this.helpAndSupport.ForeColor = System.Drawing.Color.White;
            this.helpAndSupport.Location = new System.Drawing.Point(24, 488);
            this.helpAndSupport.Margin = new System.Windows.Forms.Padding(5);
            this.helpAndSupport.Name = "helpAndSupport";
            this.helpAndSupport.Size = new System.Drawing.Size(208, 48);
            this.helpAndSupport.TabIndex = 7;
            this.helpAndSupport.Text = "Help & Support";
            this.helpAndSupport.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.helpAndSupport.UseVisualStyleBackColor = true;
            this.helpAndSupport.Click += new System.EventHandler(this.HelpAndSupport_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Montserrat Medium", 8.249999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(16, 424);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(60, 15);
            this.label2.TabIndex = 7;
            this.label2.Text = "SETTINGS";
            // 
            // settings
            // 
            this.settings.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.settings.Font = new System.Drawing.Font("Montserrat", 8.999999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.settings.ForeColor = System.Drawing.Color.White;
            this.settings.Location = new System.Drawing.Point(24, 440);
            this.settings.Margin = new System.Windows.Forms.Padding(5);
            this.settings.Name = "settings";
            this.settings.Size = new System.Drawing.Size(208, 48);
            this.settings.TabIndex = 6;
            this.settings.Text = "Settings";
            this.settings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.settings.UseVisualStyleBackColor = true;
            this.settings.Click += new System.EventHandler(this.DashboardSettings);
            // 
            // calendarTrackerDashboard
            // 
            this.calendarTrackerDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.calendarTrackerDashboard.Font = new System.Drawing.Font("Montserrat", 8.999999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.calendarTrackerDashboard.ForeColor = System.Drawing.Color.White;
            this.calendarTrackerDashboard.Location = new System.Drawing.Point(24, 360);
            this.calendarTrackerDashboard.Margin = new System.Windows.Forms.Padding(5);
            this.calendarTrackerDashboard.Name = "calendarTrackerDashboard";
            this.calendarTrackerDashboard.Size = new System.Drawing.Size(208, 48);
            this.calendarTrackerDashboard.TabIndex = 5;
            this.calendarTrackerDashboard.Text = "Calendar";
            this.calendarTrackerDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.calendarTrackerDashboard.UseVisualStyleBackColor = true;
            this.calendarTrackerDashboard.Click += new System.EventHandler(this.CalendarTrackerDashboard_Click);
            // 
            // inventoryDashboard
            // 
            this.inventoryDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.inventoryDashboard.Font = new System.Drawing.Font("Montserrat", 8.999999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inventoryDashboard.ForeColor = System.Drawing.Color.White;
            this.inventoryDashboard.Location = new System.Drawing.Point(24, 312);
            this.inventoryDashboard.Margin = new System.Windows.Forms.Padding(5);
            this.inventoryDashboard.Name = "inventoryDashboard";
            this.inventoryDashboard.Size = new System.Drawing.Size(208, 48);
            this.inventoryDashboard.TabIndex = 4;
            this.inventoryDashboard.Text = "Inventory";
            this.inventoryDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.inventoryDashboard.UseVisualStyleBackColor = true;
            this.inventoryDashboard.Click += new System.EventHandler(this.InventoryDashboard_Click);
            // 
            // emergencyPlanDashboard
            // 
            this.emergencyPlanDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.emergencyPlanDashboard.Font = new System.Drawing.Font("Montserrat", 8.999999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.emergencyPlanDashboard.ForeColor = System.Drawing.Color.White;
            this.emergencyPlanDashboard.Location = new System.Drawing.Point(24, 264);
            this.emergencyPlanDashboard.Margin = new System.Windows.Forms.Padding(5);
            this.emergencyPlanDashboard.Name = "emergencyPlanDashboard";
            this.emergencyPlanDashboard.Size = new System.Drawing.Size(208, 48);
            this.emergencyPlanDashboard.TabIndex = 3;
            this.emergencyPlanDashboard.Text = "Emergency Plans";
            this.emergencyPlanDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.emergencyPlanDashboard.UseVisualStyleBackColor = true;
            this.emergencyPlanDashboard.Click += new System.EventHandler(this.EmergencyPlanDashboard_Click);
            // 
            // oPRDashboard
            // 
            this.oPRDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.oPRDashboard.Font = new System.Drawing.Font("Montserrat", 8.999999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.oPRDashboard.ForeColor = System.Drawing.Color.White;
            this.oPRDashboard.Location = new System.Drawing.Point(24, 216);
            this.oPRDashboard.Margin = new System.Windows.Forms.Padding(5);
            this.oPRDashboard.Name = "oPRDashboard";
            this.oPRDashboard.Size = new System.Drawing.Size(208, 48);
            this.oPRDashboard.TabIndex = 2;
            this.oPRDashboard.Text = "Out Patient Records";
            this.oPRDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.oPRDashboard.UseVisualStyleBackColor = true;
            this.oPRDashboard.Click += new System.EventHandler(this.OPRDashboard_Click);
            // 
            // eHRDashboard
            // 
            this.eHRDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.eHRDashboard.Font = new System.Drawing.Font("Montserrat", 8.999999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.eHRDashboard.ForeColor = System.Drawing.Color.White;
            this.eHRDashboard.Location = new System.Drawing.Point(24, 168);
            this.eHRDashboard.Margin = new System.Windows.Forms.Padding(5);
            this.eHRDashboard.Name = "eHRDashboard";
            this.eHRDashboard.Size = new System.Drawing.Size(208, 48);
            this.eHRDashboard.TabIndex = 1;
            this.eHRDashboard.Text = "Electronic Health Records";
            this.eHRDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.eHRDashboard.UseVisualStyleBackColor = false;
            this.eHRDashboard.Click += new System.EventHandler(this.EHRDashboard_Click);
            // 
            // mainPanel
            // 
            this.mainPanel.AutoScroll = true;
            this.mainPanel.Controls.Add(this.homePage1);
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanel.Location = new System.Drawing.Point(256, 0);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(1214, 779);
            this.mainPanel.TabIndex = 3;
            // 
            // homePage1
            // 
            this.homePage1.AutoScroll = true;
            this.homePage1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(247)))), ((int)(((byte)(255)))));
            this.homePage1.Location = new System.Drawing.Point(0, 0);
            this.homePage1.Name = "homePage1";
            this.homePage1.Size = new System.Drawing.Size(1208, 779);
            this.homePage1.TabIndex = 0;
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1470, 779);
            this.Controls.Add(this.mainPanel);
            this.Controls.Add(this.sideBarPanel);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Dashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Dashboard";
            this.sideBarPanel.ResumeLayout(false);
            this.sideBarPanel.PerformLayout();
            this.mainPanel.ResumeLayout(false);
            this.ResumeLayout(false);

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