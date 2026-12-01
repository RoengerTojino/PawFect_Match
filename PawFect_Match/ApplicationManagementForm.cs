
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using PawFect_Match.Helpers;
using PawFect_Match.Models;
using PawFect_Match.Services;

namespace PawFect_Match
{
    public partial class ApplicationManagementForm : Form
    {
        private readonly ApplicationService _applicationService;
        private List<AdoptionApplication> _applications;

        private readonly Color darkGreen = Color.FromArgb(35, 83, 55);
        private readonly Color lightGreen = Color.FromArgb(225, 239, 222);
        private readonly Color cream = Color.FromArgb(250, 247, 237);
        private readonly Color textDark = Color.FromArgb(45, 55, 45);

        public ApplicationManagementForm()
        {
            InitializeComponent();

            _applicationService = new ApplicationService();
            _applications = new List<AdoptionApplication>();

            cmbStatusFilter.Items.Clear();
            cmbStatusFilter.Items.AddRange(new object[]
            {
                "All",
                "Submitted",
                "UnderReview",
                "Approved",
                "Rejected",
                "Withdrawn"
            });

            cmbStatusFilter.SelectedIndex = 0;

            dgvApplications.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvApplications.MultiSelect = false;
            dgvApplications.ReadOnly = true;
            dgvApplications.AllowUserToAddRows = false;
            dgvApplications.AutoGenerateColumns = false;
            dgvApplications.RowHeadersVisible = false;
            dgvApplications.AllowUserToResizeRows = false;
            dgvApplications.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            txtSearch.TextChanged += txtSearch_TextChanged;
            cmbStatusFilter.SelectedIndexChanged +=
                cmbStatusFilter_SelectedIndexChanged;

            btnRefresh.Click += btnRefresh_Click;
            btnViewDetails.Click += btnViewDetails_Click;
            btnApprove.Click += btnApprove_Click;
            btnReject.Click += btnReject_Click;
            btnBack.Click += btnBack_Click;

            // ADMIN SIDEBAR
            bntDashboard.Click += bntDashboard_Click;
            bntAnimals.Click += bntAnimals_Click;
            bntMedicalRecords.Click += bntMedicalRecords_Click;
            bntAdopter.Click += bntAdopter_Click;
            bntApplication.Click += bntApplication_Click;
            bntHistory.Click += bntHistory_Click;
            bntLogOut.Click += bntLogOut_Click;

            dgvApplications.SelectionChanged +=
                dgvApplications_SelectionChanged;

            btnApprove.Enabled = false;
            btnReject.Enabled = false;
            btnViewDetails.Enabled = false;

            ApplyDesign();
            LoadApplications();
        }

