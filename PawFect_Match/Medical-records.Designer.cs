namespace PawFect_Match
{
    partial class Medical_records
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlMedical = new Panel();
            bntLogOut = new Button();
            bntHistory = new Button();
            bntApplications = new Button();
            bntAdopters = new Button();
            bntMedicalRecord = new Button();
            bntAnimals = new Button();
            bntDashboard = new Button();
            lblPawfect = new Label();
            lblMedical = new Label();
            lblSelect = new Label();
            cmbSelect = new ComboBox();
            dataGridView1 = new DataGridView();
            RecordsID = new DataGridViewTextBoxColumn();
            Date = new DataGridViewTextBoxColumn();
            Type = new DataGridViewTextBoxColumn();
            Description = new DataGridViewTextBoxColumn();
            ProviderNotes = new DataGridViewTextBoxColumn();
            NextDueDate = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewTextBoxColumn();
            lblRecord = new Label();
            cmbRecord = new ComboBox();
            lblRecordDate = new Label();
            dtpRecordDate = new DateTimePicker();
            lblDescription = new Label();
            rtbDescription = new RichTextBox();
            lblNextDate = new Label();
            dtpNextDueDate = new DateTimePicker();
            bntAdd = new Button();
            bntUpdateRecord = new Button();
            bntArchiveRecord = new Button();
            bntRefresh = new Button();
            picLogo = new PictureBox();
            pnlMedical.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            // 
            // pnlMedical
            // 
            pnlMedical.BackColor = Color.DarkGreen;
            pnlMedical.Controls.Add(picLogo);
            pnlMedical.Controls.Add(bntLogOut);
            pnlMedical.Controls.Add(bntHistory);
            pnlMedical.Controls.Add(bntApplications);
            pnlMedical.Controls.Add(bntAdopters);
            pnlMedical.Controls.Add(bntMedicalRecord);
            pnlMedical.Controls.Add(bntAnimals);
            pnlMedical.Controls.Add(bntDashboard);
            pnlMedical.Controls.Add(lblPawfect);
            pnlMedical.Location = new Point(12, 12);
            pnlMedical.Name = "pnlMedical";
            pnlMedical.Size = new Size(200, 650);
            pnlMedical.TabIndex = 0;
            // 
            // bntLogOut
            // 
            bntLogOut.BackColor = Color.OrangeRed;
            bntLogOut.FlatAppearance.BorderSize = 0;
            bntLogOut.FlatStyle = FlatStyle.Flat;
            bntLogOut.ForeColor = SystemColors.ControlLightLight;
            bntLogOut.Location = new Point(20, 607);
            bntLogOut.Name = "bntLogOut";
            bntLogOut.Size = new Size(140, 40);
            bntLogOut.TabIndex = 7;
            bntLogOut.Text = "Log-Out";
            bntLogOut.UseVisualStyleBackColor = false;
            // 
            // bntHistory
            // 
            bntHistory.BackColor = Color.PaleGreen;
            bntHistory.FlatStyle = FlatStyle.Flat;
            bntHistory.Location = new Point(20, 488);
            bntHistory.Name = "bntHistory";
            bntHistory.Size = new Size(140, 40);
            bntHistory.TabIndex = 6;
            bntHistory.Text = "History";
            bntHistory.UseVisualStyleBackColor = false;
            // 
            // bntApplications
            // 
            bntApplications.BackColor = Color.PaleGreen;
            bntApplications.FlatStyle = FlatStyle.Flat;
            bntApplications.Location = new Point(20, 414);
            bntApplications.Name = "bntApplications";
            bntApplications.Size = new Size(140, 40);
            bntApplications.TabIndex = 5;
            bntApplications.Text = "Applications";
            bntApplications.UseVisualStyleBackColor = false;
            // 
            // bntAdopters
            // 
            bntAdopters.BackColor = Color.PaleGreen;
            bntAdopters.FlatStyle = FlatStyle.Flat;
            bntAdopters.Location = new Point(20, 346);
            bntAdopters.Name = "bntAdopters";
            bntAdopters.Size = new Size(140, 40);
            bntAdopters.TabIndex = 4;
            bntAdopters.Text = "Adopters";
            bntAdopters.UseVisualStyleBackColor = false;
            // 
            // bntMedicalRecord
            // 
            bntMedicalRecord.BackColor = Color.DarkGreen;
            bntMedicalRecord.FlatAppearance.BorderSize = 0;
            bntMedicalRecord.FlatStyle = FlatStyle.Flat;
            bntMedicalRecord.ForeColor = SystemColors.ControlLightLight;
            bntMedicalRecord.Location = new Point(20, 274);
            bntMedicalRecord.Name = "bntMedicalRecord";
            bntMedicalRecord.Size = new Size(140, 40);
            bntMedicalRecord.TabIndex = 3;
            bntMedicalRecord.Text = "Medical Records";
            bntMedicalRecord.UseVisualStyleBackColor = false;
            // 
            // bntAnimals
            // 
            bntAnimals.BackColor = Color.PaleGreen;
            bntAnimals.FlatStyle = FlatStyle.Flat;
            bntAnimals.Location = new Point(20, 203);
            bntAnimals.Name = "bntAnimals";
            bntAnimals.Size = new Size(140, 40);
            bntAnimals.TabIndex = 2;
            bntAnimals.Text = "Animals";
            bntAnimals.UseVisualStyleBackColor = false;
            // 
            // bntDashboard
            // 
            bntDashboard.BackColor = Color.PaleGreen;
            bntDashboard.FlatStyle = FlatStyle.Flat;
            bntDashboard.Location = new Point(20, 140);
            bntDashboard.Name = "bntDashboard";
            bntDashboard.Size = new Size(140, 40);
            bntDashboard.TabIndex = 1;
            bntDashboard.Text = "Dashboard";
            bntDashboard.UseVisualStyleBackColor = false;
            // 
            // lblPawfect
            // 
            lblPawfect.AutoSize = true;
            lblPawfect.ForeColor = SystemColors.ControlLightLight;
            lblPawfect.Location = new Point(46, 77);
            lblPawfect.Name = "lblPawfect";
            lblPawfect.Size = new Size(105, 20);
            lblPawfect.TabIndex = 0;
            lblPawfect.Text = "Pawfect Match";
            // 
            // lblMedical
            // 
            lblMedical.AutoSize = true;
            lblMedical.Font = new Font("Segoe UI", 15F);
            lblMedical.Location = new Point(232, 12);
            lblMedical.Name = "lblMedical";
            lblMedical.Size = new Size(198, 35);
            lblMedical.TabIndex = 1;
            lblMedical.Text = "Medical Records";
            // 
            // lblSelect
            // 
            lblSelect.AutoSize = true;
            lblSelect.Location = new Point(239, 76);
            lblSelect.Name = "lblSelect";
            lblSelect.Size = new Size(100, 20);
            lblSelect.TabIndex = 2;
            lblSelect.Text = "Select Animal";
            // 
            // cmbSelect
            // 
            cmbSelect.FormattingEnabled = true;
            cmbSelect.Location = new Point(345, 73);
            cmbSelect.Name = "cmbSelect";
            cmbSelect.Size = new Size(151, 28);
            cmbSelect.TabIndex = 3;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = SystemColors.ControlLightLight;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { RecordsID, Date, Type, Description, ProviderNotes, NextDueDate, Column1 });
            dataGridView1.Location = new Point(232, 120);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(740, 260);
            dataGridView1.TabIndex = 4;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // RecordsID
            // 
            RecordsID.HeaderText = "Record ID";
            RecordsID.MinimumWidth = 6;
            RecordsID.Name = "RecordsID";
            RecordsID.Width = 125;
            // 
            // Date
            // 
            Date.HeaderText = "Date";
            Date.MinimumWidth = 6;
            Date.Name = "Date";
            Date.Width = 125;
            // 
            // Type
            // 
            Type.HeaderText = "Type";
            Type.MinimumWidth = 6;
            Type.Name = "Type";
            Type.Width = 125;
            // 
            // Description
            // 
            Description.HeaderText = "Description";
            Description.MinimumWidth = 6;
            Description.Name = "Description";
            Description.Width = 125;
            // 
            // ProviderNotes
            // 
            ProviderNotes.HeaderText = "Provider/Notes";
            ProviderNotes.MinimumWidth = 6;
            ProviderNotes.Name = "ProviderNotes";
            ProviderNotes.Width = 125;
            // 
            // NextDueDate
            // 
            NextDueDate.HeaderText = "Next Due Date";
            NextDueDate.MinimumWidth = 6;
            NextDueDate.Name = "NextDueDate";
            NextDueDate.Width = 125;
            // 
            // Column1
            // 
            Column1.HeaderText = "Column1";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.Width = 125;
            // 
            // lblRecord
            // 
            lblRecord.AutoSize = true;
            lblRecord.Location = new Point(239, 399);
            lblRecord.Name = "lblRecord";
            lblRecord.Size = new Size(91, 20);
            lblRecord.TabIndex = 5;
            lblRecord.Text = "Record Type";
            // 
            // cmbRecord
            // 
            cmbRecord.FormattingEnabled = true;
            cmbRecord.Items.AddRange(new object[] { "Vaccination", "Examination", "Treatment", "Condition", "Sterilization", "Other" });
            cmbRecord.Location = new Point(336, 399);
            cmbRecord.Name = "cmbRecord";
            cmbRecord.Size = new Size(151, 28);
            cmbRecord.TabIndex = 6;
            // 
            // lblRecordDate
            // 
            lblRecordDate.AutoSize = true;
            lblRecordDate.Location = new Point(561, 402);
            lblRecordDate.Name = "lblRecordDate";
            lblRecordDate.Size = new Size(92, 20);
            lblRecordDate.TabIndex = 7;
            lblRecordDate.Text = "Record Date";
            // 
            // dtpRecordDate
            // 
            dtpRecordDate.Location = new Point(659, 399);
            dtpRecordDate.Name = "dtpRecordDate";
            dtpRecordDate.Size = new Size(250, 27);
            dtpRecordDate.TabIndex = 8;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(239, 448);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(85, 20);
            lblDescription.TabIndex = 9;
            lblDescription.Text = "Description";
            // 
            // rtbDescription
            // 
            rtbDescription.Location = new Point(232, 471);
            rtbDescription.Name = "rtbDescription";
            rtbDescription.Size = new Size(330, 90);
            rtbDescription.TabIndex = 10;
            rtbDescription.Text = "";
            // 
            // lblNextDate
            // 
            lblNextDate.AutoSize = true;
            lblNextDate.Location = new Point(623, 448);
            lblNextDate.Name = "lblNextDate";
            lblNextDate.Size = new Size(107, 20);
            lblNextDate.TabIndex = 11;
            lblNextDate.Text = "Next Due Date";
            // 
            // dtpNextDueDate
            // 
            dtpNextDueDate.Location = new Point(623, 471);
            dtpNextDueDate.Name = "dtpNextDueDate";
            dtpNextDueDate.Size = new Size(250, 27);
            dtpNextDueDate.TabIndex = 12;
            // 
            // bntAdd
            // 
            bntAdd.BackColor = Color.DarkGreen;
            bntAdd.FlatAppearance.BorderSize = 0;
            bntAdd.FlatStyle = FlatStyle.Flat;
            bntAdd.ForeColor = SystemColors.ControlLightLight;
            bntAdd.Location = new Point(293, 603);
            bntAdd.Name = "bntAdd";
            bntAdd.Size = new Size(160, 40);
            bntAdd.TabIndex = 13;
            bntAdd.Text = "Add Record";
            bntAdd.UseVisualStyleBackColor = false;
            // 
            // bntUpdateRecord
            // 
            bntUpdateRecord.BackColor = Color.DarkGreen;
            bntUpdateRecord.FlatAppearance.BorderSize = 0;
            bntUpdateRecord.FlatStyle = FlatStyle.Flat;
            bntUpdateRecord.ForeColor = SystemColors.ControlLightLight;
            bntUpdateRecord.Location = new Point(493, 603);
            bntUpdateRecord.Name = "bntUpdateRecord";
            bntUpdateRecord.Size = new Size(160, 40);
            bntUpdateRecord.TabIndex = 14;
            bntUpdateRecord.Text = "Update Record";
            bntUpdateRecord.UseVisualStyleBackColor = false;
            // 
            // bntArchiveRecord
            // 
            bntArchiveRecord.BackColor = Color.DarkGreen;
            bntArchiveRecord.FlatAppearance.BorderSize = 0;
            bntArchiveRecord.FlatStyle = FlatStyle.Flat;
            bntArchiveRecord.ForeColor = SystemColors.ControlLightLight;
            bntArchiveRecord.Location = new Point(677, 603);
            bntArchiveRecord.Name = "bntArchiveRecord";
            bntArchiveRecord.Size = new Size(160, 40);
            bntArchiveRecord.TabIndex = 15;
            bntArchiveRecord.Text = "Archive Record";
            bntArchiveRecord.UseVisualStyleBackColor = false;
            // 
            // bntRefresh
            // 
            bntRefresh.BackColor = Color.DarkGreen;
            bntRefresh.FlatAppearance.BorderSize = 0;
            bntRefresh.FlatStyle = FlatStyle.Flat;
            bntRefresh.ForeColor = SystemColors.ControlLightLight;
            bntRefresh.Location = new Point(812, 7);
            bntRefresh.Name = "bntRefresh";
            bntRefresh.Size = new Size(160, 40);
            bntRefresh.TabIndex = 16;
            bntRefresh.Text = "Refresh";
            bntRefresh.UseVisualStyleBackColor = false;
            // 
            // picLogo
            // 
            picLogo.Image = Properties.Resources.Pawfect_Match_Adoption_Logo;
            picLogo.Location = new Point(35, 12);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(125, 62);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 8;
            picLogo.TabStop = false;
            // 
            // Medical_records
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.OldLace;
            ClientSize = new Size(982, 674);
            Controls.Add(bntRefresh);
            Controls.Add(bntArchiveRecord);
            Controls.Add(bntUpdateRecord);
            Controls.Add(bntAdd);
            Controls.Add(dtpNextDueDate);
            Controls.Add(lblNextDate);
            Controls.Add(rtbDescription);
            Controls.Add(lblDescription);
            Controls.Add(dtpRecordDate);
            Controls.Add(lblRecordDate);
            Controls.Add(cmbRecord);
            Controls.Add(lblRecord);
            Controls.Add(dataGridView1);
            Controls.Add(cmbSelect);
            Controls.Add(lblSelect);
            Controls.Add(lblMedical);
            Controls.Add(pnlMedical);
            Name = "Medical_records";
            Text = "Medical_records";
            pnlMedical.ResumeLayout(false);
            pnlMedical.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlMedical;
        private Button bntDashboard;
        private Label lblPawfect;
        private Button bntAnimals;
        private Button bntMedicalRecord;
        private Button bntAdopters;
        private Button bntLogOut;
        private Button bntHistory;
        private Button bntApplications;
        private Label lblMedical;
        private Label lblSelect;
        private ComboBox cmbSelect;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn RecordsID;
        private DataGridViewTextBoxColumn Date;
        private DataGridViewTextBoxColumn Type;
        private DataGridViewTextBoxColumn Description;
        private DataGridViewTextBoxColumn ProviderNotes;
        private DataGridViewTextBoxColumn NextDueDate;
        private DataGridViewTextBoxColumn Column1;
        private Label lblRecord;
        private ComboBox cmbRecord;
        private Label lblRecordDate;
        private DateTimePicker dtpRecordDate;
        private Label lblDescription;
        private RichTextBox rtbDescription;
        private Label lblNextDate;
        private DateTimePicker dtpNextDueDate;
        private Button bntAdd;
        private Button bntUpdateRecord;
        private Button bntArchiveRecord;
        private Button bntRefresh;
        private PictureBox picLogo;
    }
}