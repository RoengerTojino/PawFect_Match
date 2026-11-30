
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using PawFect_Match.Models;
using PawFect_Match.Services;

namespace PawFect_Match
{
    public partial class AdoptionHistoryForm : Form
    {
        private readonly AdoptionService _adoptionService;
        private List<AdoptionHistory> _historyList;

        public AdoptionHistoryForm()
        {
            InitializeComponent();

            _adoptionService = new AdoptionService();
            _historyList = new List<AdoptionHistory>();

            // Main buttons
            txtSearch.TextChanged += txtSearch_TextChanged;
            btnViewDetails.Click += btnViewDetails_Click;
            btnBack.Click += btnBack_Click;
            bntRefresh.Click += bntRefresh_Click;

            // Sidebar navigation
            bntDashboard.Click += bntDashboard_Click;
            bntMedicalRecord.Click += bntMedicalRecord_Click;
            lblAnimals.Click += lblAnimals_Click;
            bntAdopter.Click += bntAdopter_Click;
            bntApplications.Click += bntApplications_Click;
            bntHistory.Click += bntHistory_Click;
            bntLogOut.Click += bntLogOut_Click;

            // Load adoption history
            LoadAdoptionHistory();
        }

        private void OpenChildForm(Form childForm)
        {
            childForm.StartPosition = FormStartPosition.CenterScreen;
            childForm.FormClosed += (s, e) => this.Show();

            this.Hide();
            childForm.Show();
        }

        private void LoadAdoptionHistory()
        {
            try
            {
                _historyList = _adoptionService.GetAllAdoptionHistory();
                DisplayHistory(_historyList);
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

            List<AdoptionHistory> filtered = _historyList
                .Where(record =>
                    record.AnimalName.IndexOf(
                        search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    record.AdopterName.IndexOf(
                        search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    record.Species.IndexOf(
                        search, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();

            DisplayHistory(filtered);
        }

        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            if (dgvAdoptionHistory.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select an adoption record first.",
                    "No Record Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            int adoptionID = Convert.ToInt32(
                dgvAdoptionHistory.SelectedRows[0]
                    .Cells["colAdoptionID"].Value);

            AdoptionHistory record = _historyList
                .FirstOrDefault(item => item.AdoptionID == adoptionID);

            if (record == null)
                return;

            string details =
                "Adoption ID: " + record.AdoptionID +
                "\nApplication ID: " + record.ApplicationID +
                "\n\nAnimal: " + record.AnimalName +
                "\nSpecies: " + record.Species +
                "\nAdopter: " + record.AdopterName +
                "\nAdoption Date: " + record.AdoptionDate.ToString("MMMM dd, yyyy") +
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

        // Sidebar navigation events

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
            MessageBox.Show(
                "Adopter Management is not yet connected.",
                "Coming Soon",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void bntApplications_Click(object sender, EventArgs e)
        {
            OpenChildForm(new ApplicationManagementForm());
        }

        private void bntHistory_Click(object sender, EventArgs e)
        {
            // Already viewing Adoption History.
        }

        private void bntLogOut_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
