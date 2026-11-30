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
            ((System.ComponentModel.ISupportInitialize)dgvAdoptionHistory).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(12, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(351, 54);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Adoption History";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.Location = new Point(24, 92);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(340, 28);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "View your adoption adoption records";
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSearch.Location = new Point(24, 155);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(140, 28);
            lblSearch.TabIndex = 2;
            lblSearch.Text = "Search Animal:";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearch.Location = new Point(170, 155);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(200, 34);
            txtSearch.TabIndex = 3;
            // 
            // dgvAdoptionHistory
            // 
            dgvAdoptionHistory.AllowUserToAddRows = false;
            dgvAdoptionHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAdoptionHistory.BackgroundColor = Color.White;
            dgvAdoptionHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAdoptionHistory.Columns.AddRange(new DataGridViewColumn[] { colAdoptionID, colAnimalName, colSpecies, colAdoptionDate, colAdopterName });
            dgvAdoptionHistory.Location = new Point(24, 232);
            dgvAdoptionHistory.Name = "dgvAdoptionHistory";
            dgvAdoptionHistory.ReadOnly = true;
            dgvAdoptionHistory.RowHeadersVisible = false;
            dgvAdoptionHistory.RowHeadersWidth = 62;
            dgvAdoptionHistory.Size = new Size(900, 350);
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
            btnViewDetails.Location = new Point(44, 614);
            btnViewDetails.Name = "btnViewDetails";
            btnViewDetails.Size = new Size(120, 40);
            btnViewDetails.TabIndex = 5;
            btnViewDetails.Text = "View Details";
            btnViewDetails.UseVisualStyleBackColor = false;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.LightGray;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Location = new Point(202, 614);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(100, 40);
            btnBack.TabIndex = 6;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // AdoptionHistoryForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1078, 694);
            Controls.Add(btnBack);
            Controls.Add(btnViewDetails);
            Controls.Add(dgvAdoptionHistory);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Name = "AdoptionHistoryForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Adoption History";
            ((System.ComponentModel.ISupportInitialize)dgvAdoptionHistory).EndInit();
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
    }
}