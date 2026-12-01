namespace PawFect_Match
{
    partial class Admin_Dashboard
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
            panel1 = new Panel();
            pnlSideBar = new Panel();
            picLogo = new PictureBox();
            bntLogOut = new Button();
            bntHistory = new Button();
            bntApplications = new Button();
            bntAdopters = new Button();
            bntMedicals = new Button();
            bntAnimals = new Button();
            bntDashboard = new Button();
            lblLogo = new Label();
            lblAdmin = new Label();
            lblWelcome = new Label();
            pnlAnimalcards = new Panel();
            lblTotalAnimalCounts = new Label();
            lblTotalAnimals = new Label();
            pnlApplications = new Panel();
            lblTotalApplications = new Label();
            lblApplications = new Label();
            pnlAdopters = new Panel();
            lblTotalAdoptions = new Label();
            lblCompletedAdoptions = new Label();
            pnlAvailable = new Panel();
            lblTotalAvailableAnimals = new Label();
            lblAvailableAnimals = new Label();
            bntRefresh = new Button();
            dgvRecentApplications = new DataGridView();
            lblRecent = new Label();
            pnlSideBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            pnlAnimalcards.SuspendLayout();
            pnlApplications.SuspendLayout();
            pnlAdopters.SuspendLayout();
            pnlAvailable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentApplications).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Location = new Point(3, 2);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(0, 0);
            panel1.TabIndex = 0;
            // 
            // pnlSideBar
            // 
            pnlSideBar.BackColor = Color.DarkGreen;
            pnlSideBar.Controls.Add(picLogo);
            pnlSideBar.Controls.Add(bntLogOut);
            pnlSideBar.Controls.Add(bntHistory);
            pnlSideBar.Controls.Add(bntApplications);
            pnlSideBar.Controls.Add(bntAdopters);
            pnlSideBar.Controls.Add(bntMedicals);
            pnlSideBar.Controls.Add(bntAnimals);
            pnlSideBar.Controls.Add(bntDashboard);
            pnlSideBar.Controls.Add(lblLogo);
            pnlSideBar.Location = new Point(3, 2);
            pnlSideBar.Margin = new Padding(3, 2, 3, 2);
            pnlSideBar.Name = "pnlSideBar";
            pnlSideBar.Size = new Size(184, 450);
            pnlSideBar.TabIndex = 1;
            // 
            // picLogo
            // 
            picLogo.Image = Properties.Resources.Pawfect_Match_Adoption_Logo;
            picLogo.Location = new Point(32, 5);
            picLogo.Margin = new Padding(3, 2, 3, 2);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(109, 46);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 8;
            picLogo.TabStop = false;
            // 
            // bntLogOut
            // 
            bntLogOut.BackColor = Color.OrangeRed;
            bntLogOut.ForeColor = SystemColors.ControlLightLight;
            bntLogOut.Location = new Point(16, 410);
            bntLogOut.Margin = new Padding(3, 2, 3, 2);
            bntLogOut.Name = "bntLogOut";
            bntLogOut.Size = new Size(158, 30);
            bntLogOut.TabIndex = 7;
            bntLogOut.Text = "Log-Out";
            bntLogOut.UseVisualStyleBackColor = false;
            // 
            // bntHistory
            // 
            bntHistory.BackColor = Color.LightGreen;
            bntHistory.Location = new Point(16, 332);
            bntHistory.Margin = new Padding(3, 2, 3, 2);
            bntHistory.Name = "bntHistory";
            bntHistory.Size = new Size(158, 30);
            bntHistory.TabIndex = 6;
            bntHistory.Text = "Adoption History";
            bntHistory.UseVisualStyleBackColor = false;
            bntHistory.Click += bntHistory_Click_1;
            // 
            // bntApplications
            // 
            bntApplications.BackColor = Color.LightGreen;
            bntApplications.Location = new Point(16, 278);
            bntApplications.Margin = new Padding(3, 2, 3, 2);
            bntApplications.Name = "bntApplications";
            bntApplications.Size = new Size(158, 30);
            bntApplications.TabIndex = 5;
            bntApplications.Text = "Applications";
            bntApplications.UseVisualStyleBackColor = false;
            // 
            // bntAdopters
            // 
            bntAdopters.BackColor = Color.LightGreen;
            bntAdopters.Location = new Point(16, 229);
            bntAdopters.Margin = new Padding(3, 2, 3, 2);
            bntAdopters.Name = "bntAdopters";
            bntAdopters.Size = new Size(158, 30);
            bntAdopters.TabIndex = 4;
            bntAdopters.Text = "Manage Adopters";
            bntAdopters.UseVisualStyleBackColor = false;
            // 
            // bntMedicals
            // 
            bntMedicals.BackColor = Color.LightGreen;
            bntMedicals.Location = new Point(16, 175);
            bntMedicals.Margin = new Padding(3, 2, 3, 2);
            bntMedicals.Name = "bntMedicals";
            bntMedicals.Size = new Size(158, 30);
            bntMedicals.TabIndex = 3;
            bntMedicals.Text = "Medical Records";
            bntMedicals.UseVisualStyleBackColor = false;
            // 
            // bntAnimals
            // 
            bntAnimals.BackColor = Color.LightGreen;
            bntAnimals.Location = new Point(16, 124);
            bntAnimals.Margin = new Padding(3, 2, 3, 2);
            bntAnimals.Name = "bntAnimals";
            bntAnimals.Size = new Size(158, 30);
            bntAnimals.TabIndex = 2;
            bntAnimals.Text = "Manage Animals";
            bntAnimals.UseVisualStyleBackColor = false;
            // 
            // bntDashboard
            // 
            bntDashboard.BackColor = Color.LimeGreen;
            bntDashboard.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bntDashboard.Location = new Point(16, 80);
            bntDashboard.Margin = new Padding(3, 2, 3, 2);
            bntDashboard.Name = "bntDashboard";
            bntDashboard.Size = new Size(158, 30);
            bntDashboard.TabIndex = 1;
            bntDashboard.Text = "Dashboard";
            bntDashboard.UseVisualStyleBackColor = false;
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.BackColor = Color.Green;
            lblLogo.ForeColor = SystemColors.ControlLightLight;
            lblLogo.Location = new Point(45, 53);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(86, 15);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "Pawfect Match";
            // 
            // lblAdmin
            // 
            lblAdmin.AutoSize = true;
            lblAdmin.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAdmin.Location = new Point(201, 7);
            lblAdmin.Name = "lblAdmin";
            lblAdmin.Size = new Size(182, 28);
            lblAdmin.TabIndex = 2;
            lblAdmin.Text = "Admin Dashboard";
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblWelcome.Location = new Point(201, 46);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(132, 21);
            lblWelcome.TabIndex = 3;
            lblWelcome.Text = "Welcome, Admin";
            // 
            // pnlAnimalcards
            // 
            pnlAnimalcards.BackColor = Color.PaleGreen;
            pnlAnimalcards.Controls.Add(lblTotalAnimalCounts);
            pnlAnimalcards.Controls.Add(lblTotalAnimals);
            pnlAnimalcards.Location = new Point(217, 91);
            pnlAnimalcards.Margin = new Padding(3, 2, 3, 2);
            pnlAnimalcards.Name = "pnlAnimalcards";
            pnlAnimalcards.Size = new Size(219, 86);
            pnlAnimalcards.TabIndex = 4;
            pnlAnimalcards.Paint += pnlAnimalcards_Paint;
            // 
            // lblTotalAnimalCounts
            // 
            lblTotalAnimalCounts.AutoSize = true;
            lblTotalAnimalCounts.Location = new Point(94, 54);
            lblTotalAnimalCounts.Name = "lblTotalAnimalCounts";
            lblTotalAnimalCounts.Size = new Size(13, 15);
            lblTotalAnimalCounts.TabIndex = 1;
            lblTotalAnimalCounts.Text = "0";
            // 
            // lblTotalAnimals
            // 
            lblTotalAnimals.AutoSize = true;
            lblTotalAnimals.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalAnimals.Location = new Point(55, 15);
            lblTotalAnimals.Name = "lblTotalAnimals";
            lblTotalAnimals.Size = new Size(80, 15);
            lblTotalAnimals.TabIndex = 0;
            lblTotalAnimals.Text = "Total Animals";
            // 
            // pnlApplications
            // 
            pnlApplications.BackColor = Color.PaleGreen;
            pnlApplications.Controls.Add(lblTotalApplications);
            pnlApplications.Controls.Add(lblApplications);
            pnlApplications.Location = new Point(568, 91);
            pnlApplications.Margin = new Padding(3, 2, 3, 2);
            pnlApplications.Name = "pnlApplications";
            pnlApplications.Size = new Size(219, 86);
            pnlApplications.TabIndex = 5;
            // 
            // lblTotalApplications
            // 
            lblTotalApplications.AutoSize = true;
            lblTotalApplications.Location = new Point(104, 44);
            lblTotalApplications.Name = "lblTotalApplications";
            lblTotalApplications.Size = new Size(13, 15);
            lblTotalApplications.TabIndex = 1;
            lblTotalApplications.Text = "0";
            // 
            // lblApplications
            // 
            lblApplications.AutoSize = true;
            lblApplications.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblApplications.Location = new Point(41, 15);
            lblApplications.Name = "lblApplications";
            lblApplications.Size = new Size(122, 15);
            lblApplications.TabIndex = 0;
            lblApplications.Text = "Pending Applications";
            // 
            // pnlAdopters
            // 
            pnlAdopters.BackColor = Color.PaleGreen;
            pnlAdopters.Controls.Add(lblTotalAdoptions);
            pnlAdopters.Controls.Add(lblCompletedAdoptions);
            pnlAdopters.Location = new Point(217, 214);
            pnlAdopters.Margin = new Padding(3, 2, 3, 2);
            pnlAdopters.Name = "pnlAdopters";
            pnlAdopters.Size = new Size(219, 86);
            pnlAdopters.TabIndex = 6;
            // 
            // lblTotalAdoptions
            // 
            lblTotalAdoptions.AutoSize = true;
            lblTotalAdoptions.Location = new Point(94, 50);
            lblTotalAdoptions.Name = "lblTotalAdoptions";
            lblTotalAdoptions.Size = new Size(13, 15);
            lblTotalAdoptions.TabIndex = 1;
            lblTotalAdoptions.Text = "0";
            // 
            // lblCompletedAdoptions
            // 
            lblCompletedAdoptions.AutoSize = true;
            lblCompletedAdoptions.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCompletedAdoptions.Location = new Point(38, 13);
            lblCompletedAdoptions.Name = "lblCompletedAdoptions";
            lblCompletedAdoptions.Size = new Size(127, 15);
            lblCompletedAdoptions.TabIndex = 0;
            lblCompletedAdoptions.Text = "Completed Adoptions";
            // 
            // pnlAvailable
            // 
            pnlAvailable.BackColor = Color.PaleGreen;
            pnlAvailable.Controls.Add(lblTotalAvailableAnimals);
            pnlAvailable.Controls.Add(lblAvailableAnimals);
            pnlAvailable.Location = new Point(568, 206);
            pnlAvailable.Margin = new Padding(3, 2, 3, 2);
            pnlAvailable.Name = "pnlAvailable";
            pnlAvailable.Size = new Size(219, 94);
            pnlAvailable.TabIndex = 7;
            // 
            // lblTotalAvailableAnimals
            // 
            lblTotalAvailableAnimals.AutoSize = true;
            lblTotalAvailableAnimals.Location = new Point(104, 50);
            lblTotalAvailableAnimals.Name = "lblTotalAvailableAnimals";
            lblTotalAvailableAnimals.Size = new Size(13, 15);
            lblTotalAvailableAnimals.TabIndex = 1;
            lblTotalAvailableAnimals.Text = "0";
            // 
            // lblAvailableAnimals
            // 
            lblAvailableAnimals.AutoSize = true;
            lblAvailableAnimals.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAvailableAnimals.Location = new Point(55, 13);
            lblAvailableAnimals.Name = "lblAvailableAnimals";
            lblAvailableAnimals.Size = new Size(107, 15);
            lblAvailableAnimals.TabIndex = 0;
            lblAvailableAnimals.Text = "Available Amimals";
            // 
            // bntRefresh
            // 
            bntRefresh.BackColor = Color.LightGreen;
            bntRefresh.ForeColor = SystemColors.ActiveCaptionText;
            bntRefresh.Location = new Point(759, 9);
            bntRefresh.Margin = new Padding(3, 2, 3, 2);
            bntRefresh.Name = "bntRefresh";
            bntRefresh.Size = new Size(82, 22);
            bntRefresh.TabIndex = 8;
            bntRefresh.Text = "Refresh";
            bntRefresh.UseVisualStyleBackColor = false;
            // 
            // dgvRecentApplications
            // 
            dgvRecentApplications.AllowUserToAddRows = false;
            dgvRecentApplications.AllowUserToDeleteRows = false;
            dgvRecentApplications.BackgroundColor = Color.White;
            dgvRecentApplications.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRecentApplications.Location = new Point(203, 347);
            dgvRecentApplications.Margin = new Padding(3, 2, 3, 2);
            dgvRecentApplications.MultiSelect = false;
            dgvRecentApplications.Name = "dgvRecentApplications";
            dgvRecentApplications.ReadOnly = true;
            dgvRecentApplications.RowHeadersVisible = false;
            dgvRecentApplications.RowHeadersWidth = 51;
            dgvRecentApplications.Size = new Size(648, 94);
            dgvRecentApplications.TabIndex = 9;
            // 
            // lblRecent
            // 
            lblRecent.AutoSize = true;
            lblRecent.Location = new Point(203, 332);
            lblRecent.Name = "lblRecent";
            lblRecent.Size = new Size(112, 15);
            lblRecent.TabIndex = 10;
            lblRecent.Text = "Recent Applications";
            // 
            // Admin_Dashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.OldLace;
            ClientSize = new Size(859, 452);
            Controls.Add(lblRecent);
            Controls.Add(dgvRecentApplications);
            Controls.Add(bntRefresh);
            Controls.Add(pnlAvailable);
            Controls.Add(pnlAdopters);
            Controls.Add(pnlApplications);
            Controls.Add(pnlAnimalcards);
            Controls.Add(lblWelcome);
            Controls.Add(lblAdmin);
            Controls.Add(pnlSideBar);
            Controls.Add(panel1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Admin_Dashboard";
            Text = "Admin_Dashboard";
            pnlSideBar.ResumeLayout(false);
            pnlSideBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            pnlAnimalcards.ResumeLayout(false);
            pnlAnimalcards.PerformLayout();
            pnlApplications.ResumeLayout(false);
            pnlApplications.PerformLayout();
            pnlAdopters.ResumeLayout(false);
            pnlAdopters.PerformLayout();
            pnlAvailable.ResumeLayout(false);
            pnlAvailable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentApplications).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Panel pnlSideBar;
        private Button bntDashboard;
        private Label lblLogo;
        private Button bntMedicals;
        private Button bntAnimals;
        private Button bntLogOut;
        private Button bntHistory;
        private Button bntApplications;
        private Button bntAdopters;
        private Label lblAdmin;
        private Label lblWelcome;
        private Panel pnlAnimalcards;
        private Panel pnlApplications;
        private Panel panel3;
        private Panel panel4;
        private Panel pnlAdopters;
        private Panel pnlAvailable;
        private Panel pnl;
        private Label lblTotalAnimalCounts;
        private Label lblTotalAnimals;
        private Button bntRefresh;
        private Label lblTotalApplications;
        private Label lblApplications;
        private Label lblTotalAdoptions;
        private Label lblCompletedAdoptions;
        private Label lblAvailableAnimals;
        private Label lblTotalAvailableAnimals;
        private DataGridView dgvRecentApplications;
        private Label lblRecent;
        private PictureBox picLogo;
        private PictureBox pictureBox3;
    }
}