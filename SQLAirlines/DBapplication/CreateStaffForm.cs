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
    // Member A: the administrator creates a staff member and their login together.
    // Choosing the role "Admin" is how an admin creates other admins.
    public partial class CreateStaffForm : Form
    {
        Controller controllerObj;

        // Job title and department suggested for each role (the admin can change them)
        static readonly Dictionary<string, string[]> RoleDefaults = new Dictionary<string, string[]>
        {
            { "Admin",            new[] { "System Administrator", "IT" } },
            { "FlightOpsManager", new[] { "Flight Operations Manager", "Flight Operations" } },
            { "GroundStaff",      new[] { "Gate Agent", "Ground Services" } },
        };

        public CreateStaffForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
        }

        private void CreateStaffForm_Load(object sender, EventArgs e)
        {
            dtpHireDate.MaxDate = DateTime.Today;
            dtpHireDate.Value = DateTime.Today;
            cmbRole.Items.AddRange(new object[] { "Admin", "FlightOpsManager", "GroundStaff" });
            cmbRole.SelectedIndex = 0;
        }

        private bool IsDefault(string text, int index)
        {
            return text.Trim() == "" || RoleDefaults.Values.Any(d => d[index] == text.Trim());
        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            string[] defaults = RoleDefaults[cmbRole.SelectedItem.ToString()];
            // Only replace what the admin has not typed themselves
            if (IsDefault(txtJobTitle.Text, 0))
                txtJobTitle.Text = defaults[0];
            if (IsDefault(txtDepartment.Text, 1))
                txtDepartment.Text = defaults[1];
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            if (txtFirstName.Text.Trim() == "" || txtLastName.Text.Trim() == "" ||
                txtJobTitle.Text.Trim() == "" || txtDepartment.Text.Trim() == "" || username == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }
            if (username.Contains(" "))
            {
                MessageBox.Show("The username cannot contain spaces.");
                return;
            }
            if (txtPassword.Text.Length < 6)
            {
                MessageBox.Show("The password must be at least 6 characters.");
                return;
            }
            if (txtPassword.Text != txtConfirm.Text)
            {
                MessageBox.Show("The two passwords do not match.");
                return;
            }

            string role = cmbRole.SelectedItem.ToString();
            int result = controllerObj.CreateStaffAccount(
                txtFirstName.Text.Trim(), txtLastName.Text.Trim(),
                txtJobTitle.Text.Trim(), txtDepartment.Text.Trim(),
                numSalary.Value, dtpHireDate.Value.Date,
                username, txtPassword.Text, role);

            if (result > 0)
            {
                MessageBox.Show("Account \"" + username + "\" (" + role + ") has been created.");
                txtFirstName.Clear();
                txtLastName.Clear();
                txtUsername.Clear();
                txtPassword.Clear();
                txtConfirm.Clear();
                numSalary.Value = 0;
                txtFirstName.Focus();
            }
            else
            {
                MessageBox.Show("Creating the account failed:\n" + controllerObj.LastError);
            }
        }

        private void CreateStaffForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            controllerObj.TerminateConnection();
        }
    }
}
