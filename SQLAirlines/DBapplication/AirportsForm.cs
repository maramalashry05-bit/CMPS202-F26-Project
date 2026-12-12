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
    // Member A: the administrator adds airports that flights can come from or go to.
    public partial class AirportsForm : Form
    {
        Controller controllerObj;

        public AirportsForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
        }

        private void AirportsForm_Load(object sender, EventArgs e)
        {
            LoadAirports();
        }

        private void LoadAirports()
        {
            FlightUi.ShowTable(controllerObj, dgvAirports, controllerObj.GetAirports(), "AirportDisplay");
            if (dgvAirports.Columns.Contains("AirportCode"))
            {
                dgvAirports.Columns["AirportCode"].HeaderText = "Code";
                dgvAirports.Columns["AirportName"].HeaderText = "Airport";
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string code = txtCode.Text.Trim().ToUpper();
            if (code.Length != 3 || !code.All(char.IsLetter))
            {
                MessageBox.Show("The airport code must be 3 letters, for example MUC.");
                return;
            }
            if (txtName.Text.Trim() == "" || txtCity.Text.Trim() == "" || txtCountry.Text.Trim() == "")
            {
                MessageBox.Show("Please fill in the airport name, city and country.");
                return;
            }
            int result = controllerObj.AddAirport(code, txtName.Text.Trim(), txtCity.Text.Trim(), txtCountry.Text.Trim());
            if (result > 0)
            {
                MessageBox.Show("Airport " + code + " has been added.");
                txtCode.Clear();
                txtName.Clear();
                txtCity.Clear();
                txtCountry.Clear();
                LoadAirports();
                FlightUi.SelectRow(dgvAirports, "AirportCode", code);
            }
            else
                FlightUi.ShowError(controllerObj, "Adding the airport");
        }

        private void AirportsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            controllerObj.TerminateConnection();
        }
    }
}
