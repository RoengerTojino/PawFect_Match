namespace PawFect_Match
{
    partial class ApplicationManagementForm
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
            lbltitle = new Label();
            lblSubtitle = new Label();
            lblSearch = new Label();
            txtSearch = new TextBox();
            lblStatusFilter = new Label();
            cmbStatusFilter = new ComboBox();
            dgvApplications = new DataGridView();
            colApplicationID = new DataGridViewTextBoxColumn();
            colAdopterName = new DataGridViewTextBoxColumn();
            colAnimalName = new DataGridViewTextBoxColumn();
            colDateSubmitted = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            btnViewDetails = new Button();
            btnApprove = new Button();
            btnReject = new Button();
            btnRefresh = new Button();
            btnBack = new Button();
            panel1 = new Panel();
            lblPawfect = new Label();
            pictureBox1 = new PictureBox();
            bntDashboard = new Button();
            bntAnimals = new Button();
            bntMedicalRecords = new Button();
            bntAdopter = new Button();
            bntApplication = new Button();
            bntHistory = new Button();
            bntLogOut = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvApplications).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lbltitle
            // 
            lbltitle.AutoSize = true;
            lbltitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbltitle.Location = new Point(253, 9);
            lbltitle.Margin = new Padding(2, 0, 2, 0);
            lbltitle.Name = "lbltitle";
            lbltitle.Size = new Size(426, 46);
            lbltitle.TabIndex = 0;
            lbltitle.Text = "Application Management";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.Location = new Point(266, 67);
            lblSubtitle.Margin = new Padding(2, 0, 2, 0);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(333, 23);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Review and manage adoption applications";
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSearch.Location = new Point(266, 100);
            lblSearch.Margin = new Padding(2, 0, 2, 0);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(163, 23);
            lblSearch.TabIndex = 2;
            lblSearch.Text = "Search Applications:";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearch.Location = new Point(421, 100);
            txtSearch.Margin = new Padding(2, 2, 2, 2);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(161, 30);
            txtSearch.TabIndex = 3;
            // 
            // lblStatusFilter
            // 
            lblStatusFilter.AutoSize = true;
            lblStatusFilter.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStatusFilter.Location = new Point(266, 132);
            lblStatusFilter.Margin = new Padding(2, 0, 2, 0);
            lblStatusFilter.Name = "lblStatusFilter";
            lblStatusFilter.Size = new Size(102, 23);
            lblStatusFilter.TabIndex = 4;
            lblStatusFilter.Text = "Status Filter:";
            // 
            // cmbStatusFilter
            // 
            cmbStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatusFilter.FormattingEnabled = true;
            cmbStatusFilter.Location = new Point(421, 132);
            cmbStatusFilter.Margin = new Padding(2, 2, 2, 2);
            cmbStatusFilter.Name = "cmbStatusFilter";
            cmbStatusFilter.Size = new Size(121, 28);
            cmbStatusFilter.TabIndex = 5;
            // 
            // dgvApplications
            // 
            dgvApplications.AllowUserToAddRows = false;
            dgvApplications.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvApplications.BackgroundColor = Color.White;
            dgvApplications.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvApplications.Columns.AddRange(new DataGridViewColumn[] { colApplicationID, colAdopterName, colAnimalName, colDateSubmitted, colStatus });
            dgvApplications.Location = new Point(253, 207);
            dgvApplications.Margin = new Padding(2, 2, 2, 2);
            dgvApplications.Name = "dgvApplications";
            dgvApplications.ReadOnly = true;
            dgvApplications.RowHeadersVisible = false;
            dgvApplications.RowHeadersWidth = 62;
            dgvApplications.Size = new Size(720, 240);
            dgvApplications.TabIndex = 6;
            // 
            // colApplicationID
            // 
            colApplicationID.HeaderText = "Application ID";
            colApplicationID.MinimumWidth = 8;
            colApplicationID.Name = "colApplicationID";
            colApplicationID.ReadOnly = true;
            // 
            // colAdopterName
            // 
            colAdopterName.HeaderText = "Adopter Name";
            colAdopterName.MinimumWidth = 8;
            colAdopterName.Name = "colAdopterName";
            colAdopterName.ReadOnly = true;
            // 
            // colAnimalName
            // 
            colAnimalName.HeaderText = "Animal Name";
            colAnimalName.MinimumWidth = 8;
            colAnimalName.Name = "colAnimalName";
            colAnimalName.ReadOnly = true;
            // 
            // colDateSubmitted
            // 
            colDateSubmitted.HeaderText = "Date Submitted";
            colDateSubmitted.MinimumWidth = 8;
            colDateSubmitted.Name = "colDateSubmitted";
            colDateSubmitted.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 8;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // btnViewDetails
            // 
            btnViewDetails.BackColor = Color.LightGreen;
            btnViewDetails.FlatStyle = FlatStyle.Flat;
            btnViewDetails.Location = new Point(266, 470);
            btnViewDetails.Margin = new Padding(2, 2, 2, 2);
            btnViewDetails.Name = "btnViewDetails";
            btnViewDetails.Size = new Size(96, 32);
            btnViewDetails.TabIndex = 7;
            btnViewDetails.Text = "View Details";
            btnViewDetails.UseVisualStyleBackColor = false;
            // 
            // btnApprove
            // 
            btnApprove.BackColor = Color.LightGreen;
            btnApprove.FlatStyle = FlatStyle.Flat;
            btnApprove.Location = new Point(489, 470);
            btnApprove.Margin = new Padding(2, 2, 2, 2);
            btnApprove.Name = "btnApprove";
            btnApprove.Size = new Size(80, 32);
            btnApprove.TabIndex = 8;
            btnApprove.Text = "Approve";
            btnApprove.UseVisualStyleBackColor = false;
            // 
            // btnReject
            // 
            btnReject.BackColor = Color.LightCoral;
            btnReject.FlatStyle = FlatStyle.Flat;
            btnReject.Location = new Point(590, 470);
            btnReject.Margin = new Padding(2, 2, 2, 2);
            btnReject.Name = "btnReject";
            btnReject.Size = new Size(80, 32);
            btnReject.TabIndex = 9;
            btnReject.Text = "Reject";
            btnReject.UseVisualStyleBackColor = false;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.DarkGreen;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.ForeColor = SystemColors.Control;
            btnRefresh.Location = new Point(757, 470);
            btnRefresh.Margin = new Padding(2, 2, 2, 2);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(80, 32);
            btnRefresh.TabIndex = 10;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.DarkGreen;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.ForeColor = SystemColors.Control;
            btnBack.Location = new Point(858, 470);
            btnBack.Margin = new Padding(2, 2, 2, 2);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(80, 32);
            btnBack.TabIndex = 11;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkGreen;
            panel1.Controls.Add(bntLogOut);
            panel1.Controls.Add(bntHistory);
            panel1.Controls.Add(bntApplication);
            panel1.Controls.Add(bntAdopter);
            panel1.Controls.Add(bntMedicalRecords);
            panel1.Controls.Add(bntAnimals);
            panel1.Controls.Add(bntDashboard);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(lblPawfect);
            panel1.Location = new Point(2, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(237, 650);
            panel1.TabIndex = 12;
            // 
            // lblPawfect
            // 
            lblPawfect.AutoSize = true;
            lblPawfect.ForeColor = SystemColors.Control;
            lblPawfect.Location = new Point(51, 75);
            lblPawfect.Name = "lblPawfect";
            lblPawfect.Size = new Size(105, 20);
            lblPawfect.TabIndex = 0;
            lblPawfect.Text = "Pawfect Match";
            lblPawfect.Click += lblPawfect_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Pawfect_Match_Adoption_Logo;
            pictureBox1.Location = new Point(41, 10);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(125, 62);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // bntDashboard
            // 
            bntDashboard.BackColor = Color.PaleGreen;
            bntDashboard.FlatStyle = FlatStyle.Flat;
            bntDashboard.Location = new Point(41, 122);
            bntDashboard.Name = "bntDashboard";
            bntDashboard.Size = new Size(140, 40);
            bntDashboard.TabIndex = 2;
            bntDashboard.Text = "Dashboard";
            bntDashboard.UseVisualStyleBackColor = false;
            // 
            // bntAnimals
            // 
            bntAnimals.BackColor = Color.PaleGreen;
            bntAnimals.FlatStyle = FlatStyle.Flat;
            bntAnimals.Location = new Point(41, 194);
            bntAnimals.Name = "bntAnimals";
            bntAnimals.Size = new Size(140, 40);
            bntAnimals.TabIndex = 3;
            bntAnimals.Text = "Animals";
            bntAnimals.UseVisualStyleBackColor = false;
            // 
            // bntMedicalRecords
            // 
            bntMedicalRecords.BackColor = Color.PaleGreen;
            bntMedicalRecords.FlatStyle = FlatStyle.Flat;
            bntMedicalRecords.Location = new Point(41, 263);
            bntMedicalRecords.Name = "bntMedicalRecords";
            bntMedicalRecords.Size = new Size(140, 40);
            bntMedicalRecords.TabIndex = 4;
            bntMedicalRecords.Text = "Medical Records";
            bntMedicalRecords.UseVisualStyleBackColor = false;
            // 
            // bntAdopter
            // 
            bntAdopter.BackColor = Color.PaleGreen;
            bntAdopter.FlatStyle = FlatStyle.Flat;
            bntAdopter.Location = new Point(41, 327);
            bntAdopter.Name = "bntAdopter";
            bntAdopter.Size = new Size(140, 40);
            bntAdopter.TabIndex = 5;
            bntAdopter.Text = "Adopter";
            bntAdopter.UseVisualStyleBackColor = false;
            // 
            // bntApplication
            // 
            bntApplication.BackColor = Color.PaleGreen;
            bntApplication.FlatStyle = FlatStyle.Flat;
            bntApplication.Location = new Point(41, 392);
            bntApplication.Name = "bntApplication";
            bntApplication.Size = new Size(140, 40);
            bntApplication.TabIndex = 6;
            bntApplication.Text = "Applications";
            bntApplication.UseVisualStyleBackColor = false;
            // 
            // bntHistory
            // 
            bntHistory.BackColor = Color.PaleGreen;
            bntHistory.FlatStyle = FlatStyle.Flat;
            bntHistory.Location = new Point(41, 460);
            bntHistory.Name = "bntHistory";
            bntHistory.Size = new Size(140, 40);
            bntHistory.TabIndex = 7;
            bntHistory.Text = "History";
            bntHistory.UseVisualStyleBackColor = false;
            // 
            // bntLogOut
            // 
            bntLogOut.BackColor = Color.OrangeRed;
            bntLogOut.FlatAppearance.BorderSize = 0;
            bntLogOut.FlatStyle = FlatStyle.Flat;
            bntLogOut.ForeColor = SystemColors.Control;
            bntLogOut.Location = new Point(41, 599);
            bntLogOut.Name = "bntLogOut";
            bntLogOut.Size = new Size(140, 40);
            bntLogOut.TabIndex = 8;
            bntLogOut.Text = "Log-Out";
            bntLogOut.UseVisualStyleBackColor = false;
            // 
            // ApplicationManagementForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.OldLace;
            ClientSize = new Size(982, 653);
            Controls.Add(panel1);
            Controls.Add(btnBack);
            Controls.Add(btnRefresh);
            Controls.Add(btnReject);
            Controls.Add(btnApprove);
            Controls.Add(btnViewDetails);
            Controls.Add(dgvApplications);
            Controls.Add(cmbStatusFilter);
            Controls.Add(lblStatusFilter);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(lblSubtitle);
            Controls.Add(lbltitle);
            Margin = new Padding(2, 2, 2, 2);
            Name = "ApplicationManagementForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Application Management";
            ((System.ComponentModel.ISupportInitialize)dgvApplications).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbltitle;
        private Label lblSubtitle;
        private Label lblSearch;
        private TextBox txtSearch;
        private Label lblStatusFilter;
        private ComboBox cmbStatusFilter;
        private DataGridView dgvApplications;
        private DataGridViewTextBoxColumn colApplicationID;
        private DataGridViewTextBoxColumn colAdopterName;
        private DataGridViewTextBoxColumn colAnimalName;
        private DataGridViewTextBoxColumn colDateSubmitted;
        private DataGridViewTextBoxColumn colStatus;
        private Button btnViewDetails;
        private Button btnApprove;
        private Button btnReject;
        private Button btnRefresh;
        private Button btnBack;
        private Panel panel1;
        private PictureBox pictureBox1;
        private Label lblPawfect;
        private Button bntLogOut;
        private Button bntHistory;
        private Button bntApplication;
        private Button bntAdopter;
        private Button bntMedicalRecords;
        private Button bntAnimals;
        private Button bntDashboard;
    }
}