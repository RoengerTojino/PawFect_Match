
using System;
using System.Windows.Forms;

namespace PawFect_Match
{
    public partial class NewAdminDashboard : Form
    {
        public NewAdminDashboard()
        {
            InitializeComponent();

            bntAnimals.Click += bntAnimals_Click;
            bntMedicalRecord.Click += bntMedicalRecord_Click;
            bntApplications.Click += bntApplications_Click;
            bntHistory.Click += bntHistory_Click;
            bntDashboard.Click += bntDashboard_Click;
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

        private void bntMedicalRecord_Click(object sender, EventArgs e)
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

        private void bntDashboard_Click(object sender, EventArgs e)
        {
            // Already on the dashboard.
        }

        private void bntAdopters_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Adopter Management is not yet connected.",
                "Coming Soon",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void bntLogOut_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void lblPendingApplications_Click(object sender, EventArgs e)
        {
            OpenChildForm(new ApplicationManagementForm());
        }
    }
}
