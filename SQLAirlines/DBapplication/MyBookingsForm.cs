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
    // Member C: the passenger's bookings with the total price (from the view BookingTotals),
    // the tickets of the selected booking, and the checked bags of the selected ticket
    // with their extra fee and reclaim carousel.
    public partial class MyBookingsForm : Form
    {
        Controller controllerObj;

        public MyBookingsForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
        }

        private void MyBookingsForm_Load(object sender, EventArgs e)
        {
            LoadBookings();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            DataRow row = FlightUi.SelectedRow(dgvBookings);
            object selected = row == null ? null : row["Booking no."];
            LoadBookings();
            FlightUi.SelectRow(dgvBookings, "Booking no.", selected);
        }

        private void LoadBookings()
        {
            DataTable bookings = controllerObj.GetMyBookings(Session.PassengerID);
            FlightUi.ShowTable(controllerObj, dgvBookings, bookings);
            if (bookings == null)
            {
                lblBookings.Text = "My bookings (none yet: use Flights > Search and book)";
                FlightUi.ShowTable(dgvTickets, null);
                FlightUi.ShowTable(dgvBaggage, null);
            }
            else
                lblBookings.Text = "My bookings (" + bookings.Rows.Count + ")";
            LoadTickets();
        }

        private void dgvBookings_SelectionChanged(object sender, EventArgs e)
        {
            LoadTickets();
        }

        private void LoadTickets()
        {
            DataRow row = FlightUi.SelectedRow(dgvBookings);
            if (row == null)
            {
                FlightUi.ShowTable(dgvTickets, null);
                LoadBaggage();
                return;
            }
            int bookingID = Convert.ToInt32(row["Booking no."]);
            FlightUi.ShowTable(controllerObj, dgvTickets,
                controllerObj.GetBookingTickets(bookingID, Session.PassengerID), "TicketID");
            lblTickets.Text = "Tickets in booking no. " + bookingID;
            LoadBaggage();
        }

        private void dgvTickets_SelectionChanged(object sender, EventArgs e)
        {
            LoadBaggage();
        }

        private void LoadBaggage()
        {
            DataRow row = FlightUi.SelectedRow(dgvTickets);
            if (row == null)
            {
                FlightUi.ShowTable(dgvBaggage, null);
                lblBaggage.Text = "Checked bags of the selected ticket";
                return;
            }
            DataTable bags = controllerObj.GetTicketBaggage(Convert.ToInt32(row["TicketID"]), Session.PassengerID);
            FlightUi.ShowTable(controllerObj, dgvBaggage, bags);
            lblBaggage.Text = "Checked bags of " + row["Traveller"]
                            + (bags == null ? " (none checked in yet)" : " (" + bags.Rows.Count + ")");
        }

        private void MyBookingsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            controllerObj.TerminateConnection();
        }
    }
}
