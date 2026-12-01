
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using PawFect_Match.Helpers;
using PawFect_Match.Models;
using PawFect_Match.Services;

namespace PawFect_Match
{
    public partial class Medical_records : Form
    {
        private readonly AnimalService _animalService;
        private readonly MedicalRecordService _medicalService;

        private List<Animal> _animals;
        private List<MedicalRecord> _records;

        private int _selectedRecordID = 0;

        private readonly Color darkGreen = Color.FromArgb(35, 83, 55);
        private readonly Color lightGreen = Color.FromArgb(225, 239, 222);
        private readonly Color cream = Color.FromArgb(250, 247, 237);
        private readonly Color textDark = Color.FromArgb(45, 55, 45);
        private readonly Color mutedText = Color.FromArgb(110, 120, 108);

        public Medical_records()
        {
            InitializeComponent();

            _animalService = new AnimalService();
            _medicalService = new MedicalRecordService();

            _animals = new List<Animal>();
            _records = new List<MedicalRecord>();

            cmbSelect.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRecord.DropDownStyle = ComboBoxStyle.DropDownList;

            dtpRecordDate.MaxDate = DateTime.Today;

            dtpNextDueDate.ShowCheckBox = true;
            dtpNextDueDate.Checked = false;

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AllowUserToResizeRows = false;

            dataGridView1.Columns["Column1"].Visible = false;
            dataGridView1.Columns["ProviderNotes"].HeaderText = "Created By";

            cmbSelect.SelectedIndexChanged += cmbSelect_SelectedIndexChanged;

            bntAdd.Click += bntAdd_Click;
            bntUpdateRecord.Click += bntUpdateRecord_Click;
            bntArchiveRecord.Click += bntArchiveRecord_Click;
            bntRefresh.Click += bntRefresh_Click;

            dataGridView1.CellClick += dataGridView1_CellClick;

            bntDashboard.Click += bntDashboard_Click;
            bntAnimals.Click += bntAnimals_Click;
            bntMedicalRecord.Click += bntMedicalRecord_Click;
            bntAdopters.Click += bntAdopters_Click;
            bntApplications.Click += bntApplications_Click;
            bntHistory.Click += bntHistory_Click;
            bntLogOut.Click += bntLogOut_Click;

            bntUpdateRecord.Enabled = false;
            bntArchiveRecord.Enabled = false;

            ApplyDesign();
            LoadAnimals();
        }

