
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

        private readonly Color darkGreen = Color.FromArgb(35, 83, 61);
        private readonly Color mediumGreen = Color.FromArgb(65, 110, 79);
        private readonly Color backgroundColor = Color.FromArgb(246, 248, 245);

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
            Size = new Size(1200, 780);
            MinimumSize = new Size(950, 650);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = backgroundColor;

            // HEADER
            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 115,
                BackColor = darkGreen
            };

            Label lblTitle = new Label
            {
                Text = "Find Your Perfect Companion",
                Location = new Point(30, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 21, FontStyle.Bold),
                ForeColor = Color.White
            };

            Label lblSubtitle = new Label
            {
                Text = "Meet our lovely animals waiting for a forever home.",
                Location = new Point(34, 65),
                AutoSize = true,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(225, 238, 228)
            };

            Button btnBack = new Button
            {
                Text = "<  Back to Dashboard",
                Size = new Size(175, 42),
                Location = new Point(header.Width - 200, 35),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Color.White,
                ForeColor = darkGreen,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(225, 239, 228);

            // Close this form. The existing dashboard FormClosed
            // handler will show the hidden dashboard again.
            btnBack.Click += (s, e) => Close();

            header.Controls.Add(lblTitle);
            header.Controls.Add(lblSubtitle);
            header.Controls.Add(btnBack);

            header.Resize += (s, e) =>
            {
                btnBack.Location = new Point(header.ClientSize.Width - 200, 35);
            };

            // SEARCH AND FILTER AREA
            Panel filterPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 105,
                BackColor = Color.White
            };

            Label lblSearch = new Label
            {
                Text = "Search animals",
                Location = new Point(30, 12),
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = darkGreen
            };

            txtSearch = new TextBox
            {
                Location = new Point(30, 38),
                Size = new Size(320, 34),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle
            };

            txtSearch.PlaceholderText = "Search by name or breed...";

            Label lblSpecies = new Label
            {
                Text = "Animal Type",
                Location = new Point(375, 12),
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = darkGreen
            };

            cmbSpecies = new ComboBox
            {
                Location = new Point(375, 38),
                Size = new Size(180, 34),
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
                Location = new Point(580, 36),
                Size = new Size(105, 38),
                BackColor = mediumGreen,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatAppearance.MouseOverBackColor = darkGreen;
            btnRefresh.Click += (s, e) => LoadAnimals();

            filterPanel.Controls.Add(lblSearch);
            filterPanel.Controls.Add(txtSearch);
            filterPanel.Controls.Add(lblSpecies);
            filterPanel.Controls.Add(cmbSpecies);
            filterPanel.Controls.Add(btnRefresh);

            // CONTENT AREA
            Panel contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = backgroundColor,
                Padding = new Padding(22, 15, 22, 15)
            };

            lblCount = new Label
            {
                Text = "Available Animals",
                Dock = DockStyle.Top,
                Height = 38,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = darkGreen,
                TextAlign = ContentAlignment.MiddleLeft
            };

            flpAnimals = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = backgroundColor,
                Padding = new Padding(5),
                WrapContents = true,
                FlowDirection = FlowDirection.LeftToRight
            };

            contentPanel.Controls.Add(flpAnimals);
            contentPanel.Controls.Add(lblCount);

            Controls.Add(contentPanel);
            Controls.Add(filterPanel);
            Controls.Add(header);

            txtSearch.TextChanged += (s, e) => ApplyFilters();
            cmbSpecies.SelectedIndexChanged += (s, e) => ApplyFilters();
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

            List<Animal> filteredAnimals = _animals.Where(animal =>
            {
                bool matchesSpecies =
                    species == "All Animals" ||
                    string.Equals(
                        animal.Species,
                        species,
                        StringComparison.OrdinalIgnoreCase);

                bool matchesSearch =
                    (animal.Name ?? "").IndexOf(
                        search,
                        StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (animal.Breed ?? "").IndexOf(
                        search,
                        StringComparison.OrdinalIgnoreCase) >= 0;

                return matchesSpecies && matchesSearch;
            }).ToList();

            // Dispose old card images before clearing controls.
            foreach (Control control in flpAnimals.Controls)
            {
                DisposeImages(control);
            }

            flpAnimals.Controls.Clear();

            lblCount.Text =
                "Available Animals (" + filteredAnimals.Count + ")";

            if (filteredAnimals.Count == 0)
            {
                Label lblEmpty = new Label
                {
                    Text = "No animals found. Try another search.",
                    Font = new Font("Segoe UI", 12),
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
                Size = new Size(265, 365),
                BackColor = Color.White,
                Margin = new Padding(12),
                BorderStyle = BorderStyle.FixedSingle
            };

            PictureBox picture = new PictureBox
            {
                Location = new Point(10, 10),
                Size = new Size(243, 155),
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
                    Font = new Font("Segoe UI", 9)
                };

                picture.Controls.Add(placeholder);
            }

            Label lblName = new Label
            {
                Text = animal.Name ?? "Unnamed Animal",
                Location = new Point(14, 178),
                Size = new Size(235, 30),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = darkGreen,
                AutoEllipsis = true
            };

            Label lblBreed = CreateInfoLabel(
                "Breed: " + (string.IsNullOrWhiteSpace(animal.Breed)
                    ? "Not specified" : animal.Breed), 15, 218);

            Label lblAge = CreateInfoLabel(
                "Age: " + animal.Age, 15, 243);

            Label lblGender = CreateInfoLabel(
                "Gender: " + animal.Gender, 135, 243);

            Label lblSize = CreateInfoLabel(
                "Size: " + animal.Size, 15, 268);

            Label lblStatus = new Label
            {
                Text = "AVAILABLE FOR ADOPTION",
                Location = new Point(15, 300),
                Size = new Size(235, 20),
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = mediumGreen
            };

            Button btnDetails = new Button
            {
                Text = "View Details",
                Location = new Point(15, 325),
                Size = new Size(235, 30),
                BackColor = darkGreen,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btnDetails.FlatAppearance.BorderSize = 0;
            btnDetails.FlatAppearance.MouseOverBackColor = mediumGreen;
            btnDetails.Click += (s, e) => OpenAnimalDetails(animal);

            card.Controls.Add(picture);
            card.Controls.Add(lblName);
            card.Controls.Add(lblBreed);
            card.Controls.Add(lblAge);
            card.Controls.Add(lblGender);
            card.Controls.Add(lblSize);
            card.Controls.Add(lblStatus);
            card.Controls.Add(btnDetails);

            return card;
        }

        private Label CreateInfoLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(65, 65, 65)
            };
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

                List<string> possiblePaths = new List<string>();

                if (!string.IsNullOrWhiteSpace(photoPath))
                {
                    if (Path.IsPathRooted(photoPath))
                        possiblePaths.Add(photoPath);

                    possiblePaths.Add(
                        Path.Combine(
                            AppContext.BaseDirectory,
                            photoPath));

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
                // Show placeholder when the photo is unavailable.
            }

            return null;
        }

        private void DisposeImages(Control control)
        {
            foreach (Control child in control.Controls)
            {
                DisposeImages(child);
            }

            if (control is PictureBox picture && picture.Image != null)
            {
                Image oldImage = picture.Image;
                picture.Image = null;
                oldImage.Dispose();
            }
        }
    }
}
