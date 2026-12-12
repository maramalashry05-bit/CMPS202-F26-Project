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
    // Member B: give each dated flight its aircraft, and each departure from Cairo a gate.
    public partial class AssignAircraftGateForm : Form
    {
        Controller controllerObj;
        bool loading;
        int currentID;          // InstanceID of the selected flight, 0 if none

        public AssignAircraftGateForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
            // The grid has no current row until the form is visible, so show the first flight then
            this.Shown += (s, e) => ShowSelected();
        }

        private void AssignAircraftGateForm_Load(object sender, EventArgs e)
        {
            cmbDirection.Items.AddRange(new object[] { "Departures", "Arrivals", "All" });
            cmbDirection.SelectedIndex = 0;
            dtpFrom.Value = DateTime.Today;
            dtpTo.Value = DateTime.Today.AddDays(7);
            LoadFlights();
        }

        private void LoadFlights()
        {
            loading = true;
            FlightUi.ShowTable(controllerObj, dgvFlights,
                controllerObj.GetFlightInstances(dtpFrom.Value, dtpTo.Value, cmbDirection.SelectedItem.ToString(), null),
                "InstanceID", "IsDeparture", "AirlineCode");
            if (currentID != 0)
                FlightUi.SelectRow(dgvFlights, "InstanceID", currentID);
            loading = false;
            ShowSelected();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            if (dtpTo.Value.Date < dtpFrom.Value.Date)
            {
                MessageBox.Show("The \"To\" date must be on or after the \"From\" date.");
                return;
            }
            currentID = 0;
            LoadFlights();
        }

        private void dgvFlights_SelectionChanged(object sender, EventArgs e)
        {
            if (!loading)
                ShowSelected();
        }

        private void SetEditing(bool aircraft, bool gate)
        {
            cmbAircraft.Enabled = aircraft;
            btnAssignAircraft.Enabled = aircraft;
            cmbGate.Enabled = gate;
            btnAssignGate.Enabled = gate;
            btnRemoveGate.Enabled = gate;
        }

        private void ShowSelected()
        {
            DataRow row = FlightUi.SelectedRow(dgvFlights);
            if (row == null)
            {
                currentID = 0;
                lblSelected.Text = "Select a flight in the list.";
                cmbAircraft.DataSource = null;
                cmbGate.DataSource = null;
                SetEditing(false, false);
                return;
            }

            currentID = Convert.ToInt32(row["InstanceID"]);
            string status = row["Status"].ToString();
            bool isDeparture = Convert.ToInt32(row["IsDeparture"]) == 1;
            lblSelected.Text = row["Flight"] + " on " + row["Date"] + ",  " + row["Route"]
                             + ",  departs " + row["Departs"] + "  (" + status + ")";

            DataTable details = controllerObj.GetFlightDetails(currentID);
            if (details == null)
                return;
            DataRow flight = details.Rows[0];

            FlightUi.FillCombo(controllerObj, cmbAircraft, controllerObj.GetActiveAircraftOfAirline(row["AirlineCode"].ToString()),
                               "AircraftDisplay", "RegistrationNo");
            cmbAircraft.SelectedValue = flight["RegistrationNo"].ToString();

            if (isDeparture)
            {
                FlightUi.FillCombo(controllerObj, cmbGate, controllerObj.GetFreeGatesForFlight(currentID), "GateDisplay", "GateID");
                if (flight["GateID"] != DBNull.Value)
                    cmbGate.SelectedValue = Convert.ToInt32(flight["GateID"]);
            }
            else
                cmbGate.DataSource = null;

            bool canChange = status != "Departed" && status != "Landed" && status != "Cancelled";
            SetEditing(canChange, canChange && isDeparture);
        }

        private void btnAssignAircraft_Click(object sender, EventArgs e)
        {
            if (currentID == 0 || cmbAircraft.SelectedValue == null)
            {
                MessageBox.Show("Select a flight and an aircraft.");
                return;
            }
            int result = controllerObj.AssignAircraft(currentID, cmbAircraft.SelectedValue.ToString());
            if (result > 0)
                LoadFlights();
            else
                FlightUi.ShowError(controllerObj, "Assigning the aircraft");
        }

        private void btnAssignGate_Click(object sender, EventArgs e)
        {
            if (currentID == 0 || cmbGate.SelectedValue == null)
            {
                MessageBox.Show("Select a departure and a gate. If the gate list is empty, no gate is free at that time.");
                return;
            }
            int result = controllerObj.AssignGate(currentID, Convert.ToInt32(cmbGate.SelectedValue));
            if (result > 0)
                LoadFlights();
            else
                FlightUi.ShowError(controllerObj, "Assigning the gate");
        }

        private void btnRemoveGate_Click(object sender, EventArgs e)
        {
            if (currentID == 0)
                return;
            if (!FlightUi.Confirm("Remove the gate from this flight?"))
                return;
            int result = controllerObj.AssignGate(currentID, null);
            if (result > 0)
                LoadFlights();
            else
                FlightUi.ShowError(controllerObj, "Removing the gate");
        }

        private void AssignAircraftGateForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            controllerObj.TerminateConnection();
        }
    }
}
