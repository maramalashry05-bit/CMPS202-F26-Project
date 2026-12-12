namespace DBapplication
{
    partial class AssignCrewForm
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
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.btnShow = new System.Windows.Forms.Button();
            this.dgvFlights = new System.Windows.Forms.DataGridView();
            this.lblCrewTitle = new System.Windows.Forms.Label();
            this.dgvCrew = new System.Windows.Forms.DataGridView();
            this.btnRemove = new System.Windows.Forms.Button();
            this.grpAdd = new System.Windows.Forms.GroupBox();
            this.lblEmployee = new System.Windows.Forms.Label();
            this.cmbEmployee = new System.Windows.Forms.ComboBox();
            this.lblDutyRole = new System.Windows.Forms.Label();
            this.cmbDutyRole = new System.Windows.Forms.ComboBox();
            this.lblStart = new System.Windows.Forms.Label();
            this.dtpStart = new System.Windows.Forms.DateTimePicker();
            this.lblEnd = new System.Windows.Forms.Label();
            this.dtpEnd = new System.Windows.Forms.DateTimePicker();
            this.btnAssign = new System.Windows.Forms.Button();
            this.lblShiftHint = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFlights)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCrew)).BeginInit();
            this.grpAdd.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(12, 15);
            this.lblDate.Name = "lblDate";
            this.lblDate.TabIndex = 1;
            this.lblDate.Text = "Flights on";
            // 
            // dtpDate
            // 
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Location = new System.Drawing.Point(96, 12);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(140, 27);
            this.dtpDate.TabIndex = 2;
            // 
            // btnShow
            // 
            this.btnShow.UseVisualStyleBackColor = true;
            this.btnShow.Location = new System.Drawing.Point(250, 9);
            this.btnShow.Name = "btnShow";
            this.btnShow.Size = new System.Drawing.Size(100, 34);
            this.btnShow.TabIndex = 3;
            this.btnShow.Text = "Show";
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            // 
            // dgvFlights
            // 
            this.dgvFlights.AllowUserToAddRows = false;
            this.dgvFlights.AllowUserToDeleteRows = false;
            this.dgvFlights.AllowUserToResizeRows = false;
            this.dgvFlights.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFlights.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvFlights.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFlights.MultiSelect = false;
            this.dgvFlights.ReadOnly = true;
            this.dgvFlights.RowHeadersVisible = false;
            this.dgvFlights.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFlights.Location = new System.Drawing.Point(12, 52);
            this.dgvFlights.Name = "dgvFlights";
            this.dgvFlights.Size = new System.Drawing.Size(1126, 260);
            this.dgvFlights.TabIndex = 4;
            this.dgvFlights.SelectionChanged += new System.EventHandler(this.dgvFlights_SelectionChanged);
            // 
            // lblCrewTitle
            // 
            this.lblCrewTitle.AutoSize = true;
            this.lblCrewTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCrewTitle.Location = new System.Drawing.Point(12, 324);
            this.lblCrewTitle.Name = "lblCrewTitle";
            this.lblCrewTitle.TabIndex = 5;
            this.lblCrewTitle.Text = "Staff on the selected flight";
            // 
            // dgvCrew
            // 
            this.dgvCrew.AllowUserToAddRows = false;
            this.dgvCrew.AllowUserToDeleteRows = false;
            this.dgvCrew.AllowUserToResizeRows = false;
            this.dgvCrew.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCrew.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvCrew.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCrew.MultiSelect = false;
            this.dgvCrew.ReadOnly = true;
            this.dgvCrew.RowHeadersVisible = false;
            this.dgvCrew.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCrew.Location = new System.Drawing.Point(12, 350);
            this.dgvCrew.Name = "dgvCrew";
            this.dgvCrew.Size = new System.Drawing.Size(900, 180);
            this.dgvCrew.TabIndex = 6;
            // 
            // btnRemove
            // 
            this.btnRemove.UseVisualStyleBackColor = true;
            this.btnRemove.Location = new System.Drawing.Point(924, 350);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(214, 36);
            this.btnRemove.TabIndex = 7;
            this.btnRemove.Text = "Remove selected duty";
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            // 
            // grpAdd
            // 
            this.grpAdd.Controls.Add(this.lblEmployee);
            this.grpAdd.Controls.Add(this.cmbEmployee);
            this.grpAdd.Controls.Add(this.lblDutyRole);
            this.grpAdd.Controls.Add(this.cmbDutyRole);
            this.grpAdd.Controls.Add(this.lblStart);
            this.grpAdd.Controls.Add(this.dtpStart);
            this.grpAdd.Controls.Add(this.lblEnd);
            this.grpAdd.Controls.Add(this.dtpEnd);
            this.grpAdd.Controls.Add(this.btnAssign);
            this.grpAdd.Controls.Add(this.lblShiftHint);
            this.grpAdd.Location = new System.Drawing.Point(12, 540);
            this.grpAdd.Name = "grpAdd";
            this.grpAdd.Size = new System.Drawing.Size(1126, 148);
            this.grpAdd.TabIndex = 8;
            this.grpAdd.Text = "Add a duty to the selected flight";
            this.grpAdd.TabStop = false;
            // 
            // lblEmployee
            // 
            this.lblEmployee.AutoSize = true;
            this.lblEmployee.Location = new System.Drawing.Point(16, 34);
            this.lblEmployee.Name = "lblEmployee";
            this.lblEmployee.TabIndex = 1;
            this.lblEmployee.Text = "Employee";
            // 
            // cmbEmployee
            // 
            this.cmbEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEmployee.FormattingEnabled = true;
            this.cmbEmployee.Location = new System.Drawing.Point(120, 31);
            this.cmbEmployee.Name = "cmbEmployee";
            this.cmbEmployee.Size = new System.Drawing.Size(420, 28);
            this.cmbEmployee.TabIndex = 2;
            // 
            // lblDutyRole
            // 
            this.lblDutyRole.AutoSize = true;
            this.lblDutyRole.Location = new System.Drawing.Point(560, 34);
            this.lblDutyRole.Name = "lblDutyRole";
            this.lblDutyRole.TabIndex = 3;
            this.lblDutyRole.Text = "Duty";
            // 
            // cmbDutyRole
            // 
            this.cmbDutyRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.cmbDutyRole.FormattingEnabled = true;
            this.cmbDutyRole.MaxLength = 50;
            this.cmbDutyRole.Location = new System.Drawing.Point(610, 31);
            this.cmbDutyRole.Name = "cmbDutyRole";
            this.cmbDutyRole.Size = new System.Drawing.Size(220, 28);
            this.cmbDutyRole.TabIndex = 4;
            // 
            // lblStart
            // 
            this.lblStart.AutoSize = true;
            this.lblStart.Location = new System.Drawing.Point(16, 74);
            this.lblStart.Name = "lblStart";
            this.lblStart.TabIndex = 5;
            this.lblStart.Text = "Shift starts";
            // 
            // dtpStart
            // 
            this.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpStart.CustomFormat = "yyyy-MM-dd  HH:mm";
            this.dtpStart.Location = new System.Drawing.Point(120, 71);
            this.dtpStart.Name = "dtpStart";
            this.dtpStart.Size = new System.Drawing.Size(200, 27);
            this.dtpStart.TabIndex = 6;
            // 
            // lblEnd
            // 
            this.lblEnd.AutoSize = true;
            this.lblEnd.Location = new System.Drawing.Point(340, 74);
            this.lblEnd.Name = "lblEnd";
            this.lblEnd.TabIndex = 7;
            this.lblEnd.Text = "Shift ends";
            // 
            // dtpEnd
            // 
            this.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpEnd.CustomFormat = "yyyy-MM-dd  HH:mm";
            this.dtpEnd.Location = new System.Drawing.Point(430, 71);
            this.dtpEnd.Name = "dtpEnd";
            this.dtpEnd.Size = new System.Drawing.Size(200, 27);
            this.dtpEnd.TabIndex = 8;
            // 
            // btnAssign
            // 
            this.btnAssign.UseVisualStyleBackColor = true;
            this.btnAssign.Location = new System.Drawing.Point(650, 67);
            this.btnAssign.Name = "btnAssign";
            this.btnAssign.Size = new System.Drawing.Size(180, 36);
            this.btnAssign.TabIndex = 9;
            this.btnAssign.Text = "Assign duty";
            this.btnAssign.Click += new System.EventHandler(this.btnAssign_Click);
            // 
            // lblShiftHint
            // 
            this.lblShiftHint.AutoSize = true;
            this.lblShiftHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblShiftHint.Location = new System.Drawing.Point(16, 112);
            this.lblShiftHint.Name = "lblShiftHint";
            this.lblShiftHint.TabIndex = 10;
            this.lblShiftHint.Text = "Shifts are filled in from the flight times. One person cannot have two shifts that overlap.";
            // 
            // AssignCrewForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1150, 700);
            this.Controls.Add(this.grpAdd);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.dgvCrew);
            this.Controls.Add(this.lblCrewTitle);
            this.Controls.Add(this.dgvFlights);
            this.Controls.Add(this.btnShow);
            this.Controls.Add(this.dtpDate);
            this.Controls.Add(this.lblDate);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "AssignCrewForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Assign crew and staff to flights";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AssignCrewForm_FormClosing);
            this.Load += new System.EventHandler(this.AssignCrewForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFlights)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCrew)).EndInit();
            this.grpAdd.ResumeLayout(false);
            this.grpAdd.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Button btnShow;
        private System.Windows.Forms.DataGridView dgvFlights;
        private System.Windows.Forms.Label lblCrewTitle;
        private System.Windows.Forms.DataGridView dgvCrew;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.GroupBox grpAdd;
        private System.Windows.Forms.Label lblEmployee;
        private System.Windows.Forms.ComboBox cmbEmployee;
        private System.Windows.Forms.Label lblDutyRole;
        private System.Windows.Forms.ComboBox cmbDutyRole;
        private System.Windows.Forms.Label lblStart;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private System.Windows.Forms.Label lblEnd;
        private System.Windows.Forms.DateTimePicker dtpEnd;
        private System.Windows.Forms.Button btnAssign;
        private System.Windows.Forms.Label lblShiftHint;
    }
}
