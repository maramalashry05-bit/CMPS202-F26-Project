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
    // Member A: the administrator edits a staff member's details and role.
    // Opened from Manage accounts with the selected username.
    public partial class EditStaffForm : Form
    {
        Controller controllerObj;
        string username;

        public EditStaffForm(string username)
        {
            InitializeComponent();
            controllerObj = new Controller();
            this.username = username;
        }

        private void EditStaffForm_Load(object sender, EventArgs e)
        {
            cmbRole.Items.AddRange(new object[] { "Admin", "FlightOpsManager", "GroundStaff" });
            lblUsernameValue.Text = username;

            DataTable dt = controllerObj.GetStaffAccount(username);
            if (dt == null)
            {
                MessageBox.Show("This account could not be loaded.");
                this.Close();
                return;
            }
            DataRow row = dt.Rows[0];
            txtFirstName.Text = row["FirstName"].ToString();
            txtLastName.Text = row["LastName"].ToString();
            txtJobTitle.Text = row["JobTitle"].ToString();
            txtDepartment.Text = row["Department"].ToString();
            numSalary.Value = Math.Min(numSalary.Maximum, Convert.ToDecimal(row["Salary"]));
            cmbRole.SelectedItem = row["Role"].ToString();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtFirstName.Text.Trim() == "" || txtLastName.Text.Trim() == "" ||
                txtJobTitle.Text.Trim() == "" || txtDepartment.Text.Trim() == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }
            string role = cmbRole.SelectedItem.ToString();
            if (username == Session.Username && role != "Admin")
            {
                MessageBox.Show("You cannot remove your own Admin role.");
                return;
            }

            int result = controllerObj.UpdateStaffAccount(username, txtFirstName.Text.Trim(), txtLastName.Text.Trim(),
                                                          txtJobTitle.Text.Trim(), txtDepartment.Text.Trim(),
                                                          numSalary.Value, role);
            if (result > 0)
            {
                MessageBox.Show("The account has been saved.");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
                FlightUi.ShowError(controllerObj, "Saving the account");
        }

        private void EditStaffForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            controllerObj.TerminateConnection();
        }
    }
}
