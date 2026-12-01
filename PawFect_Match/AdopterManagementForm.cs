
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
        private Label lblAdopterCount;

        private readonly Color darkGreen = Color.FromArgb(35, 83, 61);
        private readonly Color lightGreen = Color.FromArgb(232, 243, 235);
        private readonly Color backgroundColor = Color.FromArgb(246, 248, 245);
        private readonly Color textColor = Color.FromArgb(45, 55, 48);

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
            Text = "PawFect Match - Adopter Management";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1150, 720);
            MinimumSize = new Size(950, 600);
            BackColor = backgroundColor;
            Font = new Font("Segoe UI", 10);

            // HEADER
            Panel header = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(1150, 125),
                BackColor = darkGreen,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            Label lblTitle = new Label
            {
                Text = "Adopter Management",
                Font = new Font("Segoe UI", 23, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(35, 22),
                AutoSize = true
            };

            Label lblSubtitle = new Label
            {
                Text = "Manage and view registered adopter profiles",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(220, 235, 224),
                Location = new Point(39, 72),
                AutoSize = true
            };

            header.Controls.Add(lblTitle);
            header.Controls.Add(lblSubtitle);

            // CONTENT PANEL
            Panel content = new Panel
            {
                Location = new Point(25, 145),
                Size = new Size(1080, 500),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                         AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.White,
                Padding = new Padding(20)
            };

            // SECTION TITLE
            Label lblSection = new Label
            {
                Text = "Registered Adopters",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = darkGreen,
                Location = new Point(20, 18),
                AutoSize = true
            };

            lblAdopterCount = new Label
            {
                Text = "0 adopters",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = darkGreen,
                BackColor = lightGreen,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(850, 20),
                Size = new Size(170, 30),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            // SEARCH
            Label lblSearch = new Label
            {
                Text = "Search by name, phone, or address",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = textColor,
                Location = new Point(22, 75),
                AutoSize = true
            };

            txtSearch = new TextBox
            {
                Location = new Point(22, 102),
                Size = new Size(400, 34),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle
            };

            txtSearch.TextChanged += txtSearch_TextChanged;

            // TABLE
            dgvAdopters = new DataGridView
            {
                Location = new Point(22, 155),
                Size = new Size(1030, 285),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                         AnchorStyles.Left | AnchorStyles.Right,

                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Color.FromArgb(230, 235, 230),
                EnableHeadersVisualStyles = false
            };

            dgvAdopters.ColumnHeadersDefaultCellStyle.BackColor = darkGreen;
            dgvAdopters.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvAdopters.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);
            dgvAdopters.ColumnHeadersDefaultCellStyle.SelectionBackColor = darkGreen;
            dgvAdopters.ColumnHeadersHeight = 42;

            dgvAdopters.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            dgvAdopters.DefaultCellStyle.ForeColor = textColor;
            dgvAdopters.DefaultCellStyle.BackColor = Color.White;
            dgvAdopters.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(207, 229, 211);
            dgvAdopters.DefaultCellStyle.SelectionForeColor = textColor;
            dgvAdopters.DefaultCellStyle.Padding = new Padding(5);

            dgvAdopters.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(246, 249, 246);

            dgvAdopters.RowTemplate.Height = 38;

            dgvAdopters.Columns.Add("colAdopterID", "ID");
            dgvAdopters.Columns.Add("colFullName", "Full Name");
            dgvAdopters.Columns.Add("colPhone", "Phone Number");
            dgvAdopters.Columns.Add("colAddress", "Address");
            dgvAdopters.Columns.Add("colPreferredAnimal", "Preferred Animal");
            dgvAdopters.Columns.Add("colExperience", "Experience");

            dgvAdopters.Columns["colAdopterID"].FillWeight = 45;
            dgvAdopters.Columns["colFullName"].FillWeight = 120;
            dgvAdopters.Columns["colPhone"].FillWeight = 95;
            dgvAdopters.Columns["colAddress"].FillWeight = 150;
            dgvAdopters.Columns["colPreferredAnimal"].FillWeight = 95;
            dgvAdopters.Columns["colExperience"].FillWeight = 85;

            // BUTTONS
            btnViewDetails = CreateButton(
                "View Details", darkGreen, Color.White,
                new Point(22, 455), new Size(145, 38));

            btnRefresh = CreateButton(
                "Refresh", lightGreen, darkGreen,
                new Point(180, 455), new Size(115, 38));

            btnBack = CreateButton(
                "Back", Color.FromArgb(235, 238, 235), textColor,
                new Point(937, 455), new Size(115, 38));

            btnViewDetails.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnRefresh.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

            btnViewDetails.Click += btnViewDetails_Click;
            btnRefresh.Click += btnRefresh_Click;
            btnBack.Click += btnBack_Click;

            content.Controls.Add(lblSection);
            content.Controls.Add(lblAdopterCount);
            content.Controls.Add(lblSearch);
            content.Controls.Add(txtSearch);
            content.Controls.Add(dgvAdopters);
            content.Controls.Add(btnViewDetails);
            content.Controls.Add(btnRefresh);
            content.Controls.Add(btnBack);

            Controls.Add(header);
            Controls.Add(content);
        }

        private Button CreateButton(
            string text, Color backColor, Color foreColor,
            Point location, Size size)
        {
            Button button = new Button
            {
                Text = text,
                Location = location,
                Size = size,
                BackColor = backColor,
                ForeColor = foreColor,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 0;
            return button;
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

            lblAdopterCount.Text =
                adopters.Count + (adopters.Count == 1 ? " adopter" : " adopters");
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim();

            List<Adopter> filtered = _adopters
                .Where(a =>
                    (a.FullName ?? "").IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (a.Phone ?? "").IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (a.Address ?? "").IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();

            DisplayAdopters(filtered);
        }

        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            if (dgvAdopters.CurrentRow == null ||
                dgvAdopters.CurrentRow.Cells["colAdopterID"].Value == null)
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
