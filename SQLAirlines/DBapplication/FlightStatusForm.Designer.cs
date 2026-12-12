namespace DBapplication
{
    partial class FlightStatusForm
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
            this.grpFlights = new System.Windows.Forms.GroupBox();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.cmbDirection = new System.Windows.Forms.ComboBox();
            this.btnShow = new System.Windows.Forms.Button();
            this.dgvFlights = new System.Windows.Forms.DataGridView();
            this.lblNewStatus = new System.Windows.Forms.Label();
            this.cmbFlightStatus = new System.Windows.Forms.ComboBox();
            this.btnSetFlightStatus = new System.Windows.Forms.Button();
            this.lblFlightHint = new System.Windows.Forms.Label();
            this.grpGates = new System.Windows.Forms.GroupBox();
            this.dgvGates = new System.Windows.Forms.DataGridView();
            this.lblGateStatus = new System.Windows.Forms.Label();
            this.cmbGateStatus = new System.Windows.Forms.ComboBox();
            this.btnSetGateStatus = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFlights)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGates)).BeginInit();
            this.grpFlights.SuspendLayout();
            this.grpGates.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpFlights
            // 
            this.grpFlights.Controls.Add(this.lblDate);
            this.grpFlights.Controls.Add(this.dtpDate);
            this.grpFlights.Controls.Add(this.cmbDirection);
            this.grpFlights.Controls.Add(this.btnShow);
            this.grpFlights.Controls.Add(this.dgvFlights);
            this.grpFlights.Controls.Add(this.lblNewStatus);
            this.grpFlights.Controls.Add(this.cmbFlightStatus);
            this.grpFlights.Controls.Add(this.btnSetFlightStatus);
            this.grpFlights.Controls.Add(this.lblFlightHint);
            this.grpFlights.Location = new System.Drawing.Point(12, 12);
            this.grpFlights.Name = "grpFlights";
            this.grpFlights.Size = new System.Drawing.Size(820, 616);
            this.grpFlights.TabIndex = 1;
            this.grpFlights.Text = "Flights";
            this.grpFlights.TabStop = false;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(12, 31);
            this.lblDate.Name = "lblDate";
            this.lblDate.TabIndex = 1;
            this.lblDate.Text = "Date";
            // 
            // dtpDate
            // 
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Location = new System.Drawing.Point(60, 28);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(140, 27);
            this.dtpDate.TabIndex = 2;
            // 
            // cmbDirection
            // 
            this.cmbDirection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDirection.FormattingEnabled = true;
            this.cmbDirection.Location = new System.Drawing.Point(214, 28);
            this.cmbDirection.Name = "cmbDirection";
            this.cmbDirection.Size = new System.Drawing.Size(190, 28);
            this.cmbDirection.TabIndex = 3;
            // 
            // btnShow
            // 
            this.btnShow.UseVisualStyleBackColor = true;
            this.btnShow.Location = new System.Drawing.Point(418, 25);
            this.btnShow.Name = "btnShow";
            this.btnShow.Size = new System.Drawing.Size(100, 34);
            this.btnShow.TabIndex = 4;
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
            this.dgvFlights.Location = new System.Drawing.Point(12, 68);
            this.dgvFlights.Name = "dgvFlights";
            this.dgvFlights.Size = new System.Drawing.Size(796, 478);
            this.dgvFlights.TabIndex = 5;
            // 
            // lblNewStatus
            // 
            this.lblNewStatus.AutoSize = true;
            this.lblNewStatus.Location = new System.Drawing.Point(12, 565);
            this.lblNewStatus.Name = "lblNewStatus";
            this.lblNewStatus.TabIndex = 6;
            this.lblNewStatus.Text = "Selected flight";
            // 
            // cmbFlightStatus
            // 
            this.cmbFlightStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFlightStatus.FormattingEnabled = true;
            this.cmbFlightStatus.Location = new System.Drawing.Point(130, 562);
            this.cmbFlightStatus.Name = "cmbFlightStatus";
            this.cmbFlightStatus.Size = new System.Drawing.Size(170, 28);
            this.cmbFlightStatus.TabIndex = 7;
            // 
            // btnSetFlightStatus
            // 
            this.btnSetFlightStatus.UseVisualStyleBackColor = true;
            this.btnSetFlightStatus.Location = new System.Drawing.Point(312, 558);
            this.btnSetFlightStatus.Name = "btnSetFlightStatus";
            this.btnSetFlightStatus.Size = new System.Drawing.Size(150, 36);
            this.btnSetFlightStatus.TabIndex = 8;
            this.btnSetFlightStatus.Text = "Set status";
            this.btnSetFlightStatus.Click += new System.EventHandler(this.btnSetFlightStatus_Click);
            // 
            // lblFlightHint
            // 
            this.lblFlightHint.AutoSize = true;
            this.lblFlightHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblFlightHint.Location = new System.Drawing.Point(474, 566);
            this.lblFlightHint.Name = "lblFlightHint";
            this.lblFlightHint.TabIndex = 9;
            this.lblFlightHint.Text = "Cancelling frees the gate and the crew.";
            // 
            // grpGates
            // 
            this.grpGates.Controls.Add(this.dgvGates);
            this.grpGates.Controls.Add(this.lblGateStatus);
            this.grpGates.Controls.Add(this.cmbGateStatus);
            this.grpGates.Controls.Add(this.btnSetGateStatus);
            this.grpGates.Location = new System.Drawing.Point(844, 12);
            this.grpGates.Name = "grpGates";
            this.grpGates.Size = new System.Drawing.Size(404, 616);
            this.grpGates.TabIndex = 2;
            this.grpGates.Text = "Gates";
            this.grpGates.TabStop = false;
            // 
            // dgvGates
            // 
            this.dgvGates.AllowUserToAddRows = false;
            this.dgvGates.AllowUserToDeleteRows = false;
            this.dgvGates.AllowUserToResizeRows = false;
            this.dgvGates.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGates.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvGates.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGates.MultiSelect = false;
            this.dgvGates.ReadOnly = true;
            this.dgvGates.RowHeadersVisible = false;
            this.dgvGates.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGates.Location = new System.Drawing.Point(12, 28);
            this.dgvGates.Name = "dgvGates";
            this.dgvGates.Size = new System.Drawing.Size(380, 518);
            this.dgvGates.TabIndex = 1;
            // 
            // lblGateStatus
            // 
            this.lblGateStatus.AutoSize = true;
            this.lblGateStatus.Location = new System.Drawing.Point(12, 565);
            this.lblGateStatus.Name = "lblGateStatus";
            this.lblGateStatus.TabIndex = 2;
            this.lblGateStatus.Text = "Selected gate";
            // 
            // cmbGateStatus
            // 
            this.cmbGateStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGateStatus.FormattingEnabled = true;
            this.cmbGateStatus.Location = new System.Drawing.Point(120, 562);
            this.cmbGateStatus.Name = "cmbGateStatus";
            this.cmbGateStatus.Size = new System.Drawing.Size(140, 28);
            this.cmbGateStatus.TabIndex = 3;
            // 
            // btnSetGateStatus
            // 
            this.btnSetGateStatus.UseVisualStyleBackColor = true;
            this.btnSetGateStatus.Location = new System.Drawing.Point(270, 558);
            this.btnSetGateStatus.Name = "btnSetGateStatus";
            this.btnSetGateStatus.Size = new System.Drawing.Size(122, 36);
            this.btnSetGateStatus.TabIndex = 4;
            this.btnSetGateStatus.Text = "Set status";
            this.btnSetGateStatus.Click += new System.EventHandler(this.btnSetGateStatus_Click);
            // 
            // FlightStatusForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1260, 640);
            this.Controls.Add(this.grpGates);
            this.Controls.Add(this.grpFlights);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "FlightStatusForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Flight and gate status";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FlightStatusForm_FormClosing);
            this.Load += new System.EventHandler(this.FlightStatusForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFlights)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGates)).EndInit();
            this.grpFlights.ResumeLayout(false);
            this.grpFlights.PerformLayout();
            this.grpGates.ResumeLayout(false);
            this.grpGates.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpFlights;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.ComboBox cmbDirection;
        private System.Windows.Forms.Button btnShow;
        private System.Windows.Forms.DataGridView dgvFlights;
        private System.Windows.Forms.Label lblNewStatus;
        private System.Windows.Forms.ComboBox cmbFlightStatus;
        private System.Windows.Forms.Button btnSetFlightStatus;
        private System.Windows.Forms.Label lblFlightHint;
        private System.Windows.Forms.GroupBox grpGates;
        private System.Windows.Forms.DataGridView dgvGates;
        private System.Windows.Forms.Label lblGateStatus;
        private System.Windows.Forms.ComboBox cmbGateStatus;
        private System.Windows.Forms.Button btnSetGateStatus;
    }
}
