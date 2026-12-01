
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using PawFect_Match.Helpers;
using PawFect_Match.Models;
using PawFect_Match.Repositories;
using PawFect_Match.Services;

namespace PawFect_Match
{
    public partial class Adopter_Dashboard : Form
    {
        private readonly AnimalService _animalService;
        private readonly AdopterRepository _adopterRepository;
        private readonly ApplicationRepository _applicationRepository;
        private readonly ApplicationService _applicationService;

        private Label lblAvailableCount;
        private Label lblApplicationsCount;
        private Label lblPendingCount;
        private Label lblApprovedCount;
        private Label lblDashboardStatus;
        private DataGridView dgvRecentAnimals;

        private readonly Color darkGreen = Color.FromArgb(35, 83, 61);
        private readonly Color lightGreen = Color.FromArgb(232, 243, 235);
        private readonly Color textColor = Color.FromArgb(45, 55, 48);

        public Adopter_Dashboard()
        {
            InitializeComponent();

            _animalService = new AnimalService();
            _adopterRepository = new AdopterRepository();
            _applicationRepository = new ApplicationRepository();
            _applicationService = new ApplicationService();

            bntMyApplications.Click += bntMyApplications_Click;
            bntProfile.Click += bntProfile_Click;
            bntAdoptionHistory.Click += bntAdoptionHistory_Click;
            bntLogOut.Click += bntLogOut_Click;

            SetupDynamicDashboard();
            LoadDashboardData();
        }

        private void SetupDynamicDashboard()
        {
            // Hide the old sample recommendations.
            flpRecommendedAnimals.Visible = false;
            flpRecommendedCat.Visible = false;
            lblRecommended.Visible = false;
            picDogMax.Visible = false;
            picCat.Visible = false;
            lblNameMax.Visible = false;
            lblAge2.Visible = false;
            lblHobbiesMax.Visible = false;
            lblMatchScoreMax.Visible = false;
            lblScoreMax.Visible = false;
            lblNameLuna.Visible = false;
            lblAgeLuna.Visible = false;
            lblHobbiesLuna.Visible = false;
            lblScoreMatchLuna.Visible = false;
            lblLunaScore.Visible = false;

            BackColor = Color.FromArgb(246, 248, 245);
            Text = "PawFect Match - Adopter Dashboard";
            MinimumSize = new Size(1050, 650);
            Size = new Size(1200, 760);
            StartPosition = FormStartPosition.CenterScreen;

            SetupSidebar();

            lblWelcome.Location = new Point(235, 18);
            lblWelcome.Font = new Font("Segoe UI", 21, FontStyle.Bold);
            lblWelcome.ForeColor = darkGreen;
            lblWelcome.Text = "Welcome!";

            Label lblOverview = new Label
            {
                Text = "Your Adoption Overview",
                Location = new Point(235, 85),
                AutoSize = true,
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = darkGreen
            };

            Controls.Add(lblOverview);

            Panel cardAvailable = CreateStatCard(
                "Available Animals", 235, Color.FromArgb(232, 243, 235));

            Panel cardApplications = CreateStatCard(
                "My Applications", 455, Color.FromArgb(235, 240, 250));

            Panel cardPending = CreateStatCard(
                "Pending Review", 675, Color.FromArgb(250, 244, 226));

            Panel cardApproved = CreateStatCard(
                "Approved", 895, Color.FromArgb(239, 233, 249));

            lblAvailableCount = (Label)cardAvailable.Tag;
            lblApplicationsCount = (Label)cardApplications.Tag;
            lblPendingCount = (Label)cardPending.Tag;
            lblApprovedCount = (Label)cardApproved.Tag;

            Controls.AddRange(new Control[]
            {
                cardAvailable,
                cardApplications,
                cardPending,
                cardApproved
            });

            Label lblRecent = new Label
            {
                Text = "Recently Added Available Animals",
                Location = new Point(235, 240),
                AutoSize = true,
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = darkGreen
            };

            Label lblRecentSubtitle = new Label
            {
                Text = "View animal photos and your compatibility results",
                Location = new Point(238, 270),
                AutoSize = true,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray
            };

            Controls.Add(lblRecent);
            Controls.Add(lblRecentSubtitle);

            dgvRecentAnimals = new DataGridView
            {
                Location = new Point(235, 305),
                Size = new Size(925, 300),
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
                GridColor = Color.FromArgb(230, 235, 230),
                EnableHeadersVisualStyles = false
            };

            dgvRecentAnimals.ColumnHeadersDefaultCellStyle.BackColor = darkGreen;
            dgvRecentAnimals.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvRecentAnimals.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);
            dgvRecentAnimals.ColumnHeadersHeight = 40;

