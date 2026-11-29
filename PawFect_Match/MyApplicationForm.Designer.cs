namespace PawFect_Match
{
    partial class MyApplicationForm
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
            dgvApplications = new DataGridView();
            colApplicationID = new DataGridViewTextBoxColumn();
            colAnimalName = new DataGridViewTextBoxColumn();
            colDateSubmitted = new DataGridViewTextBoxColumn();
            colstatus = new DataGridViewTextBoxColumn();
            colLastUpdated = new DataGridViewTextBoxColumn();
            btnViewDetails = new Button();
            btnRefresh = new Button();
            btnCancelApplication = new Button();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvApplications).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(12, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(328, 54);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "My Applications";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.Location = new Point(12, 87);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(298, 28);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Track your adoption applications";
            // 
            // dgvApplications
            // 
            dgvApplications.AllowUserToAddRows = false;
            dgvApplications.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvApplications.BackgroundColor = Color.White;
            dgvApplications.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvApplications.Columns.AddRange(new DataGridViewColumn[] { colApplicationID, colAnimalName, colDateSubmitted, colstatus, colLastUpdated });
            dgvApplications.Location = new Point(38, 140);
            dgvApplications.Name = "dgvApplications";
            dgvApplications.ReadOnly = true;
            dgvApplications.RowHeadersVisible = false;
            dgvApplications.RowHeadersWidth = 62;
            dgvApplications.Size = new Size(850, 300);
            dgvApplications.TabIndex = 2;
            // 
            // colApplicationID
            // 
            colApplicationID.HeaderText = "Application ID";
            colApplicationID.MinimumWidth = 8;
            colApplicationID.Name = "colApplicationID";
            colApplicationID.ReadOnly = true;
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
            // colstatus
            // 
            colstatus.HeaderText = "Status";
            colstatus.MinimumWidth = 8;
            colstatus.Name = "colstatus";
            colstatus.ReadOnly = true;
            // 
            // colLastUpdated
            // 
            colLastUpdated.HeaderText = "Last Updated";
            colLastUpdated.MinimumWidth = 8;
            colLastUpdated.Name = "colLastUpdated";
            colLastUpdated.ReadOnly = true;
            // 
            // btnViewDetails
            // 
            btnViewDetails.BackColor = Color.LightGreen;
            btnViewDetails.FlatStyle = FlatStyle.Flat;
            btnViewDetails.Location = new Point(38, 487);
            btnViewDetails.Name = "btnViewDetails";
            btnViewDetails.Size = new Size(120, 40);
            btnViewDetails.TabIndex = 3;
            btnViewDetails.Text = "View Details";
            btnViewDetails.UseVisualStyleBackColor = false;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.LightGray;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Location = new Point(220, 487);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(100, 40);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            // 
            // btnCancelApplication
            // 
            btnCancelApplication.BackColor = Color.LightGray;
            btnCancelApplication.FlatStyle = FlatStyle.Flat;
            btnCancelApplication.Location = new Point(388, 487);
            btnCancelApplication.Name = "btnCancelApplication";
            btnCancelApplication.Size = new Size(180, 45);
            btnCancelApplication.TabIndex = 5;
            btnCancelApplication.Text = "Cancel Application";
            btnCancelApplication.UseVisualStyleBackColor = false;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.LightGray;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Location = new Point(428, 542);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(100, 40);
            btnBack.TabIndex = 6;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // MyApplicationForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(978, 594);
            Controls.Add(btnBack);
            Controls.Add(btnCancelApplication);
            Controls.Add(btnRefresh);
            Controls.Add(btnViewDetails);
            Controls.Add(dgvApplications);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Name = "MyApplicationForm";
            Text = "My Applications";
            ((System.ComponentModel.ISupportInitialize)dgvApplications).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private DataGridView dgvApplications;
        private DataGridViewTextBoxColumn colApplicationID;
        private DataGridViewTextBoxColumn colAnimalName;
        private DataGridViewTextBoxColumn colDateSubmitted;
        private DataGridViewTextBoxColumn colstatus;
        private DataGridViewTextBoxColumn colLastUpdated;
        private Button btnViewDetails;
        private Button btnRefresh;
        private Button btnCancelApplication;
        private Button btnBack;
    }
}