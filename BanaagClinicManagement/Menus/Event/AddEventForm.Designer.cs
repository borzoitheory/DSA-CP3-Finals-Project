namespace BanaagClinicManagement.Form_Designs.Event
{
    partial class AddEventForm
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
            lblTitle = new Label();
            txtTitle = new TextBox();
            lblDate = new Label();
            dtpEventDate = new DateTimePicker();
            lblStart = new Label();
            dtpStartTime = new DateTimePicker();
            lblEnd = new Label();
            dtpEndTime = new DateTimePicker();
            lblNotes = new Label();
            txtNotes = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Montserrat", 9.5F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(6, 32, 43);
            lblTitle.Location = new Point(20, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(340, 20);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Title of Task";
            // 
            // txtTitle
            // 
            txtTitle.Font = new Font("Montserrat", 9.5F);
            txtTitle.Location = new Point(20, 40);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(340, 23);
            txtTitle.TabIndex = 1;
            // 
            // lblDate
            // 
            lblDate.Font = new Font("Montserrat", 9.5F, FontStyle.Bold);
            lblDate.ForeColor = Color.FromArgb(6, 32, 43);
            lblDate.Location = new Point(20, 76);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(160, 20);
            lblDate.TabIndex = 2;
            lblDate.Text = "Date";
            // 
            // dtpEventDate
            // 
            dtpEventDate.Font = new Font("Montserrat", 9.5F);
            dtpEventDate.Format = DateTimePickerFormat.Short;
            dtpEventDate.Location = new Point(20, 98);
            dtpEventDate.Name = "dtpEventDate";
            dtpEventDate.Size = new Size(160, 23);
            dtpEventDate.TabIndex = 3;
            // 
            // lblStart
            // 
            lblStart.Font = new Font("Montserrat", 9F, FontStyle.Bold);
            lblStart.ForeColor = Color.FromArgb(6, 32, 43);
            lblStart.Location = new Point(200, 76);
            lblStart.Name = "lblStart";
            lblStart.Size = new Size(78, 20);
            lblStart.TabIndex = 4;
            lblStart.Text = "Start Time";
            // 
            // dtpStartTime
            // 
            dtpStartTime.Font = new Font("Montserrat", 8.5F);
            dtpStartTime.Format = DateTimePickerFormat.Time;
            dtpStartTime.Location = new Point(200, 98);
            dtpStartTime.Name = "dtpStartTime";
            dtpStartTime.ShowUpDown = true;
            dtpStartTime.Size = new Size(78, 21);
            dtpStartTime.TabIndex = 5;
            // 
            // lblEnd
            // 
            lblEnd.Font = new Font("Montserrat", 9F, FontStyle.Bold);
            lblEnd.ForeColor = Color.FromArgb(6, 32, 43);
            lblEnd.Location = new Point(282, 76);
            lblEnd.Name = "lblEnd";
            lblEnd.Size = new Size(78, 20);
            lblEnd.TabIndex = 6;
            lblEnd.Text = "End Time";
            // 
            // dtpEndTime
            // 
            dtpEndTime.Font = new Font("Montserrat", 8.5F);
            dtpEndTime.Format = DateTimePickerFormat.Time;
            dtpEndTime.Location = new Point(282, 98);
            dtpEndTime.Name = "dtpEndTime";
            dtpEndTime.ShowUpDown = true;
            dtpEndTime.Size = new Size(78, 21);
            dtpEndTime.TabIndex = 7;
            // 
            // lblNotes
            // 
            lblNotes.Font = new Font("Montserrat", 9.5F, FontStyle.Bold);
            lblNotes.ForeColor = Color.FromArgb(6, 32, 43);
            lblNotes.Location = new Point(20, 134);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(340, 20);
            lblNotes.TabIndex = 8;
            lblNotes.Text = "Notes (Optional)";
            // 
            // txtNotes
            // 
            txtNotes.Font = new Font("Montserrat", 9F);
            txtNotes.Location = new Point(20, 156);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(340, 86);
            txtNotes.TabIndex = 9;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(6, 32, 43);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Montserrat", 9F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(164, 262);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(96, 36);
            btnSave.TabIndex = 10;
            btnSave.Text = "Save Event";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.White;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Montserrat", 9F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(6, 32, 43);
            btnCancel.Location = new Point(268, 262);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(92, 36);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // AddEventForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 247, 255);
            ClientSize = new Size(380, 320);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(txtNotes);
            Controls.Add(lblNotes);
            Controls.Add(dtpEndTime);
            Controls.Add(lblEnd);
            Controls.Add(dtpStartTime);
            Controls.Add(lblStart);
            Controls.Add(dtpEventDate);
            Controls.Add(lblDate);
            Controls.Add(txtTitle);
            Controls.Add(lblTitle);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddEventForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add Event / Reminder";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private TextBox txtTitle;
        private Label lblDate;
        private DateTimePicker dtpEventDate;
        private Label lblStart;
        private DateTimePicker dtpStartTime;
        private Label lblEnd;
        private DateTimePicker dtpEndTime;
        private Label lblNotes;
        private TextBox txtNotes;
        private Button btnSave;
        private Button btnCancel;
    }
}