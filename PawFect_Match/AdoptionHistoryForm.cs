
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using PawFect_Match.Helpers;
using PawFect_Match.Models;
using PawFect_Match.Services;

namespace PawFect_Match
{
    public partial class AdoptionHistoryForm : Form
    {
        private readonly AdoptionService adoptionService;
        private List<AdoptionHistory> historyList;

        public AdoptionHistoryForm()
        {
            InitializeComponent();

            adoptionService = new AdoptionService();
            historyList = new List<AdoptionHistory>();

            dgvAdoptionHistory.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvAdoptionHistory.MultiSelect = false;
            dgvAdoptionHistory.ReadOnly = true;

            txtSearch.TextChanged += txtSearch_TextChanged;
            btnViewDetails.Click += btnViewDetails_Click;
            btnBack.Click += btnBack_Click;
            bntRefresh.Click += bntRefresh_Click;

            bntDashboard.Click += bntDashboard_Click;
            bntMedicalRecord.Click += bntMedicalRecord_Click;
            lblAnimals.Click += lblAnimals_Click;
            bntAdopter.Click += bntAdopter_Click;
            bntApplications.Click += bntApplications_Click;
            bntHistory.Click += bntHistory_Click;
            bntLogOut.Click += bntLogOut_Click;

            // Hide administrator navigation for adopters.
            if (SessionContext.IsAdopter)
            {
                bntDashboard.Visible = false;
                bntMedicalRecord.Visible = false;
                lblAnimals.Visible = false;
                bntAdopter.Visible = false;
                bntApplications.Visible = false;
                bntHistory.Visible = false;

                lblTitle.Text = "My Adoption History";
                lblSubtitle.Text = "Your completed adoptions";
            }

            LoadAdoptionHistory();
        }

        private void LoadAdoptionHistory()
        {
            try
            {
                if (SessionContext.IsAdmin)
                {
                    historyList = adoptionService.GetAllAdoptionHistory();
                }
                else if (SessionContext.IsAdopter)
                {
                    historyList = adoptionService.GetMyAdoptionHistory();
                }
                else
                {
                    MessageBox.Show(
                        "Please log in to view adoption history.",
                        "Access Denied",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    Close();
                    return;
                }

                DisplayHistory(historyList);

                if (historyList.Count == 0)
                {
                    lblSubtitle.Text = SessionContext.IsAdopter
                        ? "You do not have any completed adoptions yet."
                        : "No completed adoption records found.";
                }
                else
                {
                    lblSubtitle.Text = historyList.Count +
                        " adoption record(s) found.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load adoption history.\n\n" + ex.Message,
                    "Adoption History",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void DisplayHistory(List<AdoptionHistory> records)
        {
            dgvAdoptionHistory.Rows.Clear();

            foreach (AdoptionHistory record in records)
            {
                dgvAdoptionHistory.Rows.Add(
                    record.AdoptionID,
                    record.AnimalName,
                    record.Species,
                    record.AdoptionDate.ToString("MMM dd, yyyy"),
                    record.AdopterName);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim();

            List<AdoptionHistory> filtered = historyList
                .Where(record =>
                    (record.AnimalName ?? "").IndexOf(
                        search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (record.AdopterName ?? "").IndexOf(
                        search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (record.Species ?? "").IndexOf(
                        search, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();

            DisplayHistory(filtered);
        }

        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            if (dgvAdoptionHistory.CurrentRow == null)
            {
                MessageBox.Show(
                    "Please select an adoption record first.",
                    "No Record Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            int adoptionID = Convert.ToInt32(
                dgvAdoptionHistory.CurrentRow.Cells["colAdoptionID"].Value);

            AdoptionHistory record = historyList.FirstOrDefault(
                item => item.AdoptionID == adoptionID);

            if (record == null)
                return;

            string details =
                "Adoption ID: " + record.AdoptionID +
                "\nApplication ID: " + record.ApplicationID +
                "\n\nAnimal: " + record.AnimalName +
                "\nSpecies: " + record.Species +
                "\nAdopter: " + record.AdopterName +
                "\nAdoption Date: " +
                record.AdoptionDate.ToString("MMMM dd, yyyy") +
                "\n\nAdoption Notes:\n" +
                (string.IsNullOrWhiteSpace(record.Notes)
                    ? "No adoption notes."
                    : record.Notes) +
                "\n\nApplication Review Notes:\n" +
                (string.IsNullOrWhiteSpace(record.ReviewNotes)
                    ? "No review notes."
                    : record.ReviewNotes);

            MessageBox.Show(
                details,
                "Adoption Details",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void bntRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadAdoptionHistory();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void bntDashboard_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void bntMedicalRecord_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Medical_records());
        }

        private void lblAnimals_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Animal_Management());
        }

        private void bntAdopter_Click(object sender, EventArgs e)
        {
            OpenChildForm(new AdopterManagementForm());
        }

        private void bntApplications_Click(object sender, EventArgs e)
        {
            OpenChildForm(new ApplicationManagementForm());
        }

        private void bntHistory_Click(object sender, EventArgs e)
        {
            // Already viewing adoption history.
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
                }
            };

            Hide();
            childForm.Show();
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

            Form dashboard = Application.OpenForms[
                SessionContext.IsAdmin
                    ? "Admin_Dashboard"
                    : "Adopter_Dashboard"];

            SessionContext.Logout();

            Close();

            if (dashboard != null)
                dashboard.Close();
        }
    }
}
