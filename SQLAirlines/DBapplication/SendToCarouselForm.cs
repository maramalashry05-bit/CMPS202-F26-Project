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
    // Member D: route the bags of a flight arriving in Cairo to a reclaim carousel.
    public partial class SendToCarouselForm : Form
    {
        Controller controllerObj;

        public SendToCarouselForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
        }

        private void SendToCarouselForm_Load(object sender, EventArgs e)
        {
            FlightUi.FillCombo(controllerObj, cmbCarousel, controllerObj.GetAvailableArrivalCarousels(),
                               "CarouselDisplay", "CarouselID");
            dtpDate.Value = DateTime.Today;
            LoadFlights(0);
        }

        private void dtpDate_ValueChanged(object sender, EventArgs e)
        {
            LoadFlights(0);
        }

        // selectInstanceID: the flight to choose again after a change (0 = the first one)
        private void LoadFlights(int selectInstanceID)
        {
            FlightUi.FillCombo(controllerObj, cmbFlight, controllerObj.GetArrivingFlights(dtpDate.Value),
                               "FlightDisplay", "InstanceID");
            if (selectInstanceID != 0)
                cmbFlight.SelectedValue = selectInstanceID;
            LoadBags();
        }

        private void cmbFlight_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadBags();
        }

        private int SelectedFlightID()
        {
            return cmbFlight.SelectedValue == null ? 0 : Convert.ToInt32(cmbFlight.SelectedValue);
        }

        private void LoadBags()
        {
            int id = SelectedFlightID();
            if (id == 0)
            {
                FlightUi.ShowTable(dgvBags, null);
                grpBags.Text = "No arriving flights on this date";
                return;
            }
            DataTable bags = controllerObj.GetFlightBagsForCarousel(id);
            FlightUi.ShowTable(controllerObj, dgvBags, bags, "CarouselID");
            grpBags.Text = "Bags of this flight (" + (bags == null ? 0 : bags.Rows.Count) + ")";
        }

        private bool CarouselChosen()
        {
            if (cmbCarousel.SelectedValue != null)
                return true;
            MessageBox.Show("No carousel is available. Set a carousel to Available first (Baggage > Carousel status).");
            return false;
        }

        private void btnSendSelected_Click(object sender, EventArgs e)
        {
            DataRow bag = FlightUi.SelectedRow(dgvBags);
            if (bag == null)
            {
                MessageBox.Show("Select a bag in the list first.");
                return;
            }
            if (!CarouselChosen())
                return;
            if (bag["CarouselID"] != DBNull.Value &&
                !FlightUi.Confirm("Bag " + bag["Bag tag"] + " is already on " + bag["Carousel"] + ". Move it to " + cmbCarousel.Text + "?"))
                return;

            int result = controllerObj.AssignBagToCarousel(bag["Bag tag"].ToString(), Convert.ToInt32(cmbCarousel.SelectedValue));
            if (result > 0)
                LoadFlights(SelectedFlightID());
            else
                FlightUi.ShowError(controllerObj, "Sending the bag");
        }

        private void btnSendAll_Click(object sender, EventArgs e)
        {
            int id = SelectedFlightID();
            if (id == 0)
            {
                MessageBox.Show("Choose an arriving flight first.");
                return;
            }
            if (!CarouselChosen())
                return;

            int sent = controllerObj.AssignFlightBagsToCarousel(id, Convert.ToInt32(cmbCarousel.SelectedValue));
            if (sent > 0)
            {
                MessageBox.Show(sent + " bag(s) sent to " + cmbCarousel.Text + ".");
                LoadFlights(id);
            }
            else if (controllerObj.LastError == "")
                MessageBox.Show("No bags of this flight are waiting for a carousel.");
            else
                FlightUi.ShowError(controllerObj, "Sending the bags");
        }

        private void SendToCarouselForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            controllerObj.TerminateConnection();
        }
    }
}
