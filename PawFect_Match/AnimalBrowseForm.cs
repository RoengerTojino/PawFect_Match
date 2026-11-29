using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PawFect_Match
{
    public partial class AnimalBrowseForm : Form
    {
        private class Animal
        {
            public string Name { get; set; }
            public string Species { get; set; }
            public string Size { get; set; }
            public int Age { get; set; }
        }

        private List<Animal> animals = new List<Animal>();

        public AnimalBrowseForm()
        {
            InitializeComponent();

            cmbSize.SelectedIndex = 0;

            animals.Add(new Animal
            {
                Name = "Buddy",
                Species = "Dog",
                Size = "Medium",
                Age = 2
            });

            animals.Add(new Animal
            {
                Name = "Mittens",
                Species = "Cat",
                Size = "Small",
                Age = 1
            });

            animals.Add(new Animal
            {
                Name = "Max",
                Species = "Dog",
                Size = "Large",
                Age = 4
            });

            LoadAnimals();
        }

        private void LoadAnimals()
        {
            flpAnimals.Controls.Clear();

            int maxAge = 100;

            if (int.TryParse(numMaxAge.Text, out int parsedAge))
            {
                maxAge = parsedAge;
            }

            var filtered = animals.Where(a =>
    a.Name.IndexOf(txtSearchAnimal.Text, StringComparison.OrdinalIgnoreCase) >= 0 &&
    (string.IsNullOrWhiteSpace(textBox1.Text) ||
     a.Species.IndexOf(textBox1.Text.Trim(), StringComparison.OrdinalIgnoreCase) >= 0) &&
    (cmbSize.SelectedItem == null ||
     cmbSize.SelectedItem.ToString() == "All" ||
       a.Size == cmbSize.SelectedItem.ToString()) &&
       a.Age >= numMinAge.Value &&
       a.Age <= maxAge
        ).ToList();
            if (comboBox1.SelectedItem?.ToString() == "Name")
            {
                filtered = filtered.OrderBy(a => a.Name).ToList();
            }
            else if (comboBox1.SelectedItem?.ToString() == "Age")
            {
                filtered = filtered.OrderBy(a => a.Age).ToList();
            }


            foreach (Animal animal in filtered)
            {
                Panel card = new Panel();
                card.Width = 200;
                card.Height = 110;
                card.BorderStyle = BorderStyle.FixedSingle;
                card.BackColor = Color.White;
                card.Margin = new Padding(10);

                Label info = new Label();
                info.AutoSize = true;
                info.Location = new Point(10, 10);
                info.Text = "Name: " + animal.Name +
                            "\nSpecies: " + animal.Species +
                            "\nSize: " + animal.Size +
                            "\nAge: " + animal.Age;

                card.Controls.Add(info);
                flpAnimals.Controls.Add(card);
            }
        }

        private void numMaxAge_SelectedItemChanged(object sender, EventArgs e)
        {
            LoadAnimals();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAnimals();
        }
    }
}
