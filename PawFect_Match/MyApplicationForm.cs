
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using PawFect_Match.Helpers;
using PawFect_Match.Models;
using PawFect_Match.Repositories;
using PawFect_Match.Services;

namespace PawFect_Match
{
    public partial class MyApplicationForm : Form
    {
        private readonly AdopterRepository adopterRepository;
        private readonly ApplicationRepository applicationRepository;
        private readonly AnimalRepository animalRepository;
        private readonly ApplicationService applicationService;

        private List<AdoptionApplication> applications =
            new List<AdoptionApplication>();

        private readonly Color darkGreen = Color.FromArgb(31, 78, 54);
        private readonly Color mediumGreen = Color.FromArgb(54, 112, 77);
        private readonly Color lightGreen = Color.FromArgb(222, 240, 222);
        private readonly Color cream = Color.FromArgb(250, 248, 239);
        private readonly Color textDark = Color.FromArgb(45, 55, 45);

        public MyApplicationForm()
        {
            InitializeComponent();

            adopterRepository = new AdopterRepository();
            applicationRepository = new ApplicationRepository();
            animalRepository = new AnimalRepository();
            applicationService = new ApplicationService();

            SetupLayout();
            SetupEvents();

            Load += MyApplicationForm_Load;
        }

        private void SetupLayout()
        {
            SuspendLayout();

            Text = "Pawfect Match - My Applications";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1180, 720);
            MinimumSize = new Size(1000, 650);
            BackColor = cream;
            Font = new Font("Segoe UI", 9F);

            // Sidebar
            panel1.Dock = DockStyle.Left;
            panel1.Width = 235;
            panel1.BackColor = darkGreen;

            pictureBox1.Location = new Point(55, 25);
            pictureBox1.Size = new Size(125, 75);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;

            lblPawfect.Location = new Point(35, 105);
            lblPawfect.Size = new Size(165, 30);
            lblPawfect.TextAlign = ContentAlignment.MiddleCenter;
            lblPawfect.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblPawfect.ForeColor = Color.White;

            StyleSidebarButton(bntMyProfile, "My Profile", 175);
            StyleSidebarButton(bntBrowse, "Browse Animals", 235);
            StyleSidebarButton(bntMyApplication, "My Applications", 295);
            StyleSidebarButton(bntAdoptionHistory, "Adoption History", 355);

            bntMyApplication.BackColor = Color.White;
            bntMyApplication.ForeColor = darkGreen;
            bntMyApplication.Font =
                new Font("Segoe UI", 9.5F, FontStyle.Bold);

            bntLogOut.Location = new Point(25, 620);
            bntLogOut.Size = new Size(185, 42);
            bntLogOut.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            bntLogOut.BackColor = Color.FromArgb(190, 65, 55);
            bntLogOut.ForeColor = Color.White;
            bntLogOut.FlatStyle = FlatStyle.Flat;
            bntLogOut.FlatAppearance.BorderSize = 0;
            bntLogOut.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            bntLogOut.Cursor = Cursors.Hand;

            // Page title
            lblTitle.Location = new Point(275, 25);
            lblTitle.AutoSize = true;
            lblTitle.Text = "My Applications";
            lblTitle.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            lblTitle.ForeColor = darkGreen;

            lblSubtitle.Location = new Point(278, 78);
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(105, 110, 100);
            lblSubtitle.Text = "Track and manage your adoption applications.";

            // Back button
            StyleButton(btnBack, Color.White, darkGreen);
            btnBack.Text = "← Dashboard";
            btnBack.Size = new Size(135, 38);
            btnBack.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            // Application table
            dgvApplications.Location = new Point(275, 155);
            dgvApplications.Anchor =
                AnchorStyles.Top | AnchorStyles.Bottom |
                AnchorStyles.Left | AnchorStyles.Right;

            dgvApplications.BackgroundColor = Color.White;
            dgvApplications.BorderStyle = BorderStyle.None;
            dgvApplications.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;
            dgvApplications.GridColor = Color.FromArgb(230, 235, 228);
            dgvApplications.EnableHeadersVisualStyles = false;
            dgvApplications.ColumnHeadersDefaultCellStyle.BackColor = darkGreen;
            dgvApplications.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvApplications.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvApplications.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            dgvApplications.ColumnHeadersHeight = 45;

