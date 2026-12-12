namespace DBapplication
{
    partial class ManageAccountsForm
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
            this.lblShow = new System.Windows.Forms.Label();
            this.cmbFilterRole = new System.Windows.Forms.ComboBox();
            this.dgvAccounts = new System.Windows.Forms.DataGridView();
            this.btnDeactivate = new System.Windows.Forms.Button();
            this.btnActivate = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.lblHint = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAccounts)).BeginInit();
            this.SuspendLayout();
            // 
            // lblShow
            // 
            this.lblShow.AutoSize = true;
            this.lblShow.Location = new System.Drawing.Point(12, 15);
            this.lblShow.Name = "lblShow";
            this.lblShow.TabIndex = 1;
            this.lblShow.Text = "Show role";
            // 
            // cmbFilterRole
            // 
            this.cmbFilterRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterRole.FormattingEnabled = true;
            this.cmbFilterRole.Location = new System.Drawing.Point(100, 12);
            this.cmbFilterRole.Name = "cmbFilterRole";
            this.cmbFilterRole.Size = new System.Drawing.Size(220, 28);
            this.cmbFilterRole.TabIndex = 2;
            this.cmbFilterRole.SelectedIndexChanged += new System.EventHandler(this.cmbFilterRole_SelectedIndexChanged);
            // 
            // dgvAccounts
            // 
            this.dgvAccounts.AllowUserToAddRows = false;
            this.dgvAccounts.AllowUserToDeleteRows = false;
            this.dgvAccounts.AllowUserToResizeRows = false;
            this.dgvAccounts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAccounts.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvAccounts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAccounts.MultiSelect = false;
            this.dgvAccounts.ReadOnly = true;
            this.dgvAccounts.RowHeadersVisible = false;
            this.dgvAccounts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAccounts.Location = new System.Drawing.Point(12, 50);
            this.dgvAccounts.Name = "dgvAccounts";
            this.dgvAccounts.Size = new System.Drawing.Size(876, 480);
            this.dgvAccounts.TabIndex = 3;
            // 
            // btnDeactivate
            // 
            this.btnDeactivate.UseVisualStyleBackColor = true;
            this.btnDeactivate.Location = new System.Drawing.Point(12, 544);
            this.btnDeactivate.Name = "btnDeactivate";
            this.btnDeactivate.Size = new System.Drawing.Size(200, 40);
            this.btnDeactivate.TabIndex = 4;
            this.btnDeactivate.Text = "Deactivate selected";
            this.btnDeactivate.Click += new System.EventHandler(this.btnDeactivate_Click);
            // 
            // btnActivate
            // 
            this.btnActivate.UseVisualStyleBackColor = true;
            this.btnActivate.Location = new System.Drawing.Point(222, 544);
            this.btnActivate.Name = "btnActivate";
            this.btnActivate.Size = new System.Drawing.Size(200, 40);
            this.btnActivate.TabIndex = 5;
            this.btnActivate.Text = "Activate selected";
            this.btnActivate.Click += new System.EventHandler(this.btnActivate_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Location = new System.Drawing.Point(432, 544);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(200, 40);
            this.btnEdit.TabIndex = 6;
            this.btnEdit.Text = "Edit selected";
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // lblHint
            // 
            this.lblHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblHint.Location = new System.Drawing.Point(646, 548);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(242, 44);
            this.lblHint.TabIndex = 7;
            this.lblHint.Text = "Deactivated users cannot log in. Only staff accounts can be edited.";
            // 
            // ManageAccountsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnActivate);
            this.Controls.Add(this.btnDeactivate);
            this.Controls.Add(this.dgvAccounts);
            this.Controls.Add(this.cmbFilterRole);
            this.Controls.Add(this.lblShow);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "ManageAccountsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Manage accounts";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ManageAccountsForm_FormClosing);
            this.Load += new System.EventHandler(this.ManageAccountsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAccounts)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblShow;
        private System.Windows.Forms.ComboBox cmbFilterRole;
        private System.Windows.Forms.DataGridView dgvAccounts;
        private System.Windows.Forms.Button btnDeactivate;
        private System.Windows.Forms.Button btnActivate;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Label lblHint;
    }
}