            dgvRecentAnimals.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            dgvRecentAnimals.DefaultCellStyle.ForeColor = textColor;
            dgvRecentAnimals.DefaultCellStyle.SelectionBackColor = lightGreen;
            dgvRecentAnimals.DefaultCellStyle.SelectionForeColor = textColor;
            dgvRecentAnimals.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(246, 249, 246);
            dgvRecentAnimals.RowTemplate.Height = 82;

            DataGridViewImageColumn photoColumn =
                new DataGridViewImageColumn
                {
                    Name = "Photo",
                    HeaderText = "Photo",
                    ImageLayout = DataGridViewImageCellLayout.Zoom,
                    FillWeight = 17
                };

            dgvRecentAnimals.Columns.Add(photoColumn);
            dgvRecentAnimals.Columns.Add("AnimalName", "Animal Name");
            dgvRecentAnimals.Columns.Add("Species", "Species");
            dgvRecentAnimals.Columns.Add("Breed", "Breed");
            dgvRecentAnimals.Columns.Add("Age", "Age");
            dgvRecentAnimals.Columns.Add("Size", "Size");
            dgvRecentAnimals.Columns.Add("Compatibility", "Your Match");

            dgvRecentAnimals.Columns["AnimalName"].FillWeight = 20;
            dgvRecentAnimals.Columns["Species"].FillWeight = 12;
            dgvRecentAnimals.Columns["Breed"].FillWeight = 18;
            dgvRecentAnimals.Columns["Age"].FillWeight = 8;
            dgvRecentAnimals.Columns["Size"].FillWeight = 10;
            dgvRecentAnimals.Columns["Compatibility"].FillWeight = 20;

            Controls.Add(dgvRecentAnimals);

            lblDashboardStatus = new Label
            {
                Location = new Point(235, 615),
                Size = new Size(925, 35),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left |
                         AnchorStyles.Right,
                Font = new Font("Segoe UI", 9),
                ForeColor = darkGreen
            };

            Controls.Add(lblDashboardStatus);

            Button btnRefresh = new Button
            {
                Text = "Refresh",
                Location = new Point(1045, 18),
                Size = new Size(115, 38),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = lightGreen,
                ForeColor = darkGreen,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(210, 231, 215);
            btnRefresh.Click += (s, e) => LoadDashboardData();

            Controls.Add(btnRefresh);
        }

        private void SetupSidebar()
        {
            panel1.BackColor = darkGreen;
            panel1.Location = new Point(12, 9);
            panel1.Size = new Size(205, 720);
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                            AnchorStyles.Left;

            lblPawfect.ForeColor = Color.White;
            lblPawfect.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblPawfect.Location = new Point(30, 85);

            picLogo.Location = new Point(32, 16);
            picLogo.Size = new Size(125, 62);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;

            StyleSidebarButton(bntProfile, "My Profile", 155);
            StyleSidebarButton(bntBrowse, "Browse Animals", 220);
            StyleSidebarButton(bntMyApplications, "My Applications", 285);
            StyleSidebarButton(bntAdoptionHistory, "Adoption History", 350);

            bntLogOut.Location = new Point(12, 650);
            bntLogOut.Size = new Size(180, 44);
            bntLogOut.Anchor = AnchorStyles.Bottom |
                               AnchorStyles.Left | AnchorStyles.Right;
            bntLogOut.BackColor = Color.FromArgb(180, 75, 65);
            bntLogOut.ForeColor = Color.White;
            bntLogOut.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            bntLogOut.FlatStyle = FlatStyle.Flat;
            bntLogOut.FlatAppearance.BorderSize = 0;
            bntLogOut.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(150, 55, 48);
            bntLogOut.Cursor = Cursors.Hand;
            bntLogOut.Text = "Log Out";
        }

