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
    // Member A: the administrator adds halls (concourses) to terminals.
    public partial class HallsForm : Form
    {
        Controller controllerObj;

        public HallsForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
        }

        private void HallsForm_Load(object sender, EventArgs e)
        {
            cmbType.Items.AddRange(new object[] { "Departure", "Arrival", "Mixed" });
            cmbType.SelectedIndex = 0;
            FlightUi.FillCombo(controllerObj, cmbTerminal, controllerObj.GetTerminals(), "TerminalName", "TerminalID");
            LoadHalls();
        }

        private void LoadHalls()
        {
            FlightUi.ShowTable(controllerObj, dgvHalls, controllerObj.GetHalls(), "HallID", "HallDisplay");
            if (dgvHalls.Columns.Contains("HallName"))
            {
                dgvHalls.Columns["HallName"].HeaderText = "Hall";
                dgvHalls.Columns["HallType"].HeaderText = "Type";
                dgvHalls.Columns["TerminalName"].HeaderText = "Terminal";
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtName.Text.Trim() == "")
            {
                MessageBox.Show("Enter the hall name, for example Hall J.");
                return;
            }
            if (cmbTerminal.SelectedValue == null)
            {
                MessageBox.Show("Add a terminal first.");
                return;
            }
            int result = controllerObj.AddHall(txtName.Text.Trim(), cmbType.SelectedItem.ToString(),
                                               Convert.ToInt32(cmbTerminal.SelectedValue));
            if (result > 0)
            {
                MessageBox.Show("The hall has been added.");
                txtName.Clear();
                LoadHalls();
            }
            else
                FlightUi.ShowError(controllerObj, "Adding the hall");
        }

        private void HallsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            controllerObj.TerminateConnection();
        }
    }
}
