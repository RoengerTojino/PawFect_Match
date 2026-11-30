
using System;
using System.Net.Mail;
using System.Windows.Forms;
using PawFect_Match.Models;
using PawFect_Match.Services;

namespace PawFect_Match
{
    public partial class Register : Form
    {
        private readonly AuthenticationService _authenticationService;

        public Register()
        {
            InitializeComponent();

            _authenticationService = new AuthenticationService();

            lblError.Visible = false;
            AcceptButton = bntRegister;

            bntRegister.Click += bntRegister_Click;
            bntBackToLogin.Click += bntBackToLogin_Click;
        }

        private void bntRegister_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;

            string fullName = txtFullName.Text.Trim();
            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;
            string phone = txtPhoneNumber.Text.Trim();
            string address = txtAddress.Text.Trim();

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(confirmPassword))
            {
                ShowError("Please complete all required fields.");
                return;
            }

            if (password.Length < 8)
            {
                ShowError("Password must contain at least 8 characters.");
                return;
            }

            if (password != confirmPassword)
            {
                ShowError("Passwords do not match.");
                txtConfirmPassword.Clear();
                txtConfirmPassword.Focus();
                return;
            }

            try
            {
                MailAddress emailAddress = new MailAddress(email);

                if (emailAddress.Address != email)
                {
                    ShowError("Please enter a valid email address.");
                    return;
                }
            }
            catch (FormatException)
            {
                ShowError("Please enter a valid email address.");
                return;
            }

            try
            {
                Adopter adopter = new Adopter
                {
                    FullName = fullName,
                    Username = username,
                    Email = email,
                    Phone = phone,
                    Address = address,

                    // These details can be completed in the
                    // adopter profile after registration.
                    HomeType = "Unknown",
                    ActivityLevel = "Unknown",
                    ExperienceLevel = "Unknown",

                    PreferredAnimal = "No preference",
                    PreferredSize = "No preference",

                    HasYard = false,
                    HasFencedYard = false,
                    HasOtherPets = false,
                    HasChildren = false
                };

                _authenticationService.RegisterAdopter(
                    adopter,
                    password);

                MessageBox.Show(
                    "Your account has been created successfully!",
                    "Registration Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                Close();
            }
            catch (ArgumentException ex)
            {
                ShowError(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ShowError(ex.Message);
            }
            catch (Exception)
            {
                ShowError(
                    "Unable to create your account. Please try again.");
            }
        }

        private void bntBackToLogin_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.Visible = true;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void lblAddress_Click(object sender, EventArgs e)
        {
        }
    }
}
