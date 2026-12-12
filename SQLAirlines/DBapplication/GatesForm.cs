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
    // Member A: the administrator adds boarding gates to Departure or Mixed halls.
    public partial class GatesForm : Form
    {
        Controller controllerObj;

        public GatesForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
        }

        private void GatesForm_Load(object sender, EventArgs e)
        {
            FlightUi.FillCombo(controllerObj, cmbHall, controllerObj.GetHallsForGates(), "HallDisplay", "HallID");
            LoadGates();
        }

        private void LoadGates()
        {
            FlightUi.ShowTable(controllerObj, dgvGates, controllerObj.GetGates(), "GateID");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string code = txtCode.Text.Trim();
            if (code == "" || code.Contains(" "))
            {
                MessageBox.Show("Enter the gate code without spaces, for example A5.");
                return;
            }
            if (cmbHall.SelectedValue == null)
            {
                MessageBox.Show("Add a Departure or Mixed hall first.");
                return;
            }
            int result = controllerObj.AddGate(code, Convert.ToInt32(cmbHall.SelectedValue));
            if (result > 0)
            {
                MessageBox.Show("Gate " + code + " has been added.");
                txtCode.Clear();
                LoadGates();
                FlightUi.SelectRow(dgvGates, "Gate", code);
            }
            else
                FlightUi.ShowError(controllerObj, "Adding the gate");
        }

        private void GatesForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            controllerObj.TerminateConnection();
        }
    }
}