        // DESIGN
        private void ApplyDesign()
        {
            ClientSize = new Size(1450, 900);
            MinimumSize = new Size(1200, 800);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = cream;
            Text = "PawFect Match - Medical Records";
            Font = new Font("Segoe UI", 10F);

            // SIDEBAR
            pnlMedical.Location = new Point(15, 15);
            pnlMedical.Size = new Size(220, 870);
            pnlMedical.BackColor = darkGreen;

            picLogo.Location = new Point(45, 25);
            picLogo.Size = new Size(130, 85);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;

            lblPawfect.Location = new Point(25, 115);
            lblPawfect.Size = new Size(170, 35);
            lblPawfect.TextAlign = ContentAlignment.MiddleCenter;
            lblPawfect.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblPawfect.ForeColor = Color.White;

            StyleSidebarButton(bntDashboard, "Dashboard", 185);
            StyleSidebarButton(bntAnimals, "Animals", 250);
            StyleSidebarButton(bntMedicalRecord, "Medical Records", 315);
            StyleSidebarButton(bntAdopters, "Adopters", 380);
            StyleSidebarButton(bntApplications, "Applications", 445);
            StyleSidebarButton(bntHistory, "Adoption History", 510);

            bntMedicalRecord.BackColor = Color.FromArgb(66, 115, 79);
            bntMedicalRecord.ForeColor = Color.White;

            bntLogOut.Location = new Point(25, 800);
            bntLogOut.Size = new Size(170, 42);
            bntLogOut.BackColor = Color.FromArgb(190, 75, 65);
            bntLogOut.ForeColor = Color.White;
            bntLogOut.FlatStyle = FlatStyle.Flat;
            bntLogOut.FlatAppearance.BorderSize = 0;
            bntLogOut.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            bntLogOut.Cursor = Cursors.Hand;

            // PAGE HEADER
            lblMedical.Location = new Point(260, 25);
            lblMedical.Size = new Size(600, 50);
            lblMedical.Text = "Medical Records";
            lblMedical.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            lblMedical.ForeColor = darkGreen;

            bntRefresh.Location = new Point(1260, 32);
            bntRefresh.Size = new Size(150, 42);
            StylePrimaryButton(bntRefresh);
            bntRefresh.Text = "Refresh Records";

            // ANIMAL SELECTION
            lblSelect.Location = new Point(265, 105);
            lblSelect.Size = new Size(150, 28);
            lblSelect.Text = "Select Animal";
            StyleLabel(lblSelect);

            cmbSelect.Location = new Point(265, 137);
            cmbSelect.Size = new Size(400, 35);
            StyleComboBox(cmbSelect);

            // TABLE SECTION
            dataGridView1.Location = new Point(260, 195);
            dataGridView1.Size = new Size(1150, 315);
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.GridColor = Color.FromArgb(230, 235, 228);
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = darkGreen;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridView1.ColumnHeadersHeight = 42;
            dataGridView1.DefaultCellStyle.Font =
                new Font("Segoe UI", 9.5F);
            dataGridView1.DefaultCellStyle.ForeColor = textDark;
            dataGridView1.DefaultCellStyle.SelectionBackColor = lightGreen;
            dataGridView1.DefaultCellStyle.SelectionForeColor = textDark;
            dataGridView1.RowTemplate.Height = 38;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(246, 249, 243);

            // EDITOR SECTION
            lblRecord.Location = new Point(265, 550);
            lblRecord.Size = new Size(180, 25);
            lblRecord.Text = "Record Type";
            StyleLabel(lblRecord);

            cmbRecord.Location = new Point(265, 580);
            cmbRecord.Size = new Size(300, 35);
            StyleComboBox(cmbRecord);

            lblRecordDate.Location = new Point(620, 550);
            lblRecordDate.Size = new Size(180, 25);
            lblRecordDate.Text = "Record Date";
            StyleLabel(lblRecordDate);

            dtpRecordDate.Location = new Point(620, 580);
            dtpRecordDate.Size = new Size(300, 35);
            dtpRecordDate.Font = new Font("Segoe UI", 10F);

            lblDescription.Location = new Point(265, 635);
            lblDescription.Size = new Size(200, 25);
            lblDescription.Text = "Medical Description";
            StyleLabel(lblDescription);

            rtbDescription.Location = new Point(265, 665);
            rtbDescription.Size = new Size(655, 105);
            rtbDescription.Font = new Font("Segoe UI", 10F);
            rtbDescription.BorderStyle = BorderStyle.FixedSingle;
            rtbDescription.BackColor = Color.White;

            lblNextDate.Location = new Point(970, 550);
            lblNextDate.Size = new Size(200, 25);
            lblNextDate.Text = "Next Due Date (Optional)";
            StyleLabel(lblNextDate);

            dtpNextDueDate.Location = new Point(970, 580);
            dtpNextDueDate.Size = new Size(300, 35);
            dtpNextDueDate.Font = new Font("Segoe UI", 10F);

            // ACTION BUTTONS
            bntAdd.Location = new Point(970, 665);
            bntAdd.Size = new Size(190, 45);
            bntAdd.Text = "Add Record";
            StylePrimaryButton(bntAdd);

            bntUpdateRecord.Location = new Point(970, 720);
            bntUpdateRecord.Size = new Size(190, 45);
            bntUpdateRecord.Text = "Update Record";
            StylePrimaryButton(bntUpdateRecord);

            bntArchiveRecord.Location = new Point(1170, 665);
            bntArchiveRecord.Size = new Size(190, 45);
            bntArchiveRecord.Text = "Archive Record";
            StyleDangerButton(bntArchiveRecord);
        }

        private void StyleSidebarButton(Button button, string text, int y)
        {
            button.Location = new Point(25, y);
            button.Size = new Size(170, 45);
            button.Text = text;
            button.BackColor = lightGreen;
            button.ForeColor = darkGreen;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Padding = new Padding(15, 0, 0, 0);
            button.Cursor = Cursors.Hand;
        }

        private void StylePrimaryButton(Button button)
        {
            button.BackColor = darkGreen;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
        }

        private void StyleDangerButton(Button button)
        {
            button.BackColor = Color.FromArgb(190, 75, 65);
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
        }

        private void StyleLabel(Label label)
        {
            label.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label.ForeColor = textDark;
        }

        private void StyleComboBox(ComboBox combo)
        {
            combo.Font = new Font("Segoe UI", 10F);
            combo.BackColor = Color.White;
            combo.ForeColor = textDark;
        }

        // OPEN ANOTHER ADMIN PAGE
        private void OpenChildForm(Form childForm)
        {
            childForm.StartPosition = FormStartPosition.CenterScreen;
            childForm.FormClosed += (s, e) => this.Show();

            this.Hide();
            childForm.Show();
        }

        // SIDEBAR NAVIGATION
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