        private void StyleSidebarButton(
            Button button, string caption, int top)
        {
            button.Text = caption;
            button.Location = new Point(12, top);
            button.Size = new Size(180, 46);
            button.Anchor = AnchorStyles.Top |
                            AnchorStyles.Left | AnchorStyles.Right;
            button.BackColor = Color.FromArgb(49, 103, 76);
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(75, 130, 96);
            button.Cursor = Cursors.Hand;
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Padding = new Padding(12, 0, 0, 0);
        }

        private Panel CreateStatCard(
            string title, int left, Color cardColor)
        {
            Panel card = new Panel
            {
                Location = new Point(left, 125),
                Size = new Size(205, 95),
                BackColor = cardColor
            };

            Label lblTitle = new Label
            {
                Text = title,
                Location = new Point(13, 12),
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = textColor
            };

            Label lblValue = new Label
            {
                Text = "0",
                Location = new Point(13, 38),
                AutoSize = true,
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = darkGreen
            };

            card.Controls.Add(lblTitle);
            card.Controls.Add(lblValue);
            card.Tag = lblValue;

            return card;
        }

        private void LoadDashboardData()
        {
            try
            {
                if (!SessionContext.IsAdopter)
                {
                    lblDashboardStatus.Text =
                        "Please log in using an adopter account.";
                    return;
                }

                int userID = SessionContext.CurrentUser.UserID;

                Adopter adopter =
                    _adopterRepository.GetAdopterByUserID(userID);

                List<Animal> animals =
                    _animalService.GetAvailableAnimals();

                lblAvailableCount.Text = animals.Count.ToString();

                if (adopter == null)
                {
                    lblWelcome.Text = "Welcome!";
                    lblApplicationsCount.Text = "0";
                    lblPendingCount.Text = "0";
                    lblApprovedCount.Text = "0";
                    dgvRecentAnimals.Rows.Clear();

                    lblDashboardStatus.Text =
                        "Your adopter profile has not been found.";
                    return;
                }

                lblWelcome.Text = "Welcome, " + adopter.FullName + "!";

                List<AdoptionApplication> applications =
                    _applicationRepository.GetApplicationsByAdopter(
                        adopter.AdopterID);

                int pending = applications.Count(a =>
                    a.Status == ApplicationStatus.Submitted ||
                    a.Status == ApplicationStatus.UnderReview);

                int approved = applications.Count(a =>
                    a.Status == ApplicationStatus.Approved);

                lblApplicationsCount.Text = applications.Count.ToString();
                lblPendingCount.Text = pending.ToString();
                lblApprovedCount.Text = approved.ToString();

                dgvRecentAnimals.Rows.Clear();

                foreach (Animal animal in animals
                    .OrderByDescending(a => a.CreatedAt)
                    .Take(5))
                {
                    string matchText = GetCompatibilityText(
                        animal, applications);

                    Image animalImage = GetAnimalImage(animal);

                    if (animalImage == null)
                        animalImage = CreatePlaceholderImage();

                    dgvRecentAnimals.Rows.Add(
                        animalImage,
                        animal.Name,
                        animal.Species,
                        string.IsNullOrWhiteSpace(animal.Breed)
                            ? "Not specified"
                            : animal.Breed,
                        animal.Age,
                        animal.Size,
                        matchText
                    );
                }

                lblDashboardStatus.Text =
                    "Dashboard information successfully updated.";

                lblDashboardStatus.ForeColor = darkGreen;
            }
            catch (Exception ex)
            {
                lblDashboardStatus.Text =
                    "Unable to load dashboard: " + ex.Message;

                lblDashboardStatus.ForeColor = Color.Firebrick;
            }
        }

