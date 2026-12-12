namespace DBapplication
{
    partial class GenerateFlightsForm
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
            this.lblFlight = new System.Windows.Forms.Label();
            this.cmbFlight = new System.Windows.Forms.ComboBox();
            this.lblDays = new System.Windows.Forms.Label();
            this.lblDaysValue = new System.Windows.Forms.Label();
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.lblAircraft = new System.Windows.Forms.Label();
            this.cmbAircraft = new System.Windows.Forms.ComboBox();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.lblHint = new System.Windows.Forms.Label();
            this.lblResult = new System.Windows.Forms.Label();
            this.dgvFlights = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFlights)).BeginInit();
            this.SuspendLayout();
            // 
            // lblFlight
            // 
            this.lblFlight.AutoSize = true;
            this.lblFlight.Location = new System.Drawing.Point(16, 19);
            this.lblFlight.Name = "lblFlight";
            this.lblFlight.TabIndex = 1;
            this.lblFlight.Text = "Flight";
            // 
            // cmbFlight
            // 
            this.cmbFlight.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFlight.FormattingEnabled = true;
            this.cmbFlight.Location = new System.Drawing.Point(140, 16);
            this.cmbFlight.Name = "cmbFlight";
            this.cmbFlight.Size = new System.Drawing.Size(360, 28);
            this.cmbFlight.TabIndex = 2;
            this.cmbFlight.SelectedIndexChanged += new System.EventHandler(this.cmbFlight_SelectedIndexChanged);
            // 
            // lblDays
            // 
            this.lblDays.AutoSize = true;
            this.lblDays.Location = new System.Drawing.Point(520, 19);
            this.lblDays.Name = "lblDays";
            this.lblDays.TabIndex = 3;
            this.lblDays.Text = "Operates on:";
            // 
            // lblDaysValue
            // 
            this.lblDaysValue.AutoSize = true;
            this.lblDaysValue.Location = new System.Drawing.Point(620, 19);
            this.lblDaysValue.Name = "lblDaysValue";
            this.lblDaysValue.TabIndex = 4;
            this.lblDaysValue.Text = "-";
            // 
            // lblFrom
            // 
            this.lblFrom.AutoSize = true;
            this.lblFrom.Location = new System.Drawing.Point(16, 57);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.TabIndex = 5;
            this.lblFrom.Text = "From date";
            // 
            // dtpFrom
            // 
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new System.Drawing.Point(140, 54);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(150, 27);
            this.dtpFrom.TabIndex = 6;
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Location = new System.Drawing.Point(310, 57);
            this.lblTo.Name = "lblTo";
            this.lblTo.TabIndex = 7;
            this.lblTo.Text = "To date";
            // 
            // dtpTo
            // 
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Location = new System.Drawing.Point(380, 54);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(150, 27);
            this.dtpTo.TabIndex = 8;
            // 
            // lblAircraft
            // 
            this.lblAircraft.AutoSize = true;
            this.lblAircraft.Location = new System.Drawing.Point(16, 95);
            this.lblAircraft.Name = "lblAircraft";
            this.lblAircraft.TabIndex = 9;
            this.lblAircraft.Text = "Aircraft";
            // 
            // cmbAircraft
            // 
            this.cmbAircraft.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAircraft.FormattingEnabled = true;
            this.cmbAircraft.Location = new System.Drawing.Point(140, 92);
            this.cmbAircraft.Name = "cmbAircraft";
            this.cmbAircraft.Size = new System.Drawing.Size(390, 28);
            this.cmbAircraft.TabIndex = 10;
            // 
            // btnGenerate
            // 
            this.btnGenerate.UseVisualStyleBackColor = true;
            this.btnGenerate.Location = new System.Drawing.Point(140, 132);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(190, 38);
            this.btnGenerate.TabIndex = 11;
            this.btnGenerate.Text = "Generate flights";
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = true;
            this.lblHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblHint.Location = new System.Drawing.Point(345, 141);
            this.lblHint.Name = "lblHint";
            this.lblHint.TabIndex = 12;
            this.lblHint.Text = "Days that already have this flight are skipped. At most 3 months at a time.";
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Location = new System.Drawing.Point(16, 186);
            this.lblResult.Name = "lblResult";
            this.lblResult.TabIndex = 13;
            this.lblResult.Text = "Dated flights of this flight number in the chosen period:";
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
            this.dgvFlights.Location = new System.Drawing.Point(16, 212);
            this.dgvFlights.Name = "dgvFlights";
            this.dgvFlights.Size = new System.Drawing.Size(968, 376);
            this.dgvFlights.TabIndex = 14;
            // 
            // GenerateFlightsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.dgvFlights);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.btnGenerate);
            this.Controls.Add(this.cmbAircraft);
            this.Controls.Add(this.lblAircraft);
            this.Controls.Add(this.dtpTo);
            this.Controls.Add(this.lblTo);
            this.Controls.Add(this.dtpFrom);
            this.Controls.Add(this.lblFrom);
            this.Controls.Add(this.lblDaysValue);
            this.Controls.Add(this.lblDays);
            this.Controls.Add(this.cmbFlight);
            this.Controls.Add(this.lblFlight);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "GenerateFlightsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Generate dated flights";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.GenerateFlightsForm_FormClosing);
            this.Load += new System.EventHandler(this.GenerateFlightsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFlights)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblFlight;
        private System.Windows.Forms.ComboBox cmbFlight;
        private System.Windows.Forms.Label lblDays;
        private System.Windows.Forms.Label lblDaysValue;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Label lblAircraft;
        private System.Windows.Forms.ComboBox cmbAircraft;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.DataGridView dgvFlights;
    }
}
