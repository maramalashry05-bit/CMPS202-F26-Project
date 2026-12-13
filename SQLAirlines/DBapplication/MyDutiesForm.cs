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
    // Member D: the logged-in employee's flight duties, and the actual departure
    // and arrival times of the flights they are assigned to.
    public partial class MyDutiesForm : Form
    {
        Controller controllerObj;

        public MyDutiesForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
        }

        private void MyDutiesForm_Load(object sender, EventArgs e)
        {
            lblTitle.Text = "My duties - " + Session.FullName;
            if (Session.EmployeeID <= 0)
            {
                MessageBox.Show("This account does not belong to an employee.");
                grpTimes.Enabled = false;
                return;
            }
            LoadDuties(0);
        }

        private void LoadDuties(int selectInstanceID)
        {
            DataTable duties = controllerObj.GetMyDuties(Session.EmployeeID);
            FlightUi.ShowTable(controllerObj, dgvDuties, duties, "InstanceID",
                "ScheduledDeparture", "ScheduledArrival", "ActualDepartureTime", "ActualArrivalTime");
            if (duties == null && controllerObj.LastError == "")
                lblHint.Text = "You have no flight duties yet. The flight operations manager assigns them.";
            if (selectInstanceID != 0)
                FlightUi.SelectRow(dgvDuties, "InstanceID", selectInstanceID);
            ShowSelectedTimes();
        }

        private void dgvDuties_SelectionChanged(object sender, EventArgs e)
        {
            ShowSelectedTimes();
        }

        // Puts the recorded times (or the scheduled ones) in the two pickers
        private void ShowSelectedTimes()
        {
            DataRow row = FlightUi.SelectedRow(dgvDuties);
            grpTimes.Enabled = row != null && row["Status"].ToString() != "Cancelled";
            if (row == null)
                return;

            dtpDeparture.Value = Convert.ToDateTime(row["ActualDepartureTime"] == DBNull.Value
                                 ? row["ScheduledDeparture"] : row["ActualDepartureTime"]);
            dtpArrival.Value = Convert.ToDateTime(row["ActualArrivalTime"] == DBNull.Value
                               ? row["ScheduledArrival"] : row["ActualArrivalTime"]);
            grpTimes.Text = "Actual times of flight " + row["Flight"] + " on " + row["Date"];
        }

        private void btnSaveDeparture_Click(object sender, EventArgs e)
        {
            DataRow row = FlightUi.SelectedRow(dgvDuties);
            if (row == null)
            {
                MessageBox.Show("Select a flight in the list first.");
                return;
            }
            int id = Convert.ToInt32(row["InstanceID"]);
            int result = controllerObj.RecordActualDeparture(Session.EmployeeID, id, dtpDeparture.Value);
            if (result > 0)
                LoadDuties(id);
            else
                FlightUi.ShowError(controllerObj, "Saving the departure time");
        }

        private void btnSaveArrival_Click(object sender, EventArgs e)
        {
            DataRow row = FlightUi.SelectedRow(dgvDuties);
            if (row == null)
            {
                MessageBox.Show("Select a flight in the list first.");
                return;
            }
            int id = Convert.ToInt32(row["InstanceID"]);
            int result = controllerObj.RecordActualArrival(Session.EmployeeID, id, dtpArrival.Value);
            if (result > 0)
                LoadDuties(id);
            else
                FlightUi.ShowError(controllerObj, "Saving the arrival time");
        }

        private void MyDutiesForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            controllerObj.TerminateConnection();
        }
    }
}
