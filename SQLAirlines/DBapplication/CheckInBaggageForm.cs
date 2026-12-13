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
    // Member D: check in bags against a passenger's ticket on a flight departing from Cairo.
    // The extra fee comes from the view vw_BaggageExtraFee (23 kg free in Economy,
    // 32 kg in Business and First, extra kilograms at the airline's rate).
    public partial class CheckInBaggageForm : Form
    {
        Controller controllerObj;

        public CheckInBaggageForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
        }

        private void CheckInBaggageForm_Load(object sender, EventArgs e)
        {
            dtpDate.Value = DateTime.Today;
            LoadFlights();
        }

        private void dtpDate_ValueChanged(object sender, EventArgs e)
        {
            LoadFlights();
        }

        private void LoadFlights()
        {
            FlightUi.FillCombo(controllerObj, cmbFlight, controllerObj.GetCheckInFlights(dtpDate.Value),
                               "FlightDisplay", "InstanceID");
            LoadFlight(0);
        }

        private void cmbFlight_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadFlight(0);
        }

        // The data row behind the chosen flight (AirlineCode, ExcessBaggageRatePerKg...), or null
        private DataRow SelectedFlight()
        {
            DataRowView view = cmbFlight.SelectedItem as DataRowView;
            return view == null ? null : view.Row;
        }

        private void LoadFlight(int selectTicketID)
        {
            DataRow flight = SelectedFlight();
            if (flight == null)
            {
                lblRate.Text = "No departures still taking bags on this date.";
                FlightUi.ShowTable(dgvTickets, null);
                FlightUi.ShowTable(dgvBags, null);
                txtTag.Text = "";
                ShowPassenger();
                return;
            }

            lblRate.Text = string.Format("Extra baggage: {0:N2} EGP per kg", flight["ExcessBaggageRatePerKg"]);
            int id = Convert.ToInt32(flight["InstanceID"]);
            FlightUi.ShowTable(controllerObj, dgvTickets, controllerObj.GetFlightTicketsForCheckIn(id), "TicketID");
            if (selectTicketID != 0)
                FlightUi.SelectRow(dgvTickets, "TicketID", selectTicketID);

            DataTable bags = controllerObj.GetFlightBaggage(id);
            FlightUi.ShowTable(controllerObj, dgvBags, bags);
            grpBags.Text = "Bags checked in on this flight (" + (bags == null ? 0 : bags.Rows.Count) + ")";

            txtTag.Text = controllerObj.SuggestBaggageTag(flight["AirlineCode"].ToString());
            ShowPassenger();
        }

        private void dgvTickets_SelectionChanged(object sender, EventArgs e)
        {
            ShowPassenger();
        }

        private void ShowPassenger()
        {
            DataRow ticket = FlightUi.SelectedRow(dgvTickets);
            btnCheckIn.Enabled = ticket != null;
            if (ticket == null)
                lblPassenger.Text = "No passenger selected";
            else
                lblPassenger.Text = ticket["Passenger"] + "  -  seat " + ticket["Seat"] + ", " + ticket["Class"];
            ShowFee();
        }

        private void numWeight_ValueChanged(object sender, EventArgs e)
        {
            ShowFee();
        }

        // Preview only; the fee saved and shown everywhere else comes from the database view
        private void ShowFee()
        {
            DataRow ticket = FlightUi.SelectedRow(dgvTickets);
            DataRow flight = SelectedFlight();
            if (ticket == null || flight == null)
            {
                lblFee.Text = "";
                return;
            }
            decimal allowance = Convert.ToDecimal(ticket["Free kg per bag"]);
            decimal rate = Convert.ToDecimal(flight["ExcessBaggageRatePerKg"]);
            decimal fee = Math.Max(0, numWeight.Value - allowance) * rate;
            lblFee.Text = fee == 0 ? "No extra fee" : string.Format("Extra fee: {0:N2} EGP", fee);
        }

        private void btnNewTag_Click(object sender, EventArgs e)
        {
            DataRow flight = SelectedFlight();
            if (flight != null)
                txtTag.Text = controllerObj.SuggestBaggageTag(flight["AirlineCode"].ToString());
        }

        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            DataRow ticket = FlightUi.SelectedRow(dgvTickets);
            if (ticket == null)
            {
                MessageBox.Show("Select a passenger in the list first.");
                return;
            }
            string tag = txtTag.Text.Trim().ToUpper();
            if (tag == "" || tag.Contains(" "))
            {
                MessageBox.Show("Enter a bag tag without spaces, or press New tag.");
                return;
            }

            int ticketID = Convert.ToInt32(ticket["TicketID"]);
            int result = controllerObj.CheckInBaggage(tag, ticketID, numWeight.Value, txtHandling.Text.Trim());
            if (result <= 0)
            {
                FlightUi.ShowError(controllerObj, "Checking in the bag");
                return;
            }

            string message = "Bag " + tag + " is checked in for " + ticket["Passenger"] + ".";
            DataTable fee = controllerObj.GetBaggageExtraFee(tag);
            if (fee != null)
            {
                decimal extra = Convert.ToDecimal(fee.Rows[0]["ExtraFee"]);
                message += extra == 0 ? "\nNo extra fee." : string.Format("\nExtra fee to pay: {0:N2} EGP", extra);
            }
            MessageBox.Show(message, "SQL Airlines", MessageBoxButtons.OK, MessageBoxIcon.Information);

            txtHandling.Text = "";
            LoadFlight(ticketID);
        }

        private void CheckInBaggageForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            controllerObj.TerminateConnection();
        }
    }
}
