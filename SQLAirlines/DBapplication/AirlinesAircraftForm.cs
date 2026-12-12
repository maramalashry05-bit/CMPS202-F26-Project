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
    // Member B: register airlines and aircraft, change baggage rates and aircraft status.
    public partial class AirlinesAircraftForm : Form
    {
        Controller controllerObj;
        bool loading;

        public AirlinesAircraftForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
        }

        private void AirlinesAircraftForm_Load(object sender, EventArgs e)
        {
            cmbAircraftStatus.Items.AddRange(new object[] { "Active", "Maintenance", "Retired" });
            cmbAircraftStatus.SelectedIndex = 0;
            LoadAirlines();
            LoadAircraft();
        }

        private void LoadAirlines()
        {
            loading = true;
            DataTable dt = controllerObj.GetAirlines();
            FlightUi.ShowTable(controllerObj, dgvAirlines, dt, "AirlineDisplay");
            FlightUi.FillCombo(controllerObj, cmbAircraftAirline, dt, "AirlineDisplay", "Code");

            // The filter list starts with "All airlines"
            DataTable filter = new DataTable();
            filter.Columns.Add("Code");
            filter.Columns.Add("AirlineDisplay");
            filter.Rows.Add("", "All airlines");
            if (dt != null)
                foreach (DataRow row in dt.Rows)
                    filter.Rows.Add(row["Code"], row["AirlineDisplay"]);
            string keep = cmbFilterAirline.SelectedValue as string;
            FlightUi.FillCombo(controllerObj, cmbFilterAirline, filter, "AirlineDisplay", "Code");
            if (keep != null)
                cmbFilterAirline.SelectedValue = keep;
            loading = false;
        }

        private void LoadAircraft()
        {
            string airline = cmbFilterAirline.SelectedValue as string;
            if (airline == "")
                airline = null;
            FlightUi.ShowTable(controllerObj, dgvAircraft, controllerObj.GetAircraft(airline));
        }

        private void cmbFilterAirline_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!loading)
                LoadAircraft();
        }

        private void btnAddAirline_Click(object sender, EventArgs e)
        {
            string code = txtAirlineCode.Text.Trim();
            if (code.Length != 2 || !code.All(char.IsLetterOrDigit))
            {
                MessageBox.Show("The airline code must be 2 letters or digits, for example MS.");
                return;
            }
            if (txtAirlineName.Text.Trim() == "" || txtAirlineCountry.Text.Trim() == "")
            {
                MessageBox.Show("Please enter the airline name and country.");
                return;
            }

            int result = controllerObj.AddAirline(code, txtAirlineName.Text.Trim(),
                                                  txtAirlineCountry.Text.Trim(), numRate.Value);
            if (result > 0)
            {
                MessageBox.Show("The airline has been added.");
                txtAirlineCode.Clear();
                txtAirlineName.Clear();
                txtAirlineCountry.Clear();
                numRate.Value = 0;
                LoadAirlines();
            }
            else
                FlightUi.ShowError(controllerObj, "Adding the airline");
        }

        private void btnUpdateRate_Click(object sender, EventArgs e)
        {
            DataRow row = FlightUi.SelectedRow(dgvAirlines);
            if (row == null)
            {
                MessageBox.Show("Select an airline in the list first.");
                return;
            }
            if (!FlightUi.Confirm("Set the excess baggage rate of " + row["Airline"] + " to " + numRate.Value + " per kg?"))
                return;

            int result = controllerObj.UpdateExcessBaggageRate(row["Code"].ToString(), numRate.Value);
            if (result > 0)
                LoadAirlines();
            else
                FlightUi.ShowError(controllerObj, "Saving the rate");
        }

        private void btnAddAircraft_Click(object sender, EventArgs e)
        {
            string reg = txtReg.Text.Trim();
            if (reg == "" || reg.Contains(" "))
            {
                MessageBox.Show("Enter the aircraft registration without spaces, for example SU-GDL.");
                return;
            }
            if (txtModel.Text.Trim() == "")
            {
                MessageBox.Show("Enter the aircraft model.");
                return;
            }
            if (cmbAircraftAirline.SelectedValue == null)
            {
                MessageBox.Show("Choose the airline that owns the aircraft.");
                return;
            }

            int result = controllerObj.AddAircraft(reg, txtModel.Text.Trim(), (int)numSeats.Value,
                                                   cmbAircraftAirline.SelectedValue.ToString());
            if (result > 0)
            {
                MessageBox.Show("The aircraft has been added.");
                txtReg.Clear();
                txtModel.Clear();
                LoadAircraft();
            }
            else
                FlightUi.ShowError(controllerObj, "Adding the aircraft");
        }

        private void btnSetAircraftStatus_Click(object sender, EventArgs e)
        {
            DataRow row = FlightUi.SelectedRow(dgvAircraft);
            if (row == null)
            {
                MessageBox.Show("Select an aircraft in the list first.");
                return;
            }
            string status = cmbAircraftStatus.SelectedItem.ToString();
            if (status == "Retired" && !FlightUi.Confirm("Retire aircraft " + row["Registration"] + "? It will not fly again."))
                return;

            string reg = row["Registration"].ToString();
            int result = controllerObj.SetAircraftStatus(reg, status);
            if (result > 0)
            {
                LoadAircraft();
                FlightUi.SelectRow(dgvAircraft, "Registration", reg);
            }
            else
                FlightUi.ShowError(controllerObj, "Changing the status");
        }

        private void AirlinesAircraftForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            controllerObj.TerminateConnection();
        }
    }
}
