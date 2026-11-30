namespace PawFect_Match
{
    partial class AdoptionHistoryForm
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
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblSearch = new Label();
            txtSearch = new TextBox();
            dgvAdoptionHistory = new DataGridView();
            colAdoptionID = new DataGridViewTextBoxColumn();
            colAnimalName = new DataGridViewTextBoxColumn();
            colSpecies = new DataGridViewTextBoxColumn();
            colAdoptionDate = new DataGridViewTextBoxColumn();
            colAdopterName = new DataGridViewTextBoxColumn();
            btnViewDetails = new Button();
            btnBack = new Button();
            bntRefresh = new Button();
            pnlSidebar = new Panel();
            lblPawfect = new Label();
            picLogo = new PictureBox();
            bntDashboard = new Button();
            bntMedicalRecord = new Button();
            lblAnimals = new Button();
            bntAdopter = new Button();
            bntApplications = new Button();
            bntHistory = new Button();
            bntLogOut = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvAdoptionHistory).BeginInit();
            pnlSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(254, 9);
            lblTitle.Margin = new Padding(2, 0, 2, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(299, 46);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Adoption History";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.Location = new Point(263, 76);
            lblSubtitle.Margin = new Padding(2, 0, 2, 0);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(294, 23);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "View your adoption adoption records";
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSearch.Location = new Point(254, 154);
            lblSearch.Margin = new Padding(2, 0, 2, 0);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(123, 23);
            lblSearch.TabIndex = 2;
            lblSearch.Text = "Search Animal:";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearch.Location = new Point(371, 154);
            txtSearch.Margin = new Padding(2, 2, 2, 2);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(161, 30);
            txtSearch.TabIndex = 3;
            // 
            // dgvAdoptionHistory
            // 
            dgvAdoptionHistory.AllowUserToAddRows = false;
            dgvAdoptionHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAdoptionHistory.BackgroundColor = Color.White;
            dgvAdoptionHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAdoptionHistory.Columns.AddRange(new DataGridViewColumn[] { colAdoptionID, colAnimalName, colSpecies, colAdoptionDate, colAdopterName });
            dgvAdoptionHistory.Location = new Point(254, 188);
            dgvAdoptionHistory.Margin = new Padding(2, 2, 2, 2);
            dgvAdoptionHistory.Name = "dgvAdoptionHistory";
            dgvAdoptionHistory.ReadOnly = true;
            dgvAdoptionHistory.RowHeadersVisible = false;
            dgvAdoptionHistory.RowHeadersWidth = 62;
            dgvAdoptionHistory.Size = new Size(704, 269);
            dgvAdoptionHistory.TabIndex = 4;
            // 
            // colAdoptionID
            // 
            colAdoptionID.HeaderText = "AdoptionID";
            colAdoptionID.MinimumWidth = 8;
            colAdoptionID.Name = "colAdoptionID";
            colAdoptionID.ReadOnly = true;
            // 
            // colAnimalName
            // 
            colAnimalName.HeaderText = "Animal Name";
            colAnimalName.MinimumWidth = 8;
            colAnimalName.Name = "colAnimalName";
            colAnimalName.ReadOnly = true;
            // 
            // colSpecies
            // 
            colSpecies.HeaderText = "Species";
            colSpecies.MinimumWidth = 8;
            colSpecies.Name = "colSpecies";
            colSpecies.ReadOnly = true;
            // 
            // colAdoptionDate
            // 
            colAdoptionDate.HeaderText = "Adoption Date";
            colAdoptionDate.MinimumWidth = 8;
            colAdoptionDate.Name = "colAdoptionDate";
            colAdoptionDate.ReadOnly = true;
            // 
            // colAdopterName
            // 
            colAdopterName.HeaderText = "Adopter Name";
            colAdopterName.MinimumWidth = 8;
            colAdopterName.Name = "colAdopterName";
            colAdopterName.ReadOnly = true;
            // 
            // btnViewDetails
            // 
            btnViewDetails.BackColor = Color.LightGreen;
            btnViewDetails.FlatStyle = FlatStyle.Flat;
            btnViewDetails.Location = new Point(263, 487);
            btnViewDetails.Margin = new Padding(2, 2, 2, 2);
            btnViewDetails.Name = "btnViewDetails";
            btnViewDetails.Size = new Size(96, 32);
            btnViewDetails.TabIndex = 5;
            btnViewDetails.Text = "View Details";
            btnViewDetails.UseVisualStyleBackColor = false;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.LightGray;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Location = new Point(390, 487);
            btnBack.Margin = new Padding(2, 2, 2, 2);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(80, 32);
            btnBack.TabIndex = 6;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // bntRefresh
            // 
            bntRefresh.BackColor = Color.DarkGreen;
            bntRefresh.ForeColor = SystemColors.Control;
            bntRefresh.Location = new Point(830, 15);
            bntRefresh.Name = "bntRefresh";
            bntRefresh.Size = new Size(140, 40);
            bntRefresh.TabIndex = 7;
            bntRefresh.Text = "Refresh";
            bntRefresh.UseVisualStyleBackColor = false;
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.DarkGreen;
            pnlSidebar.Controls.Add(bntLogOut);
            pnlSidebar.Controls.Add(bntHistory);
            pnlSidebar.Controls.Add(bntApplications);
            pnlSidebar.Controls.Add(bntAdopter);
            pnlSidebar.Controls.Add(lblAnimals);
            pnlSidebar.Controls.Add(bntMedicalRecord);
            pnlSidebar.Controls.Add(bntDashboard);
            pnlSidebar.Controls.Add(picLogo);
            pnlSidebar.Controls.Add(lblPawfect);
            pnlSidebar.Location = new Point(2, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(207, 650);
            pnlSidebar.TabIndex = 8;
            // 
            // lblPawfect
            // 
            lblPawfect.AutoSize = true;
            lblPawfect.ForeColor = SystemColors.Control;
            lblPawfect.Location = new Point(50, 79);
            lblPawfect.Name = "lblPawfect";
            lblPawfect.Size = new Size(105, 20);
            lblPawfect.TabIndex = 0;
            lblPawfect.Text = "Pawfect Match";
            // 
            // picLogo
            // 
            picLogo.Image = Properties.Resources.Pawfect_Match_Adoption_Logo;
            picLogo.Location = new Point(40, 12);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(125, 62);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 1;
            picLogo.TabStop = false;
            // 
            // bntDashboard
            // 
            bntDashboard.BackColor = Color.PaleGreen;
            bntDashboard.FlatStyle = FlatStyle.Flat;
            bntDashboard.Location = new Point(25, 144);
            bntDashboard.Name = "bntDashboard";
            bntDashboard.Size = new Size(140, 40);
            bntDashboard.TabIndex = 2;
            bntDashboard.Text = "Dashboard";
            bntDashboard.UseVisualStyleBackColor = false;
            // 
            // bntMedicalRecord
            // 
            bntMedicalRecord.BackColor = Color.PaleGreen;
            bntMedicalRecord.FlatStyle = FlatStyle.Flat;
            bntMedicalRecord.Location = new Point(25, 291);
            bntMedicalRecord.Name = "bntMedicalRecord";
            bntMedicalRecord.Size = new Size(140, 40);
            bntMedicalRecord.TabIndex = 3;
            bntMedicalRecord.Text = "Medical Records";
            bntMedicalRecord.UseVisualStyleBackColor = false;
            // 
            // lblAnimals
            // 
            lblAnimals.BackColor = Color.PaleGreen;
            lblAnimals.FlatStyle = FlatStyle.Flat;
            lblAnimals.Location = new Point(25, 218);
            lblAnimals.Name = "lblAnimals";
            lblAnimals.Size = new Size(140, 40);
            lblAnimals.TabIndex = 4;
            lblAnimals.Text = "Animals";
            lblAnimals.UseVisualStyleBackColor = false;
            // 
            // bntAdopter
            // 
            bntAdopter.BackColor = Color.PaleGreen;
            bntAdopter.FlatStyle = FlatStyle.Flat;
            bntAdopter.Location = new Point(25, 360);
            bntAdopter.Name = "bntAdopter";
            bntAdopter.Size = new Size(140, 40);
            bntAdopter.TabIndex = 5;
            bntAdopter.Text = "Adopter";
            bntAdopter.UseVisualStyleBackColor = false;
            // 
            // bntApplications
            // 
            bntApplications.BackColor = Color.PaleGreen;
            bntApplications.FlatStyle = FlatStyle.Flat;
            bntApplications.Location = new Point(25, 428);
            bntApplications.Name = "bntApplications";
            bntApplications.Size = new Size(140, 40);
            bntApplications.TabIndex = 6;
            bntApplications.Text = "Applications";
            bntApplications.UseVisualStyleBackColor = false;
            // 
            // bntHistory
            // 
            bntHistory.BackColor = Color.PaleGreen;
            bntHistory.FlatStyle = FlatStyle.Flat;
            bntHistory.Location = new Point(25, 497);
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
            bntLogOut.Location = new Point(25, 601);
            bntLogOut.Name = "bntLogOut";
            bntLogOut.Size = new Size(140, 40);
            bntLogOut.TabIndex = 9;
            bntLogOut.Text = "Log-Out";
            bntLogOut.UseVisualStyleBackColor = false;
            // 
            // AdoptionHistoryForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.OldLace;
            ClientSize = new Size(982, 653);
            Controls.Add(pnlSidebar);
            Controls.Add(bntRefresh);
            Controls.Add(btnBack);
            Controls.Add(btnViewDetails);
            Controls.Add(dgvAdoptionHistory);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Margin = new Padding(2, 2, 2, 2);
            Name = "AdoptionHistoryForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Adoption History";
            ((System.ComponentModel.ISupportInitialize)dgvAdoptionHistory).EndInit();
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblSearch;
        private TextBox txtSearch;
        private DataGridView dgvAdoptionHistory;
        private DataGridViewTextBoxColumn colAdoptionID;
        private DataGridViewTextBoxColumn colAnimalName;
        private DataGridViewTextBoxColumn colSpecies;
        private DataGridViewTextBoxColumn colAdoptionDate;
        private DataGridViewTextBoxColumn colAdopterName;
        private Button btnViewDetails;
        private Button btnBack;
        private Button bntRefresh;
        private Panel pnlSidebar;
        private PictureBox picLogo;
        private Label lblPawfect;
        private Button bntHistory;
        private Button bntApplications;
        private Button bntAdopter;
        private Button lblAnimals;
        private Button bntMedicalRecord;
        private Button bntDashboard;
        private Button bntLogOut;
    }
}