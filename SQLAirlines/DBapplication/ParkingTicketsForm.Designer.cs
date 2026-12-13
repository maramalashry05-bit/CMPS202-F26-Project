namespace DBapplication
{
    partial class ParkingTicketsForm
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
            this.grpIssue = new System.Windows.Forms.GroupBox();
            this.lblTerminal = new System.Windows.Forms.Label();
            this.cmbTerminal = new System.Windows.Forms.ComboBox();
            this.lblPlate = new System.Windows.Forms.Label();
            this.txtPlate = new System.Windows.Forms.TextBox();
            this.btnIssue = new System.Windows.Forms.Button();
            this.grpTickets = new System.Windows.Forms.GroupBox();
            this.chkOpenOnly = new System.Windows.Forms.CheckBox();
            this.dgvParking = new System.Windows.Forms.DataGridView();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblFeeHint = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvParking)).BeginInit();
            this.grpIssue.SuspendLayout();
            this.grpTickets.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpIssue
            // 
            this.grpIssue.Controls.Add(this.lblTerminal);
            this.grpIssue.Controls.Add(this.cmbTerminal);
            this.grpIssue.Controls.Add(this.lblPlate);
            this.grpIssue.Controls.Add(this.txtPlate);
            this.grpIssue.Controls.Add(this.btnIssue);
            this.grpIssue.Location = new System.Drawing.Point(12, 12);
            this.grpIssue.Name = "grpIssue";
            this.grpIssue.Size = new System.Drawing.Size(976, 80);
            this.grpIssue.TabIndex = 0;
            this.grpIssue.TabStop = false;
            this.grpIssue.Text = "Issue a parking ticket";
            // 
            // lblTerminal
            // 
            this.lblTerminal.AutoSize = true;
            this.lblTerminal.Location = new System.Drawing.Point(15, 36);
            this.lblTerminal.Name = "lblTerminal";
            this.lblTerminal.TabIndex = 0;
            this.lblTerminal.Text = "Terminal";
            // 
            // cmbTerminal
            // 
            this.cmbTerminal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTerminal.FormattingEnabled = true;
            this.cmbTerminal.Location = new System.Drawing.Point(95, 32);
            this.cmbTerminal.Name = "cmbTerminal";
            this.cmbTerminal.Size = new System.Drawing.Size(300, 28);
            this.cmbTerminal.TabIndex = 1;
            // 
            // lblPlate
            // 
            this.lblPlate.AutoSize = true;
            this.lblPlate.Location = new System.Drawing.Point(415, 36);
            this.lblPlate.Name = "lblPlate";
            this.lblPlate.TabIndex = 2;
            this.lblPlate.Text = "Plate number";
            // 
            // txtPlate
            // 
            this.txtPlate.MaxLength = 15;
            this.txtPlate.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtPlate.Location = new System.Drawing.Point(520, 32);
            this.txtPlate.Name = "txtPlate";
            this.txtPlate.Size = new System.Drawing.Size(180, 27);
            this.txtPlate.TabIndex = 3;
            // 
            // btnIssue
            // 
            this.btnIssue.UseVisualStyleBackColor = true;
            this.btnIssue.Location = new System.Drawing.Point(715, 28);
            this.btnIssue.Name = "btnIssue";
            this.btnIssue.Size = new System.Drawing.Size(160, 36);
            this.btnIssue.TabIndex = 4;
            this.btnIssue.Text = "Issue ticket";
            this.btnIssue.Click += new System.EventHandler(this.btnIssue_Click);
            // 
            // grpTickets
            // 
            this.grpTickets.Controls.Add(this.chkOpenOnly);
            this.grpTickets.Controls.Add(this.dgvParking);
            this.grpTickets.Controls.Add(this.btnClose);
            this.grpTickets.Controls.Add(this.lblFeeHint);
            this.grpTickets.Location = new System.Drawing.Point(12, 102);
            this.grpTickets.Name = "grpTickets";
            this.grpTickets.Size = new System.Drawing.Size(976, 500);
            this.grpTickets.TabIndex = 1;
            this.grpTickets.TabStop = false;
            this.grpTickets.Text = "Parking tickets";
            // 
            // chkOpenOnly
            // 
            this.chkOpenOnly.AutoSize = true;
            this.chkOpenOnly.Location = new System.Drawing.Point(15, 30);
            this.chkOpenOnly.Name = "chkOpenOnly";
            this.chkOpenOnly.TabIndex = 0;
            this.chkOpenOnly.Text = "Show open tickets only";
            this.chkOpenOnly.CheckedChanged += new System.EventHandler(this.chkOpenOnly_CheckedChanged);
            // 
            // dgvParking
            // 
            this.dgvParking.AllowUserToAddRows = false;
            this.dgvParking.AllowUserToDeleteRows = false;
            this.dgvParking.AllowUserToResizeRows = false;
            this.dgvParking.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvParking.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvParking.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvParking.MultiSelect = false;
            this.dgvParking.ReadOnly = true;
            this.dgvParking.RowHeadersVisible = false;
            this.dgvParking.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvParking.Location = new System.Drawing.Point(12, 60);
            this.dgvParking.Name = "dgvParking";
            this.dgvParking.Size = new System.Drawing.Size(952, 380);
            this.dgvParking.TabIndex = 1;
            // 
            // btnClose
            // 
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Location = new System.Drawing.Point(12, 450);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(190, 38);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "Close selected ticket";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblFeeHint
            // 
            this.lblFeeHint.AutoSize = true;
            this.lblFeeHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblFeeHint.Location = new System.Drawing.Point(215, 459);
            this.lblFeeHint.Name = "lblFeeHint";
            this.lblFeeHint.TabIndex = 3;
            this.lblFeeHint.Text = "Fee = hours parked, rounded up, x the terminal's hourly rate when the ticket is closed.";
            // 
            // ParkingTicketsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1000, 614);
            this.Controls.Add(this.grpTickets);
            this.Controls.Add(this.grpIssue);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "ParkingTicketsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Parking tickets";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ParkingTicketsForm_FormClosing);
            this.Load += new System.EventHandler(this.ParkingTicketsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvParking)).EndInit();
            this.grpIssue.ResumeLayout(false);
            this.grpIssue.PerformLayout();
            this.grpTickets.ResumeLayout(false);
            this.grpTickets.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpIssue;
        private System.Windows.Forms.Label lblTerminal;
        private System.Windows.Forms.ComboBox cmbTerminal;
        private System.Windows.Forms.Label lblPlate;
        private System.Windows.Forms.TextBox txtPlate;
        private System.Windows.Forms.Button btnIssue;
        private System.Windows.Forms.GroupBox grpTickets;
        private System.Windows.Forms.CheckBox chkOpenOnly;
        private System.Windows.Forms.DataGridView dgvParking;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblFeeHint;
    }
}
