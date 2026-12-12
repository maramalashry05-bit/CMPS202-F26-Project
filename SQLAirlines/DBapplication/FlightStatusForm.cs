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
    // Member B: change flight status (Scheduled, On Time, Delayed, Boarding, Departed, Landed, Cancelled)
    // and gate status (Available, Occupied, Maintenance).
    public partial class FlightStatusForm : Form
    {
        Controller controllerObj;

        public FlightStatusForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
        }

        private void FlightStatusForm_Load(object sender, EventArgs e)
        {
            dtpDate.Value = DateTime.Today;
            cmbDirection.Items.AddRange(new object[] { "All", "Departures", "Arrivals" });
            cmbDirection.SelectedIndex = 0;
            cmbFlightStatus.Items.AddRange(Controller.FlightStatuses);
            cmbFlightStatus.SelectedIndex = 1;
            cmbGateStatus.Items.AddRange(new object[] { "Available", "Occupied", "Maintenance" });
            cmbGateStatus.SelectedIndex = 0;
            LoadFlights(0);
            LoadGates(0);
        }

        private void LoadFlights(int selectInstanceID)
        {
            FlightUi.ShowTable(controllerObj, dgvFlights,
                controllerObj.GetFlightInstances(dtpDate.Value, dtpDate.Value, cmbDirection.SelectedItem.ToString(), null),
                "InstanceID", "IsDeparture", "AirlineCode");
            if (selectInstanceID != 0)
                FlightUi.SelectRow(dgvFlights, "InstanceID", selectInstanceID);
        }

        private void LoadGates(int selectGateID)
        {
            FlightUi.ShowTable(controllerObj, dgvGates, controllerObj.GetGatesWithNextFlight(), "GateID");
            if (selectGateID != 0)
                FlightUi.SelectRow(dgvGates, "GateID", selectGateID);
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            LoadFlights(0);
        }

        private void btnSetFlightStatus_Click(object sender, EventArgs e)
        {
            DataRow row = FlightUi.SelectedRow(dgvFlights);
            if (row == null)
            {
                MessageBox.Show("Select a flight in the list first.");
                return;
            }
            string status = cmbFlightStatus.SelectedItem.ToString();
            if (status == row["Status"].ToString())
            {
                MessageBox.Show("The flight is already " + status + ".");
                return;
            }
            if (status == "Cancelled" &&
                !FlightUi.Confirm("Cancel flight " + row["Flight"] + " on " + row["Date"] + "? Its gate and crew duties will be removed."))
                return;

            int id = Convert.ToInt32(row["InstanceID"]);
            int result = controllerObj.UpdateFlightStatus(id, status);
            if (result > 0)
            {
                LoadFlights(id);
                LoadGates(0);
            }
            else
                FlightUi.ShowError(controllerObj, "Changing the flight status");
        }

        private void btnSetGateStatus_Click(object sender, EventArgs e)
        {
            DataRow row = FlightUi.SelectedRow(dgvGates);
            if (row == null)
            {
                MessageBox.Show("Select a gate in the list first.");
                return;
            }
            int gateID = Convert.ToInt32(row["GateID"]);
            int result = controllerObj.SetGateStatus(gateID, cmbGateStatus.SelectedItem.ToString());
            if (result > 0)
                LoadGates(gateID);
            else
                FlightUi.ShowError(controllerObj, "Changing the gate status");
        }

        private void FlightStatusForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            controllerObj.TerminateConnection();
        }
    }
}