        private void bntAnimals_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Animal_Management());
        }

        private void bntMedicalRecord_Click(object sender, EventArgs e)
        {
            LoadAnimals();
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

        // LOAD ANIMALS INTO DROPDOWN
        private void LoadAnimals()
        {
            try
            {
                _animals = _animalService.GetAllAnimals();

                cmbSelect.DataSource = null;
                cmbSelect.DataSource = _animals;
                cmbSelect.DisplayMember = "Name";
                cmbSelect.ValueMember = "AnimalID";

                if (_animals.Count > 0)
                {
                    cmbSelect.SelectedIndex = 0;
                    LoadMedicalRecords();
                }
                else
                {
                    _records.Clear();
                    dataGridView1.Rows.Clear();
                    ClearFields();
                }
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

        // GET SELECTED ANIMAL ID
        private int GetSelectedAnimalID()
        {
            if (cmbSelect.SelectedValue == null)
                return 0;

            if (!int.TryParse(
                cmbSelect.SelectedValue.ToString(),
                out int animalID))
                return 0;

            return animalID;
        }

        // LOAD MEDICAL RECORDS
        private void LoadMedicalRecords()
        {
            try
            {
                int animalID = GetSelectedAnimalID();

                if (animalID <= 0)
                    return;

                _records = _medicalService.GetMedicalRecords(animalID);

                DisplayMedicalRecords();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Unable to Load Medical Records",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // DISPLAY RECORDS IN TABLE
        private void DisplayMedicalRecords()
        {
            dataGridView1.Rows.Clear();

            foreach (MedicalRecord record in _records)
            {
                dataGridView1.Rows.Add(
                    record.MedicalRecordID,
                    record.RecordDate.ToShortDateString(),
                    record.RecordType,
                    record.Description,
                    "User ID: " + record.CreatedBy,
                    record.NextDueDate.HasValue
                        ? record.NextDueDate.Value.ToShortDateString()
                        : "None",
                    ""
                );
            }
        }

        // ANIMAL SELECTION CHANGED
        private void cmbSelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IsHandleCreated)
                LoadMedicalRecords();
        }

        // SELECT RECORD FROM TABLE
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            try
            {
                int recordID = Convert.ToInt32(
                    dataGridView1.Rows[e.RowIndex]
                        .Cells["RecordsID"].Value);

                MedicalRecord record = _records.Find(
                    r => r.MedicalRecordID == recordID);

                if (record == null)
                    return;

                _selectedRecordID = record.MedicalRecordID;

                cmbRecord.Text = record.RecordType;
                rtbDescription.Text = record.Description;
                dtpRecordDate.Value = record.RecordDate;

                if (record.NextDueDate.HasValue)
                {
                    dtpNextDueDate.Value = record.NextDueDate.Value;
                    dtpNextDueDate.Checked = true;
                }
                else
                {
                    dtpNextDueDate.Checked = false;
                }

                bntUpdateRecord.Enabled = true;
                bntArchiveRecord.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Unable to Select Record",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // CREATE RECORD OBJECT FROM FORM
        private MedicalRecord CreateRecordFromFields()
        {
            if (GetSelectedAnimalID() <= 0)
                throw new InvalidOperationException("Please select an animal.");

            if (cmbRecord.SelectedIndex < 0)
                throw new ArgumentException("Please select a record type.");

            if (string.IsNullOrWhiteSpace(rtbDescription.Text))
                throw new ArgumentException("Please enter a medical record description.");

            DateTime? nextDueDate = dtpNextDueDate.Checked
                ? dtpNextDueDate.Value.Date
                : (DateTime?)null;

            return new MedicalRecord
            {
                AnimalID = GetSelectedAnimalID(),
                RecordType = cmbRecord.Text,
                Description = rtbDescription.Text.Trim(),
                RecordDate = dtpRecordDate.Value.Date,
                NextDueDate = nextDueDate
            };
        }

        // ADD RECORD
        private void bntAdd_Click(object sender, EventArgs e)
        {
            try
            {
                MedicalRecord record = CreateRecordFromFields();

                int recordID = _medicalService.AddMedicalRecord(record);

                MessageBox.Show(
                    "Medical record added successfully! Record ID: " + recordID,
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadMedicalRecords();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Unable to Add Record",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // UPDATE RECORD
        private void bntUpdateRecord_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedRecordID <= 0)
                    throw new InvalidOperationException(
                        "Please select a medical record first.");

                MedicalRecord record = CreateRecordFromFields();
                record.MedicalRecordID = _selectedRecordID;

                _medicalService.UpdateMedicalRecord(record);

                MessageBox.Show(
                    "Medical record updated successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadMedicalRecords();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Unable to Update Record",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // ARCHIVE RECORD
        private void bntArchiveRecord_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedRecordID <= 0)
                    throw new InvalidOperationException(
                        "Please select a medical record first.");

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to archive this medical record?",
                    "Confirm Archive",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                _medicalService.ArchiveMedicalRecord(_selectedRecordID);

                MessageBox.Show(
                    "Medical record archived successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadMedicalRecords();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Unable to Archive Record",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // CLEAR FORM
        private void ClearFields()
        {
            _selectedRecordID = 0;

            cmbRecord.SelectedIndex = -1;
            rtbDescription.Clear();

            dtpRecordDate.Value = DateTime.Today;
            dtpNextDueDate.Value = DateTime.Today;
            dtpNextDueDate.Checked = false;

            dataGridView1.ClearSelection();

            bntUpdateRecord.Enabled = false;
            bntArchiveRecord.Enabled = false;
        }

        // REFRESH
        private void bntRefresh_Click(object sender, EventArgs e)
        {
            LoadAnimals();
        }

        // EXISTING DESIGNER EVENT
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}