        private string GetCompatibilityText(
            Animal animal,
            List<AdoptionApplication> applications)
        {
            AdoptionApplication existingApplication = applications
                .Where(a => a.AnimalID == animal.AnimalID)
                .OrderByDescending(a => a.SubmittedAt)
                .FirstOrDefault();

            if (existingApplication == null)
                return "Apply to calculate";

            try
            {
                CompatibilityResult result =
                    _applicationService.GetCompatibilityResult(
                        existingApplication.ApplicationID);

                if (result == null || !result.SafetyPassed)
                    return "Needs review";

                return result.TotalScore.ToString("0") + "%";
            }
            catch
            {
                return "Pending";
            }
        }

        private Image GetAnimalImage(Animal animal)
        {
            try
            {
                string photoPath = animal.PhotoPath ?? "";

                List<string> possiblePaths = new List<string>();

                if (!string.IsNullOrWhiteSpace(photoPath))
                {
                    if (Path.IsPathRooted(photoPath))
                        possiblePaths.Add(photoPath);

                    possiblePaths.Add(
                        Path.Combine(AppContext.BaseDirectory, photoPath));

                    possiblePaths.Add(
                        Path.Combine(
                            AppContext.BaseDirectory,
                            "AnimalPhotos",
                            Path.GetFileName(photoPath)));
                }

                possiblePaths.Add(
                    Path.Combine(
                        AppContext.BaseDirectory,
                        "AnimalPhotos",
                        animal.Name + ".jpg"));

                foreach (string path in possiblePaths)
                {
                    if (File.Exists(path))
                    {
                        using (Image original = Image.FromFile(path))
                        {
                            return new Bitmap(original);
                        }
                    }
                }
            }
            catch
            {
                // Use the placeholder if the photo cannot be loaded.
            }

            return null;
        }

        private Image CreatePlaceholderImage()
        {
            Bitmap bitmap = new Bitmap(100, 75);

            using (Graphics graphics = Graphics.FromImage(bitmap))
            using (SolidBrush brush =
                new SolidBrush(Color.FromArgb(235, 237, 228)))
            using (Font font = new Font("Segoe UI", 8))
            using (SolidBrush textBrush = new SolidBrush(Color.Gray))
            {
                graphics.FillRectangle(brush, 0, 0, 100, 75);

                string text = "No Photo";
                SizeF size = graphics.MeasureString(text, font);

                graphics.DrawString(
                    text,
                    font,
                    textBrush,
                    (100 - size.Width) / 2,
                    (75 - size.Height) / 2);
            }

            return bitmap;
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
                    LoadDashboardData();
                }
            };

            Hide();
            childForm.Show();
        }

        private void bntBrowse_Click(object sender, EventArgs e)
        {
            OpenChildForm(new AnimalBrowseForm());
        }

        private void bntMyApplications_Click(object sender, EventArgs e)
        {
            OpenChildForm(new MyApplicationForm());
        }

        private void bntProfile_Click(object sender, EventArgs e)
        {
            OpenChildForm(new AdopterProfileForm());
        }

        private void bntAdoptionHistory_Click(object sender, EventArgs e)
        {
            OpenChildForm(new AdoptionHistoryForm());
        }

        private void bntLogOut_Click(object sender, EventArgs e)
        {
            SessionContext.Logout();
            Application.Restart();
        }

        private void flpRecommendedAnimals_Paint(
            object sender, PaintEventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void lblMatchScoreMax_Click(
            object sender, EventArgs e)
        {
        }

        private void lblNameMax_Click(object sender, EventArgs e)
        {
        }
    }
}
