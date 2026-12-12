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
    // Member C: one booking with one or more tickets on the chosen flight.
    // Each ticket names its own traveller (the logged-in passenger or anyone else),
    // a cabin class, a free seat of that class and an optional special request.
    // Nothing is saved until "Confirm booking"; then all tickets are saved together or none.
    public partial class BookingForm : Form
    {
        const int MaxTicketsPerBooking = 9;

        Controller controllerObj;
        int instanceID;
        DataRow flight;                 // the row from GetFlightOffer (prices, capacity...)
        int capacity;
        DataRow me;                     // the logged-in passenger's details, or null
        List<NewTicket> pending = new List<NewTicket>();

        public BookingForm(int instanceID)
        {
            InitializeComponent();
            controllerObj = new Controller();
            this.instanceID = instanceID;
        }

        private void BookingForm_Load(object sender, EventArgs e)
        {
            DataTable dt = controllerObj.GetFlightOffer(instanceID);
            if (dt == null)
            {
                MessageBox.Show("The flight could not be loaded:\n" + controllerObj.LastError);
                BeginInvoke(new MethodInvoker(Close));
                return;
            }
            flight = dt.Rows[0];
            capacity = Convert.ToInt32(flight["SeatingCapacity"]);

            lblFlight.Text = flight["Flight"] + "   " + flight["From"] + "  to  " + flight["To"];
            lblFlightInfo.Text = flight["Airline"] + "   |   " + flight["Date"] + "   |   departs " + flight["Departs"]
                               + ", arrives " + flight["Arrives"] + "   |   " + flight["Status"]
                               + "   |   " + flight["Seats left"] + " seats left";

            // Only the cabins this aircraft has
            foreach (string cabin in Controller.CabinClasses)
                if (Controller.SeatsOfCabin(capacity, cabin).Count > 0)
                    cmbClass.Items.Add(cabin);

            dtpBirthDate.MaxDate = DateTime.Today;

            if (Session.PassengerID > 0)
            {
                DataTable profile = controllerObj.GetPassengerProfile(Session.PassengerID);
                if (profile != null)
                    me = profile.Rows[0];
            }
            if (me != null)
                rdoMe.Checked = true;
            else
            {
                rdoMe.Enabled = false;
                rdoOther.Checked = true;
            }
            ApplyTravellerMode();

            if (cmbClass.Items.Count > 0)
                cmbClass.SelectedIndex = 0;     // loads the seats
            RefreshTickets();
        }

        // ---------- Traveller: myself or someone else ----------

        private void rdoMe_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoMe.Checked)
                ApplyTravellerMode();
        }

        private void rdoOther_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoOther.Checked)
                ApplyTravellerMode();
        }

        // "Myself" fills in the passenger's own details (read-only); "Another traveller" clears them
        private void ApplyTravellerMode()
        {
            bool mine = rdoMe.Checked && me != null;
            if (mine)
            {
                txtFirstName.Text = me["FirstName"].ToString();
                txtLastName.Text = me["LastName"].ToString();
                txtPassport.Text = me["PassportNumber"].ToString();
                txtNationality.Text = me["Nationality"].ToString();
                dtpBirthDate.Value = Convert.ToDateTime(me["DateOfBirth"]);
            }
            else
            {
                txtFirstName.Text = "";
                txtLastName.Text = "";
                txtPassport.Text = "";
                txtNationality.Text = "";
                dtpBirthDate.Value = DateTime.Today.AddYears(-30);
            }
            txtFirstName.ReadOnly = mine;
            txtLastName.ReadOnly = mine;
            txtPassport.ReadOnly = mine;
            txtNationality.ReadOnly = mine;
            dtpBirthDate.Enabled = !mine;
            txtRequest.Text = "";
        }

        // ---------- Cabin class and seat ----------

        private void cmbClass_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSeats();
        }

        // Free seats of the chosen class: not sold already and not chosen in this booking
        private void LoadSeats()
        {
            cmbSeat.Items.Clear();
            if (cmbClass.SelectedItem == null)
                return;
            string cabin = cmbClass.SelectedItem.ToString();
            lblPrice.Text = string.Format("{0:N2} EGP", flight[cabin + " (EGP)"]);

            List<string> taken = controllerObj.GetTakenSeats(instanceID);
            if (taken == null)
            {
                FlightUi.ReportLoadError(controllerObj, null);
                return;
            }
            foreach (NewTicket t in pending)
                taken.Add(t.SeatNumber);

            List<string> free = Controller.SeatsOfCabin(capacity, cabin).Except(taken).ToList();
            foreach (string seat in free)
                cmbSeat.Items.Add(seat);
            if (cmbSeat.Items.Count > 0)
                cmbSeat.SelectedIndex = 0;
            lblSeatsLeft.Text = free.Count == 0 ? "No free seats in " + cabin : free.Count + " free in " + cabin;
        }

        // ---------- Tickets of this booking ----------

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string first = txtFirstName.Text.Trim();
            string last = txtLastName.Text.Trim();
            string passport = txtPassport.Text.Trim().ToUpper();
            string nationality = txtNationality.Text.Trim();

            if (first == "" || last == "" || passport == "" || nationality == "")
            {
                MessageBox.Show("Please fill in the traveller's name, passport number and nationality.");
                return;
            }
            if (passport.Length < 5 || passport.Contains(" "))
            {
                MessageBox.Show("Please enter a valid passport number (at least 5 characters, no spaces).");
                return;
            }
            if (cmbClass.SelectedItem == null || cmbSeat.SelectedItem == null)
            {
                MessageBox.Show("There is no free seat in this cabin class. Choose another class.");
                return;
            }
            if (pending.Count >= MaxTicketsPerBooking)
            {
                MessageBox.Show("One booking can have at most " + MaxTicketsPerBooking + " tickets.");
                return;
            }
            if (pending.Any(t => t.PassportNumber == passport))
            {
                MessageBox.Show("This traveller is already in the booking. Each traveller needs only one ticket.");
                return;
            }
            if (!rdoMe.Checked && me != null && passport == me["PassportNumber"].ToString().ToUpper())
            {
                MessageBox.Show("This is your own passport. Choose \"Myself\" instead.");
                return;
            }

            string cabin = cmbClass.SelectedItem.ToString();
            NewTicket ticket = new NewTicket();
            ticket.PassengerID = rdoMe.Checked && me != null ? Session.PassengerID : 0;
            ticket.FirstName = first;
            ticket.LastName = last;
            ticket.PassportNumber = passport;
            ticket.Nationality = nationality;
            ticket.DateOfBirth = dtpBirthDate.Value.Date;
            ticket.CabinClass = cabin;
            ticket.SeatNumber = cmbSeat.SelectedItem.ToString();
            ticket.Price = Convert.ToDecimal(flight[cabin + " (EGP)"]);
            ticket.SpecialRequest = txtRequest.Text.Trim();
            pending.Add(ticket);

            RefreshTickets();
            LoadSeats();

            // Next traveller: someone else
            if (rdoOther.Checked)
                ApplyTravellerMode();
            else
                rdoOther.Checked = true;
            txtFirstName.Focus();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            DataRow row = FlightUi.SelectedRow(dgvTickets);
            if (row == null)
            {
                MessageBox.Show("Select a ticket in the list first.");
                return;
            }
            pending.RemoveAt(Convert.ToInt32(row["No"]));
            RefreshTickets();
            LoadSeats();
        }

        private void RefreshTickets()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("No", typeof(int));
            dt.Columns.Add("Traveller", typeof(string));
            dt.Columns.Add("Passport", typeof(string));
            dt.Columns.Add("Class", typeof(string));
            dt.Columns.Add("Seat", typeof(string));
            dt.Columns.Add("Price (EGP)", typeof(decimal));
            dt.Columns.Add("Special request", typeof(string));

            decimal total = 0;
            for (int i = 0; i < pending.Count; i++)
            {
                NewTicket t = pending[i];
                string name = t.FirstName + " " + t.LastName + (t.PassengerID > 0 ? " (you)" : "");
                dt.Rows.Add(i, name, t.PassportNumber, t.CabinClass, t.SeatNumber, t.Price, t.SpecialRequest);
                total += t.Price;
            }
            FlightUi.ShowTable(dgvTickets, dt, "No");
            lblTotal.Text = string.Format("Total: {0:N2} EGP", total);

            // "Myself" only once per booking
            bool meAdded = pending.Any(t => t.PassengerID > 0);
            rdoMe.Enabled = me != null && !meAdded;
            if (meAdded && rdoMe.Checked)
                rdoOther.Checked = true;
        }

        // ---------- Save ----------

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (pending.Count == 0)
            {
                MessageBox.Show("Add at least one traveller with \"Add to booking\" first.");
                return;
            }
            if (Session.PassengerID <= 0)
            {
                MessageBox.Show("Only a passenger account can make a booking.");
                return;
            }
            decimal total = pending.Sum(t => t.Price);
            if (!FlightUi.Confirm(string.Format("Book {0} ticket(s) on flight {1} on {2} for {3:N2} EGP?",
                                                pending.Count, flight["Flight"], flight["Date"], total)))
                return;

            int bookingID = controllerObj.CreateBooking(Session.PassengerID, instanceID, pending);
            if (bookingID > 0)
            {
                MessageBox.Show("Booking no. " + bookingID + " is confirmed.\nYou can see it under My bookings.",
                                "SQL Airlines", MessageBoxButtons.OK, MessageBoxIcon.Information);
                pending.Clear();
                this.Close();
                return;
            }

            string message = controllerObj.LastError;
            if (message.Contains("UNIQUE KEY") || message.Contains("duplicate key"))
                message = "A seat was taken, or a traveller was booked on this flight, by someone else just now. "
                        + "Remove that ticket and choose again.";
            MessageBox.Show("The booking was not saved:\n" + message, "SQL Airlines",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
            LoadSeats();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BookingForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (pending.Count > 0 && !FlightUi.Confirm("Close without booking? The tickets you added will be lost."))
            {
                e.Cancel = true;
                return;
            }
            controllerObj.TerminateConnection();
        }
    }
}
