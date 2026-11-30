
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

            LoadApplications();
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

            IEnumerable<AdoptionApplication> filtered =
                _applications;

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
        private void txtSearch_TextChanged(
            object sender, EventArgs e)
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
        private void btnViewDetails_Click(
            object sender, EventArgs e)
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
        private void btnApprove_Click(
            object sender, EventArgs e)
        {
            ReviewSelectedApplication(true);
        }

        // REJECT
        private void btnReject_Click(
            object sender, EventArgs e)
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
                prompt.StartPosition =
                    FormStartPosition.CenterParent;
                prompt.FormBorderStyle =
                    FormBorderStyle.FixedDialog;
                prompt.MaximizeBox = false;
                prompt.MinimizeBox = false;

                Label label = new Label
                {
                    Text = message,
                    Location = new Point(15, 15),
                    Size = new Size(390, 30)
                };

                TextBox notes = new TextBox
                {
                    Location = new Point(15, 50),
                    Size = new Size(390, 110),
                    Multiline = true,
                    MaxLength = 1000,
                    ScrollBars = ScrollBars.Vertical
                };

                Button confirm = new Button
                {
                    Text = "Submit",
                    Location = new Point(220, 175),
                    Size = new Size(85, 35),
                    DialogResult = DialogResult.OK
                };

                Button cancel = new Button
                {
                    Text = "Cancel",
                    Location = new Point(320, 175),
                    Size = new Size(85, 35),
                    DialogResult = DialogResult.Cancel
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

            // Restart so the application returns to one login screen.
            Application.Restart();
        }

        private void lblPawfect_Click(object sender, EventArgs e)
        {
        }
    }
}
