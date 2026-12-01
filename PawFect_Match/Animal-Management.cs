
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using PawFect_Match.Models;
using PawFect_Match.Services;
using PawFect_Match.Helpers;

namespace PawFect_Match
{
    public partial class Animal_Management : Form
    {
        private readonly AnimalService _animalService;
        private List<Animal> _animals;
        private int _selectedAnimalID = 0;

        private readonly Color darkGreen = Color.FromArgb(31, 78, 55);
        private readonly Color mediumGreen = Color.FromArgb(54, 112, 77);
        private readonly Color lightGreen = Color.FromArgb(226, 240, 226);
        private readonly Color cream = Color.FromArgb(248, 247, 239);
        private readonly Color textColor = Color.FromArgb(43, 55, 46);

        public Animal_Management()
        {
            InitializeComponent();

            _animalService = new AnimalService();
            _animals = new List<Animal>();

            SetupLayout();
            SetupDropdowns();
            SetupEvents();
            StyleControls();

            SpeciesAnimalChanged(null, EventArgs.Empty);
            ClearFields();
            LoadAnimals();
        }

        // =========================
        // DESIGN AND LAYOUT
        // =========================

        private void SetupLayout()
        {
            Text = "Pawfect Match | Animal Management";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1450, 960);
            MinimumSize = new Size(1200, 850);
            BackColor = cream;
            Font = new Font("Segoe UI", 9F);

            // SIDEBAR
            pnlSidebar.Location = new Point(15, 15);
            pnlSidebar.Size = new Size(205, 925);
            pnlSidebar.BackColor = darkGreen;
            pnlSidebar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;

            picLogo.Location = new Point(35, 15);
            picLogo.Size = new Size(135, 85);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;

            lblTitle.Text = "PAWFECT MATCH";
            lblTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(40, 105);
            lblTitle.BackColor = darkGreen;

            StyleSidebarButton(bntDashboard, "Dashboard", 175);
            StyleSidebarButton(bntAnimal, "Manage Animals", 235);
            StyleSidebarButton(bntMedicals, "Medical Records", 295);
            StyleSidebarButton(bntAdopters, "Adopters", 355);
            StyleSidebarButton(bntApplications, "Applications", 415);
            StyleSidebarButton(bntHistory, "Adoption History", 475);

            bntAnimal.BackColor = Color.FromArgb(115, 166, 112);
            bntAnimal.ForeColor = Color.White;

            bntLogOut.Location = new Point(12, 850);
            bntLogOut.Size = new Size(181, 43);
            bntLogOut.BackColor = Color.FromArgb(178, 73, 61);
            bntLogOut.ForeColor = Color.White;
            bntLogOut.FlatStyle = FlatStyle.Flat;
            bntLogOut.FlatAppearance.BorderSize = 0;
            bntLogOut.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            bntLogOut.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            // MAIN HEADER
            bntTitle.Text = "Animal Management";
            bntTitle.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            bntTitle.ForeColor = darkGreen;
            bntTitle.Location = new Point(250, 20);
            bntTitle.Size = new Size(600, 45);

            lblSubTitle.Text = "Manage shelter animals, update records, and maintain animal profiles.";
            lblSubTitle.Font = new Font("Segoe UI", 9.5F);
            lblSubTitle.ForeColor = Color.Gray;
            lblSubTitle.Location = new Point(253, 68);
            lblSubTitle.Size = new Size(750, 25);

            bntRefresh.Text = "Refresh";
            bntRefresh.Location = new Point(1290, 30);
            bntRefresh.Size = new Size(125, 38);
            bntRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            // SEARCH AND FILTERS
            lblSearch.Text = "Search";
            Place(lblSearch, 253, 120, 70, 25);

            Place(txtSearch, 315, 116, 240, 34);

            lblSpecies.Text = "Species";
            Place(lblSpecies, 585, 120, 65, 25);

            Place(cmbSpecies, 650, 116, 170, 34);

            lblStatus.Text = "Status";
            Place(lblStatus, 850, 120, 60, 25);

            Place(cmbStatus, 910, 116, 180, 34);

            // ANIMAL TABLE
            Place(dgvAnimals, 250, 165, 1165, 265);
            dgvAnimals.Anchor =
                AnchorStyles.Top | AnchorStyles.Left |
                AnchorStyles.Right;