            dgvApplications.DefaultCellStyle.Font =
                new Font("Segoe UI", 9F);
            dgvApplications.DefaultCellStyle.ForeColor = textDark;
            dgvApplications.DefaultCellStyle.BackColor = Color.White;
            dgvApplications.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(190, 225, 194);
            dgvApplications.DefaultCellStyle.SelectionForeColor = textDark;
            dgvApplications.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(247, 250, 245);
            dgvApplications.RowTemplate.Height = 42;

            dgvApplications.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvApplications.MultiSelect = false;
            dgvApplications.ReadOnly = true;
            dgvApplications.AllowUserToAddRows = false;
            dgvApplications.AllowUserToResizeRows = false;
            dgvApplications.RowHeadersVisible = false;
            dgvApplications.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            colApplicationID.FillWeight = 85;
            colAnimalName.FillWeight = 125;
            colDateSubmitted.FillWeight = 115;
            colstatus.FillWeight = 90;
            colLastUpdated.FillWeight = 115;

            // Action buttons
            StyleButton(btnViewDetails, mediumGreen, Color.White);
            btnViewDetails.Size = new Size(145, 42);

            StyleButton(btnRefresh, lightGreen, darkGreen);
            btnRefresh.Size = new Size(115, 42);

            StyleButton(btnCancelApplication,
                Color.FromArgb(190, 65, 55), Color.White);
            btnCancelApplication.Size = new Size(175, 42);

            // Re-add existing controls in the correct order.
            Controls.Clear();

            Controls.Add(panel1);
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(btnBack);
            Controls.Add(dgvApplications);
            Controls.Add(btnViewDetails);
            Controls.Add(btnRefresh);
            Controls.Add(btnCancelApplication);

            Resize += MyApplicationForm_Resize;
            PositionControls();

            ResumeLayout(true);
        }

        private void PositionControls()
        {
            int mainLeft = panel1.Width + 40;
            int rightMargin = 35;
            int bottomMargin = 30;

            lblTitle.Location = new Point(mainLeft, 25);
            lblSubtitle.Location = new Point(mainLeft + 3, 78);

            btnBack.Location = new Point(
                ClientSize.Width - btnBack.Width - rightMargin, 35);

            dgvApplications.Location = new Point(mainLeft, 155);
            dgvApplications.Size = new Size(
                ClientSize.Width - mainLeft - rightMargin,
                ClientSize.Height - 300);

            int buttonY = ClientSize.Height - bottomMargin - 42;

            btnViewDetails.Location = new Point(mainLeft, buttonY);
            btnRefresh.Location = new Point(mainLeft + 160, buttonY);
            btnCancelApplication.Location = new Point(
                mainLeft + 290, buttonY);

            bntLogOut.Location = new Point(
                25, panel1.ClientSize.Height - 55);
        }

        private void MyApplicationForm_Resize(object sender, EventArgs e)
        {
            PositionControls();
        }

        private void StyleSidebarButton(
            Button button, string text, int top)
        {
            button.Text = text;
            button.Location = new Point(25, top);
            button.Size = new Size(185, 42);
            button.BackColor = lightGreen;
            button.ForeColor = darkGreen;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Segoe UI", 9.5F);
            button.Cursor = Cursors.Hand;
            button.TextAlign = ContentAlignment.MiddleCenter;
        }

        private void StyleButton(
            Button button, Color background, Color foreground)
        {
            button.BackColor = background;
            button.ForeColor = foreground;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
        }

        private void SetupEvents()
        {
            btnViewDetails.Click += btnViewDetails_Click;
            btnRefresh.Click += btnRefresh_Click;
            btnCancelApplication.Click += btnCancelApplication_Click;
            btnBack.Click += btnBack_Click;

            bntMyProfile.Click += bntMyProfile_Click;
            bntBrowse.Click += bntBrowse_Click;
            bntMyApplication.Click += bntMyApplication_Click;
            bntAdoptionHistory.Click += bntAdoptionHistory_Click;
            bntLogOut.Click += bntLogOut_Click;
        }

        private void MyApplicationForm_Load(object sender, EventArgs e)
        {
            LoadApplications();
        }

