
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using PawFect_Match.Data;
using PawFect_Match.Helpers;

namespace PawFect_Match
{
    public partial class Admin_Dashboard : Form
    {
        private readonly Color darkGreen = Color.FromArgb(27, 65, 49);
        private readonly Color sidebarGreen = Color.FromArgb(24, 55, 42);
        private readonly Color accentGreen = Color.FromArgb(70, 145, 99);
        private readonly Color backgroundColor = Color.FromArgb(246, 248, 243);
        private readonly Color cardColor = Color.White;
        private readonly Color textColor = Color.FromArgb(42, 55, 47);
        private readonly Color mutedColor = Color.FromArgb(115, 130, 119);

        public Admin_Dashboard()
        {
            InitializeComponent();

            // Connect button events.
            bntAnimals.Click += bntAnimals_Click;
            bntMedicals.Click += bntMedicals_Click;
            bntApplications.Click += bntApplications_Click;
            bntAdopters.Click += bntAdopters_Click;
            bntLogOut.Click += bntLogOut_Click;
            bntRefresh.Click += bntRefresh_Click;
            bntDashboard.Click += bntDashboard_Click;

            // Adoption History is already connected in the Designer.
            // Do not connect it again here.

            if (SessionContext.CurrentUser != null)
            {
                lblWelcome.Text =
                    "Welcome back, " + SessionContext.CurrentUser.Username + "!";
            }

            SetupDashboardDesign();

            Resize += Admin_Dashboard_Resize;

            LoadDashboardData();
        }

        private void SetupDashboardDesign()
        {
            Text = "Pawfect Match | Admin Dashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1180, 760);
            MinimumSize = new Size(1000, 650);
            BackColor = backgroundColor;
            Font = new Font("Segoe UI", 9F);

            panel1.Visible = false;

            // Sidebar
            pnlSideBar.Dock = DockStyle.Left;
            pnlSideBar.Width = 220;
            pnlSideBar.BackColor = sidebarGreen;

            picLogo.Size = new Size(125, 75);
            picLogo.Location = new Point(47, 15);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;

            lblLogo.Text = "PAWFECT MATCH";
            lblLogo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.BackColor = sidebarGreen;
            lblLogo.AutoSize = false;
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            lblLogo.Location = new Point(15, 91);
            lblLogo.Size = new Size(190, 30);

            StyleSidebarButton(bntDashboard);
            StyleSidebarButton(bntAnimals);
            StyleSidebarButton(bntMedicals);
            StyleSidebarButton(bntAdopters);
            StyleSidebarButton(bntApplications);
            StyleSidebarButton(bntHistory);

            bntLogOut.FlatStyle = FlatStyle.Flat;
            bntLogOut.FlatAppearance.BorderSize = 0;
            bntLogOut.BackColor = Color.FromArgb(176, 75, 66);
            bntLogOut.ForeColor = Color.White;
            bntLogOut.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            bntLogOut.Cursor = Cursors.Hand;

            // Dashboard heading
            lblAdmin.Text = "Admin Dashboard";
            lblAdmin.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            lblAdmin.ForeColor = darkGreen;
            lblAdmin.AutoSize = true;

            lblWelcome.Font = new Font("Segoe UI", 10F);
            lblWelcome.ForeColor = mutedColor;
            lblWelcome.AutoSize = true;

            // Statistic cards
            StyleCard(pnlAnimalcards);
            StyleCard(pnlAvailable);
            StyleCard(pnlApplications);
            StyleCard(pnlAdopters);

            StyleCardTitle(lblTotalAnimals);
            StyleCardTitle(lblAvailableAnimals);
            StyleCardTitle(lblApplications);
            StyleCardTitle(lblCompletedAdoptions);

            StyleCardNumber(lblTotalAnimalCounts);
            StyleCardNumber(lblTotalAvailableAnimals);
            StyleCardNumber(lblTotalApplications);
            StyleCardNumber(lblTotalAdoptions);

            // Recent applications heading
            lblRecent.Text = "Recent Applications";
            lblRecent.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblRecent.ForeColor = darkGreen;
            lblRecent.AutoSize = true;

            // Refresh button
            bntRefresh.Text = "Refresh";
            bntRefresh.FlatStyle = FlatStyle.Flat;
            bntRefresh.FlatAppearance.BorderSize = 0;
            bntRefresh.BackColor = accentGreen;
            bntRefresh.ForeColor = Color.White;
            bntRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            bntRefresh.Cursor = Cursors.Hand;

            // Recent applications table
            dgvRecentApplications.BackgroundColor = Color.White;
            dgvRecentApplications.BorderStyle = BorderStyle.None;
            dgvRecentApplications.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRecentApplications.GridColor =
                Color.FromArgb(232, 237, 232);

            dgvRecentApplications.EnableHeadersVisualStyles = false;
            dgvRecentApplications.ColumnHeadersDefaultCellStyle.BackColor =
                darkGreen;
            dgvRecentApplications.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;
            dgvRecentApplications.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvRecentApplications.ColumnHeadersHeight = 42;

            dgvRecentApplications.DefaultCellStyle.Font =
                new Font("Segoe UI", 9F);
            dgvRecentApplications.DefaultCellStyle.ForeColor = textColor;
            dgvRecentApplications.DefaultCellStyle.BackColor = Color.White;
            dgvRecentApplications.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(218, 237, 222);
            dgvRecentApplications.DefaultCellStyle.SelectionForeColor =
                darkGreen;

            dgvRecentApplications.RowTemplate.Height = 36;
            dgvRecentApplications.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvRecentApplications.MultiSelect = false;
            dgvRecentApplications.ReadOnly = true;
            dgvRecentApplications.AllowUserToAddRows = false;
            dgvRecentApplications.AllowUserToDeleteRows = false;
            dgvRecentApplications.RowHeadersVisible = false;
            dgvRecentApplications.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            LayoutDashboard();
            SetActiveSidebarButton(bntDashboard);
        }

