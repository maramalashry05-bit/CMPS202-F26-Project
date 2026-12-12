namespace DBapplication
{
    partial class AssignAircraftGateForm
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
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.lblShow = new System.Windows.Forms.Label();
            this.cmbDirection = new System.Windows.Forms.ComboBox();
            this.btnShow = new System.Windows.Forms.Button();
            this.dgvFlights = new System.Windows.Forms.DataGridView();
            this.grpAssign = new System.Windows.Forms.GroupBox();
            this.lblSelected = new System.Windows.Forms.Label();
            this.lblAircraft = new System.Windows.Forms.Label();
            this.cmbAircraft = new System.Windows.Forms.ComboBox();
            this.btnAssignAircraft = new System.Windows.Forms.Button();
            this.lblGate = new System.Windows.Forms.Label();
            this.cmbGate = new System.Windows.Forms.ComboBox();
            this.btnAssignGate = new System.Windows.Forms.Button();
            this.btnRemoveGate = new System.Windows.Forms.Button();
            this.lblGateHint = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFlights)).BeginInit();
            this.grpAssign.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblFrom
            // 
            this.lblFrom.AutoSize = true;
            this.lblFrom.Location = new System.Drawing.Point(12, 15);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.TabIndex = 1;
            this.lblFrom.Text = "From";
            // 
            // dtpFrom
            // 
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new System.Drawing.Point(62, 12);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(140, 27);
            this.dtpFrom.TabIndex = 2;
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Location = new System.Drawing.Point(216, 15);
            this.lblTo.Name = "lblTo";
            this.lblTo.TabIndex = 3;
            this.lblTo.Text = "To";
            // 
            // dtpTo
            // 
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Location = new System.Drawing.Point(246, 12);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(140, 27);
            this.dtpTo.TabIndex = 4;
            // 
            // lblShow
            // 
            this.lblShow.AutoSize = true;
            this.lblShow.Location = new System.Drawing.Point(404, 15);
            this.lblShow.Name = "lblShow";
            this.lblShow.TabIndex = 5;
            this.lblShow.Text = "Show";
            // 
            // cmbDirection
            // 
            this.cmbDirection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDirection.FormattingEnabled = true;
            this.cmbDirection.Location = new System.Drawing.Point(452, 12);
            this.cmbDirection.Name = "cmbDirection";
            this.cmbDirection.Size = new System.Drawing.Size(200, 28);
            this.cmbDirection.TabIndex = 6;
            // 
            // btnShow
            // 
            this.btnShow.UseVisualStyleBackColor = true;
            this.btnShow.Location = new System.Drawing.Point(668, 9);
            this.btnShow.Name = "btnShow";
            this.btnShow.Size = new System.Drawing.Size(110, 34);
            this.btnShow.TabIndex = 7;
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
            this.dgvFlights.Size = new System.Drawing.Size(1126, 400);
            this.dgvFlights.TabIndex = 8;
            this.dgvFlights.SelectionChanged += new System.EventHandler(this.dgvFlights_SelectionChanged);
            // 
            // grpAssign
            // 
            this.grpAssign.Controls.Add(this.lblSelected);
            this.grpAssign.Controls.Add(this.lblAircraft);
            this.grpAssign.Controls.Add(this.cmbAircraft);
            this.grpAssign.Controls.Add(this.btnAssignAircraft);
            this.grpAssign.Controls.Add(this.lblGate);
            this.grpAssign.Controls.Add(this.cmbGate);
            this.grpAssign.Controls.Add(this.btnAssignGate);
            this.grpAssign.Controls.Add(this.btnRemoveGate);
            this.grpAssign.Controls.Add(this.lblGateHint);
            this.grpAssign.Location = new System.Drawing.Point(12, 462);
            this.grpAssign.Name = "grpAssign";
            this.grpAssign.Size = new System.Drawing.Size(1126, 186);
            this.grpAssign.TabIndex = 9;
            this.grpAssign.Text = "Selected flight";
            this.grpAssign.TabStop = false;
            // 
            // lblSelected
            // 
            this.lblSelected.AutoSize = true;
            this.lblSelected.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSelected.Location = new System.Drawing.Point(16, 30);
            this.lblSelected.Name = "lblSelected";
            this.lblSelected.TabIndex = 1;
            this.lblSelected.Text = "Select a flight in the list.";
            // 
            // lblAircraft
            // 
            this.lblAircraft.AutoSize = true;
            this.lblAircraft.Location = new System.Drawing.Point(16, 70);
            this.lblAircraft.Name = "lblAircraft";
            this.lblAircraft.TabIndex = 2;
            this.lblAircraft.Text = "Aircraft";
            // 
            // cmbAircraft
            // 
            this.cmbAircraft.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAircraft.FormattingEnabled = true;
            this.cmbAircraft.Location = new System.Drawing.Point(110, 67);
            this.cmbAircraft.Name = "cmbAircraft";
            this.cmbAircraft.Size = new System.Drawing.Size(420, 28);
            this.cmbAircraft.TabIndex = 3;
            // 
            // btnAssignAircraft
            // 
            this.btnAssignAircraft.UseVisualStyleBackColor = true;
            this.btnAssignAircraft.Location = new System.Drawing.Point(545, 64);
            this.btnAssignAircraft.Name = "btnAssignAircraft";
            this.btnAssignAircraft.Size = new System.Drawing.Size(170, 34);
            this.btnAssignAircraft.TabIndex = 4;
            this.btnAssignAircraft.Text = "Assign aircraft";
            this.btnAssignAircraft.Click += new System.EventHandler(this.btnAssignAircraft_Click);
            // 
            // lblGate
            // 
            this.lblGate.AutoSize = true;
            this.lblGate.Location = new System.Drawing.Point(16, 110);
            this.lblGate.Name = "lblGate";
            this.lblGate.TabIndex = 5;
            this.lblGate.Text = "Gate";
            // 
            // cmbGate
            // 
            this.cmbGate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGate.FormattingEnabled = true;
            this.cmbGate.Location = new System.Drawing.Point(110, 107);
            this.cmbGate.Name = "cmbGate";
            this.cmbGate.Size = new System.Drawing.Size(420, 28);
            this.cmbGate.TabIndex = 6;
            // 
            // btnAssignGate
            // 
            this.btnAssignGate.UseVisualStyleBackColor = true;
            this.btnAssignGate.Location = new System.Drawing.Point(545, 104);
            this.btnAssignGate.Name = "btnAssignGate";
            this.btnAssignGate.Size = new System.Drawing.Size(170, 34);
            this.btnAssignGate.TabIndex = 7;
            this.btnAssignGate.Text = "Assign gate";
            this.btnAssignGate.Click += new System.EventHandler(this.btnAssignGate_Click);
            // 
            // btnRemoveGate
            // 
            this.btnRemoveGate.UseVisualStyleBackColor = true;
            this.btnRemoveGate.Location = new System.Drawing.Point(725, 104);
            this.btnRemoveGate.Name = "btnRemoveGate";
            this.btnRemoveGate.Size = new System.Drawing.Size(170, 34);
            this.btnRemoveGate.TabIndex = 8;
            this.btnRemoveGate.Text = "Remove gate";
            this.btnRemoveGate.Click += new System.EventHandler(this.btnRemoveGate_Click);
            // 
            // lblGateHint
            // 
            this.lblGateHint.AutoSize = true;
            this.lblGateHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblGateHint.Location = new System.Drawing.Point(16, 150);
            this.lblGateHint.Name = "lblGateHint";
            this.lblGateHint.TabIndex = 9;
            this.lblGateHint.Text = "Only departures from Cairo get a gate. The list shows only gates free for 60 minutes before and after the departure.";
            // 
            // AssignAircraftGateForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1150, 660);
            this.Controls.Add(this.grpAssign);
            this.Controls.Add(this.dgvFlights);
            this.Controls.Add(this.btnShow);
            this.Controls.Add(this.cmbDirection);
            this.Controls.Add(this.lblShow);
            this.Controls.Add(this.dtpTo);
            this.Controls.Add(this.lblTo);
            this.Controls.Add(this.dtpFrom);
            this.Controls.Add(this.lblFrom);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "AssignAircraftGateForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Assign aircraft and gate";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AssignAircraftGateForm_FormClosing);
            this.Load += new System.EventHandler(this.AssignAircraftGateForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFlights)).EndInit();
            this.grpAssign.ResumeLayout(false);
            this.grpAssign.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Label lblShow;
        private System.Windows.Forms.ComboBox cmbDirection;
        private System.Windows.Forms.Button btnShow;
        private System.Windows.Forms.DataGridView dgvFlights;
        private System.Windows.Forms.GroupBox grpAssign;
        private System.Windows.Forms.Label lblSelected;
        private System.Windows.Forms.Label lblAircraft;
        private System.Windows.Forms.ComboBox cmbAircraft;
        private System.Windows.Forms.Button btnAssignAircraft;
        private System.Windows.Forms.Label lblGate;
        private System.Windows.Forms.ComboBox cmbGate;
        private System.Windows.Forms.Button btnAssignGate;
        private System.Windows.Forms.Button btnRemoveGate;
        private System.Windows.Forms.Label lblGateHint;
    }
}