        private void LoadApplications()
        {
            try
            {
                if (!SessionContext.IsAdopter ||
                    SessionContext.CurrentUser == null)
                {
                    MessageBox.Show("Please log in using an adopter account.");
                    return;
                }

                Adopter adopter =
                    adopterRepository.GetAdopterByUserID(
                        SessionContext.CurrentUser.UserID);

                if (adopter == null)
                {
                    MessageBox.Show("Adopter profile was not found.");
                    return;
                }

                applications =
                    applicationRepository.GetApplicationsByAdopter(
                        adopter.AdopterID);

                dgvApplications.Rows.Clear();

                foreach (AdoptionApplication application in applications)
                {
                    Animal animal =
                        animalRepository.GetAnimalByIDForManagement(
                            application.AnimalID);

                    string animalName = animal != null
                        ? animal.Name
                        : "Unknown Animal";

                    DateTime lastUpdated =
                        application.ReviewedAt ?? application.SubmittedAt;

                    dgvApplications.Rows.Add(
                        application.ApplicationID,
                        animalName,
                        application.SubmittedAt.ToString("MMM dd, yyyy"),
                        application.Status.ToString(),
                        lastUpdated.ToString("MMM dd, yyyy"));
                }

                lblSubtitle.Text = applications.Count == 0
                    ? "You currently have no adoption applications."
                    : "You have " + applications.Count +
                      " adoption application(s).";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load your applications.\n\n" + ex.Message,
                    "Loading Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private AdoptionApplication GetSelectedApplication()
        {
            if (dgvApplications.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an application first.");
                return null;
            }

            DataGridViewRow selectedRow = dgvApplications.SelectedRows[0];

            if (selectedRow.Cells["colApplicationID"].Value == null)
            {
                MessageBox.Show("Invalid application selection.");
                return null;
            }

            int applicationID = Convert.ToInt32(
                selectedRow.Cells["colApplicationID"].Value);

            return applications.Find(
                a => a.ApplicationID == applicationID);
        }

        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            AdoptionApplication application = GetSelectedApplication();

            if (application == null)
                return;

            Animal animal =
                animalRepository.GetAnimalByIDForManagement(
                    application.AnimalID);

            string animalName = animal != null
                ? animal.Name
                : "Unknown Animal";

            string details =
                "APPLICATION DETAILS\n\n" +
                "Application ID: " + application.ApplicationID + "\n" +
                "Animal: " + animalName + "\n" +
                "Date Submitted: " +
                application.SubmittedAt.ToString("MMMM dd, yyyy") + "\n" +
                "Status: " + application.Status + "\n\n" +
                "Your Message:\n" +
                (string.IsNullOrWhiteSpace(application.AdopterMessage)
                    ? "No message provided."
                    : application.AdopterMessage) +
                "\n\nReview Notes:\n" +
                (string.IsNullOrWhiteSpace(application.ReviewNotes)
                    ? "No review notes yet."
                    : application.ReviewNotes);

            MessageBox.Show(
                details,
                "Application Details",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadApplications();
        }

        private void btnCancelApplication_Click(object sender, EventArgs e)
        {
            AdoptionApplication application = GetSelectedApplication();

            if (application == null)
                return;

            if (application.Status != ApplicationStatus.Submitted &&
                application.Status != ApplicationStatus.UnderReview)
            {
                MessageBox.Show(
                    "Only submitted or under-review applications can be cancelled.",
                    "Cannot Cancel",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to cancel this application?",
                "Confirm Cancellation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                applicationService.WithdrawApplication(application);

                MessageBox.Show(
                    "Your application has been cancelled.",
                    "Application Cancelled",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadApplications();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to cancel the application.\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void OpenChildForm(Form childForm)
        {
            childForm.StartPosition = FormStartPosition.CenterScreen;

            childForm.FormClosed += (s, e) =>
            {
                if (!IsDisposed)
                {
                    Show();
                    BringToFront();
                    LoadApplications();
                }
            };

            Hide();
            childForm.Show();
        }

        private void bntMyProfile_Click(object sender, EventArgs e)
        {
            OpenChildForm(new AdopterProfileForm());
        }

        private void bntBrowse_Click(object sender, EventArgs e)
        {
            OpenChildForm(new AnimalBrowseForm());
        }

        private void bntMyApplication_Click(object sender, EventArgs e)
        {
            LoadApplications();
        }

        private void bntAdoptionHistory_Click(object sender, EventArgs e)
        {
            OpenChildForm(new AdoptionHistoryForm());
        }

        private void bntLogOut_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            SessionContext.Logout();
            Application.Restart();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
