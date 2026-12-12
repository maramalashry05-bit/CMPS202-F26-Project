namespace DBapplication
{
    partial class CreateStaffForm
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
            this.lblHireDate = new System.Windows.Forms.Label();
            this.dtpHireDate = new System.Windows.Forms.DateTimePicker();
            this.grpLogin = new System.Windows.Forms.GroupBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblConfirm = new System.Windows.Forms.Label();
            this.txtConfirm = new System.Windows.Forms.TextBox();
            this.lblLoginHint = new System.Windows.Forms.Label();
            this.btnCreate = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numSalary)).BeginInit();
            this.grpEmployee.SuspendLayout();
            this.grpLogin.SuspendLayout();
            this.SuspendLayout();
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
            this.grpEmployee.Controls.Add(this.lblHireDate);
            this.grpEmployee.Controls.Add(this.dtpHireDate);
            this.grpEmployee.Location = new System.Drawing.Point(12, 12);
            this.grpEmployee.Name = "grpEmployee";
            this.grpEmployee.Size = new System.Drawing.Size(536, 250);
            this.grpEmployee.TabIndex = 1;
            this.grpEmployee.Text = "Employee";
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
            // lblHireDate
            // 
            this.lblHireDate.AutoSize = true;
            this.lblHireDate.Location = new System.Drawing.Point(16, 214);
            this.lblHireDate.Name = "lblHireDate";
            this.lblHireDate.TabIndex = 11;
            this.lblHireDate.Text = "Hire date";
            // 
            // dtpHireDate
            // 
            this.dtpHireDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHireDate.Location = new System.Drawing.Point(160, 211);
            this.dtpHireDate.Name = "dtpHireDate";
            this.dtpHireDate.Size = new System.Drawing.Size(150, 27);
            this.dtpHireDate.TabIndex = 12;
            // 
            // grpLogin
            // 
            this.grpLogin.Controls.Add(this.lblRole);
            this.grpLogin.Controls.Add(this.cmbRole);
            this.grpLogin.Controls.Add(this.lblUsername);
            this.grpLogin.Controls.Add(this.txtUsername);
            this.grpLogin.Controls.Add(this.lblPassword);
            this.grpLogin.Controls.Add(this.txtPassword);
            this.grpLogin.Controls.Add(this.lblConfirm);
            this.grpLogin.Controls.Add(this.txtConfirm);
            this.grpLogin.Controls.Add(this.lblLoginHint);
            this.grpLogin.Location = new System.Drawing.Point(12, 272);
            this.grpLogin.Name = "grpLogin";
            this.grpLogin.Size = new System.Drawing.Size(536, 220);
            this.grpLogin.TabIndex = 2;
            this.grpLogin.Text = "Login";
            this.grpLogin.TabStop = false;
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.Location = new System.Drawing.Point(16, 34);
            this.lblRole.Name = "lblRole";
            this.lblRole.TabIndex = 1;
            this.lblRole.Text = "Role";
            // 
            // cmbRole
            // 
            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRole.FormattingEnabled = true;
            this.cmbRole.Location = new System.Drawing.Point(160, 31);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Size = new System.Drawing.Size(220, 28);
            this.cmbRole.TabIndex = 2;
            this.cmbRole.SelectedIndexChanged += new System.EventHandler(this.cmbRole_SelectedIndexChanged);
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new System.Drawing.Point(16, 72);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.TabIndex = 3;
            this.lblUsername.Text = "Username";
            // 
            // txtUsername
            // 
            this.txtUsername.MaxLength = 50;
            this.txtUsername.Location = new System.Drawing.Point(160, 69);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(360, 27);
            this.txtUsername.TabIndex = 4;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(16, 108);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.TabIndex = 5;
            this.lblPassword.Text = "Password";
            // 
            // txtPassword
            // 
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.Location = new System.Drawing.Point(160, 105);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(360, 27);
            this.txtPassword.TabIndex = 6;
            // 
            // lblConfirm
            // 
            this.lblConfirm.AutoSize = true;
            this.lblConfirm.Location = new System.Drawing.Point(16, 144);
            this.lblConfirm.Name = "lblConfirm";
            this.lblConfirm.TabIndex = 7;
            this.lblConfirm.Text = "Confirm password";
            // 
            // txtConfirm
            // 
            this.txtConfirm.UseSystemPasswordChar = true;
            this.txtConfirm.Location = new System.Drawing.Point(160, 141);
            this.txtConfirm.Name = "txtConfirm";
            this.txtConfirm.Size = new System.Drawing.Size(360, 27);
            this.txtConfirm.TabIndex = 8;
            // 
            // lblLoginHint
            // 
            this.lblLoginHint.AutoSize = true;
            this.lblLoginHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblLoginHint.Location = new System.Drawing.Point(16, 182);
            this.lblLoginHint.Name = "lblLoginHint";
            this.lblLoginHint.TabIndex = 9;
            this.lblLoginHint.Text = "The new user can change the password after logging in.";
            // 
            // btnCreate
            // 
            this.btnCreate.UseVisualStyleBackColor = true;
            this.btnCreate.Location = new System.Drawing.Point(160, 504);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(200, 40);
            this.btnCreate.TabIndex = 3;
            this.btnCreate.Text = "Create account";
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // CreateStaffForm
            // 
            this.AcceptButton = this.btnCreate;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(560, 560);
            this.Controls.Add(this.btnCreate);
            this.Controls.Add(this.grpLogin);
            this.Controls.Add(this.grpEmployee);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "CreateStaffForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Create staff account";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.CreateStaffForm_FormClosing);
            this.Load += new System.EventHandler(this.CreateStaffForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numSalary)).EndInit();
            this.grpEmployee.ResumeLayout(false);
            this.grpEmployee.PerformLayout();
            this.grpLogin.ResumeLayout(false);
            this.grpLogin.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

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
        private System.Windows.Forms.Label lblHireDate;
        private System.Windows.Forms.DateTimePicker dtpHireDate;
        private System.Windows.Forms.GroupBox grpLogin;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblConfirm;
        private System.Windows.Forms.TextBox txtConfirm;
        private System.Windows.Forms.Label lblLoginHint;
        private System.Windows.Forms.Button btnCreate;
    }
}
