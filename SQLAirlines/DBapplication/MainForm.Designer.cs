namespace DBapplication
{
    partial class MainForm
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuAccounts = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuManageAccounts = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCreateStaff = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAirportSetup = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTerminals = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHalls = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuGates = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCarousels = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAirports = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuReports = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuOpenReports = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFlights = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAirlinesAircraft = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSchedules = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuGenerateFlights = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAssignAircraftGate = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFlightStatus = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAssignCrew = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDuties = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMyDuties = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBaggage = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCheckInBaggage = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSendToCarousel = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCarouselStatus = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuParking = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuParkingTickets = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPassengerFlights = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSearchBook = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBookings = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMyBookings = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMyAccount = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuChangePassword = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLogout = new System.Windows.Forms.ToolStripMenuItem();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuAccounts, this.mnuAirportSetup, this.mnuReports, this.mnuFlights, this.mnuDuties, this.mnuBaggage, this.mnuParking, this.mnuPassengerFlights, this.mnuBookings, this.mnuMyAccount });
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(900, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // mnuAccounts
            // 
            this.mnuAccounts.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuManageAccounts, this.mnuCreateStaff });
            this.mnuAccounts.Name = "mnuAccounts";
            this.mnuAccounts.Text = "Accounts";
            // 
            // mnuManageAccounts
            // 
            this.mnuManageAccounts.Name = "mnuManageAccounts";
            this.mnuManageAccounts.Text = "Manage accounts";
            this.mnuManageAccounts.Click += new System.EventHandler(this.mnuManageAccounts_Click);
            // 
            // mnuCreateStaff
            // 
            this.mnuCreateStaff.Name = "mnuCreateStaff";
            this.mnuCreateStaff.Text = "Create staff account";
            this.mnuCreateStaff.Click += new System.EventHandler(this.mnuCreateStaff_Click);
            // 
            // mnuAirportSetup
            // 
            this.mnuAirportSetup.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuTerminals, this.mnuHalls, this.mnuGates, this.mnuCarousels, this.mnuAirports });
            this.mnuAirportSetup.Name = "mnuAirportSetup";
            this.mnuAirportSetup.Text = "Airport setup";
            // 
            // mnuTerminals
            // 
            this.mnuTerminals.Name = "mnuTerminals";
            this.mnuTerminals.Text = "Terminals and parking rates";
            this.mnuTerminals.Click += new System.EventHandler(this.mnuTerminals_Click);
            // 
            // mnuHalls
            // 
            this.mnuHalls.Name = "mnuHalls";
            this.mnuHalls.Text = "Halls";
            this.mnuHalls.Click += new System.EventHandler(this.mnuHalls_Click);
            // 
            // mnuGates
            // 
            this.mnuGates.Name = "mnuGates";
            this.mnuGates.Text = "Gates";
            this.mnuGates.Click += new System.EventHandler(this.mnuGates_Click);
            // 
            // mnuCarousels
            // 
            this.mnuCarousels.Name = "mnuCarousels";
            this.mnuCarousels.Text = "Baggage carousels";
            this.mnuCarousels.Click += new System.EventHandler(this.mnuCarousels_Click);
            // 
            // mnuAirports
            // 
            this.mnuAirports.Name = "mnuAirports";
            this.mnuAirports.Text = "Airports";
            this.mnuAirports.Click += new System.EventHandler(this.mnuAirports_Click);
            // 
            // mnuReports
            // 
            this.mnuReports.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuOpenReports });
            this.mnuReports.Name = "mnuReports";
            this.mnuReports.Text = "Reports";
            // 
            // mnuOpenReports
            // 
            this.mnuOpenReports.Name = "mnuOpenReports";
            this.mnuOpenReports.Text = "Reports";
            this.mnuOpenReports.Click += new System.EventHandler(this.mnuOpenReports_Click);
            // 
            // mnuFlights
            // 
            this.mnuFlights.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuAirlinesAircraft, this.mnuSchedules, this.mnuGenerateFlights, this.mnuAssignAircraftGate, this.mnuFlightStatus, this.mnuAssignCrew });
            this.mnuFlights.Name = "mnuFlights";
            this.mnuFlights.Text = "Flights";
            // 
            // mnuAirlinesAircraft
            // 
            this.mnuAirlinesAircraft.Name = "mnuAirlinesAircraft";
            this.mnuAirlinesAircraft.Text = "Airlines and aircraft";
            this.mnuAirlinesAircraft.Click += new System.EventHandler(this.mnuAirlinesAircraft_Click);
            // 
            // mnuSchedules
            // 
            this.mnuSchedules.Name = "mnuSchedules";
            this.mnuSchedules.Text = "Flight schedules";
            this.mnuSchedules.Click += new System.EventHandler(this.mnuSchedules_Click);
            // 
            // mnuGenerateFlights
            // 
            this.mnuGenerateFlights.Name = "mnuGenerateFlights";
            this.mnuGenerateFlights.Text = "Generate dated flights";
            this.mnuGenerateFlights.Click += new System.EventHandler(this.mnuGenerateFlights_Click);
            // 
            // mnuAssignAircraftGate
            // 
            this.mnuAssignAircraftGate.Name = "mnuAssignAircraftGate";
            this.mnuAssignAircraftGate.Text = "Assign aircraft and gate";
            this.mnuAssignAircraftGate.Click += new System.EventHandler(this.mnuAssignAircraftGate_Click);
            // 
            // mnuFlightStatus
            // 
            this.mnuFlightStatus.Name = "mnuFlightStatus";
            this.mnuFlightStatus.Text = "Flight and gate status";
            this.mnuFlightStatus.Click += new System.EventHandler(this.mnuFlightStatus_Click);
            // 
            // mnuAssignCrew
            // 
            this.mnuAssignCrew.Name = "mnuAssignCrew";
            this.mnuAssignCrew.Text = "Assign crew";
            this.mnuAssignCrew.Click += new System.EventHandler(this.mnuAssignCrew_Click);
            // 
            // mnuDuties
            // 
            this.mnuDuties.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuMyDuties });
            this.mnuDuties.Name = "mnuDuties";
            this.mnuDuties.Text = "My duties";
            // 
            // mnuMyDuties
            // 
            this.mnuMyDuties.Name = "mnuMyDuties";
            this.mnuMyDuties.Text = "My duties and actual times";
            this.mnuMyDuties.Click += new System.EventHandler(this.mnuMyDuties_Click);
            // 
            // mnuBaggage
            // 
            this.mnuBaggage.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuCheckInBaggage, this.mnuSendToCarousel, this.mnuCarouselStatus });
            this.mnuBaggage.Name = "mnuBaggage";
            this.mnuBaggage.Text = "Baggage";
            // 
            // mnuCheckInBaggage
            // 
            this.mnuCheckInBaggage.Name = "mnuCheckInBaggage";
            this.mnuCheckInBaggage.Text = "Check in baggage";
            this.mnuCheckInBaggage.Click += new System.EventHandler(this.mnuCheckInBaggage_Click);
            // 
            // mnuSendToCarousel
            // 
            this.mnuSendToCarousel.Name = "mnuSendToCarousel";
            this.mnuSendToCarousel.Text = "Send bags to a carousel";
            this.mnuSendToCarousel.Click += new System.EventHandler(this.mnuSendToCarousel_Click);
            // 
            // mnuCarouselStatus
            // 
            this.mnuCarouselStatus.Name = "mnuCarouselStatus";
            this.mnuCarouselStatus.Text = "Carousel status";
            this.mnuCarouselStatus.Click += new System.EventHandler(this.mnuCarouselStatus_Click);
            // 
            // mnuParking
            // 
            this.mnuParking.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuParkingTickets });
            this.mnuParking.Name = "mnuParking";
            this.mnuParking.Text = "Parking";
            // 
            // mnuParkingTickets
            // 
            this.mnuParkingTickets.Name = "mnuParkingTickets";
            this.mnuParkingTickets.Text = "Issue and close parking tickets";
            this.mnuParkingTickets.Click += new System.EventHandler(this.mnuParkingTickets_Click);
            // 
            // mnuPassengerFlights
            // 
            this.mnuPassengerFlights.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuSearchBook });
            this.mnuPassengerFlights.Name = "mnuPassengerFlights";
            this.mnuPassengerFlights.Text = "Flights";
            // 
            // mnuSearchBook
            // 
            this.mnuSearchBook.Name = "mnuSearchBook";
            this.mnuSearchBook.Text = "Search and book flights";
            this.mnuSearchBook.Click += new System.EventHandler(this.mnuSearchBook_Click);
            // 
            // mnuBookings
            // 
            this.mnuBookings.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuMyBookings });
            this.mnuBookings.Name = "mnuBookings";
            this.mnuBookings.Text = "My bookings";
            // 
            // mnuMyBookings
            // 
            this.mnuMyBookings.Name = "mnuMyBookings";
            this.mnuMyBookings.Text = "My bookings";
            this.mnuMyBookings.Click += new System.EventHandler(this.mnuMyBookings_Click);
            // 
            // mnuMyAccount
            // 
            this.mnuMyAccount.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuChangePassword, this.mnuLogout });
            this.mnuMyAccount.Name = "mnuMyAccount";
            this.mnuMyAccount.Text = "My account";
            // 
            // mnuChangePassword
            // 
            this.mnuChangePassword.Name = "mnuChangePassword";
            this.mnuChangePassword.Text = "Change password";
            this.mnuChangePassword.Click += new System.EventHandler(this.mnuChangePassword_Click);
            // 
            // mnuLogout
            // 
            this.mnuLogout.Name = "mnuLogout";
            this.mnuLogout.Text = "Logout";
            this.mnuLogout.Click += new System.EventHandler(this.mnuLogout_Click);
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(31, 78, 121);
            this.lblWelcome.Location = new System.Drawing.Point(30, 63);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.TabIndex = 1;
            this.lblWelcome.Text = "Welcome";
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = true;
            this.lblHint.Location = new System.Drawing.Point(32, 108);
            this.lblHint.Name = "lblHint";
            this.lblHint.TabIndex = 2;
            this.lblHint.Text = "Use the menu above to start.";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(900, 560);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.lblWelcome);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SQL Airlines";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuAccounts;
        private System.Windows.Forms.ToolStripMenuItem mnuManageAccounts;
        private System.Windows.Forms.ToolStripMenuItem mnuCreateStaff;
        private System.Windows.Forms.ToolStripMenuItem mnuAirportSetup;
        private System.Windows.Forms.ToolStripMenuItem mnuTerminals;
        private System.Windows.Forms.ToolStripMenuItem mnuHalls;
        private System.Windows.Forms.ToolStripMenuItem mnuGates;
        private System.Windows.Forms.ToolStripMenuItem mnuCarousels;
        private System.Windows.Forms.ToolStripMenuItem mnuAirports;
        private System.Windows.Forms.ToolStripMenuItem mnuReports;
        private System.Windows.Forms.ToolStripMenuItem mnuOpenReports;
        private System.Windows.Forms.ToolStripMenuItem mnuFlights;
        private System.Windows.Forms.ToolStripMenuItem mnuAirlinesAircraft;
        private System.Windows.Forms.ToolStripMenuItem mnuSchedules;
        private System.Windows.Forms.ToolStripMenuItem mnuGenerateFlights;
        private System.Windows.Forms.ToolStripMenuItem mnuAssignAircraftGate;
        private System.Windows.Forms.ToolStripMenuItem mnuFlightStatus;
        private System.Windows.Forms.ToolStripMenuItem mnuAssignCrew;
        private System.Windows.Forms.ToolStripMenuItem mnuDuties;
        private System.Windows.Forms.ToolStripMenuItem mnuMyDuties;
        private System.Windows.Forms.ToolStripMenuItem mnuBaggage;
        private System.Windows.Forms.ToolStripMenuItem mnuCheckInBaggage;
        private System.Windows.Forms.ToolStripMenuItem mnuSendToCarousel;
        private System.Windows.Forms.ToolStripMenuItem mnuCarouselStatus;
        private System.Windows.Forms.ToolStripMenuItem mnuParking;
        private System.Windows.Forms.ToolStripMenuItem mnuParkingTickets;
        private System.Windows.Forms.ToolStripMenuItem mnuPassengerFlights;
        private System.Windows.Forms.ToolStripMenuItem mnuSearchBook;
        private System.Windows.Forms.ToolStripMenuItem mnuBookings;
        private System.Windows.Forms.ToolStripMenuItem mnuMyBookings;
        private System.Windows.Forms.ToolStripMenuItem mnuMyAccount;
        private System.Windows.Forms.ToolStripMenuItem mnuChangePassword;
        private System.Windows.Forms.ToolStripMenuItem mnuLogout;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblHint;
    }
}
