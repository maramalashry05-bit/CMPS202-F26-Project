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
    // Member D: change a baggage carousel's status (Available or Maintenance).
    public partial class CarouselStatusForm : Form
    {
        Controller controllerObj;

        public CarouselStatusForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
        }

        private void CarouselStatusForm_Load(object sender, EventArgs e)
        {
            cmbStatus.Items.AddRange(new object[] { "Available", "Maintenance" });
            cmbStatus.SelectedIndex = 1;
            LoadCarousels(0);
        }

        private void LoadCarousels(int selectCarouselID)
        {
            FlightUi.ShowTable(controllerObj, dgvCarousels, controllerObj.GetCarouselsForStatus(), "CarouselID");
            if (selectCarouselID != 0)
                FlightUi.SelectRow(dgvCarousels, "CarouselID", selectCarouselID);
        }

        private void btnSetStatus_Click(object sender, EventArgs e)
        {
            DataRow row = FlightUi.SelectedRow(dgvCarousels);
            if (row == null)
            {
                MessageBox.Show("Select a carousel in the list first.");
                return;
            }
            string status = cmbStatus.SelectedItem.ToString();
            if (status == row["Status"].ToString())
            {
                MessageBox.Show("Carousel " + row["Carousel"] + " is already " + status + ".");
                return;
            }
            if (status == "Maintenance" && Convert.ToInt32(row["Bags (today and yesterday)"]) > 0 &&
                !FlightUi.Confirm("Carousel " + row["Carousel"] + " has bags from recent flights. Put it under maintenance anyway?"))
                return;

            int id = Convert.ToInt32(row["CarouselID"]);
            int result = controllerObj.SetCarouselStatus(id, status);
            if (result > 0)
                LoadCarousels(id);
            else
                FlightUi.ShowError(controllerObj, "Changing the carousel status");
        }

        private void CarouselStatusForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            controllerObj.TerminateConnection();
        }
    }
}
