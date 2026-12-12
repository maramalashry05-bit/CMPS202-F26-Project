namespace DBapplication
{
    partial class AirlinesAircraftForm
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
            this.grpAirlines = new System.Windows.Forms.GroupBox();
            this.dgvAirlines = new System.Windows.Forms.DataGridView();
            this.lblAirlineCode = new System.Windows.Forms.Label();
            this.txtAirlineCode = new System.Windows.Forms.TextBox();
            this.lblAirlineName = new System.Windows.Forms.Label();
            this.txtAirlineName = new System.Windows.Forms.TextBox();
            this.lblAirlineCountry = new System.Windows.Forms.Label();
            this.txtAirlineCountry = new System.Windows.Forms.TextBox();
            this.lblRate = new System.Windows.Forms.Label();
            this.numRate = new System.Windows.Forms.NumericUpDown();
            this.btnAddAirline = new System.Windows.Forms.Button();
            this.btnUpdateRate = new System.Windows.Forms.Button();
            this.lblAirlineHint = new System.Windows.Forms.Label();
            this.grpAircraft = new System.Windows.Forms.GroupBox();
            this.lblShowAirline = new System.Windows.Forms.Label();
            this.cmbFilterAirline = new System.Windows.Forms.ComboBox();
            this.dgvAircraft = new System.Windows.Forms.DataGridView();
            this.lblReg = new System.Windows.Forms.Label();
            this.txtReg = new System.Windows.Forms.TextBox();
            this.lblSeats = new System.Windows.Forms.Label();
            this.numSeats = new System.Windows.Forms.NumericUpDown();
            this.lblModel = new System.Windows.Forms.Label();
            this.txtModel = new System.Windows.Forms.TextBox();
            this.lblAircraftAirline = new System.Windows.Forms.Label();
            this.cmbAircraftAirline = new System.Windows.Forms.ComboBox();
            this.btnAddAircraft = new System.Windows.Forms.Button();
            this.lblNewStatus = new System.Windows.Forms.Label();
            this.cmbAircraftStatus = new System.Windows.Forms.ComboBox();
            this.btnSetAircraftStatus = new System.Windows.Forms.Button();
            this.lblAircraftHint = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAirlines)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAircraft)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSeats)).BeginInit();
            this.grpAirlines.SuspendLayout();
            this.grpAircraft.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpAirlines
            // 
            this.grpAirlines.Controls.Add(this.dgvAirlines);
            this.grpAirlines.Controls.Add(this.lblAirlineCode);
            this.grpAirlines.Controls.Add(this.txtAirlineCode);
            this.grpAirlines.Controls.Add(this.lblAirlineName);
            this.grpAirlines.Controls.Add(this.txtAirlineName);
            this.grpAirlines.Controls.Add(this.lblAirlineCountry);
            this.grpAirlines.Controls.Add(this.txtAirlineCountry);
            this.grpAirlines.Controls.Add(this.lblRate);
            this.grpAirlines.Controls.Add(this.numRate);
            this.grpAirlines.Controls.Add(this.btnAddAirline);
            this.grpAirlines.Controls.Add(this.btnUpdateRate);
            this.grpAirlines.Controls.Add(this.lblAirlineHint);
            this.grpAirlines.Location = new System.Drawing.Point(12, 12);
            this.grpAirlines.Name = "grpAirlines";
            this.grpAirlines.Size = new System.Drawing.Size(520, 616);
            this.grpAirlines.TabIndex = 1;
            this.grpAirlines.Text = "Airlines";
            this.grpAirlines.TabStop = false;
            // 
            // dgvAirlines
            // 
            this.dgvAirlines.AllowUserToAddRows = false;
            this.dgvAirlines.AllowUserToDeleteRows = false;
            this.dgvAirlines.AllowUserToResizeRows = false;
            this.dgvAirlines.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAirlines.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvAirlines.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAirlines.MultiSelect = false;
            this.dgvAirlines.ReadOnly = true;
            this.dgvAirlines.RowHeadersVisible = false;
            this.dgvAirlines.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAirlines.Location = new System.Drawing.Point(12, 28);
            this.dgvAirlines.Name = "dgvAirlines";
            this.dgvAirlines.Size = new System.Drawing.Size(496, 330);
            this.dgvAirlines.TabIndex = 1;
            // 
            // lblAirlineCode
            // 
            this.lblAirlineCode.AutoSize = true;
            this.lblAirlineCode.Location = new System.Drawing.Point(12, 374);
            this.lblAirlineCode.Name = "lblAirlineCode";
            this.lblAirlineCode.TabIndex = 2;
            this.lblAirlineCode.Text = "Code (2 letters)";
            // 
            // txtAirlineCode
            // 
            this.txtAirlineCode.MaxLength = 2;
            this.txtAirlineCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtAirlineCode.Location = new System.Drawing.Point(170, 371);
            this.txtAirlineCode.Name = "txtAirlineCode";
            this.txtAirlineCode.Size = new System.Drawing.Size(70, 27);
            this.txtAirlineCode.TabIndex = 3;
            // 
            // lblAirlineName
            // 
            this.lblAirlineName.AutoSize = true;
            this.lblAirlineName.Location = new System.Drawing.Point(12, 410);
            this.lblAirlineName.Name = "lblAirlineName";
            this.lblAirlineName.TabIndex = 4;
            this.lblAirlineName.Text = "Airline name";
            // 
            // txtAirlineName
            // 
            this.txtAirlineName.MaxLength = 100;
            this.txtAirlineName.Location = new System.Drawing.Point(170, 407);
            this.txtAirlineName.Name = "txtAirlineName";
            this.txtAirlineName.Size = new System.Drawing.Size(330, 27);
            this.txtAirlineName.TabIndex = 5;
            // 
            // lblAirlineCountry
            // 
            this.lblAirlineCountry.AutoSize = true;
            this.lblAirlineCountry.Location = new System.Drawing.Point(12, 446);
            this.lblAirlineCountry.Name = "lblAirlineCountry";
            this.lblAirlineCountry.TabIndex = 6;
            this.lblAirlineCountry.Text = "Country";
            // 
            // txtAirlineCountry
            // 
            this.txtAirlineCountry.MaxLength = 60;
            this.txtAirlineCountry.Location = new System.Drawing.Point(170, 443);
            this.txtAirlineCountry.Name = "txtAirlineCountry";
            this.txtAirlineCountry.Size = new System.Drawing.Size(330, 27);
            this.txtAirlineCountry.TabIndex = 7;
            // 
            // lblRate
            // 
            this.lblRate.AutoSize = true;
            this.lblRate.Location = new System.Drawing.Point(12, 482);
            this.lblRate.Name = "lblRate";
            this.lblRate.TabIndex = 8;
            this.lblRate.Text = "Excess baggage / kg";
            // 
            // numRate
            // 
            this.numRate.DecimalPlaces = 2;
            this.numRate.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.numRate.Location = new System.Drawing.Point(170, 480);
            this.numRate.Name = "numRate";
            this.numRate.Size = new System.Drawing.Size(120, 27);
            this.numRate.TabIndex = 9;
            // 
            // btnAddAirline
            // 
            this.btnAddAirline.UseVisualStyleBackColor = true;
            this.btnAddAirline.Location = new System.Drawing.Point(170, 525);
            this.btnAddAirline.Name = "btnAddAirline";
            this.btnAddAirline.Size = new System.Drawing.Size(150, 34);
            this.btnAddAirline.TabIndex = 10;
            this.btnAddAirline.Text = "Add airline";
            this.btnAddAirline.Click += new System.EventHandler(this.btnAddAirline_Click);
            // 
            // btnUpdateRate
            // 
            this.btnUpdateRate.UseVisualStyleBackColor = true;
            this.btnUpdateRate.Location = new System.Drawing.Point(330, 525);
            this.btnUpdateRate.Name = "btnUpdateRate";
            this.btnUpdateRate.Size = new System.Drawing.Size(170, 34);
            this.btnUpdateRate.TabIndex = 11;
            this.btnUpdateRate.Text = "Save rate of selected";
            this.btnUpdateRate.Click += new System.EventHandler(this.btnUpdateRate_Click);
            // 
            // lblAirlineHint
            // 
            this.lblAirlineHint.AutoSize = true;
            this.lblAirlineHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblAirlineHint.Location = new System.Drawing.Point(12, 572);
            this.lblAirlineHint.Name = "lblAirlineHint";
            this.lblAirlineHint.TabIndex = 12;
            this.lblAirlineHint.Text = "Select an airline to change its excess baggage rate.";
            // 
            // grpAircraft
            // 
            this.grpAircraft.Controls.Add(this.lblShowAirline);
            this.grpAircraft.Controls.Add(this.cmbFilterAirline);
            this.grpAircraft.Controls.Add(this.dgvAircraft);
            this.grpAircraft.Controls.Add(this.lblReg);
            this.grpAircraft.Controls.Add(this.txtReg);
            this.grpAircraft.Controls.Add(this.lblSeats);
            this.grpAircraft.Controls.Add(this.numSeats);
            this.grpAircraft.Controls.Add(this.lblModel);
            this.grpAircraft.Controls.Add(this.txtModel);
            this.grpAircraft.Controls.Add(this.lblAircraftAirline);
            this.grpAircraft.Controls.Add(this.cmbAircraftAirline);
            this.grpAircraft.Controls.Add(this.btnAddAircraft);
            this.grpAircraft.Controls.Add(this.lblNewStatus);
            this.grpAircraft.Controls.Add(this.cmbAircraftStatus);
            this.grpAircraft.Controls.Add(this.btnSetAircraftStatus);
            this.grpAircraft.Controls.Add(this.lblAircraftHint);
            this.grpAircraft.Location = new System.Drawing.Point(544, 12);
            this.grpAircraft.Name = "grpAircraft";
            this.grpAircraft.Size = new System.Drawing.Size(544, 616);
            this.grpAircraft.TabIndex = 2;
            this.grpAircraft.Text = "Aircraft";
            this.grpAircraft.TabStop = false;
            // 
            // lblShowAirline
            // 
            this.lblShowAirline.AutoSize = true;
            this.lblShowAirline.Location = new System.Drawing.Point(12, 31);
            this.lblShowAirline.Name = "lblShowAirline";
            this.lblShowAirline.TabIndex = 1;
            this.lblShowAirline.Text = "Show airline";
            // 
            // cmbFilterAirline
            // 
            this.cmbFilterAirline.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterAirline.FormattingEnabled = true;
            this.cmbFilterAirline.Location = new System.Drawing.Point(120, 28);
            this.cmbFilterAirline.Name = "cmbFilterAirline";
            this.cmbFilterAirline.Size = new System.Drawing.Size(300, 28);
            this.cmbFilterAirline.TabIndex = 2;
            this.cmbFilterAirline.SelectedIndexChanged += new System.EventHandler(this.cmbFilterAirline_SelectedIndexChanged);
            // 
            // dgvAircraft
            // 
            this.dgvAircraft.AllowUserToAddRows = false;
            this.dgvAircraft.AllowUserToDeleteRows = false;
            this.dgvAircraft.AllowUserToResizeRows = false;
            this.dgvAircraft.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAircraft.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvAircraft.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAircraft.MultiSelect = false;
            this.dgvAircraft.ReadOnly = true;
            this.dgvAircraft.RowHeadersVisible = false;
            this.dgvAircraft.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAircraft.Location = new System.Drawing.Point(12, 64);
            this.dgvAircraft.Name = "dgvAircraft";
            this.dgvAircraft.Size = new System.Drawing.Size(520, 294);
            this.dgvAircraft.TabIndex = 3;
            // 
            // lblReg
            // 
            this.lblReg.AutoSize = true;
            this.lblReg.Location = new System.Drawing.Point(12, 374);
            this.lblReg.Name = "lblReg";
            this.lblReg.TabIndex = 4;
            this.lblReg.Text = "Registration";
            // 
            // txtReg
            // 
            this.txtReg.MaxLength = 10;
            this.txtReg.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtReg.Location = new System.Drawing.Point(140, 371);
            this.txtReg.Name = "txtReg";
            this.txtReg.Size = new System.Drawing.Size(140, 27);
            this.txtReg.TabIndex = 5;
            // 
            // lblSeats
            // 
            this.lblSeats.AutoSize = true;
            this.lblSeats.Location = new System.Drawing.Point(300, 374);
            this.lblSeats.Name = "lblSeats";
            this.lblSeats.TabIndex = 6;
            this.lblSeats.Text = "Seats";
            // 
            // numSeats
            // 
            this.numSeats.Maximum = new decimal(new int[] { 900, 0, 0, 0 });
            this.numSeats.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numSeats.Value = new decimal(new int[] { 180, 0, 0, 0 });
            this.numSeats.Location = new System.Drawing.Point(360, 372);
            this.numSeats.Name = "numSeats";
            this.numSeats.Size = new System.Drawing.Size(90, 27);
            this.numSeats.TabIndex = 7;
            // 
            // lblModel
            // 
            this.lblModel.AutoSize = true;
            this.lblModel.Location = new System.Drawing.Point(12, 410);
            this.lblModel.Name = "lblModel";
            this.lblModel.TabIndex = 8;
            this.lblModel.Text = "Model";
            // 
            // txtModel
            // 
            this.txtModel.MaxLength = 50;
            this.txtModel.Location = new System.Drawing.Point(140, 407);
            this.txtModel.Name = "txtModel";
            this.txtModel.Size = new System.Drawing.Size(310, 27);
            this.txtModel.TabIndex = 9;
            // 
            // lblAircraftAirline
            // 
            this.lblAircraftAirline.AutoSize = true;
            this.lblAircraftAirline.Location = new System.Drawing.Point(12, 446);
            this.lblAircraftAirline.Name = "lblAircraftAirline";
            this.lblAircraftAirline.TabIndex = 10;
            this.lblAircraftAirline.Text = "Airline";
            // 
            // cmbAircraftAirline
            // 
            this.cmbAircraftAirline.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAircraftAirline.FormattingEnabled = true;
            this.cmbAircraftAirline.Location = new System.Drawing.Point(140, 443);
            this.cmbAircraftAirline.Name = "cmbAircraftAirline";
            this.cmbAircraftAirline.Size = new System.Drawing.Size(310, 28);
            this.cmbAircraftAirline.TabIndex = 11;
            // 
            // btnAddAircraft
            // 
            this.btnAddAircraft.UseVisualStyleBackColor = true;
            this.btnAddAircraft.Location = new System.Drawing.Point(140, 482);
            this.btnAddAircraft.Name = "btnAddAircraft";
            this.btnAddAircraft.Size = new System.Drawing.Size(150, 34);
            this.btnAddAircraft.TabIndex = 12;
            this.btnAddAircraft.Text = "Add aircraft";
            this.btnAddAircraft.Click += new System.EventHandler(this.btnAddAircraft_Click);
            // 
            // lblNewStatus
            // 
            this.lblNewStatus.AutoSize = true;
            this.lblNewStatus.Location = new System.Drawing.Point(12, 538);
            this.lblNewStatus.Name = "lblNewStatus";
            this.lblNewStatus.TabIndex = 13;
            this.lblNewStatus.Text = "Selected aircraft";
            // 
            // cmbAircraftStatus
            // 
            this.cmbAircraftStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAircraftStatus.FormattingEnabled = true;
            this.cmbAircraftStatus.Location = new System.Drawing.Point(140, 535);
            this.cmbAircraftStatus.Name = "cmbAircraftStatus";
            this.cmbAircraftStatus.Size = new System.Drawing.Size(150, 28);
            this.cmbAircraftStatus.TabIndex = 14;
            // 
            // btnSetAircraftStatus
            // 
            this.btnSetAircraftStatus.UseVisualStyleBackColor = true;
            this.btnSetAircraftStatus.Location = new System.Drawing.Point(300, 532);
            this.btnSetAircraftStatus.Name = "btnSetAircraftStatus";
            this.btnSetAircraftStatus.Size = new System.Drawing.Size(150, 34);
            this.btnSetAircraftStatus.TabIndex = 15;
            this.btnSetAircraftStatus.Text = "Set status";
            this.btnSetAircraftStatus.Click += new System.EventHandler(this.btnSetAircraftStatus_Click);
            // 
            // lblAircraftHint
            // 
            this.lblAircraftHint.AutoSize = true;
            this.lblAircraftHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblAircraftHint.Location = new System.Drawing.Point(12, 576);
            this.lblAircraftHint.Name = "lblAircraftHint";
            this.lblAircraftHint.TabIndex = 16;
            this.lblAircraftHint.Text = "An aircraft with upcoming flights must stay Active.";
            // 
            // AirlinesAircraftForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1100, 640);
            this.Controls.Add(this.grpAircraft);
            this.Controls.Add(this.grpAirlines);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "AirlinesAircraftForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Airlines and aircraft";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AirlinesAircraftForm_FormClosing);
            this.Load += new System.EventHandler(this.AirlinesAircraftForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAirlines)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAircraft)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSeats)).EndInit();
            this.grpAirlines.ResumeLayout(false);
            this.grpAirlines.PerformLayout();
            this.grpAircraft.ResumeLayout(false);
            this.grpAircraft.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpAirlines;
        private System.Windows.Forms.DataGridView dgvAirlines;
        private System.Windows.Forms.Label lblAirlineCode;
        private System.Windows.Forms.TextBox txtAirlineCode;
        private System.Windows.Forms.Label lblAirlineName;
        private System.Windows.Forms.TextBox txtAirlineName;
        private System.Windows.Forms.Label lblAirlineCountry;
        private System.Windows.Forms.TextBox txtAirlineCountry;
        private System.Windows.Forms.Label lblRate;
        private System.Windows.Forms.NumericUpDown numRate;
        private System.Windows.Forms.Button btnAddAirline;
        private System.Windows.Forms.Button btnUpdateRate;
        private System.Windows.Forms.Label lblAirlineHint;
        private System.Windows.Forms.GroupBox grpAircraft;
        private System.Windows.Forms.Label lblShowAirline;
        private System.Windows.Forms.ComboBox cmbFilterAirline;
        private System.Windows.Forms.DataGridView dgvAircraft;
        private System.Windows.Forms.Label lblReg;
        private System.Windows.Forms.TextBox txtReg;
        private System.Windows.Forms.Label lblSeats;
        private System.Windows.Forms.NumericUpDown numSeats;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.TextBox txtModel;
        private System.Windows.Forms.Label lblAircraftAirline;
        private System.Windows.Forms.ComboBox cmbAircraftAirline;
        private System.Windows.Forms.Button btnAddAircraft;
        private System.Windows.Forms.Label lblNewStatus;
        private System.Windows.Forms.ComboBox cmbAircraftStatus;
        private System.Windows.Forms.Button btnSetAircraftStatus;
        private System.Windows.Forms.Label lblAircraftHint;
    }
}
