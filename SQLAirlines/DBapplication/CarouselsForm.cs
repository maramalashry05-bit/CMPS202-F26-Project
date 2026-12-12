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
    // Member A: the administrator adds baggage reclaim carousels to Arrival or Mixed halls.
    public partial class CarouselsForm : Form
    {
        Controller controllerObj;

        public CarouselsForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
        }

        private void CarouselsForm_Load(object sender, EventArgs e)
        {
            FlightUi.FillCombo(controllerObj, cmbHall, controllerObj.GetHallsForCarousels(), "HallDisplay", "HallID");
            LoadCarousels();
        }

        private void LoadCarousels()
        {
            DataTable dt = controllerObj.GetCarousels();
            FlightUi.ShowTable(controllerObj, dgvCarousels, dt, "CarouselID");
            // Suggest the next free carousel number
            if (dt != null && dt.Rows.Count > 0)
            {
                int next = 1;
                foreach (DataRow r in dt.Rows)
                    next = Math.Max(next, Convert.ToInt32(r["Carousel"]) + 1);
                if (next <= numNumber.Maximum)
                    numNumber.Value = next;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbHall.SelectedValue == null)
            {
                MessageBox.Show("Add an Arrival or Mixed hall first.");
                return;
            }
            int number = (int)numNumber.Value;
            int result = controllerObj.AddCarousel(number, Convert.ToInt32(cmbHall.SelectedValue));
            if (result > 0)
            {
                MessageBox.Show("Carousel " + number + " has been added.");
                LoadCarousels();
                FlightUi.SelectRow(dgvCarousels, "Carousel", number);
            }
            else
                FlightUi.ShowError(controllerObj, "Adding the carousel");
        }

        private void CarouselsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            controllerObj.TerminateConnection();
        }
    }
}
