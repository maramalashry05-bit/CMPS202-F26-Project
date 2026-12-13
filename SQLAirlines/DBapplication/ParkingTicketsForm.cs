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
    // Member D: issue a parking ticket when a car enters a terminal's car park,
    // and close it when the car leaves (the fee is calculated and stored then).
    public partial class ParkingTicketsForm : Form
    {
        Controller controllerObj;

        public ParkingTicketsForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
        }

        private void ParkingTicketsForm_Load(object sender, EventArgs e)
        {
            FlightUi.FillCombo(controllerObj, cmbTerminal, controllerObj.GetTerminalsForParking(),
                               "TerminalDisplay", "TerminalID");
            chkOpenOnly.Checked = true;     // loads the list
        }

        private void chkOpenOnly_CheckedChanged(object sender, EventArgs e)
        {
            LoadTickets(0);
        }

        private void LoadTickets(int selectTicketID)
        {
            FlightUi.ShowTable(controllerObj, dgvParking, controllerObj.GetParkingTickets(chkOpenOnly.Checked), "ParkingTicketID");
            if (selectTicketID != 0)
                FlightUi.SelectRow(dgvParking, "ParkingTicketID", selectTicketID);
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            string plate = txtPlate.Text.Trim().ToUpper();
            if (plate.Length < 2)
            {
                MessageBox.Show("Enter the car's plate number.");
                return;
            }
            if (cmbTerminal.SelectedValue == null)
            {
                MessageBox.Show("Choose a terminal.");
                return;
            }

            int result = controllerObj.IssueParkingTicket(Convert.ToInt32(cmbTerminal.SelectedValue), plate);
            if (result > 0)
            {
                txtPlate.Text = "";
                LoadTickets(0);
            }
            else
                FlightUi.ShowError(controllerObj, "Issuing the parking ticket");
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            DataRow row = FlightUi.SelectedRow(dgvParking);
            if (row == null)
            {
                MessageBox.Show("Select a parking ticket in the list first.");
                return;
            }
            if (row["Status"].ToString() == "Closed")
            {
                MessageBox.Show("This parking ticket is already closed.");
                return;
            }
            if (!FlightUi.Confirm("Close the parking ticket of " + row["Plate"] + " now?"))
                return;

            int id = Convert.ToInt32(row["ParkingTicketID"]);
            int result = controllerObj.CloseParkingTicket(id);
            if (result > 0)
            {
                MessageBox.Show(string.Format("Ticket closed. Fee to pay: {0:N2} EGP", controllerObj.GetParkingTicketFee(id)),
                                "SQL Airlines", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadTickets(id);
            }
            else
                FlightUi.ShowError(controllerObj, "Closing the parking ticket");
        }

        private void ParkingTicketsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            controllerObj.TerminateConnection();
        }
    }
}
