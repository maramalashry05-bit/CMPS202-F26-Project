using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace DBapplication
{
    // Member B: create and edit recurring flight schedules (route, times, operating days).
    public partial class SchedulesForm : Form
    {
        Controller controllerObj;
        bool loading;
        string editingFlight;   // null while adding a new flight

        public SchedulesForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
        }

        private void SchedulesForm_Load(object sender, EventArgs e)
        {
            loading = true;
            clbDays.Items.AddRange(Controller.DayNames);
            FlightUi.FillCombo(controllerObj, cmbAirline, controllerObj.GetAirlines(), "AirlineDisplay", "Code");
            DataTable airports = controllerObj.GetAirports();   // Member A's method
            FlightUi.FillCombo(controllerObj, cmbOrigin, airports, "AirportDisplay", "AirportCode");
            FlightUi.FillCombo(controllerObj, cmbDestination, airports, "AirportDisplay", "AirportCode");
            loading = false;

            LoadSchedules();
            ClearEditor();
        }

        private void LoadSchedules()
        {
            loading = true;
            FlightUi.ShowTable(controllerObj, dgvSchedules, controllerObj.GetSchedules(),
                               "AirlineCode", "OriginCode", "DestinationCode",
                               "ScheduledDepartureTime", "ScheduledArrivalTime");
            dgvSchedules.ClearSelection();
            loading = false;
        }

        private void ClearEditor()
        {
            editingFlight = null;
            txtFlightNumber.Clear();
            txtFlightNumber.ReadOnly = false;
            cmbAirline.Enabled = true;
            cmbOrigin.Enabled = true;
            cmbDestination.Enabled = true;
            cmbOrigin.SelectedValue = "CAI";
            dtpDeparts.Value = DateTime.Today.AddHours(10);
            dtpArrives.Value = DateTime.Today.AddHours(12);
            for (int i = 0; i < clbDays.Items.Count; i++)
                clbDays.SetItemChecked(i, false);
            btnAdd.Enabled = true;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            grpEdit.Text = "Add a new flight, or select one above to edit it";
            loading = true;
            dgvSchedules.ClearSelection();
            loading = false;
        }

        private void dgvSchedules_SelectionChanged(object sender, EventArgs e)
        {
            if (loading || dgvSchedules.SelectedRows.Count == 0)
                return;
            DataRow row = FlightUi.SelectedRow(dgvSchedules);
            if (row == null)
                return;

            editingFlight = row["Flight"].ToString();
            txtFlightNumber.Text = editingFlight;
            txtFlightNumber.ReadOnly = true;
            cmbAirline.SelectedValue = row["AirlineCode"].ToString();
            cmbOrigin.SelectedValue = row["OriginCode"].ToString();
            cmbDestination.SelectedValue = row["DestinationCode"].ToString();
            cmbAirline.Enabled = false;
            cmbOrigin.Enabled = false;
            cmbDestination.Enabled = false;
            dtpDeparts.Value = DateTime.Today.Add((TimeSpan)row["ScheduledDepartureTime"]);
            dtpArrives.Value = DateTime.Today.Add((TimeSpan)row["ScheduledArrivalTime"]);

            List<int> days = controllerObj.GetScheduleDays(editingFlight);
            for (int i = 0; i < clbDays.Items.Count; i++)
                clbDays.SetItemChecked(i, days.Contains(i + 1));

            btnAdd.Enabled = false;
            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;
            grpEdit.Text = "Editing flight " + editingFlight;
        }

        private List<int> CheckedDays()
        {
            List<int> days = new List<int>();
            for (int i = 0; i < clbDays.Items.Count; i++)
                if (clbDays.GetItemChecked(i))
                    days.Add(i + 1);   // 1 = Saturday ... 7 = Friday
            return days;
        }

        // Checks shared by "add" and "save"
        private bool TimesAndDaysAreValid()
        {
            if (dtpDeparts.Value.TimeOfDay == dtpArrives.Value.TimeOfDay)
            {
                MessageBox.Show("The departure and arrival times cannot be the same.");
                return false;
            }
            if (CheckedDays().Count == 0)
            {
                MessageBox.Show("Tick at least one operating day.");
                return false;
            }
            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string flightNumber = txtFlightNumber.Text.Trim().ToUpper();
            if (cmbAirline.SelectedValue == null || cmbOrigin.SelectedValue == null || cmbDestination.SelectedValue == null)
            {
                MessageBox.Show("Choose the airline and both airports.");
                return;
            }
            string airline = cmbAirline.SelectedValue.ToString();
            string origin = cmbOrigin.SelectedValue.ToString();
            string destination = cmbDestination.SelectedValue.ToString();

            if (!Regex.IsMatch(flightNumber, "^[A-Z0-9]{2}[0-9]{1,4}$"))
            {
                MessageBox.Show("A flight number is the airline code followed by 1 to 4 digits, for example MS911.");
                return;
            }
            if (!flightNumber.StartsWith(airline))
            {
                MessageBox.Show("The flight number must start with the airline code (" + airline + ").");
                return;
            }
            if (origin == destination)
            {
                MessageBox.Show("The two airports must be different.");
                return;
            }
            if (origin != "CAI" && destination != "CAI")
            {
                MessageBox.Show("Every flight must depart from or arrive at Cairo (CAI).");
                return;
            }
            if (!TimesAndDaysAreValid())
                return;

            int result = controllerObj.AddSchedule(flightNumber, airline, origin, destination,
                                                   dtpDeparts.Value.TimeOfDay, dtpArrives.Value.TimeOfDay, CheckedDays());
            if (result > 0)
            {
                MessageBox.Show("Flight " + flightNumber + " has been added. Use \"Generate dated flights\" to create its dated flights.");
                LoadSchedules();
                ClearEditor();
            }
            else
                FlightUi.ShowError(controllerObj, "Adding the flight");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (editingFlight == null)
            {
                MessageBox.Show("Select a flight in the list first.");
                return;
            }
            if (!TimesAndDaysAreValid())
                return;

            int result = controllerObj.UpdateSchedule(editingFlight, dtpDeparts.Value.TimeOfDay,
                                                      dtpArrives.Value.TimeOfDay, CheckedDays());
            if (result > 0)
            {
                MessageBox.Show("Flight " + editingFlight + " has been saved. Dated flights already created keep their dates.");
                string keep = editingFlight;
                LoadSchedules();
                ClearEditor();
                FlightUi.SelectRow(dgvSchedules, "Flight", keep);
            }
            else
                FlightUi.ShowError(controllerObj, "Saving the flight");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (editingFlight == null)
            {
                MessageBox.Show("Select a flight in the list first.");
                return;
            }
            if (!FlightUi.Confirm("Delete flight " + editingFlight + "?"))
                return;

            int result = controllerObj.DeleteSchedule(editingFlight);
            if (result > 0)
            {
                LoadSchedules();
                ClearEditor();
            }
            else
                FlightUi.ShowError(controllerObj, "Deleting the flight");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearEditor();
        }

        private void btnAllDays_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < clbDays.Items.Count; i++)
                clbDays.SetItemChecked(i, true);
        }

        private void SchedulesForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            controllerObj.TerminateConnection();
        }
    }
}
