namespace DBapplication
{
    partial class CheckInBaggageForm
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
            this.grpFlight = new System.Windows.Forms.GroupBox();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblFlight = new System.Windows.Forms.Label();
            this.cmbFlight = new System.Windows.Forms.ComboBox();
            this.lblRate = new System.Windows.Forms.Label();
            this.grpTickets = new System.Windows.Forms.GroupBox();
            this.dgvTickets = new System.Windows.Forms.DataGridView();
            this.grpBag = new System.Windows.Forms.GroupBox();
            this.lblPassenger = new System.Windows.Forms.Label();
            this.lblTag = new System.Windows.Forms.Label();
            this.txtTag = new System.Windows.Forms.TextBox();
            this.btnNewTag = new System.Windows.Forms.Button();
            this.lblWeight = new System.Windows.Forms.Label();
            this.numWeight = new System.Windows.Forms.NumericUpDown();
            this.lblFee = new System.Windows.Forms.Label();
            this.lblHandling = new System.Windows.Forms.Label();
            this.txtHandling = new System.Windows.Forms.TextBox();
            this.lblHandlingHint = new System.Windows.Forms.Label();
            this.btnCheckIn = new System.Windows.Forms.Button();
            this.grpBags = new System.Windows.Forms.GroupBox();
            this.dgvBags = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTickets)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numWeight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBags)).BeginInit();
            this.grpFlight.SuspendLayout();
            this.grpTickets.SuspendLayout();
            this.grpBag.SuspendLayout();
            this.grpBags.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpFlight
            // 
            this.grpFlight.Controls.Add(this.lblDate);
            this.grpFlight.Controls.Add(this.dtpDate);
            this.grpFlight.Controls.Add(this.lblFlight);
            this.grpFlight.Controls.Add(this.cmbFlight);
            this.grpFlight.Controls.Add(this.lblRate);
            this.grpFlight.Location = new System.Drawing.Point(12, 12);
            this.grpFlight.Name = "grpFlight";
            this.grpFlight.Size = new System.Drawing.Size(1176, 70);
            this.grpFlight.TabIndex = 0;
            this.grpFlight.TabStop = false;
            this.grpFlight.Text = "Departing flight";
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(15, 32);
            this.lblDate.Name = "lblDate";
            this.lblDate.TabIndex = 0;
            this.lblDate.Text = "Date";
            // 
            // dtpDate
            // 
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Location = new System.Drawing.Point(65, 28);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(140, 27);
            this.dtpDate.TabIndex = 1;
            this.dtpDate.ValueChanged += new System.EventHandler(this.dtpDate_ValueChanged);
            // 
            // lblFlight
            // 
            this.lblFlight.AutoSize = true;
            this.lblFlight.Location = new System.Drawing.Point(225, 32);
            this.lblFlight.Name = "lblFlight";
            this.lblFlight.TabIndex = 2;
            this.lblFlight.Text = "Flight";
            // 
            // cmbFlight
            // 
            this.cmbFlight.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFlight.FormattingEnabled = true;
            this.cmbFlight.Location = new System.Drawing.Point(285, 28);
            this.cmbFlight.Name = "cmbFlight";
            this.cmbFlight.Size = new System.Drawing.Size(520, 28);
            this.cmbFlight.TabIndex = 3;
            this.cmbFlight.SelectedIndexChanged += new System.EventHandler(this.cmbFlight_SelectedIndexChanged);
            // 
            // lblRate
            // 
            this.lblRate.AutoSize = true;
            this.lblRate.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblRate.Location = new System.Drawing.Point(820, 32);
            this.lblRate.Name = "lblRate";
            this.lblRate.TabIndex = 4;
            this.lblRate.Text = "";
            // 
            // grpTickets
            // 
            this.grpTickets.Controls.Add(this.dgvTickets);
            this.grpTickets.Location = new System.Drawing.Point(12, 92);
            this.grpTickets.Name = "grpTickets";
            this.grpTickets.Size = new System.Drawing.Size(580, 300);
            this.grpTickets.TabIndex = 1;
            this.grpTickets.TabStop = false;
            this.grpTickets.Text = "Passengers on this flight";
            // 
            // dgvTickets
            // 
            this.dgvTickets.AllowUserToAddRows = false;
            this.dgvTickets.AllowUserToDeleteRows = false;
            this.dgvTickets.AllowUserToResizeRows = false;
            this.dgvTickets.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTickets.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvTickets.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTickets.MultiSelect = false;
            this.dgvTickets.ReadOnly = true;
            this.dgvTickets.RowHeadersVisible = false;
            this.dgvTickets.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTickets.Location = new System.Drawing.Point(12, 28);
            this.dgvTickets.Name = "dgvTickets";
            this.dgvTickets.Size = new System.Drawing.Size(556, 260);
            this.dgvTickets.TabIndex = 0;
            this.dgvTickets.SelectionChanged += new System.EventHandler(this.dgvTickets_SelectionChanged);
            // 
            // grpBag
            // 
            this.grpBag.Controls.Add(this.lblPassenger);
            this.grpBag.Controls.Add(this.lblTag);
            this.grpBag.Controls.Add(this.txtTag);
            this.grpBag.Controls.Add(this.btnNewTag);
            this.grpBag.Controls.Add(this.lblWeight);
            this.grpBag.Controls.Add(this.numWeight);
            this.grpBag.Controls.Add(this.lblFee);
            this.grpBag.Controls.Add(this.lblHandling);
            this.grpBag.Controls.Add(this.txtHandling);
            this.grpBag.Controls.Add(this.lblHandlingHint);
            this.grpBag.Controls.Add(this.btnCheckIn);
            this.grpBag.Location = new System.Drawing.Point(604, 92);
            this.grpBag.Name = "grpBag";
            this.grpBag.Size = new System.Drawing.Size(584, 300);
            this.grpBag.TabIndex = 2;
            this.grpBag.TabStop = false;
            this.grpBag.Text = "Check in a bag for the selected passenger";
            // 
            // lblPassenger
            // 
            this.lblPassenger.AutoSize = true;
            this.lblPassenger.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPassenger.Location = new System.Drawing.Point(15, 32);
            this.lblPassenger.Name = "lblPassenger";
            this.lblPassenger.TabIndex = 0;
            this.lblPassenger.Text = "No passenger selected";
            // 
            // lblTag
            // 
            this.lblTag.AutoSize = true;
            this.lblTag.Location = new System.Drawing.Point(15, 72);
            this.lblTag.Name = "lblTag";
            this.lblTag.TabIndex = 1;
            this.lblTag.Text = "Bag tag";
            // 
            // txtTag
            // 
            this.txtTag.MaxLength = 12;
            this.txtTag.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtTag.Location = new System.Drawing.Point(165, 69);
            this.txtTag.Name = "txtTag";
            this.txtTag.Size = new System.Drawing.Size(160, 27);
            this.txtTag.TabIndex = 2;
            // 
            // btnNewTag
            // 
            this.btnNewTag.UseVisualStyleBackColor = true;
            this.btnNewTag.Location = new System.Drawing.Point(335, 66);
            this.btnNewTag.Name = "btnNewTag";
            this.btnNewTag.Size = new System.Drawing.Size(120, 34);
            this.btnNewTag.TabIndex = 3;
            this.btnNewTag.Text = "New tag";
            this.btnNewTag.Click += new System.EventHandler(this.btnNewTag_Click);
            // 
            // lblWeight
            // 
            this.lblWeight.AutoSize = true;
            this.lblWeight.Location = new System.Drawing.Point(15, 112);
            this.lblWeight.Name = "lblWeight";
            this.lblWeight.TabIndex = 4;
            this.lblWeight.Text = "Weight (kg)";
            // 
            // numWeight
            // 
            this.numWeight.DecimalPlaces = 1;
            this.numWeight.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            this.numWeight.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            this.numWeight.Minimum = new decimal(new int[] { 1, 0, 0, 65536 });
            this.numWeight.Value = new decimal(new int[] { 20, 0, 0, 0 });
            this.numWeight.Location = new System.Drawing.Point(165, 109);
            this.numWeight.Name = "numWeight";
            this.numWeight.Size = new System.Drawing.Size(100, 27);
            this.numWeight.TabIndex = 5;
            this.numWeight.ValueChanged += new System.EventHandler(this.numWeight_ValueChanged);
            // 
            // lblFee
            // 
            this.lblFee.AutoSize = true;
            this.lblFee.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblFee.Location = new System.Drawing.Point(280, 112);
            this.lblFee.Name = "lblFee";
            this.lblFee.TabIndex = 6;
            this.lblFee.Text = "";
            // 
            // lblHandling
            // 
            this.lblHandling.AutoSize = true;
            this.lblHandling.Location = new System.Drawing.Point(15, 152);
            this.lblHandling.Name = "lblHandling";
            this.lblHandling.TabIndex = 7;
            this.lblHandling.Text = "Special handling";
            // 
            // txtHandling
            // 
            this.txtHandling.MaxLength = 100;
            this.txtHandling.Location = new System.Drawing.Point(165, 149);
            this.txtHandling.Name = "txtHandling";
            this.txtHandling.Size = new System.Drawing.Size(290, 27);
            this.txtHandling.TabIndex = 8;
            // 
            // lblHandlingHint
            // 
            this.lblHandlingHint.AutoSize = true;
            this.lblHandlingHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblHandlingHint.Location = new System.Drawing.Point(165, 180);
            this.lblHandlingHint.Name = "lblHandlingHint";
            this.lblHandlingHint.TabIndex = 9;
            this.lblHandlingHint.Text = "Optional, e.g. Fragile, Medical or Oversized";
            // 
            // btnCheckIn
            // 
            this.btnCheckIn.UseVisualStyleBackColor = true;
            this.btnCheckIn.Location = new System.Drawing.Point(165, 225);
            this.btnCheckIn.Name = "btnCheckIn";
            this.btnCheckIn.Size = new System.Drawing.Size(200, 40);
            this.btnCheckIn.TabIndex = 10;
            this.btnCheckIn.Text = "Check in bag";
            this.btnCheckIn.Click += new System.EventHandler(this.btnCheckIn_Click);
            // 
            // grpBags
            // 
            this.grpBags.Controls.Add(this.dgvBags);
            this.grpBags.Location = new System.Drawing.Point(12, 402);
            this.grpBags.Name = "grpBags";
            this.grpBags.Size = new System.Drawing.Size(1176, 226);
            this.grpBags.TabIndex = 3;
            this.grpBags.TabStop = false;
            this.grpBags.Text = "Bags checked in on this flight";
            // 
            // dgvBags
            // 
            this.dgvBags.AllowUserToAddRows = false;
            this.dgvBags.AllowUserToDeleteRows = false;
            this.dgvBags.AllowUserToResizeRows = false;
            this.dgvBags.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBags.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvBags.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBags.MultiSelect = false;
            this.dgvBags.ReadOnly = true;
            this.dgvBags.RowHeadersVisible = false;
            this.dgvBags.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBags.Location = new System.Drawing.Point(12, 28);
            this.dgvBags.Name = "dgvBags";
            this.dgvBags.Size = new System.Drawing.Size(1152, 186);
            this.dgvBags.TabIndex = 0;
            // 
            // CheckInBaggageForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1200, 640);
            this.Controls.Add(this.grpBags);
            this.Controls.Add(this.grpBag);
            this.Controls.Add(this.grpTickets);
            this.Controls.Add(this.grpFlight);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "CheckInBaggageForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Check in baggage";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.CheckInBaggageForm_FormClosing);
            this.Load += new System.EventHandler(this.CheckInBaggageForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTickets)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numWeight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBags)).EndInit();
            this.grpFlight.ResumeLayout(false);
            this.grpFlight.PerformLayout();
            this.grpTickets.ResumeLayout(false);
            this.grpTickets.PerformLayout();
            this.grpBag.ResumeLayout(false);
            this.grpBag.PerformLayout();
            this.grpBags.ResumeLayout(false);
            this.grpBags.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpFlight;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblFlight;
        private System.Windows.Forms.ComboBox cmbFlight;
        private System.Windows.Forms.Label lblRate;
        private System.Windows.Forms.GroupBox grpTickets;
        private System.Windows.Forms.DataGridView dgvTickets;
        private System.Windows.Forms.GroupBox grpBag;
        private System.Windows.Forms.Label lblPassenger;
        private System.Windows.Forms.Label lblTag;
        private System.Windows.Forms.TextBox txtTag;
        private System.Windows.Forms.Button btnNewTag;
        private System.Windows.Forms.Label lblWeight;
        private System.Windows.Forms.NumericUpDown numWeight;
        private System.Windows.Forms.Label lblFee;
        private System.Windows.Forms.Label lblHandling;
        private System.Windows.Forms.TextBox txtHandling;
        private System.Windows.Forms.Label lblHandlingHint;
        private System.Windows.Forms.Button btnCheckIn;
        private System.Windows.Forms.GroupBox grpBags;
        private System.Windows.Forms.DataGridView dgvBags;
    }
}
