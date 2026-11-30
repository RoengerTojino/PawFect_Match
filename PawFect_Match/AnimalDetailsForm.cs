
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using PawFect_Match.Models;

namespace PawFect_Match
{
    public partial class AnimalDetailsForm : Form
    {
        private readonly Animal _animal;

        public AnimalDetailsForm(Animal animal)
        {
            InitializeComponent();

            _animal = animal ?? throw new ArgumentNullException(nameof(animal));

            BuildInterface();
        }

        private void BuildInterface()
        {
            Text = "Animal Details - PawFect Match";
            Size = new Size(950, 650);
            MinimumSize = new Size(800, 550);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(248, 247, 240);

            Label lblTitle = new Label
            {
                Text = "Meet Your Future Companion",
                Font = new Font("Segoe UI", 21, FontStyle.Bold),
                ForeColor = Color.FromArgb(48, 83, 62),
                Location = new Point(30, 25),
                AutoSize = true
            };

            Panel card = new Panel
            {
                Location = new Point(30, 85),
                Size = new Size(870, 460),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                         AnchorStyles.Left | AnchorStyles.Right
            };

            PictureBox picAnimal = new PictureBox
            {
                Location = new Point(20, 20),
                Size = new Size(350, 400),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(235, 237, 228)
            };

            Image photo = GetAnimalImage();

            if (photo != null)
                picAnimal.Image = photo;

            Label lblName = new Label
            {
                Text = _animal.Name,
                Location = new Point(400, 25),
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.FromArgb(48, 83, 62),
                AutoSize = true
            };

            Label lblSpecies = CreateInfoLabel(
                $"Species: {_animal.Species}", 400, 85);

            Label lblBreed = CreateInfoLabel(
                $"Breed: {_animal.Breed}", 400, 125);

            Label lblAge = CreateInfoLabel(
                $"Age: {_animal.Age}", 400, 165);

            Label lblGender = CreateInfoLabel(
                $"Gender: {_animal.Gender}", 400, 205);

            Label lblSize = CreateInfoLabel(
                $"Size: {_animal.Size}", 400, 245);

            Label lblActivity = CreateInfoLabel(
                $"Activity Level: {_animal.ActivityLevel}", 400, 285);

            Label lblDescriptionTitle = new Label
            {
                Text = "About this animal",
                Location = new Point(400, 335),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                AutoSize = true
            };

            TextBox txtDescription = new TextBox
            {
                Text = string.IsNullOrWhiteSpace(_animal.Description)
                    ? "No description available."
                    : _animal.Description,
                Location = new Point(400, 365),
                Size = new Size(430, 65),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Segoe UI", 9),
                BackColor = Color.White
            };

            Button btnApply = new Button
            {
                Text = "Apply for Adoption",
                Location = new Point(510, 565),
                Size = new Size(210, 40),
                BackColor = Color.FromArgb(48, 83, 62),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };

            btnApply.FlatAppearance.BorderSize = 0;
            btnApply.Click += BtnApply_Click;

            Button btnClose = new Button
            {
                Text = "Close",
                Location = new Point(740, 565),
                Size = new Size(160, 40),
                BackColor = Color.FromArgb(235, 237, 228),
                ForeColor = Color.FromArgb(48, 83, 62),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };

            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => Close();

            card.Controls.Add(picAnimal);
            card.Controls.Add(lblName);
            card.Controls.Add(lblSpecies);
            card.Controls.Add(lblBreed);
            card.Controls.Add(lblAge);
            card.Controls.Add(lblGender);
            card.Controls.Add(lblSize);
            card.Controls.Add(lblActivity);
            card.Controls.Add(lblDescriptionTitle);
            card.Controls.Add(txtDescription);

            Controls.Add(lblTitle);
            Controls.Add(card);
            Controls.Add(btnApply);
            Controls.Add(btnClose);
        }

        private void BtnApply_Click(object sender, EventArgs e)
        {
            using (ApplicationForm applicationForm = new ApplicationForm(_animal))
            {
                applicationForm.ShowDialog(this);
            }
        }

        private Label CreateInfoLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(65, 65, 65),
                AutoSize = true
            };
        }

        private Image GetAnimalImage()
        {
            try
            {
                string photoPath = _animal.PhotoPath ?? "";

                string[] paths =
                {
                    Path.Combine(AppContext.BaseDirectory, photoPath),
                    Path.Combine(
                        AppContext.BaseDirectory,
                        "AnimalPhotos",
                        Path.GetFileName(photoPath)),
                    Path.Combine(
                        AppContext.BaseDirectory,
                        "AnimalPhotos",
                        _animal.Name + ".jpg")
                };

                foreach (string path in paths)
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
                // Leave the photo area blank if unavailable.
            }

            return null;
        }
    }
}
