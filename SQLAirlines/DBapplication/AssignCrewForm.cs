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
    // Member B: assign flight crew and ground staff to a flight with a duty and shift times.
    // Member D's "My duties" screen shows these duties to the employee.
    public partial class AssignCrewForm : Form
    {
        Controller controllerObj;
        bool loading;
        int currentID;          // InstanceID of the selected flight, 0 if none

        public AssignCrewForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
            // The grid has no current row until the form is visible, so show the first flight then
            this.Shown += (s, e) => ShowCrew();
        }

        private void AssignCrewForm_Load(object sender, EventArgs e)
        {
            dtpDate.Value = DateTime.Today;
            cmbDutyRole.Items.AddRange(new object[] { "Captain", "First Officer", "Purser", "Cabin Crew",
                                                      "Gate Agent", "Ramp Agent", "Check-in Agent", "Baggage Handler" });
            FlightUi.FillCombo(controllerObj, cmbEmployee, controllerObj.GetStaffForDuties(), "EmployeeDisplay", "EmployeeID");
            LoadFlights();
        }

        private void LoadFlights()
        {
            loading = true;
            FlightUi.ShowTable(controllerObj, dgvFlights, controllerObj.GetFlightInstances(dtpDate.Value, dtpDate.Value, "All", null),
                               "InstanceID", "IsDeparture", "AirlineCode");
            loading = false;
            ShowCrew();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            LoadFlights();
        }

        private void dgvFlights_SelectionChanged(object sender, EventArgs e)
        {
            if (!loading)
                ShowCrew();
        }

        private void ShowCrew()
        {
            DataRow row = FlightUi.SelectedRow(dgvFlights);
            if (row == null)
            {
                currentID = 0;
                lblCrewTitle.Text = "Staff on the selected flight";
                dgvCrew.DataSource = null;
                return;
            }

            currentID = Convert.ToInt32(row["InstanceID"]);
            lblCrewTitle.Text = "Staff on " + row["Flight"] + " (" + row["Route"] + ", " + row["Date"] + ")";
            FlightUi.ShowTable(controllerObj, dgvCrew, controllerObj.GetCrewOfFlight(currentID), "EmployeeID");

            // Suggest a shift: 90 minutes before departure until 30 minutes after arrival
            DataTable details = controllerObj.GetFlightDetails(currentID);
            if (details != null)
            {
                DateTime departure = Convert.ToDateTime(details.Rows[0]["ScheduledDeparture"]);
                DateTime arrival = Convert.ToDateTime(details.Rows[0]["ScheduledArrival"]);
                dtpStart.Value = departure.AddMinutes(-90);
                dtpEnd.Value = arrival.AddMinutes(30);
            }
        }

        private void btnAssign_Click(object sender, EventArgs e)
        {
            if (currentID == 0)
            {
                MessageBox.Show("Select a flight in the list first.");
                return;
            }
            if (cmbEmployee.SelectedValue == null)
            {
                MessageBox.Show("Choose an employee.");
                return;
            }
            string duty = cmbDutyRole.Text.Trim();
            if (duty == "")
            {
                MessageBox.Show("Choose or type the duty, for example Captain or Gate Agent.");
                return;
            }
            if (dtpEnd.Value <= dtpStart.Value)
            {
                MessageBox.Show("The shift must end after it starts.");
                return;
            }

            int result = controllerObj.AssignDuty(Convert.ToInt32(cmbEmployee.SelectedValue), currentID, duty,
                                                  dtpStart.Value, dtpEnd.Value);
            if (result > 0)
                FlightUi.ShowTable(controllerObj, dgvCrew, controllerObj.GetCrewOfFlight(currentID), "EmployeeID");
            else
                FlightUi.ShowError(controllerObj, "Assigning the duty");
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            DataRow row = FlightUi.SelectedRow(dgvCrew);
            if (currentID == 0 || row == null)
            {
                MessageBox.Show("Select a duty in the staff list first.");
                return;
            }
            if (!FlightUi.Confirm("Remove " + row["Name"] + " (" + row["Duty"] + ") from this flight?"))
                return;

            int result = controllerObj.RemoveDuty(Convert.ToInt32(row["EmployeeID"]), currentID);
            if (result > 0)
                FlightUi.ShowTable(controllerObj, dgvCrew, controllerObj.GetCrewOfFlight(currentID), "EmployeeID");
            else
                FlightUi.ShowError(controllerObj, "Removing the duty");
        }

        private void AssignCrewForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            controllerObj.TerminateConnection();
        }
    }
}
