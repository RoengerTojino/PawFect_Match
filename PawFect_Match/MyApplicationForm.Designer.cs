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
            panel1 = new Panel();
            lblPawfect = new Label();
            pictureBox1 = new PictureBox();
            bntMyProfile = new Button();
            bntBrowse = new Button();
            bntMyApplication = new Button();
            bntAdoptionHistory = new Button();
            this.bntLogOut = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvApplications).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(275, 9);
            lblTitle.Margin = new Padding(2, 0, 2, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(280, 46);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "My Applications";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.Location = new Point(275, 72);
            lblSubtitle.Margin = new Padding(2, 0, 2, 0);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(258, 23);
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
            dgvApplications.Location = new Point(275, 155);
            dgvApplications.Margin = new Padding(2, 2, 2, 2);
            dgvApplications.Name = "dgvApplications";
            dgvApplications.ReadOnly = true;
            dgvApplications.RowHeadersVisible = false;
            dgvApplications.RowHeadersWidth = 62;
            dgvApplications.Size = new Size(680, 240);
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
            btnViewDetails.Location = new Point(275, 433);
            btnViewDetails.Margin = new Padding(2, 2, 2, 2);
            btnViewDetails.Name = "btnViewDetails";
            btnViewDetails.Size = new Size(96, 32);
            btnViewDetails.TabIndex = 3;
            btnViewDetails.Text = "View Details";
            btnViewDetails.UseVisualStyleBackColor = false;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.DarkGreen;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.ForeColor = SystemColors.Control;
            btnRefresh.Location = new Point(421, 433);
            btnRefresh.Margin = new Padding(2, 2, 2, 2);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(80, 32);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            // 
            // btnCancelApplication
            // 
            btnCancelApplication.BackColor = Color.OrangeRed;
            btnCancelApplication.FlatStyle = FlatStyle.Flat;
            btnCancelApplication.ForeColor = SystemColors.Control;
            btnCancelApplication.Location = new Point(555, 433);
            btnCancelApplication.Margin = new Padding(2, 2, 2, 2);
            btnCancelApplication.Name = "btnCancelApplication";
            btnCancelApplication.Size = new Size(144, 36);
            btnCancelApplication.TabIndex = 5;
            btnCancelApplication.Text = "Cancel Application";
            btnCancelApplication.UseVisualStyleBackColor = false;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.DarkGreen;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.ForeColor = SystemColors.Control;
            btnBack.Location = new Point(755, 437);
            btnBack.Margin = new Padding(2, 2, 2, 2);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(80, 32);
            btnBack.TabIndex = 6;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkGreen;
            panel1.Controls.Add(this.bntLogOut);
            panel1.Controls.Add(bntAdoptionHistory);
            panel1.Controls.Add(bntMyApplication);
            panel1.Controls.Add(bntBrowse);
            panel1.Controls.Add(bntMyProfile);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(lblPawfect);
            panel1.Location = new Point(3, -1);
            panel1.Name = "panel1";
            panel1.Size = new Size(250, 653);
            panel1.TabIndex = 7;
            // 
            // lblPawfect
            // 
            lblPawfect.AutoSize = true;
            lblPawfect.ForeColor = SystemColors.Control;
            lblPawfect.Location = new Point(56, 78);
            lblPawfect.Name = "lblPawfect";
            lblPawfect.Size = new Size(105, 20);
            lblPawfect.TabIndex = 0;
            lblPawfect.Text = "Pawfect Match";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Pawfect_Match_Adoption_Logo;
            pictureBox1.Location = new Point(46, 13);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(125, 62);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // bntMyProfile
            // 
            bntMyProfile.BackColor = Color.PaleGreen;
            bntMyProfile.FlatStyle = FlatStyle.Flat;
            bntMyProfile.Location = new Point(46, 141);
            bntMyProfile.Name = "bntMyProfile";
            bntMyProfile.Size = new Size(140, 40);
            bntMyProfile.TabIndex = 2;
            bntMyProfile.Text = "My Profile";
            bntMyProfile.UseVisualStyleBackColor = false;
            // 
            // bntBrowse
            // 
            bntBrowse.BackColor = Color.PaleGreen;
            bntBrowse.FlatStyle = FlatStyle.Flat;
            bntBrowse.Location = new Point(46, 222);
            bntBrowse.Name = "bntBrowse";
            bntBrowse.Size = new Size(140, 40);
            bntBrowse.TabIndex = 3;
            bntBrowse.Text = "Browse Animals";
            bntBrowse.UseVisualStyleBackColor = false;
            // 
            // bntMyApplication
            // 
            bntMyApplication.BackColor = Color.PaleGreen;
            bntMyApplication.FlatStyle = FlatStyle.Flat;
            bntMyApplication.Location = new Point(46, 306);
            bntMyApplication.Name = "bntMyApplication";
            bntMyApplication.Size = new Size(140, 40);
            bntMyApplication.TabIndex = 4;
            bntMyApplication.Text = "My Application";
            bntMyApplication.UseVisualStyleBackColor = false;
            // 
            // bntAdoptionHistory
            // 
            bntAdoptionHistory.BackColor = Color.PaleGreen;
            bntAdoptionHistory.FlatStyle = FlatStyle.Flat;
            bntAdoptionHistory.Location = new Point(46, 385);
            bntAdoptionHistory.Name = "bntAdoptionHistory";
            bntAdoptionHistory.Size = new Size(140, 40);
            bntAdoptionHistory.TabIndex = 5;
            bntAdoptionHistory.Text = "Adoption History";
            bntAdoptionHistory.UseVisualStyleBackColor = false;
            // 
            // bntLogOut
            // 
            this.bntLogOut.BackColor = Color.OrangeRed;
            this.bntLogOut.FlatAppearance.BorderSize = 0;
            this.bntLogOut.FlatStyle = FlatStyle.Flat;
            this.bntLogOut.ForeColor = SystemColors.Control;
            this.bntLogOut.Location = new Point(46, 602);
            this.bntLogOut.Name = "bntLogOut";
            this.bntLogOut.Size = new Size(140, 40);
            this.bntLogOut.TabIndex = 6;
            this.bntLogOut.Text = "Log-Out";
            this.bntLogOut.UseVisualStyleBackColor = false;
            // 
            // MyApplicationForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.OldLace;
            ClientSize = new Size(982, 653);
            Controls.Add(panel1);
            Controls.Add(btnBack);
            Controls.Add(btnCancelApplication);
            Controls.Add(btnRefresh);
            Controls.Add(btnViewDetails);
            Controls.Add(dgvApplications);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Margin = new Padding(2, 2, 2, 2);
            Name = "MyApplicationForm";
            Text = "S";
            ((System.ComponentModel.ISupportInitialize)dgvApplications).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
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
        private Panel panel1;
        private PictureBox pictureBox1;
        private Label lblPawfect;
        private Button bntMyProfile;
        private Button button4;
        private Button bntAdoptionHistory;
        private Button bntLogOut;
        private Button bntMyApplication;
        private Button bntBrowse;
    }
}