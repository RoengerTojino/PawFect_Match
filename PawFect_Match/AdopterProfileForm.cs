
using System;
using System.Drawing;
using System.Windows.Forms;
using PawFect_Match.Models;
using PawFect_Match.Services;

namespace PawFect_Match
{
    public partial class AdopterProfileForm : Form
    {
        private readonly AdopterService _adopterService;
        private Adopter _currentProfile;

        private readonly Color darkGreen = Color.FromArgb(35, 83, 61);
        private readonly Color mediumGreen = Color.FromArgb(65, 110, 79);
        private readonly Color backgroundColor = Color.FromArgb(246, 248, 245);
        private readonly Color textColor = Color.FromArgb(55, 65, 55);

        private Panel header;
        private Panel content;
        private Panel footer;
        private Panel personalCard;
        private Panel environmentCard;

        public AdopterProfileForm()
        {
            InitializeComponent();

            _adopterService = new AdopterService();

            BuildRedesignedLayout();

            AcceptButton = btnSaveProfile;
            CancelButton = btnCancel;
        }

        private void BuildRedesignedLayout()
        {
            Text = "My Adopter Profile - PawFect Match";
            ClientSize = new Size(1100, 820);
            MinimumSize = new Size(1000, 760);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = backgroundColor;
            Font = new Font("Segoe UI", 9);

            // Remove the old Designer layout.
            // Existing controls are not disposed.
            Controls.Clear();

            // HEADER
            header = new Panel
            {
                BackColor = darkGreen,
                Location = new Point(0, 0),
                Size = new Size(ClientSize.Width, 105),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            picLogo.Location = new Point(25, 12);
            picLogo.Size = new Size(145, 80);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.BackColor = Color.Transparent;

            Label lblTitle = new Label
            {
                Text = "MY ADOPTER PROFILE",
                Location = new Point(190, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 21, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent
            };

            Label lblSubtitle = new Label
            {
                Text = "Keep your information updated to find your pawfect companion.",
                Location = new Point(194, 63),
                AutoSize = true,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(220, 235, 223),
                BackColor = Color.Transparent
            };

            header.Controls.Add(picLogo);
            header.Controls.Add(lblTitle);
            header.Controls.Add(lblSubtitle);

            // FOOTER
            footer = new Panel
            {
                BackColor = Color.White,
                Location = new Point(0, ClientSize.Height - 80),
                Size = new Size(ClientSize.Width, 80),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            btnSaveProfile.Text = "Save Profile";
            btnSaveProfile.Size = new Size(155, 43);
            btnSaveProfile.BackColor = darkGreen;
            btnSaveProfile.ForeColor = Color.White;
            btnSaveProfile.FlatStyle = FlatStyle.Flat;
            btnSaveProfile.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnSaveProfile.Cursor = Cursors.Hand;
            btnSaveProfile.FlatAppearance.BorderSize = 0;
            btnSaveProfile.FlatAppearance.MouseOverBackColor = mediumGreen;
            btnSaveProfile.Visible = true;

            btnCancel.Text = "Cancel";
            btnCancel.Size = new Size(120, 43);
            btnCancel.BackColor = Color.FromArgb(235, 238, 233);
            btnCancel.ForeColor = darkGreen;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Visible = true;

            footer.Controls.Add(btnSaveProfile);
            footer.Controls.Add(btnCancel);

            // MAIN CONTENT
            content = new Panel
            {
                BackColor = backgroundColor,
                Location = new Point(0, 105),
                Size = new Size(ClientSize.Width, ClientSize.Height - 185),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                         AnchorStyles.Left | AnchorStyles.Right,
                AutoScroll = true
            };

            personalCard = CreateCard(
                new Point(20, 20),
                new Size(455, 590));

            environmentCard = CreateCard(
                new Point(495, 20),
                new Size(565, 590));

            AddSectionTitle(personalCard, "Personal Information");
            AddSectionTitle(environmentCard, "Living Environment & Experience");

            // PERSONAL INFORMATION
            AddField(personalCard, lblFullName, txtFullName,
                "Full Name", 25, 85, 400, 34);

            AddField(personalCard, lblPhoneNumber, txtPhoneEmail,
                "Phone Number", 25, 165, 400, 34);

            AddField(personalCard, lblAddress, txtAddress,
                "Home Address", 25, 245, 400, 55);

            AddField(personalCard, lblPrefferedAnimal, cmbPrefferedAnimal,
                "Preferred Animal", 25, 345, 400, 34);

            AddField(personalCard, lblPreferred, cmbPreferred,
                "Preferred Animal Size", 25, 425, 400, 34);

            AddField(personalCard, lblHometyoe, cmbHome,
                "Home Type", 25, 505, 400, 34);

            // LIVING ENVIRONMENT
            chkHasYard.Location = new Point(25, 90);
            chkHasYard.Text = "I have a yard";
            StyleCheckBox(chkHasYard);
            environmentCard.Controls.Add(chkHasYard);

            chkHasFencedYard.Location = new Point(45, 125);
            chkHasFencedYard.Text = "My yard is fenced";
            StyleCheckBox(chkHasFencedYard);
            environmentCard.Controls.Add(chkHasFencedYard);

            AddField(environmentCard, cmbActivityLevel, cmbActivity,
                "Activity Level", 25, 175, 490, 34);

            chkHasOtherPets.Location = new Point(25, 250);
            chkHasOtherPets.Text = "I currently have other pets";
            StyleCheckBox(chkHasOtherPets);
            environmentCard.Controls.Add(chkHasOtherPets);

            AddField(environmentCard, lblOtherPets, txtOtherPet,
                "Other Pet Details", 25, 290, 490, 45);

            chkHasChildren.Location = new Point(25, 370);
            chkHasChildren.Text = "I have children in my household";
            StyleCheckBox(chkHasChildren);
            environmentCard.Controls.Add(chkHasChildren);

            AddField(environmentCard, lblChildrenAge, cmbChildrenAge,
                "Children's Age Group", 25, 405, 490, 34);

            AddField(environmentCard, lblPetExperience, cmbPetExperience,
                "Pet Ownership Experience", 25, 485, 490, 34);

            // Hide unused old Designer control.
            textBox4.Visible = false;

            content.Controls.Add(personalCard);
            content.Controls.Add(environmentCard);

            // Add panels directly to the form.
            // No docking is used, so the footer cannot be covered by content.
            Controls.Add(content);
            Controls.Add(header);
            Controls.Add(footer);

            // Initial button positions.
            PositionFooterButtons();

            // Reposition footer buttons whenever the form changes size.
            Resize += (sender, e) =>
            {
                PositionFooterButtons();
            };

            UpdateConditionalControls();
        }

        private void PositionFooterButtons()
        {
            if (footer == null)
                return;

            btnSaveProfile.Location = new Point(
                footer.ClientSize.Width - 310, 18);

            btnCancel.Location = new Point(
                footer.ClientSize.Width - 140, 18);
        }

        private Panel CreateCard(Point location, Size size)
        {
            return new Panel
            {
                Location = location,
                Size = size,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
        }

        private void AddSectionTitle(Panel parent, string title)
        {
            Label label = new Label
            {
                Text = title,
                Location = new Point(25, 25),
                Size = new Size(parent.Width - 50, 35),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = darkGreen
            };

            parent.Controls.Add(label);
        }

        private void AddField(
            Panel parent,
            Label label,
            Control input,
            string title,
            int x,
            int y,
            int width,
            int height)
        {
            label.Text = title;
            label.Location = new Point(x, y);
            label.AutoSize = true;
            label.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            label.ForeColor = textColor;
            label.Visible = true;

            input.Location = new Point(x, y + 25);
            input.Size = new Size(width, height);
            input.Font = new Font("Segoe UI", 10);
            input.BackColor = Color.FromArgb(250, 251, 249);
            input.ForeColor = textColor;
            input.Visible = true;

            if (input is TextBox textBox)
            {
                textBox.BorderStyle = BorderStyle.FixedSingle;
            }

            if (input is ComboBox comboBox)
            {
                comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            }

            parent.Controls.Add(label);
            parent.Controls.Add(input);
        }

        private void StyleCheckBox(CheckBox checkBox)
        {
            checkBox.AutoSize = true;
            checkBox.Font = new Font("Segoe UI", 9);
            checkBox.ForeColor = textColor;
            checkBox.BackColor = Color.White;
            checkBox.Visible = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                _currentProfile = _adopterService.GetMyProfile();

                txtFullName.Text = _currentProfile.FullName;
                txtPhoneEmail.Text = _currentProfile.Phone ?? "";
                txtAddress.Text = _currentProfile.Address ?? "";

                cmbPrefferedAnimal.Text = _currentProfile.PreferredAnimal;
                cmbPreferred.Text = _currentProfile.PreferredSize;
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
                    HasFencedYard = chkHasYard.Checked && chkHasFencedYard.Checked,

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
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An unexpected error occurred while saving your profile.\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void UpdateConditionalControls()
        {
            chkHasFencedYard.Enabled = chkHasYard.Checked;

            if (!chkHasYard.Checked)
                chkHasFencedYard.Checked = false;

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

        // Retained Designer event handlers.
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void lblPreferredAnimal_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox4_TextChanged(object sender, EventArgs e) { }
    }
}
