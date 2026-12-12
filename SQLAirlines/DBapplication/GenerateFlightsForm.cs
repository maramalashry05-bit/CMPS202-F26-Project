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
    // Member B: create dated flights (FlightInstance) from a recurring schedule.
    public partial class GenerateFlightsForm : Form
    {
        Controller controllerObj;
        bool loading;

        public GenerateFlightsForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
        }

        private void GenerateFlightsForm_Load(object sender, EventArgs e)
        {
            dtpFrom.Value = DateTime.Today;
            dtpTo.Value = DateTime.Today.AddDays(13);

            loading = true;
            FlightUi.FillCombo(controllerObj, cmbFlight, controllerObj.GetScheduleList(), "FlightDisplay", "FlightNumber");
            loading = false;
            ShowSelectedFlight();
        }

        private DataRowView SelectedSchedule()
        {
            return cmbFlight.SelectedItem as DataRowView;
        }

        private void ShowSelectedFlight()
        {
            DataRowView schedule = SelectedSchedule();
            if (schedule == null)
            {
                lblDaysValue.Text = "-";
                cmbAircraft.DataSource = null;
                dgvFlights.DataSource = null;
                return;
            }
            lblDaysValue.Text = schedule["DaysText"].ToString() == "" ? "no days set" : schedule["DaysText"].ToString();
            FlightUi.FillCombo(controllerObj, cmbAircraft, controllerObj.GetActiveAircraftOfAirline(schedule["AirlineCode"].ToString()),
                               "AircraftDisplay", "RegistrationNo");
            ShowExistingFlights();
        }

        private void ShowExistingFlights()
        {
            DataRowView schedule = SelectedSchedule();
            if (schedule == null)
                return;
            FlightUi.ShowTable(controllerObj, dgvFlights,
                controllerObj.GetFlightInstances(dtpFrom.Value, dtpTo.Value, "All", schedule["FlightNumber"].ToString()),
                "InstanceID", "IsDeparture", "AirlineCode");
        }

        private void cmbFlight_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!loading)
                ShowSelectedFlight();
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            DataRowView schedule = SelectedSchedule();
            if (schedule == null)
            {
                MessageBox.Show("Choose a flight first.");
                return;
            }
            if (cmbAircraft.SelectedValue == null)
            {
                MessageBox.Show("This airline has no Active aircraft. Add one in \"Airlines and aircraft\" first.");
                return;
            }
            if (dtpTo.Value.Date < dtpFrom.Value.Date)
            {
                MessageBox.Show("The \"To\" date must be on or after the \"From\" date.");
                return;
            }
            if (dtpFrom.Value.Date < DateTime.Today)
            {
                MessageBox.Show("Flights can only be generated from today onwards.");
                return;
            }

            int created = controllerObj.GenerateFlights(schedule["FlightNumber"].ToString(),
                                                        dtpFrom.Value, dtpTo.Value,
                                                        cmbAircraft.SelectedValue.ToString());
            if (created < 0)
                FlightUi.ShowError(controllerObj, "Generating the flights");
            else if (created == 0)
                MessageBox.Show("No new flights were needed: they already exist, or the flight does not operate on these days.");
            else
                MessageBox.Show(created + " dated flights were created. Give the departures a gate in \"Assign aircraft and gate\".");

            ShowExistingFlights();
        }

        private void GenerateFlightsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            controllerObj.TerminateConnection();
        }
    }
}