        private void StyleSidebarButton(Button button)
        {
            button.Size = new Size(190, 42);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = sidebarGreen;
            button.ForeColor = Color.FromArgb(225, 235, 226);
            button.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Padding = new Padding(18, 0, 0, 0);
            button.Cursor = Cursors.Hand;
        }

        private void StyleCard(Panel panel)
        {
            panel.BackColor = cardColor;
            panel.BorderStyle = BorderStyle.FixedSingle;
        }

        private void StyleCardTitle(Label label)
        {
            label.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label.ForeColor = mutedColor;
            label.AutoSize = false;
            label.TextAlign = ContentAlignment.MiddleCenter;
        }

        private void StyleCardNumber(Label label)
        {
            label.Font = new Font("Segoe UI", 27F, FontStyle.Bold);
            label.ForeColor = darkGreen;
            label.AutoSize = false;
            label.TextAlign = ContentAlignment.MiddleCenter;
        }

        private void Admin_Dashboard_Resize(object sender, EventArgs e)
        {
            LayoutDashboard();
        }

        private void LayoutDashboard()
        {
            if (pnlSideBar == null || lblAdmin == null)
                return;

            int contentLeft = 250;
            int rightMargin = 35;
            int contentWidth = ClientSize.Width - contentLeft - rightMargin;

            if (contentWidth < 600)
                contentWidth = 600;

            // Sidebar navigation positions
            int sidebarButtonX = 15;
            int sidebarButtonWidth = pnlSideBar.Width - 30;

            Button[] navigationButtons =
            {
                bntDashboard,
                bntAnimals,
                bntMedicals,
                bntAdopters,
                bntApplications,
                bntHistory
            };

            int navY = 145;

            foreach (Button button in navigationButtons)
            {
                button.Location = new Point(sidebarButtonX, navY);
                button.Size = new Size(sidebarButtonWidth, 42);
                navY += 55;
            }

            bntLogOut.Location = new Point(
                sidebarButtonX,
                ClientSize.Height - 65);

            bntLogOut.Size = new Size(sidebarButtonWidth, 42);

            // Heading
            lblAdmin.Location = new Point(contentLeft, 25);
            lblWelcome.Location = new Point(contentLeft, 68);

            bntRefresh.Location = new Point(
                ClientSize.Width - 125,
                35);

            bntRefresh.Size = new Size(90, 34);

            // Four statistic cards
            int gap = 18;
            int cardWidth = (contentWidth - (gap * 3)) / 4;
            int cardHeight = 125;
            int cardY = 130;

            Panel[] cards =
            {
                pnlAnimalcards,
                pnlAvailable,
                pnlApplications,
                pnlAdopters
            };

            Label[] titles =
            {
                lblTotalAnimals,
                lblAvailableAnimals,
                lblApplications,
                lblCompletedAdoptions
            };

            Label[] numbers =
            {
                lblTotalAnimalCounts,
                lblTotalAvailableAnimals,
                lblTotalApplications,
                lblTotalAdoptions
            };

            for (int i = 0; i < cards.Length; i++)
            {
                int x = contentLeft + (i * (cardWidth + gap));

                cards[i].Location = new Point(x, cardY);
                cards[i].Size = new Size(cardWidth, cardHeight);

                titles[i].Location = new Point(8, 20);
                titles[i].Size = new Size(cardWidth - 16, 28);

                numbers[i].Location = new Point(8, 55);
                numbers[i].Size = new Size(cardWidth - 16, 55);
            }

            // Recent applications section
            int tableY = 315;

            lblRecent.Location = new Point(contentLeft, tableY);

            dgvRecentApplications.Location = new Point(
                contentLeft,
                tableY + 35);

            dgvRecentApplications.Size = new Size(
                contentWidth,
                ClientSize.Height - tableY - 65);

            if (dgvRecentApplications.Height < 150)
                dgvRecentApplications.Height = 150;
        }