            // FORM SECTION HEADERS
            lblName.Text = "Animal Information";
            lblName.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblName.ForeColor = darkGreen;
            Place(lblName, 255, 455, 350, 30);

            lblDescription.Text = "Additional Information";
            lblDescription.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblDescription.ForeColor = darkGreen;
            Place(lblDescription, 650, 455, 350, 30);

            lblPhoto.Text = "Animal Photo";
            lblPhoto.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblPhoto.ForeColor = darkGreen;
            Place(lblPhoto, 1050, 455, 300, 30);

            // LEFT COLUMN
            Place(lblSpeciesAnimal, 255, 505, 105, 25);
            Place(cmbSpeciesAnimal, 365, 500, 235, 34);

            Place(lblBreed, 255, 550, 105, 25);
            Place(txtBreed, 365, 545, 235, 34);

            Place(lblAge, 255, 595, 105, 25);
            Place(numAge, 365, 590, 235, 34);

            Place(lblGender, 255, 640, 105, 25);
            Place(cmbGender, 365, 635, 235, 34);

            Place(lblSize, 255, 685, 105, 25);
            Place(cmbSize, 365, 680, 235, 34);

            Place(lblActivity, 255, 730, 105, 25);
            Place(cmbActivity, 365, 725, 235, 34);

            // CENTER COLUMN
            Place(lblDescription, 650, 455, 350, 30);
            Place(rtbDescription, 650, 500, 365, 115);

            pnlDogFields.Location = new Point(650, 635);
            pnlDogFields.Size = new Size(365, 90);
            pnlDogFields.BackColor = lightGreen;

            lblTraining.Location = new Point(12, 8);
            lblTraining.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            cmbTraining.Location = new Point(12, 37);
            cmbTraining.Size = new Size(335, 30);

            pnlCatsField.Location = new Point(650, 635);
            pnlCatsField.Size = new Size(365, 150);
            pnlCatsField.BackColor = lightGreen;

            lblCat.Location = new Point(12, 8);
            lblCat.Text = "Cat Temperament";
            lblCat.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            cmbTemperement.Location = new Point(12, 35);
            cmbTemperement.Size = new Size(335, 30);

            lblIndoor.Location = new Point(12, 82);
            lblIndoor.Text = "Indoor Preference";
            lblIndoor.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            chkIndoor.Location = new Point(12, 108);

            // RIGHT COLUMN
            lblPhoto.Text = "Animal Photo";
            Place(lblPhoto, 1050, 455, 300, 30);

            txtPhoto.Location = new Point(1050, 500);
            txtPhoto.Size = new Size(245, 34);
            txtPhoto.ReadOnly = true;

            bntBrowse.Text = "Browse";
            bntBrowse.Location = new Point(1300, 500);
            bntBrowse.Size = new Size(115, 34);

            picLuna.Location = new Point(1050, 550);
            picLuna.Size = new Size(365, 225);
            picLuna.SizeMode = PictureBoxSizeMode.Zoom;
            picLuna.BackColor = Color.White;
            picLuna.BorderStyle = BorderStyle.FixedSingle;

            // ACTION BUTTONS
            bntAdd.Text = "Add Animal";
            bntUpdate.Text = "Update";
            btnArchive.Text = "Archive";
            bntClear.Text = "Clear";

            Place(bntAdd, 650, 825, 155, 42);
            Place(bntUpdate, 815, 825, 155, 42);
            Place(btnArchive, 980, 825, 155, 42);
            Place(bntClear, 1145, 825, 155, 42);

            bntSave.Visible = false;

            // Hide unused controls from the old layout.
            // They are not removed because they belong to the Designer.
        }

        private void Place(Control control, int x, int y, int width, int height)
        {
            control.Location = new Point(x, y);
            control.Size = new Size(width, height);
        }

        private void StyleSidebarButton(Button button, string text, int y)
        {
            button.Text = text;
            button.Location = new Point(12, y);
            button.Size = new Size(181, 43);
            button.BackColor = lightGreen;
            button.ForeColor = darkGreen;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Padding = new Padding(15, 0, 0, 0);
        }

