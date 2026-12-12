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
    // Member A: the administrator adds terminals and sets each terminal's hourly parking rate.
    public partial class TerminalsForm : Form
    {
        Controller controllerObj;

        public TerminalsForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
        }

        private void TerminalsForm_Load(object sender, EventArgs e)
        {
            LoadTerminals(0);
        }

        private void LoadTerminals(int selectID)
        {
            FlightUi.ShowTable(controllerObj, dgvTerminals, controllerObj.GetTerminals(), "TerminalID");
            if (dgvTerminals.Columns.Contains("TerminalName"))
            {
                dgvTerminals.Columns["TerminalName"].HeaderText = "Terminal";
                dgvTerminals.Columns["ParkingHourlyRate"].HeaderText = "Parking rate / hour";
            }
            if (selectID != 0)
                FlightUi.SelectRow(dgvTerminals, "TerminalID", selectID);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtName.Text.Trim() == "")
            {
                MessageBox.Show("Enter the terminal name, for example Terminal 4.");
                return;
            }
            int result = controllerObj.AddTerminal(txtName.Text.Trim(), (int)numCapacity.Value, numRate.Value);
            if (result > 0)
            {
                MessageBox.Show("The terminal has been added.");
                txtName.Clear();
                LoadTerminals(0);
            }
            else
                FlightUi.ShowError(controllerObj, "Adding the terminal");
        }

        private void btnSaveRate_Click(object sender, EventArgs e)
        {
            DataRow row = FlightUi.SelectedRow(dgvTerminals);
            if (row == null)
            {
                MessageBox.Show("Select a terminal in the list first.");
                return;
            }
            if (!FlightUi.Confirm("Set the parking rate of " + row["TerminalName"] + " to " + numRate.Value + " per hour?"))
                return;

            int id = Convert.ToInt32(row["TerminalID"]);
            int result = controllerObj.UpdateParkingRate(id, numRate.Value);
            if (result > 0)
                LoadTerminals(id);
            else
                FlightUi.ShowError(controllerObj, "Saving the rate");
        }

        private void TerminalsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            controllerObj.TerminateConnection();
        }
    }
}
