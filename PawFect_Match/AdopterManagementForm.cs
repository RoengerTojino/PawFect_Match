
using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using PawFect_Match.Models;
using PawFect_Match.Services;

namespace PawFect_Match
{
    public partial class AdopterManagementForm : Form
    {
        private readonly AdopterManagementService _service;
        private List<Adopter> _adopters;

        private TextBox txtSearch;
        private DataGridView dgvAdopters;
        private Button btnViewDetails;
        private Button btnRefresh;
        private Button btnBack;

        public AdopterManagementForm()
        {
            InitializeComponent();

            _service = new AdopterManagementService();
            _adopters = new List<Adopter>();

            BuildInterface();
            LoadAdopters();
        }

        private void BuildInterface()
        {
            Text = "Adopter Management";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1100, 650);
            MinimumSize = new Size(900, 550);
            BackColor = Color.White;

            Label lblTitle = new Label
            {
                Text = "Adopter Management",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                Location = new Point(30, 20),
                AutoSize = true
            };

            Label lblSubtitle = new Label
            {
                Text = "View and manage registered adopter profiles",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Gray,
                Location = new Point(33, 65),
                AutoSize = true
            };

            Label lblSearch = new Label
            {
                Text = "Search adopter:",
                Location = new Point(33, 115),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };

            txtSearch = new TextBox
            {
                Location = new Point(150, 110),
                Size = new Size(300, 30),
                Font = new Font("Segoe UI", 10)
            };

            txtSearch.TextChanged += txtSearch_TextChanged;

            dgvAdopters = new DataGridView
            {
                Location = new Point(33, 155),
                Size = new Size(1015, 370),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                         AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            dgvAdopters.Columns.Add("colAdopterID", "Adopter ID");
            dgvAdopters.Columns.Add("colFullName", "Full Name");
            dgvAdopters.Columns.Add("colPhone", "Phone");
            dgvAdopters.Columns.Add("colAddress", "Address");
            dgvAdopters.Columns.Add("colPreferredAnimal", "Preferred Animal");
            dgvAdopters.Columns.Add("colExperience", "Experience");

            btnViewDetails = new Button
            {
                Text = "View Details",
                Location = new Point(33, 545),
                Size = new Size(130, 38),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };

            btnRefresh = new Button
            {
                Text = "Refresh",
                Location = new Point(175, 545),
                Size = new Size(110, 38),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };

            btnBack = new Button
            {
                Text = "Back",
                Location = new Point(938, 545),
                Size = new Size(110, 38),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };

            btnViewDetails.Click += btnViewDetails_Click;
            btnRefresh.Click += btnRefresh_Click;
            btnBack.Click += btnBack_Click;

            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(lblSearch);
            Controls.Add(txtSearch);
            Controls.Add(dgvAdopters);
            Controls.Add(btnViewDetails);
            Controls.Add(btnRefresh);
            Controls.Add(btnBack);
        }

        private void LoadAdopters()
        {
            try
            {
                _adopters = _service.GetAllAdopters();
                DisplayAdopters(_adopters);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load adopters.\n\n" + ex.Message,
                    "Adopter Management",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void DisplayAdopters(List<Adopter> adopters)
        {
            dgvAdopters.Rows.Clear();

            foreach (Adopter adopter in adopters)
            {
                dgvAdopters.Rows.Add(
                    adopter.AdopterID,
                    adopter.FullName,
                    adopter.Phone,
                    adopter.Address,
                    adopter.PreferredAnimal,
                    adopter.ExperienceLevel);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim();

            List<Adopter> filtered = _adopters
                .Where(a =>
                    a.FullName.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    a.Phone.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    a.Address.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();

            DisplayAdopters(filtered);
        }

        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            if (dgvAdopters.CurrentRow == null)
            {
                MessageBox.Show("Please select an adopter first.");
                return;
            }

            int adopterID = Convert.ToInt32(
                dgvAdopters.CurrentRow.Cells["colAdopterID"].Value);

            Adopter adopter = _adopters.FirstOrDefault(
                a => a.AdopterID == adopterID);

            if (adopter == null)
                return;

            string details =
                "Adopter ID: " + adopter.AdopterID +
                "\nUser ID: " + adopter.UserID +
                "\nFull Name: " + adopter.FullName +
                "\nPhone: " + adopter.Phone +
                "\nAddress: " + adopter.Address +
                "\n\nPREFERENCES" +
                "\nPreferred Animal: " + adopter.PreferredAnimal +
                "\nPreferred Size: " + adopter.PreferredSize +
                "\n\nHOUSEHOLD" +
                "\nHome Type: " + adopter.HomeType +
                "\nHas Yard: " + (adopter.HasYard ? "Yes" : "No") +
                "\nFenced Yard: " + (adopter.HasFencedYard ? "Yes" : "No") +
                "\nHas Other Pets: " + (adopter.HasOtherPets ? "Yes" : "No") +
                "\nOther Pet Details: " + adopter.OtherPetDetails +
                "\nHas Children: " + (adopter.HasChildren ? "Yes" : "No") +
                "\nChildren Age Group: " + adopter.ChildrenAgeGroup +
                "\n\nLIFESTYLE" +
                "\nActivity Level: " + adopter.ActivityLevel +
                "\nExperience: " + adopter.ExperienceLevel;

            MessageBox.Show(
                details,
                "Adopter Details",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadAdopters();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
