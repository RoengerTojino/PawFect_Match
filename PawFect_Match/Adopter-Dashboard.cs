
using System;
using System.Windows.Forms;

namespace PawFect_Match
{
    public partial class Adopter_Dashboard : Form
    {
        public Adopter_Dashboard()
        {
            InitializeComponent();

            // bntBrowse is already connected in the Designer.
            bntMyApplications.Click += bntMyApplications_Click;
            bntProfile.Click += bntProfile_Click;
            bntAdoptionHistory.Click += bntAdoptionHistory_Click;
            bntLogOut.Click += bntLogOut_Click;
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
            Close();
        }

        private void flpRecommendedAnimals_Paint(object sender, PaintEventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void lblMatchScoreMax_Click(object sender, EventArgs e)
        {
        }

        private void lblNameMax_Click(object sender, EventArgs e)
        {
        }
    }
}
