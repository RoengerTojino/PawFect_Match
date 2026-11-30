
using System;
using System.Collections.Generic;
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

        public MyApplicationForm()
        {
            InitializeComponent();

            // Restore entire-row selection.
            dgvApplications.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvApplications.MultiSelect = false;
            dgvApplications.ReadOnly = true;
            dgvApplications.AllowUserToAddRows = false;

            adopterRepository = new AdopterRepository();
            applicationRepository = new ApplicationRepository();
            animalRepository = new AnimalRepository();
            applicationService = new ApplicationService();

            btnViewDetails.Click += btnViewDetails_Click;
            btnRefresh.Click += btnRefresh_Click;
            btnCancelApplication.Click += btnCancelApplication_Click;
            btnBack.Click += btnBack_Click;

            bntMyProfile.Click += bntMyProfile_Click;
            bntBrowse.Click += bntBrowse_Click;
            bntMyApplication.Click += bntMyApplication_Click;
            bntAdoptionHistory.Click += bntAdoptionHistory_Click;
            bntLogOut.Click += bntLogOut_Click;

            Load += MyApplicationForm_Load;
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

                lblSubtitle.Text =
                    applications.Count == 0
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

            // Restart the application and return to its startup login form.
            Application.Restart();
        }



        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
