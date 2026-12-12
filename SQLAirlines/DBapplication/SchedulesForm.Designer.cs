namespace DBapplication
{
    partial class SchedulesForm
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
            this.dgvSchedules = new System.Windows.Forms.DataGridView();
            this.grpEdit = new System.Windows.Forms.GroupBox();
            this.lblFlightNumber = new System.Windows.Forms.Label();
            this.txtFlightNumber = new System.Windows.Forms.TextBox();
            this.lblAirline = new System.Windows.Forms.Label();
            this.cmbAirline = new System.Windows.Forms.ComboBox();
            this.lblOrigin = new System.Windows.Forms.Label();
            this.cmbOrigin = new System.Windows.Forms.ComboBox();
            this.lblDestination = new System.Windows.Forms.Label();
            this.cmbDestination = new System.Windows.Forms.ComboBox();
            this.lblDeparts = new System.Windows.Forms.Label();
            this.dtpDeparts = new System.Windows.Forms.DateTimePicker();
            this.lblArrives = new System.Windows.Forms.Label();
            this.dtpArrives = new System.Windows.Forms.DateTimePicker();
            this.lblTimesHint = new System.Windows.Forms.Label();
            this.lblDays = new System.Windows.Forms.Label();
            this.clbDays = new System.Windows.Forms.CheckedListBox();
            this.btnAllDays = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblEditHint = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSchedules)).BeginInit();
            this.grpEdit.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvSchedules
            // 
            this.dgvSchedules.AllowUserToAddRows = false;
            this.dgvSchedules.AllowUserToDeleteRows = false;
            this.dgvSchedules.AllowUserToResizeRows = false;
            this.dgvSchedules.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSchedules.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvSchedules.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSchedules.MultiSelect = false;
            this.dgvSchedules.ReadOnly = true;
            this.dgvSchedules.RowHeadersVisible = false;
            this.dgvSchedules.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSchedules.Location = new System.Drawing.Point(12, 12);
            this.dgvSchedules.Name = "dgvSchedules";
            this.dgvSchedules.Size = new System.Drawing.Size(1076, 300);
            this.dgvSchedules.TabIndex = 1;
            this.dgvSchedules.SelectionChanged += new System.EventHandler(this.dgvSchedules_SelectionChanged);
            // 
            // grpEdit
            // 
            this.grpEdit.Controls.Add(this.lblFlightNumber);
            this.grpEdit.Controls.Add(this.txtFlightNumber);
            this.grpEdit.Controls.Add(this.lblAirline);
            this.grpEdit.Controls.Add(this.cmbAirline);
            this.grpEdit.Controls.Add(this.lblOrigin);
            this.grpEdit.Controls.Add(this.cmbOrigin);
            this.grpEdit.Controls.Add(this.lblDestination);
            this.grpEdit.Controls.Add(this.cmbDestination);
            this.grpEdit.Controls.Add(this.lblDeparts);
            this.grpEdit.Controls.Add(this.dtpDeparts);
            this.grpEdit.Controls.Add(this.lblArrives);
            this.grpEdit.Controls.Add(this.dtpArrives);
            this.grpEdit.Controls.Add(this.lblTimesHint);
            this.grpEdit.Controls.Add(this.lblDays);
            this.grpEdit.Controls.Add(this.clbDays);
            this.grpEdit.Controls.Add(this.btnAllDays);
            this.grpEdit.Controls.Add(this.btnAdd);
            this.grpEdit.Controls.Add(this.btnUpdate);
            this.grpEdit.Controls.Add(this.btnDelete);
            this.grpEdit.Controls.Add(this.btnClear);
            this.grpEdit.Controls.Add(this.lblEditHint);
            this.grpEdit.Location = new System.Drawing.Point(12, 322);
            this.grpEdit.Name = "grpEdit";
            this.grpEdit.Size = new System.Drawing.Size(1076, 306);
            this.grpEdit.TabIndex = 2;
            this.grpEdit.Text = "Add a new flight, or select one above to edit it";
            this.grpEdit.TabStop = false;
            // 
            // lblFlightNumber
            // 
            this.lblFlightNumber.AutoSize = true;
            this.lblFlightNumber.Location = new System.Drawing.Point(16, 36);
            this.lblFlightNumber.Name = "lblFlightNumber";
            this.lblFlightNumber.TabIndex = 1;
            this.lblFlightNumber.Text = "Flight number";
            // 
            // txtFlightNumber
            // 
            this.txtFlightNumber.MaxLength = 8;
            this.txtFlightNumber.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtFlightNumber.Location = new System.Drawing.Point(150, 33);
            this.txtFlightNumber.Name = "txtFlightNumber";
            this.txtFlightNumber.Size = new System.Drawing.Size(120, 27);
            this.txtFlightNumber.TabIndex = 2;
            // 
            // lblAirline
            // 
            this.lblAirline.AutoSize = true;
            this.lblAirline.Location = new System.Drawing.Point(16, 72);
            this.lblAirline.Name = "lblAirline";
            this.lblAirline.TabIndex = 3;
            this.lblAirline.Text = "Airline";
            // 
            // cmbAirline
            // 
            this.cmbAirline.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAirline.FormattingEnabled = true;
            this.cmbAirline.Location = new System.Drawing.Point(150, 69);
            this.cmbAirline.Name = "cmbAirline";
            this.cmbAirline.Size = new System.Drawing.Size(300, 28);
            this.cmbAirline.TabIndex = 4;
            // 
            // lblOrigin
            // 
            this.lblOrigin.AutoSize = true;
            this.lblOrigin.Location = new System.Drawing.Point(16, 108);
            this.lblOrigin.Name = "lblOrigin";
            this.lblOrigin.TabIndex = 5;
            this.lblOrigin.Text = "From";
            // 
            // cmbOrigin
            // 
            this.cmbOrigin.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOrigin.FormattingEnabled = true;
            this.cmbOrigin.Location = new System.Drawing.Point(150, 105);
            this.cmbOrigin.Name = "cmbOrigin";
            this.cmbOrigin.Size = new System.Drawing.Size(300, 28);
            this.cmbOrigin.TabIndex = 6;
            // 
            // lblDestination
            // 
            this.lblDestination.AutoSize = true;
            this.lblDestination.Location = new System.Drawing.Point(16, 144);
            this.lblDestination.Name = "lblDestination";
            this.lblDestination.TabIndex = 7;
            this.lblDestination.Text = "To";
            // 
            // cmbDestination
            // 
            this.cmbDestination.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDestination.FormattingEnabled = true;
            this.cmbDestination.Location = new System.Drawing.Point(150, 141);
            this.cmbDestination.Name = "cmbDestination";
            this.cmbDestination.Size = new System.Drawing.Size(300, 28);
            this.cmbDestination.TabIndex = 8;
            // 
            // lblDeparts
            // 
            this.lblDeparts.AutoSize = true;
            this.lblDeparts.Location = new System.Drawing.Point(16, 180);
            this.lblDeparts.Name = "lblDeparts";
            this.lblDeparts.TabIndex = 9;
            this.lblDeparts.Text = "Departs";
            // 
            // dtpDeparts
            // 
            this.dtpDeparts.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDeparts.CustomFormat = "HH:mm";
            this.dtpDeparts.ShowUpDown = true;
            this.dtpDeparts.Location = new System.Drawing.Point(150, 177);
            this.dtpDeparts.Name = "dtpDeparts";
            this.dtpDeparts.Size = new System.Drawing.Size(100, 27);
            this.dtpDeparts.TabIndex = 10;
            // 
            // lblArrives
            // 
            this.lblArrives.AutoSize = true;
            this.lblArrives.Location = new System.Drawing.Point(270, 180);
            this.lblArrives.Name = "lblArrives";
            this.lblArrives.TabIndex = 11;
            this.lblArrives.Text = "Arrives";
            // 
            // dtpArrives
            // 
            this.dtpArrives.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpArrives.CustomFormat = "HH:mm";
            this.dtpArrives.ShowUpDown = true;
            this.dtpArrives.Location = new System.Drawing.Point(340, 177);
            this.dtpArrives.Name = "dtpArrives";
            this.dtpArrives.Size = new System.Drawing.Size(100, 27);
            this.dtpArrives.TabIndex = 12;
            // 
            // lblTimesHint
            // 
            this.lblTimesHint.AutoSize = true;
            this.lblTimesHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblTimesHint.Location = new System.Drawing.Point(16, 214);
            this.lblTimesHint.Name = "lblTimesHint";
            this.lblTimesHint.TabIndex = 13;
            this.lblTimesHint.Text = "An arrival time earlier than the departure means the next day.";
            // 
            // lblDays
            // 
            this.lblDays.AutoSize = true;
            this.lblDays.Location = new System.Drawing.Point(500, 36);
            this.lblDays.Name = "lblDays";
            this.lblDays.TabIndex = 14;
            this.lblDays.Text = "Operating days";
            // 
            // clbDays
            // 
            this.clbDays.CheckOnClick = true;
            this.clbDays.FormattingEnabled = true;
            this.clbDays.Location = new System.Drawing.Point(630, 33);
            this.clbDays.Name = "clbDays";
            this.clbDays.Size = new System.Drawing.Size(150, 172);
            this.clbDays.TabIndex = 15;
            // 
            // btnAllDays
            // 
            this.btnAllDays.UseVisualStyleBackColor = true;
            this.btnAllDays.Location = new System.Drawing.Point(790, 33);
            this.btnAllDays.Name = "btnAllDays";
            this.btnAllDays.Size = new System.Drawing.Size(110, 34);
            this.btnAllDays.TabIndex = 16;
            this.btnAllDays.Text = "Every day";
            this.btnAllDays.Click += new System.EventHandler(this.btnAllDays_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Location = new System.Drawing.Point(150, 250);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(170, 38);
            this.btnAdd.TabIndex = 17;
            this.btnAdd.Text = "Add new flight";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Location = new System.Drawing.Point(330, 250);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(210, 38);
            this.btnUpdate.TabIndex = 18;
            this.btnUpdate.Text = "Save times and days";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Location = new System.Drawing.Point(550, 250);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(160, 38);
            this.btnDelete.TabIndex = 19;
            this.btnDelete.Text = "Delete flight";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClear
            // 
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Location = new System.Drawing.Point(720, 250);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(140, 38);
            this.btnClear.TabIndex = 20;
            this.btnClear.Text = "Clear";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // lblEditHint
            // 
            this.lblEditHint.AutoSize = true;
            this.lblEditHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblEditHint.Location = new System.Drawing.Point(500, 214);
            this.lblEditHint.Name = "lblEditHint";
            this.lblEditHint.TabIndex = 21;
            this.lblEditHint.Text = "For an existing flight only the times and days can change.";
            // 
            // SchedulesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1100, 640);
            this.Controls.Add(this.grpEdit);
            this.Controls.Add(this.dgvSchedules);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "SchedulesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Flight schedules";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.SchedulesForm_FormClosing);
            this.Load += new System.EventHandler(this.SchedulesForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSchedules)).EndInit();
            this.grpEdit.ResumeLayout(false);
            this.grpEdit.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvSchedules;
        private System.Windows.Forms.GroupBox grpEdit;
        private System.Windows.Forms.Label lblFlightNumber;
        private System.Windows.Forms.TextBox txtFlightNumber;
        private System.Windows.Forms.Label lblAirline;
        private System.Windows.Forms.ComboBox cmbAirline;
        private System.Windows.Forms.Label lblOrigin;
        private System.Windows.Forms.ComboBox cmbOrigin;
        private System.Windows.Forms.Label lblDestination;
        private System.Windows.Forms.ComboBox cmbDestination;
        private System.Windows.Forms.Label lblDeparts;
        private System.Windows.Forms.DateTimePicker dtpDeparts;
        private System.Windows.Forms.Label lblArrives;
        private System.Windows.Forms.DateTimePicker dtpArrives;
        private System.Windows.Forms.Label lblTimesHint;
        private System.Windows.Forms.Label lblDays;
        private System.Windows.Forms.CheckedListBox clbDays;
        private System.Windows.Forms.Button btnAllDays;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblEditHint;
    }
}
