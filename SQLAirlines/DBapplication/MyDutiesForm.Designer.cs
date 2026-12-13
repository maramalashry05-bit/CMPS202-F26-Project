namespace DBapplication
{
    partial class MyDutiesForm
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.dgvDuties = new System.Windows.Forms.DataGridView();
            this.grpTimes = new System.Windows.Forms.GroupBox();
            this.lblDeparture = new System.Windows.Forms.Label();
            this.dtpDeparture = new System.Windows.Forms.DateTimePicker();
            this.btnSaveDeparture = new System.Windows.Forms.Button();
            this.lblDepartureHint = new System.Windows.Forms.Label();
            this.lblArrival = new System.Windows.Forms.Label();
            this.dtpArrival = new System.Windows.Forms.DateTimePicker();
            this.btnSaveArrival = new System.Windows.Forms.Button();
            this.lblArrivalHint = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDuties)).BeginInit();
            this.grpTimes.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(12, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "My duties";
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = true;
            this.lblHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblHint.Location = new System.Drawing.Point(12, 40);
            this.lblHint.Name = "lblHint";
            this.lblHint.TabIndex = 1;
            this.lblHint.Text = "Select one of your flights to record its actual departure and arrival times.";
            // 
            // dgvDuties
            // 
            this.dgvDuties.AllowUserToAddRows = false;
            this.dgvDuties.AllowUserToDeleteRows = false;
            this.dgvDuties.AllowUserToResizeRows = false;
            this.dgvDuties.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDuties.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvDuties.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDuties.MultiSelect = false;
            this.dgvDuties.ReadOnly = true;
            this.dgvDuties.RowHeadersVisible = false;
            this.dgvDuties.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDuties.Location = new System.Drawing.Point(12, 68);
            this.dgvDuties.Name = "dgvDuties";
            this.dgvDuties.Size = new System.Drawing.Size(1176, 400);
            this.dgvDuties.TabIndex = 2;
            this.dgvDuties.SelectionChanged += new System.EventHandler(this.dgvDuties_SelectionChanged);
            // 
            // grpTimes
            // 
            this.grpTimes.Controls.Add(this.lblDeparture);
            this.grpTimes.Controls.Add(this.dtpDeparture);
            this.grpTimes.Controls.Add(this.btnSaveDeparture);
            this.grpTimes.Controls.Add(this.lblDepartureHint);
            this.grpTimes.Controls.Add(this.lblArrival);
            this.grpTimes.Controls.Add(this.dtpArrival);
            this.grpTimes.Controls.Add(this.btnSaveArrival);
            this.grpTimes.Controls.Add(this.lblArrivalHint);
            this.grpTimes.Location = new System.Drawing.Point(12, 480);
            this.grpTimes.Name = "grpTimes";
            this.grpTimes.Size = new System.Drawing.Size(1176, 120);
            this.grpTimes.TabIndex = 3;
            this.grpTimes.TabStop = false;
            this.grpTimes.Text = "Actual times of the selected flight";
            // 
            // lblDeparture
            // 
            this.lblDeparture.AutoSize = true;
            this.lblDeparture.Location = new System.Drawing.Point(15, 35);
            this.lblDeparture.Name = "lblDeparture";
            this.lblDeparture.TabIndex = 0;
            this.lblDeparture.Text = "Actual departure";
            // 
            // dtpDeparture
            // 
            this.dtpDeparture.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDeparture.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDeparture.CustomFormat = "yyyy-MM-dd  HH:mm";
            this.dtpDeparture.Location = new System.Drawing.Point(160, 31);
            this.dtpDeparture.Name = "dtpDeparture";
            this.dtpDeparture.Size = new System.Drawing.Size(200, 27);
            this.dtpDeparture.TabIndex = 1;
            // 
            // btnSaveDeparture
            // 
            this.btnSaveDeparture.UseVisualStyleBackColor = true;
            this.btnSaveDeparture.Location = new System.Drawing.Point(372, 27);
            this.btnSaveDeparture.Name = "btnSaveDeparture";
            this.btnSaveDeparture.Size = new System.Drawing.Size(190, 36);
            this.btnSaveDeparture.TabIndex = 2;
            this.btnSaveDeparture.Text = "Save departure";
            this.btnSaveDeparture.Click += new System.EventHandler(this.btnSaveDeparture_Click);
            // 
            // lblDepartureHint
            // 
            this.lblDepartureHint.AutoSize = true;
            this.lblDepartureHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblDepartureHint.Location = new System.Drawing.Point(580, 35);
            this.lblDepartureHint.Name = "lblDepartureHint";
            this.lblDepartureHint.TabIndex = 3;
            this.lblDepartureHint.Text = "Saving the departure marks the flight Departed and frees its gate.";
            // 
            // lblArrival
            // 
            this.lblArrival.AutoSize = true;
            this.lblArrival.Location = new System.Drawing.Point(15, 79);
            this.lblArrival.Name = "lblArrival";
            this.lblArrival.TabIndex = 4;
            this.lblArrival.Text = "Actual arrival";
            // 
            // dtpArrival
            // 
            this.dtpArrival.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpArrival.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpArrival.CustomFormat = "yyyy-MM-dd  HH:mm";
            this.dtpArrival.Location = new System.Drawing.Point(160, 75);
            this.dtpArrival.Name = "dtpArrival";
            this.dtpArrival.Size = new System.Drawing.Size(200, 27);
            this.dtpArrival.TabIndex = 5;
            // 
            // btnSaveArrival
            // 
            this.btnSaveArrival.UseVisualStyleBackColor = true;
            this.btnSaveArrival.Location = new System.Drawing.Point(372, 71);
            this.btnSaveArrival.Name = "btnSaveArrival";
            this.btnSaveArrival.Size = new System.Drawing.Size(190, 36);
            this.btnSaveArrival.TabIndex = 6;
            this.btnSaveArrival.Text = "Save arrival";
            this.btnSaveArrival.Click += new System.EventHandler(this.btnSaveArrival_Click);
            // 
            // lblArrivalHint
            // 
            this.lblArrivalHint.AutoSize = true;
            this.lblArrivalHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblArrivalHint.Location = new System.Drawing.Point(580, 79);
            this.lblArrivalHint.Name = "lblArrivalHint";
            this.lblArrivalHint.TabIndex = 7;
            this.lblArrivalHint.Text = "Saving the arrival marks the flight Landed.";
            // 
            // MyDutiesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1200, 612);
            this.Controls.Add(this.grpTimes);
            this.Controls.Add(this.dgvDuties);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "MyDutiesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "My duties";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MyDutiesForm_FormClosing);
            this.Load += new System.EventHandler(this.MyDutiesForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDuties)).EndInit();
            this.grpTimes.ResumeLayout(false);
            this.grpTimes.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.DataGridView dgvDuties;
        private System.Windows.Forms.GroupBox grpTimes;
        private System.Windows.Forms.Label lblDeparture;
        private System.Windows.Forms.DateTimePicker dtpDeparture;
        private System.Windows.Forms.Button btnSaveDeparture;
        private System.Windows.Forms.Label lblDepartureHint;
        private System.Windows.Forms.Label lblArrival;
        private System.Windows.Forms.DateTimePicker dtpArrival;
        private System.Windows.Forms.Button btnSaveArrival;
        private System.Windows.Forms.Label lblArrivalHint;
    }
}
