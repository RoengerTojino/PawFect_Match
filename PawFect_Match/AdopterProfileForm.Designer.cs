namespace PawFect_Match
{
    partial class AdopterProfileForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblPhoneNumber = new Label();
            txtPhoneEmail = new TextBox();
            lblAddress = new Label();
            txtAddress = new TextBox();
            cmbPrefferedAnimal = new ComboBox();
            lblPrefferedAnimal = new Label();
            lblPreferred = new Label();
            cmbPreferred = new ComboBox();
            lblHometyoe = new Label();
            cmbHome = new ComboBox();
            chkHasYard = new CheckBox();
            chkHasFencedYard = new CheckBox();
            cmbActivityLevel = new Label();
            cmbActivity = new ComboBox();
            chkHasOtherPets = new CheckBox();
            lblOtherPets = new Label();
            textBox4 = new TextBox();
            chkHasChildren = new CheckBox();
            lblChildrenAge = new Label();
            cmbChildrenAge = new ComboBox();
            lblPetExperience = new Label();
            cmbPetExperience = new ComboBox();
            btnSaveProfile = new Button();
            btnCancel = new Button();
            txtOtherPet = new TextBox();
            lblPawfectMatch = new Label();
            picLogo = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(66, 178);
            lblFullName.Margin = new Padding(2, 0, 2, 0);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(79, 20);
            lblFullName.TabIndex = 0;
            lblFullName.Text = "Full Name:";
            lblFullName.Click += label1_Click;
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(155, 178);
            txtFullName.Margin = new Padding(2);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(121, 27);
            txtFullName.TabIndex = 1;
            txtFullName.TextChanged += textBox1_TextChanged;
            // 
            // lblPhoneNumber
            // 
            lblPhoneNumber.AutoSize = true;
            lblPhoneNumber.Location = new Point(52, 227);
            lblPhoneNumber.Margin = new Padding(2, 0, 2, 0);
            lblPhoneNumber.Name = "lblPhoneNumber";
            lblPhoneNumber.Size = new Size(101, 20);
            lblPhoneNumber.TabIndex = 2;
            lblPhoneNumber.Text = "Phone / Email";
            lblPhoneNumber.Click += label2_Click;
            // 
            // txtPhoneEmail
            // 
            txtPhoneEmail.Location = new Point(155, 224);
            txtPhoneEmail.Margin = new Padding(2);
            txtPhoneEmail.Name = "txtPhoneEmail";
            txtPhoneEmail.Size = new Size(121, 27);
            txtPhoneEmail.TabIndex = 3;
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(66, 263);
            lblAddress.Margin = new Padding(2, 0, 2, 0);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(65, 20);
            lblAddress.TabIndex = 4;
            lblAddress.Text = "Address:";
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(155, 260);
            txtAddress.Margin = new Padding(2);
            txtAddress.Multiline = true;
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(180, 38);
            txtAddress.TabIndex = 5;
            // 
            // cmbPrefferedAnimal
            // 
            cmbPrefferedAnimal.FormattingEnabled = true;
            cmbPrefferedAnimal.Items.AddRange(new object[] { "Dog", "Cat", "Both" });
            cmbPrefferedAnimal.Location = new Point(162, 375);
            cmbPrefferedAnimal.Margin = new Padding(2);
            cmbPrefferedAnimal.Name = "cmbPrefferedAnimal";
            cmbPrefferedAnimal.Size = new Size(146, 28);
            cmbPrefferedAnimal.TabIndex = 6;
            // 
            // lblPrefferedAnimal
            // 
            lblPrefferedAnimal.AutoSize = true;
            lblPrefferedAnimal.Location = new Point(39, 377);
            lblPrefferedAnimal.Margin = new Padding(2, 0, 2, 0);
            lblPrefferedAnimal.Name = "lblPrefferedAnimal";
            lblPrefferedAnimal.Size = new Size(124, 20);
            lblPrefferedAnimal.TabIndex = 7;
            lblPrefferedAnimal.Text = "Preferred Animal:";
            // 
            // lblPreferred
            // 
            lblPreferred.AutoSize = true;
            lblPreferred.Location = new Point(50, 412);
            lblPreferred.Margin = new Padding(2, 0, 2, 0);
            lblPreferred.Name = "lblPreferred";
            lblPreferred.Size = new Size(104, 20);
            lblPreferred.TabIndex = 8;
            lblPreferred.Text = "Preferred Size:";
            // 
            // cmbPreferred
            // 
            cmbPreferred.FormattingEnabled = true;
            cmbPreferred.Items.AddRange(new object[] { "Small", "Medium", "Large", "No preference" });
            cmbPreferred.Location = new Point(162, 412);
            cmbPreferred.Margin = new Padding(2);
            cmbPreferred.Name = "cmbPreferred";
            cmbPreferred.Size = new Size(146, 28);
            cmbPreferred.TabIndex = 9;
            // 
            // lblHometyoe
            // 
            lblHometyoe.AutoSize = true;
            lblHometyoe.Location = new Point(53, 449);
            lblHometyoe.Margin = new Padding(2, 0, 2, 0);
            lblHometyoe.Name = "lblHometyoe";
            lblHometyoe.Size = new Size(88, 20);
            lblHometyoe.TabIndex = 10;
            lblHometyoe.Text = "Home Type:";
            // 
            // cmbHome
            // 
            cmbHome.FormattingEnabled = true;
            cmbHome.Items.AddRange(new object[] { "House", "Apartment", "Condominium", "Townhouse", "Other" });
            cmbHome.Location = new Point(162, 449);
            cmbHome.Margin = new Padding(2);
            cmbHome.Name = "cmbHome";
            cmbHome.Size = new Size(146, 28);
            cmbHome.TabIndex = 11;
            // 
            // chkHasYard
            // 
            chkHasYard.AutoSize = true;
            chkHasYard.Location = new Point(489, 128);
            chkHasYard.Margin = new Padding(2);
            chkHasYard.Name = "chkHasYard";
            chkHasYard.Size = new Size(89, 24);
            chkHasYard.TabIndex = 12;
            chkHasYard.Text = "Has Yard";
            chkHasYard.UseVisualStyleBackColor = true;
            chkHasYard.CheckedChanged += chkHasYard_CheckedChanged;
            // 
            // chkHasFencedYard
            // 
            chkHasFencedYard.AutoSize = true;
            chkHasFencedYard.Enabled = false;
            chkHasFencedYard.Location = new Point(489, 156);
            chkHasFencedYard.Margin = new Padding(2);
            chkHasFencedYard.Name = "chkHasFencedYard";
            chkHasFencedYard.Size = new Size(140, 24);
            chkHasFencedYard.TabIndex = 13;
            chkHasFencedYard.Text = "Has Fenced Yard";
            chkHasFencedYard.UseVisualStyleBackColor = true;
            // 
            // cmbActivityLevel
            // 
            cmbActivityLevel.AutoSize = true;
            cmbActivityLevel.Location = new Point(486, 195);
            cmbActivityLevel.Margin = new Padding(2, 0, 2, 0);
            cmbActivityLevel.Name = "cmbActivityLevel";
            cmbActivityLevel.Size = new Size(99, 20);
            cmbActivityLevel.TabIndex = 14;
            cmbActivityLevel.Text = "Activity Level:";
            // 
            // cmbActivity
            // 
            cmbActivity.FormattingEnabled = true;
            cmbActivity.Items.AddRange(new object[] { "Low", "Moderate", "High" });
            cmbActivity.Location = new Point(598, 193);
            cmbActivity.Margin = new Padding(2);
            cmbActivity.Name = "cmbActivity";
            cmbActivity.Size = new Size(146, 28);
            cmbActivity.TabIndex = 15;
            // 
            // chkHasOtherPets
            // 
            chkHasOtherPets.AutoSize = true;
            chkHasOtherPets.Location = new Point(489, 241);
            chkHasOtherPets.Margin = new Padding(2);
            chkHasOtherPets.Name = "chkHasOtherPets";
            chkHasOtherPets.Size = new Size(127, 24);
            chkHasOtherPets.TabIndex = 16;
            chkHasOtherPets.Text = "Has Other Pets";
            chkHasOtherPets.UseVisualStyleBackColor = true;
            chkHasOtherPets.CheckedChanged += chkHasOtherPets_CheckedChanged;
            // 
            // lblOtherPets
            // 
            lblOtherPets.AutoSize = true;
            lblOtherPets.Location = new Point(489, 283);
            lblOtherPets.Margin = new Padding(2, 0, 2, 0);
            lblOtherPets.Name = "lblOtherPets";
            lblOtherPets.Size = new Size(123, 20);
            lblOtherPets.TabIndex = 17;
            lblOtherPets.Text = "Other Pet Details:";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(443, 613);
            textBox4.Margin = new Padding(2);
            textBox4.Multiline = true;
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(121, 38);
            textBox4.TabIndex = 18;
            textBox4.Visible = false;
            textBox4.TextChanged += textBox4_TextChanged;
            // 
            // chkHasChildren
            // 
            chkHasChildren.AutoSize = true;
            chkHasChildren.Location = new Point(442, 375);
            chkHasChildren.Margin = new Padding(2);
            chkHasChildren.Name = "chkHasChildren";
            chkHasChildren.Size = new Size(115, 24);
            chkHasChildren.TabIndex = 19;
            chkHasChildren.Text = "Has Children";
            chkHasChildren.UseVisualStyleBackColor = true;
            chkHasChildren.CheckedChanged += chkHasChildren_CheckedChanged_1;
            // 
            // lblChildrenAge
            // 
            lblChildrenAge.AutoSize = true;
            lblChildrenAge.Location = new Point(442, 420);
            lblChildrenAge.Margin = new Padding(2, 0, 2, 0);
            lblChildrenAge.Name = "lblChildrenAge";
            lblChildrenAge.Size = new Size(143, 20);
            lblChildrenAge.TabIndex = 20;
            lblChildrenAge.Text = "Children Age Group:";
            // 
            // cmbChildrenAge
            // 
            cmbChildrenAge.FormattingEnabled = true;
            cmbChildrenAge.Items.AddRange(new object[] { "Infant (0–2 years)", "Young children (3–6 years)", "Older children (7–12 years)", "Teenagers (13–17 years)" });
            cmbChildrenAge.Location = new Point(585, 417);
            cmbChildrenAge.Margin = new Padding(2);
            cmbChildrenAge.Name = "cmbChildrenAge";
            cmbChildrenAge.Size = new Size(146, 28);
            cmbChildrenAge.TabIndex = 21;
            cmbChildrenAge.Visible = false;
            // 
            // lblPetExperience
            // 
            lblPetExperience.AutoSize = true;
            lblPetExperience.Location = new Point(442, 457);
            lblPetExperience.Margin = new Padding(2, 0, 2, 0);
            lblPetExperience.Name = "lblPetExperience";
            lblPetExperience.Size = new Size(108, 20);
            lblPetExperience.TabIndex = 22;
            lblPetExperience.Text = "Pet Experience:";
            // 
            // cmbPetExperience
            // 
            cmbPetExperience.FormattingEnabled = true;
            cmbPetExperience.Items.AddRange(new object[] { "First-Time", "Some experience", "Experienced" });
            cmbPetExperience.Location = new Point(585, 457);
            cmbPetExperience.Margin = new Padding(2);
            cmbPetExperience.Name = "cmbPetExperience";
            cmbPetExperience.Size = new Size(146, 28);
            cmbPetExperience.TabIndex = 23;
            // 
            // btnSaveProfile
            // 
            btnSaveProfile.BackColor = Color.Lime;
            btnSaveProfile.Location = new Point(448, 504);
            btnSaveProfile.Margin = new Padding(2);
            btnSaveProfile.Name = "btnSaveProfile";
            btnSaveProfile.Size = new Size(90, 27);
            btnSaveProfile.TabIndex = 24;
            btnSaveProfile.Text = "Save Profile";
            btnSaveProfile.UseVisualStyleBackColor = false;
            btnSaveProfile.Click += btnSaveProfile_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.LightGray;
            btnCancel.Location = new Point(558, 504);
            btnCancel.Margin = new Padding(2);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(90, 27);
            btnCancel.TabIndex = 25;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // txtOtherPet
            // 
            txtOtherPet.Location = new Point(491, 306);
            txtOtherPet.Multiline = true;
            txtOtherPet.Name = "txtOtherPet";
            txtOtherPet.Size = new Size(201, 27);
            txtOtherPet.TabIndex = 26;
            // 
            // lblPawfectMatch
            // 
            lblPawfectMatch.AutoSize = true;
            lblPawfectMatch.Location = new Point(70, 129);
            lblPawfectMatch.Name = "lblPawfectMatch";
            lblPawfectMatch.Size = new Size(265, 20);
            lblPawfectMatch.TabIndex = 27;
            lblPawfectMatch.Text = "PAWFECT MATCH ADOPTER ACCOUNT";
            // 
            // picLogo
            // 
            picLogo.Image = Properties.Resources.Pawfect_Match_Adoption_Logo;
            picLogo.Location = new Point(91, 32);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(206, 75);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 28;
            picLogo.TabStop = false;
            // 
            // AdopterProfileForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.OldLace;
            ClientSize = new Size(782, 553);
            Controls.Add(picLogo);
            Controls.Add(lblPawfectMatch);
            Controls.Add(txtOtherPet);
            Controls.Add(btnCancel);
            Controls.Add(btnSaveProfile);
            Controls.Add(cmbPetExperience);
            Controls.Add(lblPetExperience);
            Controls.Add(cmbChildrenAge);
            Controls.Add(lblChildrenAge);
            Controls.Add(chkHasChildren);
            Controls.Add(textBox4);
            Controls.Add(lblOtherPets);
            Controls.Add(chkHasOtherPets);
            Controls.Add(cmbActivity);
            Controls.Add(cmbActivityLevel);
            Controls.Add(chkHasFencedYard);
            Controls.Add(chkHasYard);
            Controls.Add(cmbHome);
            Controls.Add(lblHometyoe);
            Controls.Add(cmbPreferred);
            Controls.Add(lblPreferred);
            Controls.Add(lblPrefferedAnimal);
            Controls.Add(cmbPrefferedAnimal);
            Controls.Add(txtAddress);
            Controls.Add(lblAddress);
            Controls.Add(txtPhoneEmail);
            Controls.Add(lblPhoneNumber);
            Controls.Add(txtFullName);
            Controls.Add(lblFullName);
            Margin = new Padding(2);
            Name = "AdopterProfileForm";
            Text = "AdopterProfileForm";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblPhoneNumber;
        private TextBox txtPhoneEmail;
        private TextBox textBox2;
        private Label lblAddress;
        private TextBox txtAddress;
        private ComboBox cmbPrefferedAnimal;
        private Label lblPrefferedAnimal;
        private Label lblPreferred;
        private ComboBox cmbPreferred;
        private Label lblHometyoe;
        private ComboBox comboBox1;
        private Label cmbHomeType;
        private ComboBox cmbHome;
        private CheckBox chkHasYard;
        private CheckBox chkHasFencedYard;
        private Label cmbActivityLevel;
        private ComboBox cmbActivity;
        private ComboBox comboBox3;
        private CheckBox chkHasOtherPets;
        private Label lblOtherPets;
        private TextBox textBox4;
        private CheckBox chkHasChildren;
        private Label lblChildrenAge;
        private Label cmbChildrenAgeGroup;
        private ComboBox cmbChildrenAge;
        private Label lblPetExperience;
        private Label label4;
        private ComboBox cmbPetExperience;
        private Button btnSaveProfile;
        private Button btnCancel;
        private TextBox txtOtherPet;
        private Label lblPawfectMatch;
        private PictureBox picLogo;
    }
}
