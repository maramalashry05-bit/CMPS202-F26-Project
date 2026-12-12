namespace DBapplication
{
    partial class BookingForm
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
            this.lblFlightInfo = new System.Windows.Forms.Label();
            this.grpTraveller = new System.Windows.Forms.GroupBox();
            this.rdoMe = new System.Windows.Forms.RadioButton();
            this.rdoOther = new System.Windows.Forms.RadioButton();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.lblLastName = new System.Windows.Forms.Label();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.lblPassport = new System.Windows.Forms.Label();
            this.txtPassport = new System.Windows.Forms.TextBox();
            this.lblNationality = new System.Windows.Forms.Label();
            this.txtNationality = new System.Windows.Forms.TextBox();
            this.lblBirthDate = new System.Windows.Forms.Label();
            this.dtpBirthDate = new System.Windows.Forms.DateTimePicker();
            this.lblClass = new System.Windows.Forms.Label();
            this.cmbClass = new System.Windows.Forms.ComboBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblSeat = new System.Windows.Forms.Label();
            this.cmbSeat = new System.Windows.Forms.ComboBox();
            this.lblSeatsLeft = new System.Windows.Forms.Label();
            this.lblRequest = new System.Windows.Forms.Label();
            this.txtRequest = new System.Windows.Forms.TextBox();
            this.lblRequestHint = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.grpTickets = new System.Windows.Forms.GroupBox();
            this.dgvTickets = new System.Windows.Forms.DataGridView();
            this.btnRemove = new System.Windows.Forms.Button();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblNote = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnConfirm = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTickets)).BeginInit();
            this.grpTraveller.SuspendLayout();
            this.grpTickets.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblFlight
            // 
            this.lblFlight.AutoSize = true;
            this.lblFlight.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblFlight.Location = new System.Drawing.Point(12, 12);
            this.lblFlight.Name = "lblFlight";
            this.lblFlight.TabIndex = 0;
            this.lblFlight.Text = "Flight";
            // 
            // lblFlightInfo
            // 
            this.lblFlightInfo.AutoSize = true;
            this.lblFlightInfo.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblFlightInfo.Location = new System.Drawing.Point(12, 40);
            this.lblFlightInfo.Name = "lblFlightInfo";
            this.lblFlightInfo.TabIndex = 1;
            this.lblFlightInfo.Text = "Details";
            // 
            // grpTraveller
            // 
            this.grpTraveller.Controls.Add(this.rdoMe);
            this.grpTraveller.Controls.Add(this.rdoOther);
            this.grpTraveller.Controls.Add(this.lblFirstName);
            this.grpTraveller.Controls.Add(this.txtFirstName);
            this.grpTraveller.Controls.Add(this.lblLastName);
            this.grpTraveller.Controls.Add(this.txtLastName);
            this.grpTraveller.Controls.Add(this.lblPassport);
            this.grpTraveller.Controls.Add(this.txtPassport);
            this.grpTraveller.Controls.Add(this.lblNationality);
            this.grpTraveller.Controls.Add(this.txtNationality);
            this.grpTraveller.Controls.Add(this.lblBirthDate);
            this.grpTraveller.Controls.Add(this.dtpBirthDate);
            this.grpTraveller.Controls.Add(this.lblClass);
            this.grpTraveller.Controls.Add(this.cmbClass);
            this.grpTraveller.Controls.Add(this.lblPrice);
            this.grpTraveller.Controls.Add(this.lblSeat);
            this.grpTraveller.Controls.Add(this.cmbSeat);
            this.grpTraveller.Controls.Add(this.lblSeatsLeft);
            this.grpTraveller.Controls.Add(this.lblRequest);
            this.grpTraveller.Controls.Add(this.txtRequest);
            this.grpTraveller.Controls.Add(this.lblRequestHint);
            this.grpTraveller.Controls.Add(this.btnAdd);
            this.grpTraveller.Location = new System.Drawing.Point(12, 72);
            this.grpTraveller.Name = "grpTraveller";
            this.grpTraveller.Size = new System.Drawing.Size(440, 470);
            this.grpTraveller.TabIndex = 2;
            this.grpTraveller.TabStop = false;
            this.grpTraveller.Text = "Traveller";
            // 
            // rdoMe
            // 
            this.rdoMe.AutoSize = true;
            this.rdoMe.Location = new System.Drawing.Point(15, 30);
            this.rdoMe.Name = "rdoMe";
            this.rdoMe.TabIndex = 0;
            this.rdoMe.Text = "Myself";
            this.rdoMe.CheckedChanged += new System.EventHandler(this.rdoMe_CheckedChanged);
            // 
            // rdoOther
            // 
            this.rdoOther.AutoSize = true;
            this.rdoOther.Location = new System.Drawing.Point(120, 30);
            this.rdoOther.Name = "rdoOther";
            this.rdoOther.TabIndex = 1;
            this.rdoOther.Text = "Another traveller";
            this.rdoOther.CheckedChanged += new System.EventHandler(this.rdoOther_CheckedChanged);
            // 
            // lblFirstName
            // 
            this.lblFirstName.AutoSize = true;
            this.lblFirstName.Location = new System.Drawing.Point(15, 71);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.TabIndex = 2;
            this.lblFirstName.Text = "First name";
            // 
            // txtFirstName
            // 
            this.txtFirstName.MaxLength = 50;
            this.txtFirstName.Location = new System.Drawing.Point(155, 68);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(265, 27);
            this.txtFirstName.TabIndex = 3;
            // 
            // lblLastName
            // 
            this.lblLastName.AutoSize = true;
            this.lblLastName.Location = new System.Drawing.Point(15, 107);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.TabIndex = 4;
            this.lblLastName.Text = "Last name";
            // 
            // txtLastName
            // 
            this.txtLastName.MaxLength = 50;
            this.txtLastName.Location = new System.Drawing.Point(155, 104);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(265, 27);
            this.txtLastName.TabIndex = 5;
            // 
            // lblPassport
            // 
            this.lblPassport.AutoSize = true;
            this.lblPassport.Location = new System.Drawing.Point(15, 143);
            this.lblPassport.Name = "lblPassport";
            this.lblPassport.TabIndex = 6;
            this.lblPassport.Text = "Passport number";
            // 
            // txtPassport
            // 
            this.txtPassport.MaxLength = 20;
            this.txtPassport.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtPassport.Location = new System.Drawing.Point(155, 140);
            this.txtPassport.Name = "txtPassport";
            this.txtPassport.Size = new System.Drawing.Size(265, 27);
            this.txtPassport.TabIndex = 7;
            // 
            // lblNationality
            // 
            this.lblNationality.AutoSize = true;
            this.lblNationality.Location = new System.Drawing.Point(15, 179);
            this.lblNationality.Name = "lblNationality";
            this.lblNationality.TabIndex = 8;
            this.lblNationality.Text = "Nationality";
            // 
            // txtNationality
            // 
            this.txtNationality.MaxLength = 50;
            this.txtNationality.Location = new System.Drawing.Point(155, 176);
            this.txtNationality.Name = "txtNationality";
            this.txtNationality.Size = new System.Drawing.Size(265, 27);
            this.txtNationality.TabIndex = 9;
            // 
            // lblBirthDate
            // 
            this.lblBirthDate.AutoSize = true;
            this.lblBirthDate.Location = new System.Drawing.Point(15, 215);
            this.lblBirthDate.Name = "lblBirthDate";
            this.lblBirthDate.TabIndex = 10;
            this.lblBirthDate.Text = "Date of birth";
            // 
            // dtpBirthDate
            // 
            this.dtpBirthDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBirthDate.Location = new System.Drawing.Point(155, 212);
            this.dtpBirthDate.Name = "dtpBirthDate";
            this.dtpBirthDate.Size = new System.Drawing.Size(160, 27);
            this.dtpBirthDate.TabIndex = 11;
            // 
            // lblClass
            // 
            this.lblClass.AutoSize = true;
            this.lblClass.Location = new System.Drawing.Point(15, 267);
            this.lblClass.Name = "lblClass";
            this.lblClass.TabIndex = 12;
            this.lblClass.Text = "Cabin class";
            // 
            // cmbClass
            // 
            this.cmbClass.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClass.FormattingEnabled = true;
            this.cmbClass.Location = new System.Drawing.Point(155, 264);
            this.cmbClass.Name = "cmbClass";
            this.cmbClass.Size = new System.Drawing.Size(150, 28);
            this.cmbClass.TabIndex = 13;
            this.cmbClass.SelectedIndexChanged += new System.EventHandler(this.cmbClass_SelectedIndexChanged);
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPrice.Location = new System.Drawing.Point(315, 267);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.TabIndex = 14;
            this.lblPrice.Text = "";
            // 
            // lblSeat
            // 
            this.lblSeat.AutoSize = true;
            this.lblSeat.Location = new System.Drawing.Point(15, 303);
            this.lblSeat.Name = "lblSeat";
            this.lblSeat.TabIndex = 15;
            this.lblSeat.Text = "Seat";
            // 
            // cmbSeat
            // 
            this.cmbSeat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSeat.FormattingEnabled = true;
            this.cmbSeat.MaxDropDownItems = 15;
            this.cmbSeat.Location = new System.Drawing.Point(155, 300);
            this.cmbSeat.Name = "cmbSeat";
            this.cmbSeat.Size = new System.Drawing.Size(100, 28);
            this.cmbSeat.TabIndex = 16;
            // 
            // lblSeatsLeft
            // 
            this.lblSeatsLeft.AutoSize = true;
            this.lblSeatsLeft.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblSeatsLeft.Location = new System.Drawing.Point(265, 303);
            this.lblSeatsLeft.Name = "lblSeatsLeft";
            this.lblSeatsLeft.TabIndex = 17;
            this.lblSeatsLeft.Text = "";
            // 
            // lblRequest
            // 
            this.lblRequest.AutoSize = true;
            this.lblRequest.Location = new System.Drawing.Point(15, 339);
            this.lblRequest.Name = "lblRequest";
            this.lblRequest.TabIndex = 18;
            this.lblRequest.Text = "Special request";
            // 
            // txtRequest
            // 
            this.txtRequest.MaxLength = 200;
            this.txtRequest.Location = new System.Drawing.Point(155, 336);
            this.txtRequest.Name = "txtRequest";
            this.txtRequest.Size = new System.Drawing.Size(265, 27);
            this.txtRequest.TabIndex = 19;
            // 
            // lblRequestHint
            // 
            this.lblRequestHint.AutoSize = true;
            this.lblRequestHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblRequestHint.Location = new System.Drawing.Point(155, 367);
            this.lblRequestHint.Name = "lblRequestHint";
            this.lblRequestHint.TabIndex = 20;
            this.lblRequestHint.Text = "Optional, e.g. Wheelchair or Vegetarian meal";
            // 
            // btnAdd
            // 
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Location = new System.Drawing.Point(155, 410);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(200, 40);
            this.btnAdd.TabIndex = 21;
            this.btnAdd.Text = "Add to booking";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // grpTickets
            // 
            this.grpTickets.Controls.Add(this.dgvTickets);
            this.grpTickets.Controls.Add(this.btnRemove);
            this.grpTickets.Controls.Add(this.lblTotal);
            this.grpTickets.Location = new System.Drawing.Point(464, 72);
            this.grpTickets.Name = "grpTickets";
            this.grpTickets.Size = new System.Drawing.Size(524, 470);
            this.grpTickets.TabIndex = 3;
            this.grpTickets.TabStop = false;
            this.grpTickets.Text = "Tickets in this booking";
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
            this.dgvTickets.Size = new System.Drawing.Size(500, 380);
            this.dgvTickets.TabIndex = 0;
            // 
            // btnRemove
            // 
            this.btnRemove.UseVisualStyleBackColor = true;
            this.btnRemove.Location = new System.Drawing.Point(12, 420);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(170, 36);
            this.btnRemove.TabIndex = 1;
            this.btnRemove.Text = "Remove selected";
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(200, 427);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.TabIndex = 2;
            this.lblTotal.Text = "Total: 0.00 EGP";
            // 
            // lblNote
            // 
            this.lblNote.AutoSize = true;
            this.lblNote.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblNote.Location = new System.Drawing.Point(12, 568);
            this.lblNote.Name = "lblNote";
            this.lblNote.TabIndex = 4;
            this.lblNote.Text = "Baggage fees, if any, are added at check-in.";
            // 
            // btnClose
            // 
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Location = new System.Drawing.Point(620, 556);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(160, 44);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnConfirm
            // 
            this.btnConfirm.UseVisualStyleBackColor = true;
            this.btnConfirm.Location = new System.Drawing.Point(788, 556);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(200, 44);
            this.btnConfirm.TabIndex = 6;
            this.btnConfirm.Text = "Confirm booking";
            this.btnConfirm.Click += new System.EventHandler(this.btnConfirm_Click);
            // 
            // BookingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1000, 612);
            this.Controls.Add(this.btnConfirm);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblNote);
            this.Controls.Add(this.grpTickets);
            this.Controls.Add(this.grpTraveller);
            this.Controls.Add(this.lblFlightInfo);
            this.Controls.Add(this.lblFlight);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "BookingForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Book a flight";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.BookingForm_FormClosing);
            this.Load += new System.EventHandler(this.BookingForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTickets)).EndInit();
            this.grpTraveller.ResumeLayout(false);
            this.grpTraveller.PerformLayout();
            this.grpTickets.ResumeLayout(false);
            this.grpTickets.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblFlight;
        private System.Windows.Forms.Label lblFlightInfo;
        private System.Windows.Forms.GroupBox grpTraveller;
        private System.Windows.Forms.RadioButton rdoMe;
        private System.Windows.Forms.RadioButton rdoOther;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.Label lblPassport;
        private System.Windows.Forms.TextBox txtPassport;
        private System.Windows.Forms.Label lblNationality;
        private System.Windows.Forms.TextBox txtNationality;
        private System.Windows.Forms.Label lblBirthDate;
        private System.Windows.Forms.DateTimePicker dtpBirthDate;
        private System.Windows.Forms.Label lblClass;
        private System.Windows.Forms.ComboBox cmbClass;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblSeat;
        private System.Windows.Forms.ComboBox cmbSeat;
        private System.Windows.Forms.Label lblSeatsLeft;
        private System.Windows.Forms.Label lblRequest;
        private System.Windows.Forms.TextBox txtRequest;
        private System.Windows.Forms.Label lblRequestHint;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.GroupBox grpTickets;
        private System.Windows.Forms.DataGridView dgvTickets;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnConfirm;
    }
}