        private void StyleControls()
        {
            Color inputBackColor = Color.White;

            TextBox[] textBoxes = { txtSearch, txtName, txtBreed, txtPhoto };

            foreach (TextBox box in textBoxes)
            {
                box.Font = new Font("Segoe UI", 9F);
                box.BackColor = inputBackColor;
                box.ForeColor = textColor;
                box.BorderStyle = BorderStyle.FixedSingle;
            }

            ComboBox[] comboBoxes =
            {
                cmbSpecies, cmbStatus, cmbSpeciesAnimal,
                cmbGender, cmbSize, cmbActivity,
                cmbTraining, cmbTemperement
            };

            foreach (ComboBox combo in comboBoxes)
            {
                combo.Font = new Font("Segoe UI", 9F);
                combo.BackColor = Color.White;
                combo.ForeColor = textColor;
                combo.DropDownStyle = ComboBoxStyle.DropDownList;
            }

            numAge.Font = new Font("Segoe UI", 9F);
            numAge.BackColor = Color.White;

            rtbDescription.Font = new Font("Segoe UI", 9F);
            rtbDescription.BackColor = Color.White;
            rtbDescription.BorderStyle = BorderStyle.FixedSingle;

            StyleActionButton(bntAdd, mediumGreen);
            StyleActionButton(bntUpdate, darkGreen);
            StyleActionButton(btnArchive, Color.FromArgb(178, 73, 61));
            StyleActionButton(bntClear, Color.FromArgb(105, 112, 105));
            StyleActionButton(bntRefresh, darkGreen);
            StyleActionButton(bntBrowse, mediumGreen);

            dgvAnimals.BackgroundColor = Color.White;
            dgvAnimals.BorderStyle = BorderStyle.None;
            dgvAnimals.GridColor = Color.FromArgb(230, 233, 228);
            dgvAnimals.EnableHeadersVisualStyles = false;
            dgvAnimals.ColumnHeadersDefaultCellStyle.BackColor = darkGreen;
            dgvAnimals.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvAnimals.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvAnimals.DefaultCellStyle.Font =
                new Font("Segoe UI", 9F);
            dgvAnimals.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(205, 229, 204);
            dgvAnimals.DefaultCellStyle.SelectionForeColor = textColor;
            dgvAnimals.RowTemplate.Height = 34;
            dgvAnimals.ColumnHeadersHeight = 38;
            dgvAnimals.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAnimals.MultiSelect = false;
            dgvAnimals.ReadOnly = true;
            dgvAnimals.AllowUserToAddRows = false;
            dgvAnimals.AllowUserToDeleteRows = false;
            dgvAnimals.RowHeadersVisible = false;
            dgvAnimals.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvAnimals.Columns["AnimalID"].FillWeight = 45;
            dgvAnimals.Columns["AnimalName"].FillWeight = 100;
            dgvAnimals.Columns["Species"].FillWeight = 75;
            dgvAnimals.Columns["Breed"].FillWeight = 100;
            dgvAnimals.Columns["Age"].FillWeight = 45;
            dgvAnimals.Columns["Gender"].FillWeight = 70;
            dgvAnimals.Columns["Size"].FillWeight = 65;
            dgvAnimals.Columns["Status"].FillWeight = 85;
        }

        private void StyleActionButton(Button button, Color color)
        {
            button.BackColor = color;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
        }

        // =========================
        // DROPDOWNS AND EVENTS
        // =========================

        private void SetupDropdowns()
        {
            cmbTraining.Items.Clear();
            cmbTraining.Items.AddRange(new object[]
            {
                "Not Trained",
                "Basic Trained",
                "Trained",
                "In Training"
            });

            cmbTemperement.Items.Clear();
            cmbTemperement.Items.AddRange(new object[]
            {
                "Calm",
                "Friendly",
                "Playful",
                "Independent",
                "Shy",
                "Affectionate",
                "Energetic"
            });

            cmbSpecies.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSpeciesAnimal.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSize.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbActivity.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTraining.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTemperement.DropDownStyle = ComboBoxStyle.DropDownList;

            if (cmbSpecies.Items.Count > 0)
                cmbSpecies.SelectedIndex = 0;

            if (cmbStatus.Items.Count > 0)
                cmbStatus.SelectedIndex = 0;

            if (cmbSpeciesAnimal.Items.Count > 0)
                cmbSpeciesAnimal.SelectedIndex = 0;
        }

