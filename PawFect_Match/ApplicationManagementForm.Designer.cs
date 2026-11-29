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
            ((System.ComponentModel.ISupportInitialize)dgvApplications).BeginInit();
            SuspendLayout();
            // 
            // lbltitle
            // 
            lbltitle.AutoSize = true;
            lbltitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbltitle.Location = new Point(12, 9);
            lbltitle.Name = "lbltitle";
            lbltitle.Size = new Size(502, 54);
            lbltitle.TabIndex = 0;
            lbltitle.Text = "Application Management";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.Location = new Point(12, 83);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(382, 28);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Review and manage adoption applications";
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSearch.Location = new Point(12, 124);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(188, 28);
            lblSearch.TabIndex = 2;
            lblSearch.Text = "Search Applications:";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearch.Location = new Point(206, 124);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(200, 34);
            txtSearch.TabIndex = 3;
            // 
            // lblStatusFilter
            // 
            lblStatusFilter.AutoSize = true;
            lblStatusFilter.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStatusFilter.Location = new Point(12, 164);
            lblStatusFilter.Name = "lblStatusFilter";
            lblStatusFilter.Size = new Size(118, 28);
            lblStatusFilter.TabIndex = 4;
            lblStatusFilter.Text = "Status Filter:";
            // 
            // cmbStatusFilter
            // 
            cmbStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatusFilter.FormattingEnabled = true;
            cmbStatusFilter.Location = new Point(206, 164);
            cmbStatusFilter.Name = "cmbStatusFilter";
            cmbStatusFilter.Size = new Size(150, 33);
            cmbStatusFilter.TabIndex = 5;
            // 
            // dgvApplications
            // 
            dgvApplications.AllowUserToAddRows = false;
            dgvApplications.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvApplications.BackgroundColor = Color.White;
            dgvApplications.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvApplications.Columns.AddRange(new DataGridViewColumn[] { colApplicationID, colAdopterName, colAnimalName, colDateSubmitted, colStatus });
            dgvApplications.Location = new Point(55, 219);
            dgvApplications.Name = "dgvApplications";
            dgvApplications.ReadOnly = true;
            dgvApplications.RowHeadersVisible = false;
            dgvApplications.RowHeadersWidth = 62;
            dgvApplications.Size = new Size(900, 300);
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
            btnViewDetails.Location = new Point(97, 548);
            btnViewDetails.Name = "btnViewDetails";
            btnViewDetails.Size = new Size(120, 40);
            btnViewDetails.TabIndex = 7;
            btnViewDetails.Text = "View Details";
            btnViewDetails.UseVisualStyleBackColor = false;
            // 
            // btnApprove
            // 
            btnApprove.BackColor = Color.LightGreen;
            btnApprove.FlatStyle = FlatStyle.Flat;
            btnApprove.Location = new Point(376, 548);
            btnApprove.Name = "btnApprove";
            btnApprove.Size = new Size(100, 40);
            btnApprove.TabIndex = 8;
            btnApprove.Text = "Approve";
            btnApprove.UseVisualStyleBackColor = false;
            // 
            // btnReject
            // 
            btnReject.BackColor = Color.LightCoral;
            btnReject.FlatStyle = FlatStyle.Flat;
            btnReject.Location = new Point(503, 548);
            btnReject.Name = "btnReject";
            btnReject.Size = new Size(100, 40);
            btnReject.TabIndex = 9;
            btnReject.Text = "Reject";
            btnReject.UseVisualStyleBackColor = false;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.LightGray;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Location = new Point(711, 548);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(100, 40);
            btnRefresh.TabIndex = 10;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.LightGray;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Location = new Point(838, 548);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(100, 40);
            btnBack.TabIndex = 11;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // ApplicationManagementForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(978, 594);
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
            Name = "ApplicationManagementForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Application Management";
            ((System.ComponentModel.ISupportInitialize)dgvApplications).EndInit();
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
    }
}