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
    public partial class ChangePasswordForm : Form
    {
        Controller controllerObj;

        public ChangePasswordForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtNewPassword.Text.Length < 6)
            {
                MessageBox.Show("The new password must be at least 6 characters.");
                return;
            }
            if (txtNewPassword.Text != txtConfirm.Text)
            {
                MessageBox.Show("The two new passwords do not match.");
                return;
            }
            if (txtNewPassword.Text == txtOldPassword.Text)
            {
                MessageBox.Show("The new password must be different from the current one.");
                return;
            }

            int result = controllerObj.ChangePassword(Session.Username, txtOldPassword.Text, txtNewPassword.Text);
            if (result > 0)
            {
                MessageBox.Show("Your password has been changed.");
                this.Close();
            }
            else if (controllerObj.LastError != "")
            {
                MessageBox.Show(controllerObj.LastError);
            }
            else
            {
                MessageBox.Show("The current password is not correct.");
                txtOldPassword.Clear();
            }
        }

        private void ChangePasswordForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            controllerObj.TerminateConnection();
        }
    }
}
