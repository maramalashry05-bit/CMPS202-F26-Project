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
    // Member D: the reports screen (Admin). Management reports plus one detailed
    // report from each member. Each report is a method of the Controller.
    public partial class ReportsForm : Form
    {
        Controller controllerObj;

        // Shown in the list, the line under it, and whether the From/To dates are used
        static readonly string[] ReportNames =
        {
            "Flight delays",
            "Gate usage",
            "Revenue: tickets, baggage fees and parking",
            "Parking per terminal (Member D)",
            "Accounts by role (Member A)",
            "Airline punctuality (Member B)",
            "Ticket sales per route (Member C)"
        };
        static readonly string[] ReportDescriptions =
        {
            "Flights that have departed, per flight number. Delayed = left more than 15 minutes late.",
            "Departures assigned to each gate (cancelled flights not counted).",
            "All revenue so far: ticket prices, excess baggage fees and closed parking tickets.",
            "Parking tickets and revenue of each terminal's car park.",
            "How many accounts there are of each role, active and deactivated.",
            "Per airline, between the two dates: flights, cancellations, delays and on-time percentage.",
            "Per route, between the two dates: tickets sold by class, how full the flights were and ticket revenue."
        };
        static readonly bool[] UsesDates = { false, false, false, false, false, true, true };

        public ReportsForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            dtpFrom.Value = DateTime.Today.AddDays(-7);
            dtpTo.Value = DateTime.Today.AddDays(10);
            cmbReport.Items.AddRange(ReportNames);
            cmbReport.SelectedIndex = 0;
            ShowReport();
        }

        private void cmbReport_SelectedIndexChanged(object sender, EventArgs e)
        {
            int i = cmbReport.SelectedIndex;
            dtpFrom.Enabled = UsesDates[i];
            dtpTo.Enabled = UsesDates[i];
            lblDescription.Text = ReportDescriptions[i];
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            ShowReport();
        }

        private void ShowReport()
        {
            int i = cmbReport.SelectedIndex;
            if (UsesDates[i] && dtpTo.Value.Date < dtpFrom.Value.Date)
            {
                MessageBox.Show("The To date must be on or after the From date.");
                return;
            }

            DataTable dt = null;
            switch (i)
            {
                case 0: dt = controllerObj.ReportFlightDelays(); break;
                case 1: dt = controllerObj.ReportGateUsage(); break;
                case 2: dt = controllerObj.ReportAirportRevenue(); break;
                case 3: dt = controllerObj.ReportParkingSummary(); break;
                case 4: dt = controllerObj.ReportAccountsByRole(); break;
                case 5: dt = controllerObj.ReportAirlinePunctuality(dtpFrom.Value, dtpTo.Value); break;
                case 6: dt = controllerObj.ReportRouteSales(dtpFrom.Value, dtpTo.Value); break;
            }
            FlightUi.ShowTable(controllerObj, dgvReport, dt);
            lblDescription.Text = ReportDescriptions[i]
                                + (dt == null && controllerObj.LastError == "" ? "   (no data for this report)" : "");
        }

        private void ReportsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            controllerObj.TerminateConnection();
        }
    }
}
