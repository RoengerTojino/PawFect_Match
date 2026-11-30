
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

        public Animal_Management()
        {
            InitializeComponent();

            _animalService = new AnimalService();
            _animals = new List<Animal>();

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

            cmbTraining.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTemperement.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSpeciesAnimal.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSize.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbActivity.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSpecies.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;

            if (cmbSpecies.Items.Count > 0)
                cmbSpecies.SelectedIndex = 0;

            if (cmbStatus.Items.Count > 0)
                cmbStatus.SelectedIndex = 0;

            if (cmbSpeciesAnimal.Items.Count > 0)
                cmbSpeciesAnimal.SelectedIndex = 0;

            // ANIMAL MANAGEMENT EVENTS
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

            // SIDEBAR EVENTS
            bntDashboard.Click += bntDashboard_Click;
            bntAnimal.Click += bntAnimal_Click;
            bntMedicals.Click += bntMedicals_Click;
            bntAdopters.Click += bntAdopters_Click;
            bntApplications.Click += bntApplications_Click;
            bntHistory.Click += bntHistory_Click;
            bntLogOut.Click += bntLogOut_Click;

            SpeciesAnimalChanged(null, EventArgs.Empty);
            ClearFields();
            LoadAnimals();
        }

        // SIDEBAR NAVIGATION
        private void OpenChildForm(Form childForm)
        {
            childForm.StartPosition = FormStartPosition.CenterScreen;

            childForm.FormClosed += (s, e) =>
            {
                this.Show();
                this.BringToFront();
                LoadAnimals();
            };

            this.Hide();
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

        // LOAD ALL ANIMALS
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

        // DISPLAY ANIMALS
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
                    animal.Status
                );
            }
        }

        // SEARCH AND FILTER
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
                        animal.Species, species,
                        StringComparison.OrdinalIgnoreCase);

                bool matchesStatus;

                if (status.Equals("All", StringComparison.OrdinalIgnoreCase))
                {
                    matchesStatus = true;
                }
                else if (status.Equals(
                    "Archived", StringComparison.OrdinalIgnoreCase))
                {
                    matchesStatus = animal.IsArchived;
                }
                else
                {
                    matchesStatus =
                        !animal.IsArchived &&
                        string.Equals(
                            animal.Status, status,
                            StringComparison.OrdinalIgnoreCase);
                }

                return matchesSearch && matchesSpecies && matchesStatus;
            }).ToList();

            DisplayAnimals(filtered);
        }

        // SHOW DOG OR CAT FIELDS
        private void SpeciesAnimalChanged(object sender, EventArgs e)
        {
            bool isDog = cmbSpeciesAnimal.Text == "Dog";
            bool isCat = cmbSpeciesAnimal.Text == "Cat";

            pnlDogFields.Visible = isDog;
            pnlCatsField.Visible = isCat;
        }

        // SELECT ANIMAL
        private void dgvAnimals_CellClick(
            object sender, DataGridViewCellEventArgs e)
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
                        animal.Status, "Available",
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

        // ADD ANIMAL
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

        // UPDATE ANIMAL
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

        // ARCHIVE ANIMAL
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

        // VALIDATE FORM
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

        // CREATE DOG OR CAT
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

        // SAVE PHOTO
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

        // LOAD PHOTO PREVIEW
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

        // CLEAR PHOTO PREVIEW
        private void ClearPhotoPreview()
        {
            Image oldImage = picLuna.Image;
            picLuna.Image = null;
            oldImage?.Dispose();
        }

        // BROWSE PHOTO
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

        // CLEAR BUTTON
        private void bntClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        // CLEAR FORM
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

        // REFRESH
        private void bntRefresh_Click(object sender, EventArgs e)
        {
            LoadAnimals();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
        }
    }
}