        private void SetupEvents()
        {
            bntRefresh.Click += bntRefresh_Click;
            bntAdd.Click += bntAdd_Click;
            bntUpdate.Click += bntUpdate_Click;
            bntClear.Click += bntClear_Click;
            bntBrowse.Click += bntBrowse_Click;
            btnArchive.Click += btnArchive_Click;

            txtSearch.TextChanged += FilterAnimals;
            cmbSpecies.SelectedIndexChanged += FilterAnimals;
            cmbStatus.SelectedIndexChanged += FilterAnimals;
            cmbSpeciesAnimal.SelectedIndexChanged += SpeciesAnimalChanged;

            dgvAnimals.CellClick += dgvAnimals_CellClick;

            bntDashboard.Click += bntDashboard_Click;
            bntAnimal.Click += bntAnimal_Click;
            bntMedicals.Click += bntMedicals_Click;
            bntAdopters.Click += bntAdopters_Click;
            bntApplications.Click += bntApplications_Click;
            bntHistory.Click += bntHistory_Click;
            bntLogOut.Click += bntLogOut_Click;
        }

        // =========================
        // SIDEBAR NAVIGATION
        // =========================

        private void OpenChildForm(Form childForm)
        {
            childForm.StartPosition = FormStartPosition.CenterScreen;

            childForm.FormClosed += (s, e) =>
            {
                Show();
                BringToFront();
                LoadAnimals();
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
                    Hide();
                    return;
                }
            }

