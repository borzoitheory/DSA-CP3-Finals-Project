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
            this.sideBarPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // sideBarPanel
            // 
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
            this.sideBarPanel.Size = new System.Drawing.Size(200, 683);
            this.sideBarPanel.TabIndex = 2;
            // 
            // logOut
            // 
            this.logOut.Location = new System.Drawing.Point(24, 480);
            this.logOut.Name = "logOut";
            this.logOut.Size = new System.Drawing.Size(152, 40);
            this.logOut.TabIndex = 8;
            this.logOut.Text = "Log Out";
            this.logOut.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.logOut.UseVisualStyleBackColor = true;
            this.logOut.Click += new System.EventHandler(this.logOut_Click);
            // 
            // adminName
            // 
            this.adminName.Location = new System.Drawing.Point(24, 72);
            this.adminName.Name = "adminName";
            this.adminName.Size = new System.Drawing.Size(152, 40);
            this.adminName.TabIndex = 0;
            this.adminName.Text = "Admin Name";
            this.adminName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.adminName.UseVisualStyleBackColor = true;
            this.adminName.Click += new System.EventHandler(this.AdminName_Click);
            // 
            // helpAndSupport
            // 
            this.helpAndSupport.Location = new System.Drawing.Point(24, 440);
            this.helpAndSupport.Name = "helpAndSupport";
            this.helpAndSupport.Size = new System.Drawing.Size(152, 40);
            this.helpAndSupport.TabIndex = 7;
            this.helpAndSupport.Text = "Help & Support";
            this.helpAndSupport.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.helpAndSupport.UseVisualStyleBackColor = true;
            this.helpAndSupport.Click += new System.EventHandler(this.helpAndSupport_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(24, 384);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "SETTINGS";
            // 
            // settings
            // 
            this.settings.Location = new System.Drawing.Point(24, 400);
            this.settings.Name = "settings";
            this.settings.Size = new System.Drawing.Size(152, 40);
            this.settings.TabIndex = 6;
            this.settings.Text = "Settings";
            this.settings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.settings.UseVisualStyleBackColor = true;
            this.settings.Click += new System.EventHandler(this.dashboardSettings);
            // 
            // calendarTrackerDashboard
            // 
            this.calendarTrackerDashboard.Location = new System.Drawing.Point(24, 328);
            this.calendarTrackerDashboard.Name = "calendarTrackerDashboard";
            this.calendarTrackerDashboard.Size = new System.Drawing.Size(152, 40);
            this.calendarTrackerDashboard.TabIndex = 5;
            this.calendarTrackerDashboard.Text = "Calendar";
            this.calendarTrackerDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.calendarTrackerDashboard.UseVisualStyleBackColor = true;
            this.calendarTrackerDashboard.Click += new System.EventHandler(this.calendarTrackerDashboard_Click);
            // 
            // inventoryDashboard
            // 
            this.inventoryDashboard.Location = new System.Drawing.Point(24, 288);
            this.inventoryDashboard.Name = "inventoryDashboard";
            this.inventoryDashboard.Size = new System.Drawing.Size(152, 40);
            this.inventoryDashboard.TabIndex = 4;
            this.inventoryDashboard.Text = "Inventory";
            this.inventoryDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.inventoryDashboard.UseVisualStyleBackColor = true;
            this.inventoryDashboard.Click += new System.EventHandler(this.inventoryDashboard_Click);
            // 
            // emergencyPlanDashboard
            // 
            this.emergencyPlanDashboard.Location = new System.Drawing.Point(24, 248);
            this.emergencyPlanDashboard.Name = "emergencyPlanDashboard";
            this.emergencyPlanDashboard.Size = new System.Drawing.Size(152, 40);
            this.emergencyPlanDashboard.TabIndex = 3;
            this.emergencyPlanDashboard.Text = "Emergency Plans";
            this.emergencyPlanDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.emergencyPlanDashboard.UseVisualStyleBackColor = true;
            this.emergencyPlanDashboard.Click += new System.EventHandler(this.emergencyPlanDashboard_Click);
            // 
            // oPRDashboard
            // 
            this.oPRDashboard.Location = new System.Drawing.Point(24, 208);
            this.oPRDashboard.Name = "oPRDashboard";
            this.oPRDashboard.Size = new System.Drawing.Size(152, 40);
            this.oPRDashboard.TabIndex = 2;
            this.oPRDashboard.Text = "Out Patient Records";
            this.oPRDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.oPRDashboard.UseVisualStyleBackColor = true;
            this.oPRDashboard.Click += new System.EventHandler(this.oPRDashboard_Click);
            // 
            // eHRDashboard
            // 
            this.eHRDashboard.Location = new System.Drawing.Point(24, 168);
            this.eHRDashboard.Name = "eHRDashboard";
            this.eHRDashboard.Size = new System.Drawing.Size(152, 40);
            this.eHRDashboard.TabIndex = 1;
            this.eHRDashboard.Text = "Electronic Health Records";
            this.eHRDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.eHRDashboard.UseVisualStyleBackColor = true;
            this.eHRDashboard.Click += new System.EventHandler(this.eHRDashboard_Click);
            // 
            // mainPanel
            // 
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanel.Location = new System.Drawing.Point(200, 0);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(1075, 683);
            this.mainPanel.TabIndex = 3;
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1275, 683);
            this.Controls.Add(this.mainPanel);
            this.Controls.Add(this.sideBarPanel);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Dashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Dashboard";
            this.sideBarPanel.ResumeLayout(false);
            this.sideBarPanel.PerformLayout();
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
    }
}