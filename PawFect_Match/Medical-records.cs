
using System;
using System.Collections.Generic;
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
            dataGridView1.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            dataGridView1.Columns["Column1"].Visible = false;
            dataGridView1.Columns["ProviderNotes"].HeaderText = "Created By";

            cmbSelect.SelectedIndexChanged += cmbSelect_SelectedIndexChanged;

            bntAdd.Click += bntAdd_Click;
            bntUpdateRecord.Click += bntUpdateRecord_Click;
            bntArchiveRecord.Click += bntArchiveRecord_Click;
            bntRefresh.Click += bntRefresh_Click;

            dataGridView1.CellClick += dataGridView1_CellClick;

            // SIDEBAR BUTTON EVENTS
            bntDashboard.Click += bntDashboard_Click;
            bntAnimals.Click += bntAnimals_Click;
            bntMedicalRecord.Click += bntMedicalRecord_Click;
            bntAdopters.Click += bntAdopters_Click;
            bntApplications.Click += bntApplications_Click;
            bntHistory.Click += bntHistory_Click;
            bntLogOut.Click += bntLogOut_Click;

            bntUpdateRecord.Enabled = false;
            bntArchiveRecord.Enabled = false;

            LoadAnimals();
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
                    dataGridView1.Rows.Clear();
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
        private void cmbSelect_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (IsHandleCreated)
                LoadMedicalRecords();
        }

        // SELECT RECORD FROM TABLE
        private void dataGridView1_CellClick(
            object sender, DataGridViewCellEventArgs e)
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
                throw new InvalidOperationException(
                    "Please select an animal.");

            if (cmbRecord.SelectedIndex < 0)
                throw new ArgumentException(
                    "Please select a record type.");

            if (string.IsNullOrWhiteSpace(rtbDescription.Text))
                throw new ArgumentException(
                    "Please enter a medical record description.");

            DateTime? nextDueDate =
                dtpNextDueDate.Checked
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

                int recordID =
                    _medicalService.AddMedicalRecord(record);

                MessageBox.Show(
                    "Medical record added successfully! Record ID: "
                    + recordID,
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
        private void bntUpdateRecord_Click(
            object sender, EventArgs e)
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
        private void bntArchiveRecord_Click(
            object sender, EventArgs e)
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
        private void dataGridView1_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}
