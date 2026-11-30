namespace PawFect_Match
{
    partial class Adopter_Dashboard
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
            lblWelcome = new Label();
            flpRecommendedAnimals = new FlowLayoutPanel();
            lblRecommended = new Label();
            panel1 = new Panel();
            bntLogOut = new Button();
            bntAdoptionHistory = new Button();
            bntProfile = new Button();
            bntMyApplications = new Button();
            lblPawfect = new Label();
            bntBrowse = new Button();
            picLogo = new PictureBox();
            picDogMax = new PictureBox();
            lblNameMax = new Label();
            lblAge2 = new Label();
            lblHobbiesMax = new Label();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            lblMatchScoreMax = new Label();
            lblScoreMax = new Label();
            flpRecommendedCat = new FlowLayoutPanel();
            picCat = new PictureBox();
            lblNameLuna = new Label();
            lblAgeLuna = new Label();
            lblHobbiesLuna = new Label();
            lblScoreMatchLuna = new Label();
            lblLunaScore = new Label();
            flpRecommendedAnimals.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picDogMax).BeginInit();
            flpRecommendedCat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCat).BeginInit();
            SuspendLayout();
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 15F);
            lblWelcome.Location = new Point(223, 9);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(232, 35);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome, Adopters";
            // 
            // flpRecommendedAnimals
            // 
            flpRecommendedAnimals.Controls.Add(picDogMax);
            flpRecommendedAnimals.Location = new Point(223, 113);
            flpRecommendedAnimals.Name = "flpRecommendedAnimals";
            flpRecommendedAnimals.Size = new Size(167, 155);
            flpRecommendedAnimals.TabIndex = 1;
            flpRecommendedAnimals.Paint += flpRecommendedAnimals_Paint;
            // 
            // lblRecommended
            // 
            lblRecommended.AutoSize = true;
            lblRecommended.Location = new Point(223, 90);
            lblRecommended.Name = "lblRecommended";
            lblRecommended.Size = new Size(167, 20);
            lblRecommended.TabIndex = 0;
            lblRecommended.Text = "Recommended Animals";
            lblRecommended.Click += label1_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkGreen;
            panel1.Controls.Add(picLogo);
            panel1.Controls.Add(bntLogOut);
            panel1.Controls.Add(bntAdoptionHistory);
            panel1.Controls.Add(bntProfile);
            panel1.Controls.Add(bntMyApplications);
            panel1.Controls.Add(lblPawfect);
            panel1.Controls.Add(bntBrowse);
            panel1.Location = new Point(12, 9);
            panel1.Name = "panel1";
            panel1.Size = new Size(205, 582);
            panel1.TabIndex = 2;
            // 
            // bntLogOut
            // 
            bntLogOut.BackColor = Color.OrangeRed;
            bntLogOut.FlatAppearance.BorderSize = 0;
            bntLogOut.FlatStyle = FlatStyle.Flat;
            bntLogOut.ForeColor = SystemColors.Control;
            bntLogOut.Location = new Point(12, 494);
            bntLogOut.Name = "bntLogOut";
            bntLogOut.Size = new Size(180, 40);
            bntLogOut.TabIndex = 5;
            bntLogOut.Text = "Log-Out";
            bntLogOut.UseVisualStyleBackColor = false;
            // 
            // bntAdoptionHistory
            // 
            bntAdoptionHistory.BackColor = Color.PaleGreen;
            bntAdoptionHistory.FlatStyle = FlatStyle.Flat;
            bntAdoptionHistory.Location = new Point(12, 365);
            bntAdoptionHistory.Name = "bntAdoptionHistory";
            bntAdoptionHistory.Size = new Size(180, 40);
            bntAdoptionHistory.TabIndex = 4;
            bntAdoptionHistory.Text = "Adoption History";
            bntAdoptionHistory.UseVisualStyleBackColor = false;
            // 
            // bntProfile
            // 
            bntProfile.BackColor = Color.LimeGreen;
            bntProfile.FlatAppearance.BorderSize = 0;
            bntProfile.FlatStyle = FlatStyle.Flat;
            bntProfile.Location = new Point(12, 144);
            bntProfile.Name = "bntProfile";
            bntProfile.Size = new Size(180, 40);
            bntProfile.TabIndex = 3;
            bntProfile.Text = "My Profile";
            bntProfile.UseVisualStyleBackColor = false;
            // 
            // bntMyApplications
            // 
            bntMyApplications.BackColor = Color.PaleGreen;
            bntMyApplications.FlatStyle = FlatStyle.Flat;
            bntMyApplications.Location = new Point(12, 294);
            bntMyApplications.Name = "bntMyApplications";
            bntMyApplications.Size = new Size(180, 40);
            bntMyApplications.TabIndex = 2;
            bntMyApplications.Text = "My Applications";
            bntMyApplications.UseVisualStyleBackColor = false;
            // 
            // lblPawfect
            // 
            lblPawfect.AutoSize = true;
            lblPawfect.ForeColor = SystemColors.Control;
            lblPawfect.Location = new Point(42, 81);
            lblPawfect.Name = "lblPawfect";
            lblPawfect.Size = new Size(105, 20);
            lblPawfect.TabIndex = 1;
            lblPawfect.Text = "Pawfect Match";
            // 
            // bntBrowse
            // 
            bntBrowse.BackColor = Color.PaleGreen;
            bntBrowse.FlatStyle = FlatStyle.Flat;
            bntBrowse.Location = new Point(12, 219);
            bntBrowse.Name = "bntBrowse";
            bntBrowse.Size = new Size(180, 40);
            bntBrowse.TabIndex = 0;
            bntBrowse.Text = "Browse Animals";
            bntBrowse.UseVisualStyleBackColor = false;
            bntBrowse.Click += bntBrowse_Click;
            // 
            // picLogo
            // 
            picLogo.Image = Properties.Resources.Pawfect_Match_Adoption_Logo;
            picLogo.Location = new Point(32, 16);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(125, 62);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 6;
            picLogo.TabStop = false;
            // 
            // picDogMax
            // 
            picDogMax.Image = Properties.Resources.OIP__6_;
            picDogMax.Location = new Point(3, 3);
            picDogMax.Name = "picDogMax";
            picDogMax.Size = new Size(168, 152);
            picDogMax.SizeMode = PictureBoxSizeMode.Zoom;
            picDogMax.TabIndex = 0;
            picDogMax.TabStop = false;
            // 
            // lblNameMax
            // 
            lblNameMax.AutoSize = true;
            lblNameMax.Location = new Point(400, 113);
            lblNameMax.Name = "lblNameMax";
            lblNameMax.Size = new Size(88, 20);
            lblNameMax.TabIndex = 3;
            lblNameMax.Text = "Name : Max";
            lblNameMax.Click += lblNameMax_Click;
            // 
            // lblAge2
            // 
            lblAge2.AutoSize = true;
            lblAge2.Location = new Point(400, 136);
            lblAge2.Name = "lblAge2";
            lblAge2.Size = new Size(55, 20);
            lblAge2.TabIndex = 4;
            lblAge2.Text = "Age : 2";
            // 
            // lblHobbiesMax
            // 
            lblHobbiesMax.AutoSize = true;
            lblHobbiesMax.Location = new Point(400, 156);
            lblHobbiesMax.Name = "lblHobbiesMax";
            lblHobbiesMax.Size = new Size(282, 20);
            lblHobbiesMax.TabIndex = 5;
            lblHobbiesMax.Text = "Loves playing fetch, sleeping and running";
            // 
            // lblMatchScoreMax
            // 
            lblMatchScoreMax.AutoSize = true;
            lblMatchScoreMax.Location = new Point(400, 193);
            lblMatchScoreMax.Name = "lblMatchScoreMax";
            lblMatchScoreMax.Size = new Size(91, 20);
            lblMatchScoreMax.TabIndex = 6;
            lblMatchScoreMax.Text = "Score Match";
            lblMatchScoreMax.Click += lblMatchScoreMax_Click;
            // 
            // lblScoreMax
            // 
            lblScoreMax.AutoSize = true;
            lblScoreMax.BackColor = Color.DarkGreen;
            lblScoreMax.Font = new Font("Segoe UI", 20F);
            lblScoreMax.ForeColor = SystemColors.Control;
            lblScoreMax.Location = new Point(400, 213);
            lblScoreMax.Name = "lblScoreMax";
            lblScoreMax.Size = new Size(84, 46);
            lblScoreMax.TabIndex = 7;
            lblScoreMax.Text = "98%";
            // 
            // flpRecommendedCat
            // 
            flpRecommendedCat.Controls.Add(picCat);
            flpRecommendedCat.Location = new Point(226, 313);
            flpRecommendedCat.Name = "flpRecommendedCat";
            flpRecommendedCat.Size = new Size(164, 140);
            flpRecommendedCat.TabIndex = 8;
            // 
            // picCat
            // 
            picCat.Image = Properties.Resources.pexels_tomas_andreopoulos_747795;
            picCat.Location = new Point(3, 3);
            picCat.Name = "picCat";
            picCat.Size = new Size(161, 137);
            picCat.SizeMode = PictureBoxSizeMode.Zoom;
            picCat.TabIndex = 0;
            picCat.TabStop = false;
            // 
            // lblNameLuna
            // 
            lblNameLuna.AutoSize = true;
            lblNameLuna.Location = new Point(396, 323);
            lblNameLuna.Name = "lblNameLuna";
            lblNameLuna.Size = new Size(91, 20);
            lblNameLuna.TabIndex = 9;
            lblNameLuna.Text = "Name : Luna";
            // 
            // lblAgeLuna
            // 
            lblAgeLuna.AutoSize = true;
            lblAgeLuna.Location = new Point(396, 343);
            lblAgeLuna.Name = "lblAgeLuna";
            lblAgeLuna.Size = new Size(55, 20);
            lblAgeLuna.TabIndex = 10;
            lblAgeLuna.Text = "Age : 4";
            // 
            // lblHobbiesLuna
            // 
            lblHobbiesLuna.AutoSize = true;
            lblHobbiesLuna.Location = new Point(396, 363);
            lblHobbiesLuna.Name = "lblHobbiesLuna";
            lblHobbiesLuna.Size = new Size(264, 20);
            lblHobbiesLuna.TabIndex = 11;
            lblHobbiesLuna.Text = "Loves Sleeping, Climbing, and Walking";
            // 
            // lblScoreMatchLuna
            // 
            lblScoreMatchLuna.AutoSize = true;
            lblScoreMatchLuna.Location = new Point(396, 394);
            lblScoreMatchLuna.Name = "lblScoreMatchLuna";
            lblScoreMatchLuna.Size = new Size(91, 20);
            lblScoreMatchLuna.TabIndex = 12;
            lblScoreMatchLuna.Text = "Score Match";
            // 
            // lblLunaScore
            // 
            lblLunaScore.AutoSize = true;
            lblLunaScore.BackColor = Color.DarkGreen;
            lblLunaScore.Font = new Font("Segoe UI", 20F);
            lblLunaScore.ForeColor = SystemColors.Control;
            lblLunaScore.Location = new Point(400, 414);
            lblLunaScore.Name = "lblLunaScore";
            lblLunaScore.Size = new Size(84, 46);
            lblLunaScore.TabIndex = 13;
            lblLunaScore.Text = "89%";
            // 
            // Adopter_Dashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.OldLace;
            ClientSize = new Size(982, 603);
            Controls.Add(lblLunaScore);
            Controls.Add(lblScoreMatchLuna);
            Controls.Add(lblHobbiesLuna);
            Controls.Add(lblAgeLuna);
            Controls.Add(lblNameLuna);
            Controls.Add(flpRecommendedCat);
            Controls.Add(lblScoreMax);
            Controls.Add(lblMatchScoreMax);
            Controls.Add(lblHobbiesMax);
            Controls.Add(lblAge2);
            Controls.Add(lblNameMax);
            Controls.Add(panel1);
            Controls.Add(lblRecommended);
            Controls.Add(flpRecommendedAnimals);
            Controls.Add(lblWelcome);
            Name = "Adopter_Dashboard";
            Text = "Adopter_Dashboard";
            flpRecommendedAnimals.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ((System.ComponentModel.ISupportInitialize)picDogMax).EndInit();
            flpRecommendedCat.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picCat).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblWelcome;
        private FlowLayoutPanel flpRecommendedAnimals;
        private Label lblRecommended;
        private Panel panel1;
        private Button bntBrowse;
        private Label lblPawfect;
        private Button bntMyApplications;
        private Button bntProfile;
        private Button bntLogOut;
        private Button bntAdoptionHistory;
        private PictureBox picDogMax;
        private PictureBox picLogo;
        private Label lblNameMax;
        private Label lblAge2;
        private Label lblHobbiesMax;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Label lblMatchScoreMax;
        private Label lblScoreMax;
        private FlowLayoutPanel flpRecommendedCat;
        private PictureBox picCat;
        private Label lblNameLuna;
        private Label lblAgeLuna;
        private Label lblHobbiesLuna;
        private Label lblScoreMatchLuna;
        private Label lblLunaScore;
    }
}