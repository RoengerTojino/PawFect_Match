
using System;
using System.Collections.Generic;
using System.Drawing;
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

        private readonly Color darkGreen = Color.FromArgb(31, 78, 54);
        private readonly Color mediumGreen = Color.FromArgb(54, 112, 77);
        private readonly Color lightGreen = Color.FromArgb(222, 240, 222);
        private readonly Color cream = Color.FromArgb(250, 248, 239);
        private readonly Color textDark = Color.FromArgb(45, 55, 45);

        public AdoptionHistoryForm()
        {
            InitializeComponent();

            adoptionService = new AdoptionService();
            historyList = new List<AdoptionHistory>();

            SetupLayout();
            SetupEvents();

            LoadAdoptionHistory();
        }

        private void SetupLayout()
        {
            SuspendLayout();

            Text = SessionContext.IsAdopter
                ? "Pawfect Match - My Adoption History"
                : "Pawfect Match - Adoption History";

            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1180, 720);
            MinimumSize = new Size(1000, 650);
            BackColor = cream;
            Font = new Font("Segoe UI", 9F);

            // SIDEBAR
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Width = 235;
            pnlSidebar.BackColor = darkGreen;

            picLogo.Location = new Point(55, 25);
            picLogo.Size = new Size(125, 75);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;

            lblPawfect.Location = new Point(35, 105);
            lblPawfect.Size = new Size(165, 30);
            lblPawfect.Text = "Pawfect Match";
            lblPawfect.TextAlign = ContentAlignment.MiddleCenter;
            lblPawfect.Font =
                new Font("Segoe UI", 13F, FontStyle.Bold);
            lblPawfect.ForeColor = Color.White;

            if (SessionContext.IsAdopter)
            {
                SetupAdopterSidebar();
            }
            else
            {
                SetupAdminSidebar();
            }

            // PAGE HEADER
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(275, 25);
            lblTitle.Font =
                new Font("Segoe UI", 23F, FontStyle.Bold);
            lblTitle.ForeColor = darkGreen;

            lblTitle.Text = SessionContext.IsAdopter
                ? "My Adoption History"
                : "Adoption History";

            lblSubtitle.AutoSize = true;
            lblSubtitle.Location = new Point(278, 78);
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(105, 110, 100);

            lblSubtitle.Text = SessionContext.IsAdopter
                ? "View the history of your completed adoptions."
                : "View and manage completed adoption records.";

            // SEARCH
            lblSearch.AutoSize = true;
            lblSearch.Text = "Search Records";
            lblSearch.Location = new Point(275, 135);
            lblSearch.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSearch.ForeColor = textDark;

            txtSearch.Location = new Point(395, 130);
            txtSearch.Size = new Size(300, 32);
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.BorderStyle = BorderStyle.FixedSingle;

            // TABLE
            dgvAdoptionHistory.Location = new Point(275, 185);
            dgvAdoptionHistory.BackgroundColor = Color.White;
            dgvAdoptionHistory.BorderStyle = BorderStyle.None;
            dgvAdoptionHistory.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;
            dgvAdoptionHistory.GridColor =
                Color.FromArgb(230, 235, 228);

            dgvAdoptionHistory.EnableHeadersVisualStyles = false;
            dgvAdoptionHistory.ColumnHeadersDefaultCellStyle.BackColor =
                darkGreen;
            dgvAdoptionHistory.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;
            dgvAdoptionHistory.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvAdoptionHistory.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            dgvAdoptionHistory.ColumnHeadersHeight = 45;

            dgvAdoptionHistory.DefaultCellStyle.Font =
                new Font("Segoe UI", 9F);
            dgvAdoptionHistory.DefaultCellStyle.ForeColor = textDark;
            dgvAdoptionHistory.DefaultCellStyle.BackColor = Color.White;
            dgvAdoptionHistory.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(190, 225, 194);
            dgvAdoptionHistory.DefaultCellStyle.SelectionForeColor =
                textDark;

            dgvAdoptionHistory.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(247, 250, 245);

            dgvAdoptionHistory.RowTemplate.Height = 42;
            dgvAdoptionHistory.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvAdoptionHistory.MultiSelect = false;
            dgvAdoptionHistory.ReadOnly = true;
            dgvAdoptionHistory.AllowUserToAddRows = false;
            dgvAdoptionHistory.AllowUserToResizeRows = false;
            dgvAdoptionHistory.RowHeadersVisible = false;
            dgvAdoptionHistory.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            colAdoptionID.FillWeight = 75;
            colAnimalName.FillWeight = 120;
            colSpecies.FillWeight = 85;
            colAdoptionDate.FillWeight = 110;
            colAdopterName.FillWeight = 120;

            // Hide adopter name in the adopter's own history.
            colAdopterName.Visible = !SessionContext.IsAdopter;

            // ACTION BUTTONS
            StyleButton(btnViewDetails, mediumGreen, Color.White);
            btnViewDetails.Text = "View Details";
            btnViewDetails.Size = new Size(145, 42);

            StyleButton(btnBack, Color.White, darkGreen);
            btnBack.Text = "← Dashboard";
            btnBack.Size = new Size(135, 38);

            StyleButton(bntRefresh, lightGreen, darkGreen);
            bntRefresh.Text = "↻ Refresh";
            bntRefresh.Size = new Size(120, 40);

            // REBUILD FORM CONTROL ORDER
            Controls.Clear();

            Controls.Add(pnlSidebar);
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(lblSearch);
            Controls.Add(txtSearch);
            Controls.Add(dgvAdoptionHistory);
            Controls.Add(btnViewDetails);
            Controls.Add(btnBack);
            Controls.Add(bntRefresh);

            Resize += AdoptionHistoryForm_Resize;

            PositionControls();

            ResumeLayout(true);
        }

        private void SetupAdopterSidebar()
        {
            // Reuse existing Designer buttons for adopter navigation.
            bntDashboard.Text = "My Profile";
            bntDashboard.Location = new Point(25, 175);

            lblAnimals.Text = "Browse Animals";
            lblAnimals.Location = new Point(25, 235);

            bntMedicalRecord.Text = "My Applications";
            bntMedicalRecord.Location = new Point(25, 295);

            bntHistory.Text = "Adoption History";
            bntHistory.Location = new Point(25, 355);

            StyleSidebarButton(bntDashboard);
            StyleSidebarButton(lblAnimals);
            StyleSidebarButton(bntMedicalRecord);
            StyleSidebarButton(bntHistory);

            // Highlight current page.
            bntHistory.BackColor = Color.White;
            bntHistory.ForeColor = darkGreen;
            bntHistory.Font =
                new Font("Segoe UI", 9.5F, FontStyle.Bold);

            bntAdopter.Visible = false;
            bntApplications.Visible = false;

            bntLogOut.Location = new Point(25, 620);
            bntLogOut.Size = new Size(185, 42);
            bntLogOut.Anchor =
                AnchorStyles.Left | AnchorStyles.Bottom;
            bntLogOut.BackColor =
                Color.FromArgb(190, 65, 55);
            bntLogOut.ForeColor = Color.White;
            bntLogOut.FlatStyle = FlatStyle.Flat;
            bntLogOut.FlatAppearance.BorderSize = 0;
            bntLogOut.Font =
                new Font("Segoe UI", 9.5F, FontStyle.Bold);
        }

        private void SetupAdminSidebar()
        {
            StyleSidebarButton(bntDashboard);
            StyleSidebarButton(lblAnimals);
            StyleSidebarButton(bntMedicalRecord);
            StyleSidebarButton(bntAdopter);
            StyleSidebarButton(bntApplications);
            StyleSidebarButton(bntHistory);

            bntHistory.BackColor = Color.White;
            bntHistory.ForeColor = darkGreen;
            bntHistory.Font =
                new Font("Segoe UI", 9.5F, FontStyle.Bold);

            bntLogOut.Location = new Point(25, 601);
            bntLogOut.Size = new Size(140, 40);
            bntLogOut.Anchor =
                AnchorStyles.Left | AnchorStyles.Bottom;
            bntLogOut.BackColor =
                Color.FromArgb(190, 65, 55);
            bntLogOut.ForeColor = Color.White;
            bntLogOut.FlatStyle = FlatStyle.Flat;
            bntLogOut.FlatAppearance.BorderSize = 0;
        }

        private void StyleSidebarButton(Button button)
        {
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
            button.Font =
                new Font("Segoe UI", 9.5F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
        }

        private void PositionControls()
        {
            int mainLeft = pnlSidebar.Width + 40;
            int rightMargin = 35;

            lblTitle.Location = new Point(mainLeft, 25);
            lblSubtitle.Location = new Point(mainLeft + 3, 78);

            btnBack.Location = new Point(
                ClientSize.Width - btnBack.Width - rightMargin, 35);

            lblSearch.Location = new Point(mainLeft, 135);
            txtSearch.Location = new Point(mainLeft + 120, 130);

            dgvAdoptionHistory.Location = new Point(mainLeft, 185);
            dgvAdoptionHistory.Size = new Size(
                ClientSize.Width - mainLeft - rightMargin,
                ClientSize.Height - 295);

            int buttonY = ClientSize.Height - 30 - 42;

            btnViewDetails.Location = new Point(mainLeft, buttonY);

            bntRefresh.Location = new Point(
                ClientSize.Width - bntRefresh.Width - rightMargin,
                127);

            bntLogOut.Location = new Point(
                25, pnlSidebar.ClientSize.Height -
                bntLogOut.Height - 10);
        }

        private void AdoptionHistoryForm_Resize(
            object sender, EventArgs e)
        {
            PositionControls();
        }

        private void SetupEvents()
        {
            txtSearch.TextChanged += txtSearch_TextChanged;
            btnViewDetails.Click += btnViewDetails_Click;
            btnBack.Click += btnBack_Click;
            bntRefresh.Click += bntRefresh_Click;
            bntLogOut.Click += bntLogOut_Click;

            if (SessionContext.IsAdopter)
            {
                bntDashboard.Click += adopterMyProfile_Click;
                lblAnimals.Click += adopterBrowse_Click;
                bntMedicalRecord.Click += adopterApplications_Click;
                bntHistory.Click += bntHistory_Click;
            }
            else
            {
                bntDashboard.Click += bntDashboard_Click;
                bntMedicalRecord.Click += bntMedicalRecord_Click;
                lblAnimals.Click += lblAnimals_Click;
                bntAdopter.Click += bntAdopter_Click;
                bntApplications.Click += bntApplications_Click;
                bntHistory.Click += bntHistory_Click;
            }
        }

        private void LoadAdoptionHistory()
        {
            try
            {
                if (SessionContext.IsAdmin)
                {
                    historyList =
                        adoptionService.GetAllAdoptionHistory();
                }
                else if (SessionContext.IsAdopter)
                {
                    historyList =
                        adoptionService.GetMyAdoptionHistory();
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

                if (historyList == null)
                    historyList = new List<AdoptionHistory>();

                DisplayHistory(historyList);

                if (historyList.Count == 0)
                {
                    lblSubtitle.Text = SessionContext.IsAdopter
                        ? "You do not have any completed adoptions yet."
                        : "No completed adoption records found.";
                }
                else
                {
                    lblSubtitle.Text = SessionContext.IsAdopter
                        ? "You have " + historyList.Count +
                          " completed adoption record(s)."
                        : historyList.Count +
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

            AdoptionHistory record = historyList.FirstOrDefault(
                item => item.AdoptionID == adoptionID);

            if (record == null)
                return;

            string details =
                "ADOPTION DETAILS\n\n" +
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

        // ADOPTER NAVIGATION

        private void adopterMyProfile_Click(object sender, EventArgs e)
        {
            OpenChildForm(new AdopterProfileForm());
        }

        private void adopterBrowse_Click(object sender, EventArgs e)
        {
            OpenChildForm(new AnimalBrowseForm());
        }

        private void adopterApplications_Click(object sender, EventArgs e)
        {
            OpenChildForm(new MyApplicationForm());
        }

        // ADMIN NAVIGATION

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
            LoadAdoptionHistory();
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
                    LoadAdoptionHistory();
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

            Application.Restart();
        }
    }
}
