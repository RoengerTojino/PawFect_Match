using PawFect_Match.Services;
using PawFect_Match.Models;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PawFect_Match
{
    public partial class ApplicationForm : Form
    {
        private readonly Color forestGreen = Color.FromArgb(48, 83, 62);
        private readonly Color accentGreen = Color.FromArgb(83, 130, 91);
        private readonly Color cream = Color.FromArgb(248, 247, 240);
        private readonly Color textColor = Color.FromArgb(55, 65, 55);
        private readonly Animal _selectedAnimal;

        public ApplicationForm() : this(null)
        {
        }

        public ApplicationForm(Animal animal)
        {
            InitializeComponent();

            _selectedAnimal = animal;

            if (animal != null)
            {
                txtSelectedAnimal.Text =
                    $"Name: {animal.Name}\r\n" +
                    $"Species: {animal.Species}\r\n" +
                    $"Breed: {animal.Breed}\r\n" +
                    $"Age: {animal.Age}\r\n" +
                    $"Gender: {animal.Gender}\r\n" +
                    $"Size: {animal.Size}";
            }

            BuildInterface();
            LoadAdopterProfile();
        }

        private void BuildInterface()
        {
            // Main form
            Text = "PawFect Match - Adoption Application";
            Size = new Size(1050, 850);
            MinimumSize = new Size(1050, 850);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = cream;
            Font = new Font("Segoe UI", 10);

            // Remove the old layout but keep its controls.
            Controls.Clear();

            // HEADER
            Panel header = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(1035, 125),
                BackColor = Color.White
            };

            picLogo.Location = new Point(30, 15);
            picLogo.Size = new Size(90, 90);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;

            lblPawfectMatch.Text = "PAWFECT MATCH";
            lblPawfectMatch.Location = new Point(140, 25);
            lblPawfectMatch.Font =
                new Font("Segoe UI", 11, FontStyle.Bold);
            lblPawfectMatch.ForeColor = accentGreen;
            lblPawfectMatch.AutoSize = true;

            lblApplication.Text = "Adoption Application";
            lblApplication.Location = new Point(137, 48);
            lblApplication.Font =
                new Font("Segoe UI", 23, FontStyle.Bold);
            lblApplication.ForeColor = forestGreen;
            lblApplication.AutoSize = true;

            header.Controls.Add(picLogo);
            header.Controls.Add(lblPawfectMatch);
            header.Controls.Add(lblApplication);

            // SUBTITLE
            Label lblSubtitle = new Label
            {
                Text = "Take the next step toward giving an animal a loving home.",
                Location = new Point(35, 137),
                AutoSize = true,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.DimGray
            };

            // LEFT COLUMN - SELECTED ANIMAL
            Panel animalCard = CreateCard(
                new Point(30, 175),
                new Size(475, 190));

            lblSelectedAnimal.Text = "Selected Animal";
            StyleSectionLabel(lblSelectedAnimal, 20, 15);

            StyleTextBox(txtSelectedAnimal, 20, 55, 430, 110);

            animalCard.Controls.Add(lblSelectedAnimal);
            animalCard.Controls.Add(txtSelectedAnimal);

            // LEFT COLUMN - ADOPTER PROFILE
            Panel adopterCard = CreateCard(
                new Point(30, 385),
                new Size(475, 220));

            lblAdopterProfileSummary.Text = "Your Profile";
            StyleSectionLabel(lblAdopterProfileSummary, 20, 15);

            StyleTextBox(
                txtAdopterProfileSummary,
                20, 55, 430, 140);

            adopterCard.Controls.Add(lblAdopterProfileSummary);
            adopterCard.Controls.Add(txtAdopterProfileSummary);

            // RIGHT COLUMN - COMPATIBILITY
            Panel compatibilityCard = CreateCard(
                new Point(525, 175),
                new Size(475, 190));

            lblCompatibility.Text = "Compatibility Summary";
            StyleSectionLabel(lblCompatibility, 20, 15);

            StyleTextBox(
                txtCompatibility,
                20, 55, 430, 110);

            compatibilityCard.Controls.Add(lblCompatibility);
            compatibilityCard.Controls.Add(txtCompatibility);

            // RIGHT COLUMN - ADDITIONAL MESSAGE
            Panel messageCard = CreateCard(
                new Point(525, 385),
                new Size(475, 220));

            lblAdditionalMessage.Text = "Additional Message";
            StyleSectionLabel(lblAdditionalMessage, 20, 15);

            StyleTextBox(
                txtAdditionalMessage,
                20, 55, 430, 140);

            txtAdditionalMessage.ReadOnly = false;
            txtAdditionalMessage.PlaceholderText =
                "Tell the shelter why you would like to adopt this animal...";

            messageCard.Controls.Add(lblAdditionalMessage);
            messageCard.Controls.Add(txtAdditionalMessage);

            // CONFIRMATION
            Panel footer = new Panel
            {
                Location = new Point(30, 625),
                Size = new Size(970, 125),
                BackColor = Color.White
            };

            chkInformation.Text =
                "I confirm that the information provided is true and correct.";
            chkInformation.Location = new Point(20, 20);
            chkInformation.AutoSize = true;
            chkInformation.Font = new Font("Segoe UI", 10);
            chkInformation.ForeColor = textColor;

            // SUBMIT BUTTON
            btnSubmitApplication.Text = "Submit Application";
            btnSubmitApplication.Location = new Point(590, 65);
            btnSubmitApplication.Size = new Size(210, 42);
            btnSubmitApplication.BackColor = forestGreen;
            btnSubmitApplication.ForeColor = Color.White;
            btnSubmitApplication.FlatStyle = FlatStyle.Flat;
            btnSubmitApplication.FlatAppearance.BorderSize = 0;
            btnSubmitApplication.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);
            btnSubmitApplication.Cursor = Cursors.Hand;

            // CANCEL BUTTON
            btnCancel.Text = "Cancel";
            btnCancel.Location = new Point(815, 65);
            btnCancel.Size = new Size(130, 42);
            btnCancel.BackColor = Color.FromArgb(235, 237, 228);
            btnCancel.ForeColor = forestGreen;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);
            btnCancel.Cursor = Cursors.Hand;

            btnCancel.Click += (s, e) => Close();

            footer.Controls.Add(chkInformation);
            footer.Controls.Add(btnSubmitApplication);
            footer.Controls.Add(btnCancel);

            // ADD EVERYTHING TO THE FORM
            Controls.Add(header);
            Controls.Add(lblSubtitle);
            Controls.Add(animalCard);
            Controls.Add(adopterCard);
            Controls.Add(compatibilityCard);
            Controls.Add(messageCard);
            Controls.Add(footer);
            btnSubmitApplication.Click += BtnSubmitApplication_Click;
        }

        private void BtnSubmitApplication_Click(object sender, EventArgs e)
        {
            if (_selectedAnimal == null)
            {
                MessageBox.Show(
                    "Please select an animal before submitting.",
                    "Missing Animal",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (!chkInformation.Checked)
            {
                MessageBox.Show(
                    "Please confirm that your information is true and correct.",
                    "Confirmation Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            btnSubmitApplication.Enabled = false;

            try
            {
                AdopterService adopterService = new AdopterService();
                ApplicationService applicationService = new ApplicationService();

                var adopter = adopterService.GetMyProfile();

                var application = applicationService.CreateApplication(
                    adopter,
                    _selectedAnimal,
                    txtAdditionalMessage.Text.Trim());

                MessageBox.Show(
                    "Your adoption application has been submitted successfully!",
                    "Application Submitted",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Unable to Submit Application",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            finally
            {
                btnSubmitApplication.Enabled = true;
            }
        }

        private void LoadAdopterProfile()
        {
            try
            {
                AdopterService adopterService = new AdopterService();

                var adopter = adopterService.GetMyProfile();

                txtAdopterProfileSummary.Text =
                    $"Full Name: {adopter.FullName}\r\n" +
                    $"Phone: {adopter.Phone}\r\n" +
                    $"Address: {adopter.Address}\r\n" +
                    $"Preferred Animal: {adopter.PreferredAnimal}\r\n" +
                    $"Preferred Size: {adopter.PreferredSize}\r\n" +
                    $"Home Type: {adopter.HomeType}\r\n" +
                    $"Has Yard: {(adopter.HasYard ? "Yes" : "No")}\r\n" +
                    $"Fenced Yard: {(adopter.HasFencedYard ? "Yes" : "No")}\r\n" +
                    $"Activity Level: {adopter.ActivityLevel}\r\n" +
                    $"Other Pets: {(adopter.HasOtherPets ? "Yes" : "No")}\r\n" +
                    $"Children: {(adopter.HasChildren ? "Yes" : "No")}\r\n" +
                    $"Experience: {adopter.ExperienceLevel}";

                txtCompatibility.Text =
                    "Compatibility assessment is pending.\r\n\r\n" +
                    "The system will evaluate your profile against the " +
                    "animal's requirements after the application is saved " +
                    "and safety checks are completed.";
            }
            catch (Exception ex)
            {
                txtAdopterProfileSummary.Text =
                    "Unable to load adopter profile.\r\n" +
                    ex.Message;

                txtCompatibility.Text =
                    "Please complete or verify your adopter profile.";
            }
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

        private void StyleSectionLabel(
            Label label, int x, int y)
        {
            label.Location = new Point(x, y);
            label.AutoSize = true;
            label.Font =
                new Font("Segoe UI", 13, FontStyle.Bold);
            label.ForeColor = forestGreen;
        }

        private void StyleTextBox(
            TextBox textBox,
            int x,
            int y,
            int width,
            int height)
        {
            textBox.Location = new Point(x, y);
            textBox.Size = new Size(width, height);
            textBox.Font = new Font("Segoe UI", 10);
            textBox.Multiline = true;
            textBox.ReadOnly = true;
            textBox.ScrollBars = ScrollBars.Vertical;
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.BackColor = Color.FromArgb(250, 250, 247);
            textBox.ForeColor = textColor;
        }
    }
}