        // DESIGN
        private void ApplyDesign()
        {
            ClientSize = new Size(1450, 900);
            MinimumSize = new Size(1200, 800);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = cream;
            Text = "PawFect Match - Application Management";
            Font = new Font("Segoe UI", 10F);

            // SIDEBAR
            panel1.Location = new Point(15, 15);
            panel1.Size = new Size(220, 870);
            panel1.BackColor = darkGreen;

            pictureBox1.Location = new Point(45, 25);
            pictureBox1.Size = new Size(130, 85);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;

            lblPawfect.Location = new Point(25, 115);
            lblPawfect.Size = new Size(170, 35);
            lblPawfect.TextAlign = ContentAlignment.MiddleCenter;
            lblPawfect.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblPawfect.ForeColor = Color.White;

            StyleSidebarButton(bntDashboard, "Dashboard", 185);
            StyleSidebarButton(bntAnimals, "Animals", 250);
            StyleSidebarButton(bntMedicalRecords, "Medical Records", 315);
            StyleSidebarButton(bntAdopter, "Adopters", 380);
            StyleSidebarButton(bntApplication, "Applications", 445);
            StyleSidebarButton(bntHistory, "Adoption History", 510);

            // Highlight current page
            bntApplication.BackColor = Color.FromArgb(66, 115, 79);
            bntApplication.ForeColor = Color.White;

            bntLogOut.Location = new Point(25, 800);
            bntLogOut.Size = new Size(170, 42);
            bntLogOut.BackColor = Color.FromArgb(190, 75, 65);
            bntLogOut.ForeColor = Color.White;
            bntLogOut.FlatStyle = FlatStyle.Flat;
            bntLogOut.FlatAppearance.BorderSize = 0;
            bntLogOut.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            bntLogOut.Cursor = Cursors.Hand;

            // PAGE HEADER
            lbltitle.Location = new Point(260, 25);
            lbltitle.Size = new Size(750, 50);
            lbltitle.Text = "Application Management";
            lbltitle.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            lbltitle.ForeColor = darkGreen;

            lblSubtitle.Location = new Point(265, 80);
            lblSubtitle.Size = new Size(750, 30);
            lblSubtitle.Text = "Review and manage adoption applications";
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(105, 115, 103);

            // SEARCH
            lblSearch.Location = new Point(265, 145);
            lblSearch.Size = new Size(180, 25);
            lblSearch.Text = "Search Applications";
            StyleLabel(lblSearch);

            txtSearch.Location = new Point(265, 175);
            txtSearch.Size = new Size(400, 35);
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.BorderStyle = BorderStyle.FixedSingle;

            // STATUS FILTER
            lblStatusFilter.Location = new Point(700, 145);
            lblStatusFilter.Size = new Size(150, 25);
            lblStatusFilter.Text = "Filter by Status";
            StyleLabel(lblStatusFilter);

            cmbStatusFilter.Location = new Point(700, 175);
            cmbStatusFilter.Size = new Size(260, 35);
            cmbStatusFilter.Font = new Font("Segoe UI", 10F);
            cmbStatusFilter.BackColor = Color.White;
            cmbStatusFilter.ForeColor = textDark;

            // REFRESH
            btnRefresh.Location = new Point(1240, 165);
            btnRefresh.Size = new Size(170, 42);
            btnRefresh.Text = "Refresh";
            StylePrimaryButton(btnRefresh);

            // APPLICATION TABLE
            dgvApplications.Location = new Point(260, 240);
            dgvApplications.Size = new Size(1150, 430);
            dgvApplications.BackgroundColor = Color.White;
            dgvApplications.BorderStyle = BorderStyle.None;
            dgvApplications.GridColor = Color.FromArgb(230, 235, 228);
            dgvApplications.EnableHeadersVisualStyles = false;

            dgvApplications.ColumnHeadersDefaultCellStyle.BackColor =
                darkGreen;
            dgvApplications.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;
            dgvApplications.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvApplications.ColumnHeadersHeight = 45;

            dgvApplications.DefaultCellStyle.Font =
                new Font("Segoe UI", 10F);
            dgvApplications.DefaultCellStyle.ForeColor = textDark;
            dgvApplications.DefaultCellStyle.SelectionBackColor =
                lightGreen;
            dgvApplications.DefaultCellStyle.SelectionForeColor =
                textDark;

            dgvApplications.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(246, 249, 243);
            dgvApplications.RowTemplate.Height = 42;

            // TABLE COLUMN WIDTHS
            colApplicationID.FillWeight = 75;
            colAdopterName.FillWeight = 140;
            colAnimalName.FillWeight = 120;
            colDateSubmitted.FillWeight = 130;
            colStatus.FillWeight = 100;

            // ACTION BUTTONS
            btnViewDetails.Location = new Point(265, 710);
            btnViewDetails.Size = new Size(200, 48);
            btnViewDetails.Text = "View Details";
            StylePrimaryButton(btnViewDetails);

            btnApprove.Location = new Point(490, 710);
            btnApprove.Size = new Size(200, 48);
            btnApprove.Text = "Approve";
            StylePrimaryButton(btnApprove);

            btnReject.Location = new Point(715, 710);
            btnReject.Size = new Size(200, 48);
            btnReject.Text = "Reject";
            StyleDangerButton(btnReject);

            btnBack.Location = new Point(1210, 710);
            btnBack.Size = new Size(200, 48);
            btnBack.Text = "Back";
            StyleSecondaryButton(btnBack);
        }

        private void StyleSidebarButton(Button button, string text, int y)
        {
            button.Location = new Point(25, y);
            button.Size = new Size(170, 45);
            button.Text = text;
            button.BackColor = lightGreen;
            button.ForeColor = darkGreen;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Padding = new Padding(15, 0, 0, 0);
            button.Cursor = Cursors.Hand;
        }

        private void StyleLabel(Label label)
        {
            label.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label.ForeColor = textDark;
        }

        private void StylePrimaryButton(Button button)
        {
            button.BackColor = darkGreen;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
        }

        private void StyleDangerButton(Button button)
        {
            button.BackColor = Color.FromArgb(190, 75, 65);
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
        }

        private void StyleSecondaryButton(Button button)
        {
            button.BackColor = lightGreen;
            button.ForeColor = darkGreen;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
        }