        private void SetActiveSidebarButton(Button activeButton)
        {
            Button[] buttons =
            {
                bntDashboard,
                bntAnimals,
                bntMedicals,
                bntAdopters,
                bntApplications,
                bntHistory
            };

            foreach (Button button in buttons)
            {
                button.BackColor = sidebarGreen;
                button.ForeColor = Color.FromArgb(225, 235, 226);
            }

            activeButton.BackColor = accentGreen;
            activeButton.ForeColor = Color.White;
        }

        private void LoadDashboardData()
        {
            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    lblTotalAnimalCounts.Text =
                        GetCount(connection, @"
                            SELECT COUNT(*)
                            FROM tbl_Animals
                            WHERE IsArchived = 0").ToString();

                    lblTotalAvailableAnimals.Text =
                        GetCount(connection, @"
                            SELECT COUNT(*)
                            FROM tbl_Animals
                            WHERE IsArchived = 0
                            AND Status = 'Available'").ToString();

                    lblTotalApplications.Text =
                        GetCount(connection, @"
                            SELECT COUNT(*)
                            FROM tbl_Applications
                            WHERE Status IN ('Submitted', 'UnderReview')"
                        ).ToString();

                    lblTotalAdoptions.Text =
                        GetCount(connection, @"
                            SELECT COUNT(*)
                            FROM tbl_AdoptionHistory").ToString();

                    LoadRecentApplications(connection);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load dashboard statistics.\n\n" +
                    ex.Message,
                    "Dashboard Loading Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private int GetCount(
            SqlConnection connection,
            string query)
        {
            using (SqlCommand command =
                new SqlCommand(query, connection))
            {
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        private void LoadRecentApplications(
            SqlConnection connection)
        {
            string query = @"
                SELECT TOP 5
                    app.ApplicationID AS [Application ID],
                    an.Name AS [Animal],
                    ad.FullName AS [Adopter],
                    app.Status AS [Status],
                    app.SubmittedAt AS [Date Submitted]
                FROM tbl_Applications app
                INNER JOIN tbl_Animals an
                    ON app.AnimalID = an.AnimalID
                INNER JOIN tbl_Adopters ad
                    ON app.AdopterID = ad.AdopterID
                ORDER BY app.SubmittedAt DESC";

            using (SqlDataAdapter adapter =
                new SqlDataAdapter(query, connection))
            {
                DataTable table = new DataTable();
                adapter.Fill(table);

                dgvRecentApplications.DataSource = table;

                dgvRecentApplications.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                dgvRecentApplications.ReadOnly = true;
                dgvRecentApplications.AllowUserToAddRows = false;
                dgvRecentApplications.AllowUserToDeleteRows = false;
                dgvRecentApplications.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;

                dgvRecentApplications.RowHeadersVisible = false;
            }
        }

        private void OpenChildForm(Form childForm)
        {
            childForm.StartPosition = FormStartPosition.CenterScreen;

            childForm.FormClosed += (s, e) =>
            {
                Show();
                BringToFront();
                LoadDashboardData();
            };

            Hide();
            childForm.Show();
        }

        private void bntDashboard_Click(object sender, EventArgs e)
        {
            SetActiveSidebarButton(bntDashboard);
            LoadDashboardData();
        }

        private void bntAnimals_Click(object sender, EventArgs e)
        {
            SetActiveSidebarButton(bntAnimals);
            OpenChildForm(new Animal_Management());
        }

        private void bntMedicals_Click(object sender, EventArgs e)
        {
            SetActiveSidebarButton(bntMedicals);
            OpenChildForm(new Medical_records());
        }

        private void bntApplications_Click(object sender, EventArgs e)
        {
            SetActiveSidebarButton(bntApplications);
            OpenChildForm(new ApplicationManagementForm());
        }

        private void bntHistory_Click(object sender, EventArgs e)
        {
            SetActiveSidebarButton(bntHistory);
            OpenChildForm(new AdoptionHistoryForm());
        }

        // Required because the Designer already references this handler.
        private void bntHistory_Click_1(object sender, EventArgs e)
        {
            bntHistory_Click(sender, e);
        }

        private void bntAdopters_Click(object sender, EventArgs e)
        {
            SetActiveSidebarButton(bntAdopters);
            OpenChildForm(new AdopterManagementForm());
        }

        private void bntLogOut_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                SessionContext.Logout();
                Application.Restart();
            }
        }

        private void bntRefresh_Click(object sender, EventArgs e)
        {
            LoadDashboardData();
        }

        private void pnlAnimalcards_Paint(
            object sender,
            PaintEventArgs e)
        {
        }
    }
}
