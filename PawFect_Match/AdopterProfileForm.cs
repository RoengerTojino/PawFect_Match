
using System;
using System.Windows.Forms;
using PawFect_Match.Models;
using PawFect_Match.Services;

namespace PawFect_Match
{
    public partial class AdopterProfileForm : Form
    {
        private readonly AdopterService _adopterService;
        private Adopter _currentProfile;

        public AdopterProfileForm()
        {
            InitializeComponent();

            _adopterService = new AdopterService();

            Load += Form1_Load;
           
            btnCancel.Click += btnCancel_Click;

            chkHasYard.CheckedChanged += chkHasYard_CheckedChanged;
            chkHasOtherPets.CheckedChanged += chkHasOtherPets_CheckedChanged;
            chkHasChildren.CheckedChanged += chkHasChildren_CheckedChanged_1;

            AcceptButton = btnSaveProfile;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                _currentProfile = _adopterService.GetMyProfile();

                txtFullName.Text = _currentProfile.FullName;
                txtPhoneEmail.Text = _currentProfile.Phone ?? "";
                txtAddress.Text = _currentProfile.Address ?? "";

                cmbPrefferedAnimal.Text =
                    _currentProfile.PreferredAnimal;

                cmbPreferred.Text =
                    _currentProfile.PreferredSize;

                cmbHome.Text = _currentProfile.HomeType;
                cmbActivity.Text = _currentProfile.ActivityLevel;
                cmbPetExperience.Text = _currentProfile.ExperienceLevel;

                chkHasYard.Checked = _currentProfile.HasYard;
                chkHasFencedYard.Checked = _currentProfile.HasFencedYard;

                chkHasOtherPets.Checked = _currentProfile.HasOtherPets;
                txtOtherPet.Text = _currentProfile.OtherPetDetails ?? "";

                chkHasChildren.Checked = _currentProfile.HasChildren;
                cmbChildrenAge.Text = _currentProfile.ChildrenAgeGroup ?? "";

                UpdateConditionalControls();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load your adopter profile.\n\n" + ex.Message,
                    "Profile Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                Close();
            }
        }

        private void btnSaveProfile_Click(object sender, EventArgs e)
        {
            if (_currentProfile == null)
            {
                MessageBox.Show("Your profile could not be loaded.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Please enter your full name.");
                txtFullName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(cmbHome.Text))
            {
                MessageBox.Show("Please select your home type.");
                cmbHome.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(cmbActivity.Text))
            {
                MessageBox.Show("Please select your activity level.");
                cmbActivity.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(cmbPetExperience.Text))
            {
                MessageBox.Show("Please select your pet experience.");
                cmbPetExperience.Focus();
                return;
            }

            try
            {
                Adopter updatedProfile = new Adopter
                {
                    FullName = txtFullName.Text.Trim(),
                    Phone = txtPhoneEmail.Text.Trim(),
                    Address = txtAddress.Text.Trim(),

                    PreferredAnimal = string.IsNullOrWhiteSpace(cmbPrefferedAnimal.Text)
                        ? "No preference"
                        : cmbPrefferedAnimal.Text.Trim(),

                    PreferredSize = string.IsNullOrWhiteSpace(cmbPreferred.Text)
                        ? "No preference"
                        : cmbPreferred.Text.Trim(),

                    HomeType = cmbHome.Text.Trim(),

                    HasYard = chkHasYard.Checked,
                    HasFencedYard = chkHasFencedYard.Checked,

                    ActivityLevel = cmbActivity.Text.Trim(),

                    HasOtherPets = chkHasOtherPets.Checked,
                    OtherPetDetails = chkHasOtherPets.Checked
                        ? txtOtherPet.Text.Trim()
                        : null,

                    HasChildren = chkHasChildren.Checked,
                    ChildrenAgeGroup = chkHasChildren.Checked
                        ? cmbChildrenAge.Text.Trim()
                        : null,

                    ExperienceLevel = cmbPetExperience.Text.Trim()
                };

                _adopterService.UpdateMyProfile(updatedProfile);

                _currentProfile = updatedProfile;

                MessageBox.Show(
                    "Your adopter profile has been saved successfully!",
                    "Profile Saved",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Invalid Profile Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Profile Update Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "An unexpected error occurred while saving your profile.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void UpdateConditionalControls()
        {
            chkHasFencedYard.Enabled = chkHasYard.Checked;

            if (!chkHasYard.Checked)
            {
                chkHasFencedYard.Checked = false;
            }

            lblOtherPets.Visible = chkHasOtherPets.Checked;
            txtOtherPet.Visible = chkHasOtherPets.Checked;

            lblChildrenAge.Visible = chkHasChildren.Checked;
            cmbChildrenAge.Visible = chkHasChildren.Checked;
        }

        private void chkHasYard_CheckedChanged(object sender, EventArgs e)
        {
            UpdateConditionalControls();
        }

        private void chkHasOtherPets_CheckedChanged(object sender, EventArgs e)
        {
            UpdateConditionalControls();
        }

        private void chkHasChildren_CheckedChanged_1(object sender, EventArgs e)
        {
            UpdateConditionalControls();
        }

        private void chkHasChildren_CheckedChanged(object sender, EventArgs e)
        {
            UpdateConditionalControls();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void lblPreferredAnimal_Click(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
        }
    }
}