        // LOAD APPLICATIONS
        private void LoadApplications()
        {
            try
            {
                _applications =
                    _applicationService.GetAllApplications();

                DisplayApplications();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Unable to Load Applications",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // DISPLAY APPLICATIONS
        private void DisplayApplications()
        {
            dgvApplications.Rows.Clear();

            string search = txtSearch.Text.Trim();
            string statusFilter = cmbStatusFilter.Text;

            IEnumerable<AdoptionApplication> filtered = _applications;

            if (!string.IsNullOrWhiteSpace(search))
            {
                filtered = filtered.Where(a =>
                    (a.AdopterName ?? "").IndexOf(
                        search,
                        StringComparison.OrdinalIgnoreCase) >= 0
                    ||
                    (a.AnimalName ?? "").IndexOf(
                        search,
                        StringComparison.OrdinalIgnoreCase) >= 0
                    ||
                    a.ApplicationID.ToString().Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(statusFilter) &&
                statusFilter != "All")
            {
                filtered = filtered.Where(a =>
                    a.Status.ToString() == statusFilter);
            }

            foreach (AdoptionApplication application in filtered)
            {
                dgvApplications.Rows.Add(
                    application.ApplicationID,
                    application.AdopterName,
                    application.AnimalName,
                    application.SubmittedAt.ToString("g"),
                    application.Status.ToString());
            }

            UpdateActionButtons();
        }

        // GET SELECTED APPLICATION
        private AdoptionApplication GetSelectedApplication()
        {
            if (dgvApplications.SelectedRows.Count == 0)
                return null;

            if (dgvApplications.SelectedRows[0]
                .Cells["colApplicationID"].Value == null)
                return null;

            int applicationID = Convert.ToInt32(
                dgvApplications.SelectedRows[0]
                    .Cells["colApplicationID"].Value);

            return _applications.Find(a =>
                a.ApplicationID == applicationID);
        }

        // UPDATE ACTION BUTTONS
        private void UpdateActionButtons()
        {
            AdoptionApplication application =
                GetSelectedApplication();

            bool canReview = application != null &&
                (application.Status == ApplicationStatus.Submitted ||
                 application.Status == ApplicationStatus.UnderReview);

            btnViewDetails.Enabled = application != null;
            btnApprove.Enabled = canReview;
            btnReject.Enabled = canReview;
        }

        private void dgvApplications_SelectionChanged(
            object sender, EventArgs e)
        {
            UpdateActionButtons();
        }

        // SEARCH
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            DisplayApplications();
        }

        // STATUS FILTER
        private void cmbStatusFilter_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            DisplayApplications();
        }

        // VIEW DETAILS
        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            try
            {
                AdoptionApplication application =
                    GetSelectedApplication();

                if (application == null)
                {
                    MessageBox.Show("Please select an application.");
                    return;
                }

                CompatibilityResult compatibility =
                    _applicationService.GetCompatibilityResult(
                        application.ApplicationID);

                StringBuilder details = new StringBuilder();

                details.AppendLine("APPLICATION DETAILS");
                details.AppendLine("--------------------------------");
                details.AppendLine(
                    "Application ID: " + application.ApplicationID);
                details.AppendLine(
                    "Adopter: " + application.AdopterName);
                details.AppendLine(
                    "Animal: " + application.AnimalName);
                details.AppendLine(
                    "Date Submitted: " +
                    application.SubmittedAt.ToString("f"));
                details.AppendLine(
                    "Status: " + application.Status);
                details.AppendLine();
                details.AppendLine("ADOPTER MESSAGE");
                details.AppendLine(
                    string.IsNullOrWhiteSpace(application.AdopterMessage)
                    ? "No message provided."
                    : application.AdopterMessage);

                details.AppendLine();
                details.AppendLine("COMPATIBILITY RESULT");
                details.AppendLine("--------------------------------");
                details.AppendLine(
                    "Score: " + compatibility.TotalScore + "/100");

                string grade;

                if (compatibility.TotalScore >= 85)
                    grade = "Excellent";
                else if (compatibility.TotalScore >= 70)
                    grade = "Good";
                else if (compatibility.TotalScore >= 50)
                    grade = "Fair";
                else
                    grade = "Low";

                details.AppendLine("Rating: " + grade);
                details.AppendLine();
                details.AppendLine("SCORING BREAKDOWN");

                foreach (CompatibilityScoreDetail item
                    in compatibility.Details)
                {
                    details.AppendLine(
                        item.CriterionName + ": " +
                        item.EarnedPoints + "/" + item.Weight);
                }

                details.AppendLine();
                details.AppendLine("SAFETY CHECK");
                details.AppendLine("--------------------------------");
                details.AppendLine(
                    compatibility.SafetyPassed
                    ? "Safety validation passed."
                    : "Safety validation failed.");

                details.AppendLine(
                    string.IsNullOrWhiteSpace(compatibility.SafetyNotes)
                    ? "No additional safety notes."
                    : compatibility.SafetyNotes);

                details.AppendLine();
                details.AppendLine("ADMIN REVIEW");
                details.AppendLine(
                    string.IsNullOrWhiteSpace(application.ReviewNotes)
                    ? "No review notes yet."
                    : application.ReviewNotes);

                MessageBox.Show(
                    details.ToString(),
                    "Application Details",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Unable to View Details",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // APPROVE
        private void btnApprove_Click(object sender, EventArgs e)
        {
            ReviewSelectedApplication(true);
        }

        // REJECT
        private void btnReject_Click(object sender, EventArgs e)
        {
            ReviewSelectedApplication(false);
        }

        // PROCESS REVIEW
        private void ReviewSelectedApplication(bool approve)
        {
            try
            {
                AdoptionApplication application =
                    GetSelectedApplication();

                if (application == null)
                {
                    MessageBox.Show("Please select an application.");
                    return;
                }

                string reviewNotes = ShowReviewNotesDialog(
                    "Enter the reason or notes for this decision:");

                if (reviewNotes == null)
                    return;

                _applicationService.ReviewApplication(
                    application,
                    SessionContext.CurrentUser.UserID,
                    approve,
                    reviewNotes);

                MessageBox.Show(
                    "Application successfully " +
                    (approve ? "approved." : "rejected."),
                    "Review Complete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadApplications();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Unable to Review Application",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // REVIEW NOTES DIALOG
        private string ShowReviewNotesDialog(string message)
        {
            using (Form prompt = new Form())
            {
                prompt.Text = "Application Review Notes";
                prompt.Size = new Size(440, 270);
                prompt.StartPosition = FormStartPosition.CenterParent;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.MaximizeBox = false;
                prompt.MinimizeBox = false;
                prompt.BackColor = cream;
                prompt.Font = new Font("Segoe UI", 10F);

                Label label = new Label
                {
                    Text = message,
                    Location = new Point(15, 15),
                    Size = new Size(390, 30),
                    ForeColor = textDark
                };

                TextBox notes = new TextBox
                {
                    Location = new Point(15, 50),
                    Size = new Size(390, 110),
                    Multiline = true,
                    MaxLength = 1000,
                    ScrollBars = ScrollBars.Vertical,
                    Font = new Font("Segoe UI", 10F)
                };

                Button confirm = new Button
                {
                    Text = "Submit",
                    Location = new Point(220, 175),
                    Size = new Size(85, 35),
                    DialogResult = DialogResult.OK,
                    BackColor = darkGreen,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };

                Button cancel = new Button
                {
                    Text = "Cancel",
                    Location = new Point(320, 175),
                    Size = new Size(85, 35),
                    DialogResult = DialogResult.Cancel,
                    BackColor = lightGreen,
                    ForeColor = darkGreen,
                    FlatStyle = FlatStyle.Flat
                };

                prompt.Controls.Add(label);
                prompt.Controls.Add(notes);
                prompt.Controls.Add(confirm);
                prompt.Controls.Add(cancel);

                prompt.AcceptButton = confirm;
                prompt.CancelButton = cancel;

                if (prompt.ShowDialog(this) != DialogResult.OK)
                    return null;

                if (string.IsNullOrWhiteSpace(notes.Text))
                {
                    MessageBox.Show(
                        "Review notes are required.",
                        "Missing Review Notes",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return null;
                }

                return notes.Text.Trim();
            }
        }

        // REFRESH
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadApplications();
        }

        // BACK
        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        // NAVIGATION
        private void OpenAdminPage(Form childForm)
        {
            childForm.StartPosition = FormStartPosition.CenterScreen;

            childForm.FormClosed += (s, e) =>
            {
                if (!IsDisposed)
                {
                    Show();
                    BringToFront();
                }
            };

            Hide();
            childForm.Show();
        }

        private void bntDashboard_Click(object sender, EventArgs e)
        {
            foreach (Form form in Application.OpenForms)
            {
                if (form is Admin_Dashboard dashboard)
                {
                    dashboard.Show();
                    dashboard.WindowState = FormWindowState.Normal;
                    dashboard.BringToFront();
                    this.Hide();
                    return;
                }
            }

            MessageBox.Show("Admin Dashboard could not be found.");
        }

        private void bntAnimals_Click(object sender, EventArgs e)
        {
            OpenAdminPage(new Animal_Management());
        }

        private void bntMedicalRecords_Click(object sender, EventArgs e)
        {
            OpenAdminPage(new Medical_records());
        }

        private void bntAdopter_Click(object sender, EventArgs e)
        {
            OpenAdminPage(new AdopterManagementForm());
        }

        private void bntApplication_Click(object sender, EventArgs e)
        {
            LoadApplications();
        }

        private void bntHistory_Click(object sender, EventArgs e)
        {
            OpenAdminPage(new AdoptionHistoryForm());
        }

        // LOG OUT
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

        private void lblPawfect_Click(object sender, EventArgs e)
        {
        }
    }
}
