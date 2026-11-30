
using System;
using System.Windows.Forms;

namespace PawFect_Match
{
    public partial class Admin_Dashboard : Form
    {
        public Admin_Dashboard()
        {
            InitializeComponent();

            // Connect dashboard buttons
            bntAnimals.Click += bntAnimals_Click;
            bntMedicals.Click += bntMedicals_Click;
            bntApplications.Click += bntApplications_Click;
            bntHistory.Click += bntHistory_Click;
            bntAdopters.Click += bntAdopters_Click;
            bntLogOut.Click += bntLogOut_Click;
        }

        private void OpenChildForm(Form childForm)
        {
            childForm.StartPosition = FormStartPosition.CenterScreen;
            childForm.FormClosed += (s, e) => this.Show();

            this.Hide();
            childForm.Show();
        }

        private void bntAnimals_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Animal_Management());
        }

        private void bntMedicals_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Medical_records());
        }

        private void bntApplications_Click(object sender, EventArgs e)
        {
            OpenChildForm(new ApplicationManagementForm());
        }

        private void bntHistory_Click(object sender, EventArgs e)
        {
            OpenChildForm(new AdoptionHistoryForm());
        }

        private void bntAdopters_Click(object sender, EventArgs e)
        {
            OpenChildForm(new AdopterManagementForm());
        }

        private void bntLogOut_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void bntDashboard_Click(object sender, EventArgs e)
        {
            // Already on the dashboard.
        }

        private void bntRefresh_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Dashboard refresh will be connected later.",
                "Refresh",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void pnlAnimalcards_Paint(object sender, PaintEventArgs e)
        {
            // No custom painting required.
        }
    }
}
