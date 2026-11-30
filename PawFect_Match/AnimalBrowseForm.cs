
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using PawFect_Match.Models;
using PawFect_Match.Services;

namespace PawFect_Match
{
    public partial class AnimalBrowseForm : Form
    {
        private readonly AnimalService _animalService;
        private List<Animal> _animals = new List<Animal>();

        private TextBox txtSearch;
        private ComboBox cmbSpecies;
        private FlowLayoutPanel flpAnimals;
        private Label lblCount;

        public AnimalBrowseForm()
        {
            InitializeComponent();

            _animalService = new AnimalService();

            BuildInterface();

            Load += AnimalBrowseForm_Load;
        }

        private void BuildInterface()
        {
            Text = "Browse Animals - PawFect Match";
            Size = new Size(1100, 750);
            MinimumSize = new Size(850, 600);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(248, 247, 240);

            Label lblTitle = new Label
            {
                Text = "Find Your Perfect Companion",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.FromArgb(48, 83, 62),
                Location = new Point(30, 25),
                AutoSize = true
            };

            Label lblSubtitle = new Label
            {
                Text = "Meet our lovely animals waiting for a forever home.",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.DimGray,
                Location = new Point(33, 70),
                AutoSize = true
            };

            txtSearch = new TextBox
            {
                Location = new Point(35, 120),
                Size = new Size(280, 32),
                Font = new Font("Segoe UI", 10),
                PlaceholderText = "Search by name or breed..."
            };

            cmbSpecies = new ComboBox
            {
                Location = new Point(335, 120),
                Size = new Size(150, 32),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cmbSpecies.Items.AddRange(new object[]
            {
                "All Animals",
                "Dog",
                "Cat"
            });

            cmbSpecies.SelectedIndex = 0;

            Button btnRefresh = new Button
            {
                Text = "Refresh",
                Location = new Point(505, 119),
                Size = new Size(100, 34),
                BackColor = Color.FromArgb(65, 110, 79),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += (s, e) => LoadAnimals();

            lblCount = new Label
            {
                Text = "Available Animals",
                Location = new Point(35, 175),
                AutoSize = true,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(48, 83, 62)
            };

            flpAnimals = new FlowLayoutPanel
            {
                Location = new Point(25, 210),
                Size = new Size(1030, 470),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                         AnchorStyles.Left | AnchorStyles.Right,
                AutoScroll = true,
                BackColor = Color.FromArgb(248, 247, 240),
                Padding = new Padding(5),
                WrapContents = true
            };

            txtSearch.TextChanged += (s, e) => ApplyFilters();
            cmbSpecies.SelectedIndexChanged += (s, e) => ApplyFilters();

            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(txtSearch);
            Controls.Add(cmbSpecies);
            Controls.Add(btnRefresh);
            Controls.Add(lblCount);
            Controls.Add(flpAnimals);
        }

        private void AnimalBrowseForm_Load(object sender, EventArgs e)
        {
            LoadAnimals();
        }

        private void LoadAnimals()
        {
            try
            {
                _animals = _animalService.GetAvailableAnimals();
                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load animals.\n\n" + ex.Message,
                    "Loading Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ApplyFilters()
        {
            if (flpAnimals == null)
                return;

            string search = txtSearch.Text.Trim();
            string species = cmbSpecies.SelectedItem?.ToString()
                             ?? "All Animals";

            var filteredAnimals = _animals.Where(animal =>
            {
                bool matchesSpecies =
                    species == "All Animals" ||
                    string.Equals(
                        animal.Species,
                        species,
                        StringComparison.OrdinalIgnoreCase);

                bool matchesSearch =
                    (animal.Name ?? "").Contains(
                        search,
                        StringComparison.OrdinalIgnoreCase) ||
                    (animal.Breed ?? "").Contains(
                        search,
                        StringComparison.OrdinalIgnoreCase);

                return matchesSpecies && matchesSearch;
            }).ToList();

            flpAnimals.Controls.Clear();

            lblCount.Text =
                $"Available Animals ({filteredAnimals.Count})";

            if (filteredAnimals.Count == 0)
            {
                Label lblEmpty = new Label
                {
                    Text = "No animals found.",
                    Font = new Font("Segoe UI", 13),
                    ForeColor = Color.Gray,
                    AutoSize = true,
                    Margin = new Padding(20)
                };

                flpAnimals.Controls.Add(lblEmpty);
                return;
            }

            foreach (Animal animal in filteredAnimals)
            {
                flpAnimals.Controls.Add(CreateAnimalCard(animal));
            }
        }

        private Panel CreateAnimalCard(Animal animal)
        {
            Panel card = new Panel
            {
                Size = new Size(285, 390),
                BackColor = Color.White,
                Margin = new Padding(12),
                BorderStyle = BorderStyle.FixedSingle
            };

            PictureBox picture = new PictureBox
            {
                Location = new Point(10, 10),
                Size = new Size(263, 175),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(235, 237, 228)
            };

            Image animalImage = GetAnimalImage(animal);

            if (animalImage != null)
            {
                picture.Image = animalImage;
            }
            else
            {
                Label placeholder = new Label
                {
                    Text = "Photo not available",
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = Color.Gray,
                    Font = new Font("Segoe UI", 10)
                };

                picture.Controls.Add(placeholder);
            }

            Label lblName = new Label
            {
                Text = animal.Name,
                Location = new Point(15, 195),
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = Color.FromArgb(48, 83, 62),
                AutoSize = true
            };

            Label lblBreed = new Label
            {
                Text = $"Breed: {animal.Breed}",
                Location = new Point(15, 230),
                Font = new Font("Segoe UI", 9),
                AutoSize = true
            };

            Label lblAge = new Label
            {
                Text = $"Age: {animal.Age}",
                Location = new Point(15, 255),
                Font = new Font("Segoe UI", 9),
                AutoSize = true
            };

            Label lblGender = new Label
            {
                Text = $"Gender: {animal.Gender}",
                Location = new Point(15, 280),
                Font = new Font("Segoe UI", 9),
                AutoSize = true
            };

            Label lblSize = new Label
            {
                Text = $"Size: {animal.Size}",
                Location = new Point(15, 305),
                Font = new Font("Segoe UI", 9),
                AutoSize = true
            };

            Label lblStatus = new Label
            {
                Text = "AVAILABLE FOR ADOPTION",
                Location = new Point(15, 345),
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(65, 110, 79)
            };

            card.Controls.Add(picture);
            card.Controls.Add(lblName);
            card.Controls.Add(lblBreed);
            card.Controls.Add(lblAge);
            card.Controls.Add(lblGender);
            card.Controls.Add(lblSize);
            card.Controls.Add(lblStatus);

            card.Cursor = Cursors.Hand;

            card.Click += (s, e) => OpenAnimalDetails(animal);

            foreach (Control control in card.Controls)
            {
                control.Cursor = Cursors.Hand;
                control.Click += (s, e) => OpenAnimalDetails(animal);
            }

            return card;
        }

        private void OpenAnimalDetails(Animal animal)
        {
            AnimalDetailsForm detailsForm =
                new AnimalDetailsForm(animal);

            detailsForm.FormClosed += (s, e) =>
            {
                if (!IsDisposed)
                {
                    Show();
                    BringToFront();
                }
            };

            Hide();
            detailsForm.Show();
        }

        private Image GetAnimalImage(Animal animal)
        {
            try
            {
                string photoPath = animal.PhotoPath ?? "";

                string[] possiblePaths =
                {
                    Path.Combine(
                        AppContext.BaseDirectory,
                        photoPath),

                    Path.Combine(
                        AppContext.BaseDirectory,
                        "AnimalPhotos",
                        Path.GetFileName(photoPath)),

                    Path.Combine(
                        AppContext.BaseDirectory,
                        "AnimalPhotos",
                        animal.Name + ".jpg")
                };

                foreach (string path in possiblePaths)
                {
                    if (!string.IsNullOrWhiteSpace(path) &&
                        File.Exists(path))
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
                // Show the placeholder if the photo cannot be loaded.
            }

            return null;
        }
    }
}
