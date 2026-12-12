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
    // Member C: the passenger searches flights by origin, destination and date,
    // then opens the booking screen for the chosen flight.
    public partial class SearchFlightsForm : Form
    {
        Controller controllerObj;

        public SearchFlightsForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
        }

        private void SearchFlightsForm_Load(object sender, EventArgs e)
        {
            dtpDate.MinDate = DateTime.Today;
            dtpDate.Value = DateTime.Today.AddDays(1);

            // The user sees "Dubai (DXB)", the code reads the airport code
            DataTable airports = controllerObj.GetAirports();
            FlightUi.FillCombo(controllerObj, cmbFrom, airports, "AirportDisplay", "AirportCode");
            FlightUi.FillCombo(cmbTo, airports, "AirportDisplay", "AirportCode");
            if (airports == null)
                return;

            // Start with Cairo to Dubai, a route that flies every day
            cmbFrom.SelectedValue = "CAI";
            cmbTo.SelectedValue = "DXB";
        }

        private void btnSwap_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedValue == null || cmbTo.SelectedValue == null)
                return;
            object from = cmbFrom.SelectedValue;
            cmbFrom.SelectedValue = cmbTo.SelectedValue;
            cmbTo.SelectedValue = from;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            Search(0);
        }

        // selectInstanceID: the flight to select again after a reload (0 = none)
        private void Search(int selectInstanceID)
        {
            if (cmbFrom.SelectedValue == null || cmbTo.SelectedValue == null)
            {
                MessageBox.Show("Choose the airport you fly from and the airport you fly to.");
                return;
            }
            string from = cmbFrom.SelectedValue.ToString();
            string to = cmbTo.SelectedValue.ToString();
            if (from == to)
            {
                MessageBox.Show("The two airports must be different.");
                return;
            }

            DataTable flights = controllerObj.SearchFlights(from, to, dtpDate.Value);
            FlightUi.ShowTable(controllerObj, dgvFlights, flights, "InstanceID", "SeatingCapacity", "Bookable");
            if (selectInstanceID != 0)
                FlightUi.SelectRow(dgvFlights, "InstanceID", selectInstanceID);

            if (flights == null && controllerObj.LastError != "")
                lblResult.Text = "The flights could not be loaded.";
            else if (flights == null)
                lblResult.Text = "No flights from " + cmbFrom.Text + " to " + cmbTo.Text + " on "
                               + dtpDate.Value.ToString("dddd d MMMM") + ". Try another date.";
            else
                lblResult.Text = flights.Rows.Count + " flight(s) on " + dtpDate.Value.ToString("dddd d MMMM") + ".";
        }

        private void dgvFlights_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                btnBook_Click(sender, e);
        }

        private void btnBook_Click(object sender, EventArgs e)
        {
            DataRow row = FlightUi.SelectedRow(dgvFlights);
            if (row == null)
            {
                MessageBox.Show("Search, then select a flight in the list first.");
                return;
            }

            // Say why a flight cannot be booked (the database refuses it too)
            if (Convert.ToInt32(row["Bookable"]) == 0)
            {
                string status = row["Status"].ToString();
                string reason;
                if (status == "Cancelled")
                    reason = "This flight is cancelled.";
                else if (Convert.ToInt32(row["Seats left"]) <= 0)
                    reason = "This flight is full.";
                else
                    reason = "This flight is " + status.ToLower() + " or has already left, so it can no longer be booked.";
                MessageBox.Show(reason + " Please choose another flight.", "SQL Airlines",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int instanceID = Convert.ToInt32(row["InstanceID"]);
            BookingForm f = new BookingForm(instanceID);
            f.ShowDialog();

            // Seats left may have changed
            Search(instanceID);
        }

        private void SearchFlightsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            controllerObj.TerminateConnection();
        }
    }
}
