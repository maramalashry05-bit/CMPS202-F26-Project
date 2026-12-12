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
    public partial class SignUpForm : Form
    {
        Controller controllerObj;

        public SignUpForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
            dtpBirthDate.MaxDate = DateTime.Today;
            dtpBirthDate.Value = DateTime.Today.AddYears(-25);
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            // Check the input before going to the database
            if (txtFirstName.Text.Trim() == "" || txtLastName.Text.Trim() == "" || txtPassport.Text.Trim() == "" ||
                txtNationality.Text.Trim() == "" || txtEmail.Text.Trim() == "" || txtUsername.Text.Trim() == "")
            {
                MessageBox.Show("Please fill in all fields (only the phone is optional).");
                return;
            }
            if (txtUsername.Text.Trim().Contains(" "))
            {
                MessageBox.Show("The username cannot contain spaces.");
                return;
            }
            if (!txtEmail.Text.Contains("@") || !txtEmail.Text.Contains("."))
            {
                MessageBox.Show("Please enter a valid email address.");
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

            int result = controllerObj.SignUpPassenger(
                txtUsername.Text.Trim(), txtPassword.Text,
                txtFirstName.Text.Trim(), txtLastName.Text.Trim(),
                txtPassport.Text.Trim().ToUpper(), txtNationality.Text.Trim(),
                dtpBirthDate.Value.Date, txtEmail.Text.Trim(), txtPhone.Text.Trim());

            if (result > 0)
            {
                MessageBox.Show("Your account is ready. You can log in now.");
                this.Close();
            }
            else
            {
                MessageBox.Show("Sign up failed: " + controllerObj.LastError);
            }
        }

        private void SignUpForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            controllerObj.TerminateConnection();
        }
    }
}
