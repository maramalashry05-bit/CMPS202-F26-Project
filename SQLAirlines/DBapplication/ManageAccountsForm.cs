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
    // Member A: the administrator sees every account and can deactivate or reactivate it.
    public partial class ManageAccountsForm : Form
    {
        Controller controllerObj;
        DataTable accounts;

        public ManageAccountsForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
        }

        private void ManageAccountsForm_Load(object sender, EventArgs e)
        {
            cmbFilterRole.Items.AddRange(new object[] { "All roles", "Admin", "FlightOpsManager", "GroundStaff", "Passenger" });
            cmbFilterRole.SelectedIndex = 0;   // also loads the list
        }

        private void LoadAccounts(string selectUsername)
        {
            accounts = controllerObj.GetAllAccounts();
            if (accounts != null && cmbFilterRole.SelectedIndex > 0)
                accounts.DefaultView.RowFilter = "Role = '" + cmbFilterRole.SelectedItem + "'";
            dgvAccounts.DataSource = accounts == null ? null : accounts.DefaultView;
            FlightUi.ReportLoadError(controllerObj, accounts);
            if (selectUsername != null)
                FlightUi.SelectRow(dgvAccounts, "Username", selectUsername);
        }

        private void cmbFilterRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadAccounts(null);
        }

        private void SetStatus(string status)
        {
            DataRow row = FlightUi.SelectedRow(dgvAccounts);
            if (row == null)
            {
                MessageBox.Show("Select an account in the list first.");
                return;
            }
            string username = row["Username"].ToString();

            if (status == "Deactivated")
            {
                if (username == Session.Username)
                {
                    MessageBox.Show("You cannot deactivate your own account.");
                    return;
                }
                if (!FlightUi.Confirm("Deactivate " + username + "? They will not be able to log in."))
                    return;
            }

            int result = controllerObj.SetAccountStatus(username, status);
            if (result > 0)
                LoadAccounts(username);
            else
                MessageBox.Show("Changing the account failed:\n" + controllerObj.LastError);
        }

        private void btnDeactivate_Click(object sender, EventArgs e)
        {
            SetStatus("Deactivated");
        }

        private void btnActivate_Click(object sender, EventArgs e)
        {
            SetStatus("Active");
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            DataRow row = FlightUi.SelectedRow(dgvAccounts);
            if (row == null)
            {
                MessageBox.Show("Select an account in the list first.");
                return;
            }
            if (row["Role"].ToString() == "Passenger")
            {
                MessageBox.Show("Passenger accounts are managed by the passengers themselves. Only staff accounts can be edited here.");
                return;
            }
            string username = row["Username"].ToString();
            EditStaffForm f = new EditStaffForm(username);
            if (f.ShowDialog() == DialogResult.OK)
            {
                LoadAccounts(username);
                if (username == Session.Username)
                    MessageBox.Show("Your new name shows after you log in again.");
            }
        }

        private void ManageAccountsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            controllerObj.TerminateConnection();
        }
    }
}
