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
    public partial class LoginForm : Form
    {
        Controller controllerObj;

        public LoginForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter your username and password.");
                return;
            }

            DataTable dt = controllerObj.Login(username, password);
            if (dt == null)
            {
                if (controllerObj.LastError != "")
                    MessageBox.Show(controllerObj.LastError);
                else
                    MessageBox.Show("Wrong username or password, or the account is deactivated.");
                txtPassword.Clear();
                return;
            }

            Session.Start(dt.Rows[0]);

            // Open the main window. When it closes (Logout) this screen shows again.
            MainForm mainForm = new MainForm();
            mainForm.FormClosed += new FormClosedEventHandler(mainForm_FormClosed);
            this.Hide();
            mainForm.Show();
        }

        private void mainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Session.End();
            txtPassword.Clear();
            this.Show();
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            SignUpForm signUpForm = new SignUpForm();
            signUpForm.ShowDialog();
        }

        private void LoginForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            controllerObj.TerminateConnection();
        }
    }
}