            MessageBox.Show("Admin Dashboard could not be found.");
        }

        private void bntAnimal_Click(object sender, EventArgs e)
        {
            LoadAnimals();
        }

        private void bntMedicals_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Medical_records());
        }

        private void bntAdopters_Click(object sender, EventArgs e)
        {
            OpenChildForm(new AdopterManagementForm());
        }

        private void bntApplications_Click(object sender, EventArgs e)
        {
            OpenChildForm(new ApplicationManagementForm());
        }

        private void bntHistory_Click(object sender, EventArgs e)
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
            Application.Restart();
        }

        // =========================
        // LOAD AND DISPLAY ANIMALS
        // =========================

        private void LoadAnimals()
        {
            try
            {
                _animals = _animalService.GetAllAnimals();
                FilterAnimals(null, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Unable to Load Animals",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void DisplayAnimals(List<Animal> animals)
        {
            dgvAnimals.Rows.Clear();

            foreach (Animal animal in animals)
            {
                dgvAnimals.Rows.Add(
                    animal.AnimalID,
                    animal.Name,
                    animal.Species,
                    animal.Breed,
                    animal.Age,
                    animal.Gender,
                    animal.Size,
                    animal.IsArchived ? "Archived" : animal.Status
                );
            }
        }

        // =========================
        // SEARCH AND FILTER
        // =========================

        private void FilterAnimals(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim();
            string species = cmbSpecies.Text;
            string status = cmbStatus.Text;

            var filtered = _animals.Where(animal =>
            {
                bool matchesSearch =
                    string.IsNullOrEmpty(search) ||
                    (animal.Name ?? "").IndexOf(
                        search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (animal.Breed ?? "").IndexOf(
                        search, StringComparison.OrdinalIgnoreCase) >= 0;

                bool matchesSpecies =
                    string.IsNullOrEmpty(species) ||
                    species.Equals("All", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(
                        animal.Species,
                        species,
                        StringComparison.OrdinalIgnoreCase);

                bool matchesStatus;

                if (status.Equals("All", StringComparison.OrdinalIgnoreCase))
                {
                    matchesStatus = true;
                }
                else if (status.Equals("Archived", StringComparison.OrdinalIgnoreCase))
                {
                    matchesStatus = animal.IsArchived;
                }
                else
                {
                    matchesStatus =
                        !animal.IsArchived &&
                        string.Equals(
                            animal.Status,
                            status,
                            StringComparison.OrdinalIgnoreCase);
                }

                return matchesSearch && matchesSpecies && matchesStatus;
            }).ToList();

            DisplayAnimals(filtered);
        }

        // =========================
        // DOG AND CAT FIELDS
        // =========================

        private void SpeciesAnimalChanged(object sender, EventArgs e)
        {
            bool isDog = cmbSpeciesAnimal.Text == "Dog";
            bool isCat = cmbSpeciesAnimal.Text == "Cat";

            pnlDogFields.Visible = isDog;
            pnlCatsField.Visible = isCat;
        }

        // =========================
        // SELECT ANIMAL
        // =========================

        private void dgvAnimals_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            try
            {
                int animalID = Convert.ToInt32(
                    dgvAnimals.Rows[e.RowIndex]
                        .Cells["AnimalID"].Value);

                Animal animal =
                    _animalService.GetAnimalByIDForManagement(animalID);

                if (animal == null)
                    return;

                _selectedAnimalID = animalID;

                bool canModify =
                    !animal.IsArchived &&
                    string.Equals(
                        animal.Status,
                        "Available",
                        StringComparison.OrdinalIgnoreCase);

                bntUpdate.Enabled = canModify;
                btnArchive.Enabled = canModify;

                txtName.Text = animal.Name;
                txtBreed.Text = animal.Breed;

                numAge.Value = Math.Min(
                    numAge.Maximum,
                    Math.Max(numAge.Minimum, animal.Age));

                cmbSpeciesAnimal.Text = animal.Species;
                cmbGender.Text = animal.Gender;
                cmbSize.Text = animal.Size;
                cmbActivity.Text = animal.ActivityLevel;

                rtbDescription.Text = animal.Description ?? "";
                txtPhoto.Text = animal.PhotoPath ?? "";

                if (animal is Dog dog)
                {
                    cmbTraining.Text = dog.TrainingStatus;
                    cmbTemperement.SelectedIndex = -1;
                    chkIndoor.Checked = false;
                }
                else if (animal is Cat cat)
                {
                    cmbTemperement.Text = cat.Temperament;
                    chkIndoor.Checked = cat.IndoorPreference == true;
                    cmbTraining.SelectedIndex = -1;
                }

                SpeciesAnimalChanged(null, EventArgs.Empty);
                LoadPhotoPreview(animal.PhotoPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Unable to Load Animal",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================
        // ADD ANIMAL
        // =========================

        private void bntAdd_Click(object sender, EventArgs e)
        {
            try
            {
                ValidateAnimalFields();

                Animal animal = CreateAnimalFromFields();
                animal.PhotoPath = SaveAnimalPhoto(txtPhoto.Text.Trim());

                int animalID = _animalService.RegisterAnimal(animal);

                MessageBox.Show(
                    "Animal added successfully! Animal ID: " + animalID,
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ClearFields();
                LoadAnimals();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Unable to Add Animal",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // =========================
        // UPDATE ANIMAL
        // =========================

        private void bntUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedAnimalID <= 0)
                    throw new InvalidOperationException(
                        "Please select an animal from the table first.");

                ValidateAnimalFields();

                Animal animal = CreateAnimalFromFields();
                animal.AnimalID = _selectedAnimalID;
                animal.PhotoPath = SaveAnimalPhoto(txtPhoto.Text.Trim());

                _animalService.UpdateAnimal(animal);

                MessageBox.Show(
                    "Animal information updated successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ClearFields();
                LoadAnimals();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Unable to Update Animal",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // =========================
        // ARCHIVE ANIMAL
        // =========================

        private void btnArchive_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedAnimalID <= 0)
                    throw new InvalidOperationException(
                        "Please select an animal from the table first.");

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to archive this animal?",
                    "Confirm Archive",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                _animalService.ArchiveAnimal(_selectedAnimalID);

                MessageBox.Show(
                    "Animal archived successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ClearFields();
                LoadAnimals();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Unable to Archive Animal",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // =========================
        // VALIDATION
        // =========================

        private void ValidateAnimalFields()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
                throw new ArgumentException("Animal name is required.");

            if (cmbSpeciesAnimal.SelectedIndex < 0)
                throw new ArgumentException("Please select a species.");

            if (cmbGender.SelectedIndex < 0)
                throw new ArgumentException("Please select a gender.");

            if (cmbSize.SelectedIndex < 0)
                throw new ArgumentException("Please select an animal size.");

            if (cmbActivity.SelectedIndex < 0)
                throw new ArgumentException("Please select an activity level.");
        }

        // =========================
        // CREATE DOG OR CAT
        // =========================

        private Animal CreateAnimalFromFields()
        {
            Animal animal;

            if (cmbSpeciesAnimal.Text == "Dog")
            {
                animal = new Dog
                {
                    TrainingStatus =
                        string.IsNullOrWhiteSpace(cmbTraining.Text)
                        ? null
                        : cmbTraining.Text
                };
            }
            else if (cmbSpeciesAnimal.Text == "Cat")
            {
                animal = new Cat
                {
                    Temperament =
                        string.IsNullOrWhiteSpace(cmbTemperement.Text)
                        ? null
                        : cmbTemperement.Text,

                    IndoorPreference = chkIndoor.Checked
                };
            }
            else
            {
                throw new ArgumentException(
                    "Please select a valid species.");
            }

            animal.Name = txtName.Text.Trim();
            animal.Breed = txtBreed.Text.Trim();
            animal.Age = (int)numAge.Value;
            animal.Gender = cmbGender.Text;
            animal.Size = cmbSize.Text;
            animal.ActivityLevel = cmbActivity.Text;
            animal.Description = rtbDescription.Text.Trim();

            return animal;
        }

        // =========================
        // PHOTO HANDLING
        // =========================

        private string SaveAnimalPhoto(string selectedPhotoPath)
        {
            if (string.IsNullOrWhiteSpace(selectedPhotoPath))
                return null;

            if (!File.Exists(selectedPhotoPath))
                throw new FileNotFoundException(
                    "The selected animal photo could not be found.");

            string photoFolder = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "PawFect_Match",
                "AnimalPhotos");

            Directory.CreateDirectory(photoFolder);

            string fullSelectedPath = Path.GetFullPath(selectedPhotoPath);
            string fullPhotoFolder = Path.GetFullPath(photoFolder)
                + Path.DirectorySeparatorChar;

            if (fullSelectedPath.StartsWith(
                fullPhotoFolder,
                StringComparison.OrdinalIgnoreCase))
                return fullSelectedPath;

            string extension = Path.GetExtension(selectedPhotoPath);
            string fileName = Guid.NewGuid().ToString() + extension;
            string destinationPath = Path.Combine(photoFolder, fileName);

            File.Copy(selectedPhotoPath, destinationPath, false);

            return destinationPath;
        }

        private void LoadPhotoPreview(string photoPath)
        {
            if (!string.IsNullOrWhiteSpace(photoPath) &&
                File.Exists(photoPath))
            {
                using (Image image = Image.FromFile(photoPath))
                {
                    Image oldImage = picLuna.Image;
                    picLuna.Image = new Bitmap(image);
                    oldImage?.Dispose();
                }

                picLuna.SizeMode = PictureBoxSizeMode.Zoom;
            }
            else
            {
                ClearPhotoPreview();
            }
        }

        private void ClearPhotoPreview()
        {
            Image oldImage = picLuna.Image;
            picLuna.Image = null;
            oldImage?.Dispose();
        }

        private void bntBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Select Animal Photo";
                dialog.Filter =
                    "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        txtPhoto.Text = dialog.FileName;
                        LoadPhotoPreview(dialog.FileName);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            ex.Message,
                            "Unable to Load Photo",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }
                }
            }
        }

        // =========================
        // CLEAR FORM
        // =========================

        private void bntClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            _selectedAnimalID = 0;

            txtName.Clear();
            txtBreed.Clear();
            numAge.Value = 0;

            if (cmbSpeciesAnimal.Items.Count > 0)
                cmbSpeciesAnimal.SelectedIndex = 0;

            cmbGender.SelectedIndex = -1;
            cmbSize.SelectedIndex = -1;
            cmbActivity.SelectedIndex = -1;
            cmbTraining.SelectedIndex = -1;
            cmbTemperement.SelectedIndex = -1;

            chkIndoor.Checked = false;

            rtbDescription.Clear();
            txtPhoto.Clear();

            bntUpdate.Enabled = false;
            btnArchive.Enabled = false;

            ClearPhotoPreview();
            SpeciesAnimalChanged(null, EventArgs.Empty);
        }

        // =========================
        // REFRESH
        // =========================

        private void bntRefresh_Click(object sender, EventArgs e)
        {
            LoadAnimals();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            ClearPhotoPreview();
            base.OnFormClosed(e);
        }
    }
}
