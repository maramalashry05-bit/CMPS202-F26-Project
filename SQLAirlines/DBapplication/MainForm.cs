using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace DBapplication
{
    // Main window after login. The menu shows only what the user's role may do.
    //
    // Members B, C and D: when your screen is ready, replace NotReady(...) in your
    // menu item with, for example:
    //     ScheduleForm f = new ScheduleForm();
    //     f.ShowDialog();
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            this.Text = "SQL Airlines - " + Session.FullName + " (" + Session.Role + ")";
            lblWelcome.Text = "Welcome, " + Session.FullName;

            // Show only the menus of this role ("My account" is for everyone)
            bool admin = Session.Role == "Admin";
            bool flightOps = Session.Role == "FlightOpsManager";
            bool groundStaff = Session.Role == "GroundStaff";
            bool passenger = Session.Role == "Passenger";

            mnuAccounts.Visible = admin;
            mnuAirportSetup.Visible = admin;
            mnuReports.Visible = admin;
            // ER report: only the Admin registers airlines and aircraft; the other flight screens are for Flight Ops
            mnuFlights.Visible = flightOps || admin;
            mnuAirlinesAircraft.Visible = admin;
            mnuSchedules.Visible = flightOps;
            mnuGenerateFlights.Visible = flightOps;
            mnuAssignAircraftGate.Visible = flightOps;
            mnuFlightStatus.Visible = flightOps;
            mnuAssignCrew.Visible = flightOps;
            mnuDuties.Visible = groundStaff;
            mnuBaggage.Visible = groundStaff;
            mnuParking.Visible = groundStaff;
            mnuPassengerFlights.Visible = passenger;
            mnuBookings.Visible = passenger;
        }

        private void NotReady(string owner)
        {
            MessageBox.Show("This screen is not ready yet (" + owner + ").");
        }

        // ---------- Accounts (Member A) ----------
        private void mnuManageAccounts_Click(object sender, EventArgs e)
        {
            ManageAccountsForm f = new ManageAccountsForm();
            f.ShowDialog();
        }
        private void mnuCreateStaff_Click(object sender, EventArgs e)
        {
            CreateStaffForm f = new CreateStaffForm();
            f.ShowDialog();
        }
        // ---------- Airport setup (Member A) ----------
        private void mnuTerminals_Click(object sender, EventArgs e)
        {
            TerminalsForm f = new TerminalsForm();
            f.ShowDialog();
        }
        private void mnuHalls_Click(object sender, EventArgs e)
        {
            HallsForm f = new HallsForm();
            f.ShowDialog();
        }
        private void mnuGates_Click(object sender, EventArgs e)
        {
            GatesForm f = new GatesForm();
            f.ShowDialog();
        }
        private void mnuCarousels_Click(object sender, EventArgs e)
        {
            CarouselsForm f = new CarouselsForm();
            f.ShowDialog();
        }
        private void mnuAirports_Click(object sender, EventArgs e)
        {
            AirportsForm f = new AirportsForm();
            f.ShowDialog();
        }
        // ---------- Reports (Member D) ----------
        private void mnuOpenReports_Click(object sender, EventArgs e)
        {
            ReportsForm f = new ReportsForm();
            f.ShowDialog();
        }
        // ---------- Flights (Member B) ----------
        private void mnuAirlinesAircraft_Click(object sender, EventArgs e)
        {
            AirlinesAircraftForm f = new AirlinesAircraftForm();
            f.ShowDialog();
        }
        private void mnuSchedules_Click(object sender, EventArgs e)
        {
            SchedulesForm f = new SchedulesForm();
            f.ShowDialog();
        }
        private void mnuGenerateFlights_Click(object sender, EventArgs e)
        {
            GenerateFlightsForm f = new GenerateFlightsForm();
            f.ShowDialog();
        }
        private void mnuAssignAircraftGate_Click(object sender, EventArgs e)
        {
            AssignAircraftGateForm f = new AssignAircraftGateForm();
            f.ShowDialog();
        }
        private void mnuFlightStatus_Click(object sender, EventArgs e)
        {
            FlightStatusForm f = new FlightStatusForm();
            f.ShowDialog();
        }
        private void mnuAssignCrew_Click(object sender, EventArgs e)
        {
            AssignCrewForm f = new AssignCrewForm();
            f.ShowDialog();
        }
        // ---------- My duties (Member D) ----------
        private void mnuMyDuties_Click(object sender, EventArgs e)
        {
            MyDutiesForm f = new MyDutiesForm();
            f.ShowDialog();
        }
        // ---------- Baggage (Member D) ----------
        private void mnuCheckInBaggage_Click(object sender, EventArgs e)
        {
            CheckInBaggageForm f = new CheckInBaggageForm();
            f.ShowDialog();
        }
        private void mnuSendToCarousel_Click(object sender, EventArgs e)
        {
            SendToCarouselForm f = new SendToCarouselForm();
            f.ShowDialog();
        }
        private void mnuCarouselStatus_Click(object sender, EventArgs e)
        {
            CarouselStatusForm f = new CarouselStatusForm();
            f.ShowDialog();
        }
        // ---------- Parking (Member D) ----------
        private void mnuParkingTickets_Click(object sender, EventArgs e)
        {
            ParkingTicketsForm f = new ParkingTicketsForm();
            f.ShowDialog();
        }
        // ---------- Flights (Member C) ----------
        private void mnuSearchBook_Click(object sender, EventArgs e)
        {
            SearchFlightsForm f = new SearchFlightsForm();
            f.ShowDialog();
        }
        // ---------- My bookings (Member C) ----------
        private void mnuMyBookings_Click(object sender, EventArgs e)
        {
            MyBookingsForm f = new MyBookingsForm();
            f.ShowDialog();
        }

        // ---------- My account (everyone) ----------
        private void mnuChangePassword_Click(object sender, EventArgs e)
        {
            ChangePasswordForm changePasswordForm = new ChangePasswordForm();
            changePasswordForm.ShowDialog();
        }

        private void mnuLogout_Click(object sender, EventArgs e)
        {
            this.Close();   // LoginForm shows again
        }
    }
}
