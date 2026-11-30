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
            picDog = new PictureBox();
            lblName = new Label();
            lblAge = new Label();
            lblHobbies = new Label();
            flpRecommendedCat = new FlowLayoutPanel();
            picCat = new PictureBox();
            lblNameCat = new Label();
            lblAgeCat = new Label();
            lblHobbiesCat = new Label();
            flpRecommendedAnimals.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picDog).BeginInit();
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
            flpRecommendedAnimals.Controls.Add(picDog);
            flpRecommendedAnimals.Location = new Point(223, 113);
            flpRecommendedAnimals.Name = "flpRecommendedAnimals";
            flpRecommendedAnimals.Size = new Size(337, 240);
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
            panel1.Size = new Size(185, 582);
            panel1.TabIndex = 2;
            // 
            // bntLogOut
            // 
            bntLogOut.BackColor = Color.OrangeRed;
            bntLogOut.ForeColor = SystemColors.ControlLightLight;
            bntLogOut.Location = new Point(1, 536);
            bntLogOut.Name = "bntLogOut";
            bntLogOut.Size = new Size(180, 40);
            bntLogOut.TabIndex = 5;
            bntLogOut.Text = "Log-Out";
            bntLogOut.UseVisualStyleBackColor = false;
            // 
            // bntAdoptionHistory
            // 
            bntAdoptionHistory.BackColor = Color.LimeGreen;
            bntAdoptionHistory.Location = new Point(3, 347);
            bntAdoptionHistory.Name = "bntAdoptionHistory";
            bntAdoptionHistory.Size = new Size(180, 40);
            bntAdoptionHistory.TabIndex = 4;
            bntAdoptionHistory.Text = "Adoption History";
            bntAdoptionHistory.UseVisualStyleBackColor = false;
            // 
            // bntProfile
            // 
            bntProfile.BackColor = Color.LightGreen;
            bntProfile.Location = new Point(3, 123);
            bntProfile.Name = "bntProfile";
            bntProfile.Size = new Size(180, 40);
            bntProfile.TabIndex = 3;
            bntProfile.Text = "My Profile";
            bntProfile.UseVisualStyleBackColor = false;
            // 
            // bntMyApplications
            // 
            bntMyApplications.BackColor = Color.LimeGreen;
            bntMyApplications.Location = new Point(3, 270);
            bntMyApplications.Name = "bntMyApplications";
            bntMyApplications.Size = new Size(180, 40);
            bntMyApplications.TabIndex = 2;
            bntMyApplications.Text = "My Applications";
            bntMyApplications.UseVisualStyleBackColor = false;
            // 
            // lblPawfect
            // 
            lblPawfect.AutoSize = true;
            lblPawfect.ForeColor = SystemColors.ControlLightLight;
            lblPawfect.Location = new Point(35, 81);
            lblPawfect.Name = "lblPawfect";
            lblPawfect.Size = new Size(105, 20);
            lblPawfect.TabIndex = 1;
            lblPawfect.Text = "Pawfect Match";
            // 
            // bntBrowse
            // 
            bntBrowse.BackColor = Color.LimeGreen;
            bntBrowse.Location = new Point(4, 198);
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
            picLogo.Location = new Point(24, 0);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(125, 62);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 6;
            picLogo.TabStop = false;
            // 
            // picDog
            // 
            picDog.BackgroundImage = Properties.Resources.OIP__6_;
            picDog.Location = new Point(3, 3);
            picDog.Name = "picDog";
            picDog.Size = new Size(334, 237);
            picDog.SizeMode = PictureBoxSizeMode.Zoom;
            picDog.TabIndex = 0;
            picDog.TabStop = false;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(563, 132);
            lblName.Name = "lblName";
            lblName.Size = new Size(88, 20);
            lblName.TabIndex = 3;
            lblName.Text = "Name : Max";
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Location = new Point(566, 152);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(55, 20);
            lblAge.TabIndex = 4;
            lblAge.Text = "Age : 1";
            // 
            // lblHobbies
            // 
            lblHobbies.AutoSize = true;
            lblHobbies.Location = new Point(563, 172);
            lblHobbies.Name = "lblHobbies";
            lblHobbies.Size = new Size(266, 20);
            lblHobbies.TabIndex = 5;
            lblHobbies.Text = "Loves PLaying Fetch, Running, and Toys";
            // 
            // flpRecommendedCat
            // 
            flpRecommendedCat.Controls.Add(picCat);
            flpRecommendedCat.Location = new Point(226, 370);
            flpRecommendedCat.Name = "flpRecommendedCat";
            flpRecommendedCat.Size = new Size(331, 221);
            flpRecommendedCat.TabIndex = 6;
            // 
            // picCat
            // 
            picCat.Image = Properties.Resources.pexels_tomas_andreopoulos_747795;
            picCat.Location = new Point(3, 3);
            picCat.Name = "picCat";
            picCat.Size = new Size(331, 218);
            picCat.SizeMode = PictureBoxSizeMode.Zoom;
            picCat.TabIndex = 0;
            picCat.TabStop = false;
            // 
            // lblNameCat
            // 
            lblNameCat.AutoSize = true;
            lblNameCat.Location = new Point(563, 376);
            lblNameCat.Name = "lblNameCat";
            lblNameCat.Size = new Size(91, 20);
            lblNameCat.TabIndex = 7;
            lblNameCat.Text = "Name : Luna";
            // 
            // lblAgeCat
            // 
            lblAgeCat.AutoSize = true;
            lblAgeCat.Location = new Point(566, 405);
            lblAgeCat.Name = "lblAgeCat";
            lblAgeCat.Size = new Size(55, 20);
            lblAgeCat.TabIndex = 8;
            lblAgeCat.Text = "Age : 2";
            // 
            // lblHobbiesCat
            // 
            lblHobbiesCat.AutoSize = true;
            lblHobbiesCat.Location = new Point(566, 438);
            lblHobbiesCat.Name = "lblHobbiesCat";
            lblHobbiesCat.Size = new Size(314, 20);
            lblHobbiesCat.TabIndex = 9;
            lblHobbiesCat.Text = "Loves Sleeping, Playing Outisde, and Climbing";
            // 
            // Adopter_Dashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.OldLace;
            ClientSize = new Size(982, 603);
            Controls.Add(lblHobbiesCat);
            Controls.Add(lblAgeCat);
            Controls.Add(lblNameCat);
            Controls.Add(flpRecommendedCat);
            Controls.Add(lblHobbies);
            Controls.Add(lblAge);
            Controls.Add(lblName);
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
            ((System.ComponentModel.ISupportInitialize)picDog).EndInit();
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
        private PictureBox picLogo;
        private PictureBox picDog;
        private Label lblName;
        private Label lblAge;
        private Label lblHobbies;
        private FlowLayoutPanel flpRecommendedCat;
        private PictureBox picCat;
        private Label lblNameCat;
        private Label lblAgeCat;
        private Label lblHobbiesCat;
    }
}