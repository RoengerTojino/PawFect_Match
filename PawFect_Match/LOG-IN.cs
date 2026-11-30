
using System;
using System.Windows.Forms;
using PawFect_Match.Helpers;
using PawFect_Match.Models;
using PawFect_Match.Services;

namespace PawFect_Match
{
    public partial class LOG_IN : Form
    {
        private readonly AuthenticationService _authenticationService;

        public LOG_IN()
        {
            InitializeComponent();

            _authenticationService = new AuthenticationService();

            // Initial login form settings.
            lblError.Visible = false;
            txtPassword.UseSystemPasswordChar = true;

            AcceptButton = bntLogin;

            // Connect existing designer controls to their events.
            bntLogin.Click += bntLogin_Click;
            chkPassword.CheckedChanged += chkPassword_CheckedChanged;
            lnkCreateAccount.LinkClicked += lnkCreateAccount_LinkClicked;
            lnkForgot.LinkClicked += lnkForgot_LinkClicked;
        }

        private void bntLogin_Click(object sender, EventArgs e)
        {
            string usernameOrEmail = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            lblError.Visible = false;

            if (string.IsNullOrWhiteSpace(usernameOrEmail) ||
                string.IsNullOrEmpty(password))
            {
                ShowError("Please enter your username/email and password.");
                return;
            }

            try
            {
                UserAccount user = _authenticationService.Login(
                    usernameOrEmail,
                    password);

                if (user == null)
                {
                    ShowError("Invalid username/email or password.");
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                OpenDashboard(user);
            }
            catch (Exception)
            {
                ShowError(
                    "Unable to connect to the database. Please try again.");
            }
        }

        private void chkPassword_CheckedChanged(
            object sender,
            EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkPassword.Checked;
        }

        private void lnkCreateAccount_LinkClicked(
            object sender,
            LinkLabelLinkClickedEventArgs e)
        {
            using (Register registerForm = new Register())
            {
                registerForm.ShowDialog(this);
            }
        }

        private void lnkForgot_LinkClicked(
            object sender,
            LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show(
                "Please contact the system administrator to reset your password.",
                "Forgot Password",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void OpenDashboard(UserAccount user)
        {
            Form dashboard;

            if (user.Role == UserRole.Admin)
            {
                dashboard = new Admin_Dashboard();
            }
            else if (user.Role == UserRole.Adopter)
            {
                dashboard = new Adopter_Dashboard();
            }
            else
            {
                SessionContext.Logout();

                ShowError("Your account has an invalid user role.");
                return;
            }

            dashboard.FormClosed += (sender, e) =>
            {
                SessionContext.Logout();

                // Return to the Login screen instead of closing the application.
                Show();

                txtUsername.Clear();
                txtPassword.Clear();
                lblError.Visible = false;

                txtUsername.Focus();
            };

            Hide();
            dashboard.Show();
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.Visible = true;
        }
    }
}
