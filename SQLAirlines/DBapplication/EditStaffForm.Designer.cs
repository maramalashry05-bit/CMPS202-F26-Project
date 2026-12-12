namespace DBapplication
{
    partial class EditStaffForm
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
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblUsernameValue = new System.Windows.Forms.Label();
            this.grpEmployee = new System.Windows.Forms.GroupBox();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.lblLastName = new System.Windows.Forms.Label();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.lblJobTitle = new System.Windows.Forms.Label();
            this.txtJobTitle = new System.Windows.Forms.TextBox();
            this.lblDepartment = new System.Windows.Forms.Label();
            this.txtDepartment = new System.Windows.Forms.TextBox();
            this.lblSalary = new System.Windows.Forms.Label();
            this.numSalary = new System.Windows.Forms.NumericUpDown();
            this.lblRole = new System.Windows.Forms.Label();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.lblRoleHint = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numSalary)).BeginInit();
            this.grpEmployee.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new System.Drawing.Point(12, 15);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.TabIndex = 1;
            this.lblUsername.Text = "Account";
            // 
            // lblUsernameValue
            // 
            this.lblUsernameValue.AutoSize = true;
            this.lblUsernameValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblUsernameValue.Location = new System.Drawing.Point(160, 15);
            this.lblUsernameValue.Name = "lblUsernameValue";
            this.lblUsernameValue.TabIndex = 2;
            this.lblUsernameValue.Text = "-";
            // 
            // grpEmployee
            // 
            this.grpEmployee.Controls.Add(this.lblFirstName);
            this.grpEmployee.Controls.Add(this.txtFirstName);
            this.grpEmployee.Controls.Add(this.lblLastName);
            this.grpEmployee.Controls.Add(this.txtLastName);
            this.grpEmployee.Controls.Add(this.lblJobTitle);
            this.grpEmployee.Controls.Add(this.txtJobTitle);
            this.grpEmployee.Controls.Add(this.lblDepartment);
            this.grpEmployee.Controls.Add(this.txtDepartment);
            this.grpEmployee.Controls.Add(this.lblSalary);
            this.grpEmployee.Controls.Add(this.numSalary);
            this.grpEmployee.Controls.Add(this.lblRole);
            this.grpEmployee.Controls.Add(this.cmbRole);
            this.grpEmployee.Controls.Add(this.lblRoleHint);
            this.grpEmployee.Location = new System.Drawing.Point(12, 46);
            this.grpEmployee.Name = "grpEmployee";
            this.grpEmployee.Size = new System.Drawing.Size(536, 290);
            this.grpEmployee.TabIndex = 3;
            this.grpEmployee.Text = "Employee and role";
            this.grpEmployee.TabStop = false;
            // 
            // lblFirstName
            // 
            this.lblFirstName.AutoSize = true;
            this.lblFirstName.Location = new System.Drawing.Point(16, 34);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.TabIndex = 1;
            this.lblFirstName.Text = "First name";
            // 
            // txtFirstName
            // 
            this.txtFirstName.MaxLength = 50;
            this.txtFirstName.Location = new System.Drawing.Point(160, 31);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(360, 27);
            this.txtFirstName.TabIndex = 2;
            // 
            // lblLastName
            // 
            this.lblLastName.AutoSize = true;
            this.lblLastName.Location = new System.Drawing.Point(16, 70);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.TabIndex = 3;
            this.lblLastName.Text = "Last name";
            // 
            // txtLastName
            // 
            this.txtLastName.MaxLength = 50;
            this.txtLastName.Location = new System.Drawing.Point(160, 67);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(360, 27);
            this.txtLastName.TabIndex = 4;
            // 
            // lblJobTitle
            // 
            this.lblJobTitle.AutoSize = true;
            this.lblJobTitle.Location = new System.Drawing.Point(16, 106);
            this.lblJobTitle.Name = "lblJobTitle";
            this.lblJobTitle.TabIndex = 5;
            this.lblJobTitle.Text = "Job title";
            // 
            // txtJobTitle
            // 
            this.txtJobTitle.MaxLength = 50;
            this.txtJobTitle.Location = new System.Drawing.Point(160, 103);
            this.txtJobTitle.Name = "txtJobTitle";
            this.txtJobTitle.Size = new System.Drawing.Size(360, 27);
            this.txtJobTitle.TabIndex = 6;
            // 
            // lblDepartment
            // 
            this.lblDepartment.AutoSize = true;
            this.lblDepartment.Location = new System.Drawing.Point(16, 142);
            this.lblDepartment.Name = "lblDepartment";
            this.lblDepartment.TabIndex = 7;
            this.lblDepartment.Text = "Department";
            // 
            // txtDepartment
            // 
            this.txtDepartment.MaxLength = 50;
            this.txtDepartment.Location = new System.Drawing.Point(160, 139);
            this.txtDepartment.Name = "txtDepartment";
            this.txtDepartment.Size = new System.Drawing.Size(360, 27);
            this.txtDepartment.TabIndex = 8;
            // 
            // lblSalary
            // 
            this.lblSalary.AutoSize = true;
            this.lblSalary.Location = new System.Drawing.Point(16, 178);
            this.lblSalary.Name = "lblSalary";
            this.lblSalary.TabIndex = 9;
            this.lblSalary.Text = "Salary";
            // 
            // numSalary
            // 
            this.numSalary.DecimalPlaces = 2;
            this.numSalary.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numSalary.Location = new System.Drawing.Point(160, 176);
            this.numSalary.Name = "numSalary";
            this.numSalary.Size = new System.Drawing.Size(150, 27);
            this.numSalary.TabIndex = 10;
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.Location = new System.Drawing.Point(16, 214);
            this.lblRole.Name = "lblRole";
            this.lblRole.TabIndex = 11;
            this.lblRole.Text = "Role";
            // 
            // cmbRole
            // 
            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRole.FormattingEnabled = true;
            this.cmbRole.Location = new System.Drawing.Point(160, 211);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Size = new System.Drawing.Size(220, 28);
            this.cmbRole.TabIndex = 12;
            // 
            // lblRoleHint
            // 
            this.lblRoleHint.AutoSize = true;
            this.lblRoleHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblRoleHint.Location = new System.Drawing.Point(16, 252);
            this.lblRoleHint.Name = "lblRoleHint";
            this.lblRoleHint.TabIndex = 13;
            this.lblRoleHint.Text = "You cannot remove your own Admin role.";
            // 
            // btnSave
            // 
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Location = new System.Drawing.Point(160, 348);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(200, 40);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "Save changes";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // EditStaffForm
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(560, 400);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.grpEmployee);
            this.Controls.Add(this.lblUsernameValue);
            this.Controls.Add(this.lblUsername);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "EditStaffForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Edit staff account";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.EditStaffForm_FormClosing);
            this.Load += new System.EventHandler(this.EditStaffForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numSalary)).EndInit();
            this.grpEmployee.ResumeLayout(false);
            this.grpEmployee.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblUsernameValue;
        private System.Windows.Forms.GroupBox grpEmployee;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.Label lblJobTitle;
        private System.Windows.Forms.TextBox txtJobTitle;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.TextBox txtDepartment;
        private System.Windows.Forms.Label lblSalary;
        private System.Windows.Forms.NumericUpDown numSalary;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.Label lblRoleHint;
        private System.Windows.Forms.Button btnSave;
    }
}
