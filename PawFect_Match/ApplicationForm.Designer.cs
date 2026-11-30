namespace PawFect_Match
{
    partial class ApplicationForm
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
            lblApplication = new Label();
            lblSelectedAnimal = new Label();
            lblAdopterProfileSummary = new Label();
            lblCompatibility = new Label();
            txtSelectedAnimal = new TextBox();
            txtAdopterProfileSummary = new TextBox();
            txtCompatibility = new TextBox();
            lblAdditionalMessage = new Label();
            txtAdditionalMessage = new TextBox();
            chkInformation = new CheckBox();
            btnSubmitApplication = new Button();
            btnCancel = new Button();
            lblPawfectMatch = new Label();
            picLogo = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            // 
            // lblApplication
            // 
            lblApplication.AutoSize = true;
            lblApplication.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblApplication.Location = new Point(11, 24);
            lblApplication.Margin = new Padding(2, 0, 2, 0);
            lblApplication.Name = "lblApplication";
            lblApplication.Size = new Size(263, 41);
            lblApplication.TabIndex = 0;
            lblApplication.Text = "Application Form";
            // 
            // lblSelectedAnimal
            // 
            lblSelectedAnimal.AutoSize = true;
            lblSelectedAnimal.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSelectedAnimal.Location = new Point(11, 89);
            lblSelectedAnimal.Margin = new Padding(2, 0, 2, 0);
            lblSelectedAnimal.Name = "lblSelectedAnimal";
            lblSelectedAnimal.Size = new Size(197, 32);
            lblSelectedAnimal.TabIndex = 1;
            lblSelectedAnimal.Text = "Selected Animal";
            // 
            // lblAdopterProfileSummary
            // 
            lblAdopterProfileSummary.AutoSize = true;
            lblAdopterProfileSummary.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAdopterProfileSummary.Location = new Point(11, 195);
            lblAdopterProfileSummary.Margin = new Padding(2, 0, 2, 0);
            lblAdopterProfileSummary.Name = "lblAdopterProfileSummary";
            lblAdopterProfileSummary.Size = new Size(278, 30);
            lblAdopterProfileSummary.TabIndex = 2;
            lblAdopterProfileSummary.Text = "Adopter Profile Summary";
            // 
            // lblCompatibility
            // 
            lblCompatibility.AutoSize = true;
            lblCompatibility.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCompatibility.Location = new Point(16, 327);
            lblCompatibility.Margin = new Padding(2, 0, 2, 0);
            lblCompatibility.Name = "lblCompatibility";
            lblCompatibility.Size = new Size(259, 30);
            lblCompatibility.TabIndex = 3;
            lblCompatibility.Text = "Compatibility Summary";
            // 
            // txtSelectedAnimal
            // 
            txtSelectedAnimal.Location = new Point(11, 131);
            txtSelectedAnimal.Margin = new Padding(2);
            txtSelectedAnimal.Multiline = true;
            txtSelectedAnimal.Name = "txtSelectedAnimal";
            txtSelectedAnimal.ReadOnly = true;
            txtSelectedAnimal.Size = new Size(481, 41);
            txtSelectedAnimal.TabIndex = 4;
            // 
            // txtAdopterProfileSummary
            // 
            txtAdopterProfileSummary.Location = new Point(18, 235);
            txtAdopterProfileSummary.Margin = new Padding(2);
            txtAdopterProfileSummary.Multiline = true;
            txtAdopterProfileSummary.Name = "txtAdopterProfileSummary";
            txtAdopterProfileSummary.ReadOnly = true;
            txtAdopterProfileSummary.Size = new Size(481, 65);
            txtAdopterProfileSummary.TabIndex = 5;
            // 
            // txtCompatibility
            // 
            txtCompatibility.Location = new Point(18, 370);
            txtCompatibility.Margin = new Padding(2);
            txtCompatibility.Multiline = true;
            txtCompatibility.Name = "txtCompatibility";
            txtCompatibility.ReadOnly = true;
            txtCompatibility.Size = new Size(481, 65);
            txtCompatibility.TabIndex = 6;
            // 
            // lblAdditionalMessage
            // 
            lblAdditionalMessage.AutoSize = true;
            lblAdditionalMessage.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAdditionalMessage.Location = new Point(18, 459);
            lblAdditionalMessage.Margin = new Padding(2, 0, 2, 0);
            lblAdditionalMessage.Name = "lblAdditionalMessage";
            lblAdditionalMessage.Size = new Size(218, 30);
            lblAdditionalMessage.TabIndex = 7;
            lblAdditionalMessage.Text = "Additional Message";
            // 
            // txtAdditionalMessage
            // 
            txtAdditionalMessage.Location = new Point(18, 511);
            txtAdditionalMessage.Margin = new Padding(2);
            txtAdditionalMessage.Multiline = true;
            txtAdditionalMessage.Name = "txtAdditionalMessage";
            txtAdditionalMessage.Size = new Size(481, 81);
            txtAdditionalMessage.TabIndex = 8;
            // 
            // chkInformation
            // 
            chkInformation.AutoSize = true;
            chkInformation.Location = new Point(18, 620);
            chkInformation.Margin = new Padding(2);
            chkInformation.Name = "chkInformation";
            chkInformation.Size = new Size(350, 24);
            chkInformation.TabIndex = 9;
            chkInformation.Text = "I confirm that the information is true and correct";
            chkInformation.UseVisualStyleBackColor = true;
            // 
            // btnSubmitApplication
            // 
            btnSubmitApplication.BackColor = Color.LightGreen;
            btnSubmitApplication.FlatStyle = FlatStyle.Flat;
            btnSubmitApplication.ForeColor = Color.Black;
            btnSubmitApplication.Location = new Point(16, 681);
            btnSubmitApplication.Margin = new Padding(2);
            btnSubmitApplication.Name = "btnSubmitApplication";
            btnSubmitApplication.Size = new Size(90, 27);
            btnSubmitApplication.TabIndex = 10;
            btnSubmitApplication.Text = "Submit Application";
            btnSubmitApplication.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.LightGray;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Location = new Point(147, 681);
            btnCancel.Margin = new Padding(2);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(90, 27);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // lblPawfectMatch
            // 
            lblPawfectMatch.AutoSize = true;
            lblPawfectMatch.Location = new Point(624, 41);
            lblPawfectMatch.Name = "lblPawfectMatch";
            lblPawfectMatch.Size = new Size(105, 20);
            lblPawfectMatch.TabIndex = 12;
            lblPawfectMatch.Text = "Pawfect Match";
            // 
            // picLogo
            // 
            picLogo.Image = Properties.Resources.Pawfect_Match_Adoption_Logo;
            picLogo.Location = new Point(578, 89);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(218, 211);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 13;
            picLogo.TabStop = false;
            // 
            // ApplicationForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            ClientSize = new Size(862, 819);
            Controls.Add(picLogo);
            Controls.Add(lblPawfectMatch);
            Controls.Add(btnCancel);
            Controls.Add(btnSubmitApplication);
            Controls.Add(chkInformation);
            Controls.Add(txtAdditionalMessage);
            Controls.Add(lblAdditionalMessage);
            Controls.Add(txtCompatibility);
            Controls.Add(txtAdopterProfileSummary);
            Controls.Add(txtSelectedAnimal);
            Controls.Add(lblCompatibility);
            Controls.Add(lblAdopterProfileSummary);
            Controls.Add(lblSelectedAnimal);
            Controls.Add(lblApplication);
            Margin = new Padding(2);
            Name = "ApplicationForm";
            Text = "Application Form";
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblApplication;
        private Label lblSelectedAnimal;
        private Label lblAdopterProfileSummary;
        private Label lblCompatibility;
        private Label label2;
        private TextBox txtAdopterProfileSummary;
        private TextBox txtCompatibility;
        private Label lblAdditionalMessage;
        private TextBox txtAdditionalMessage;
        private TextBox txtSelectedAnimal;
        private CheckBox chkInformation;
        private Button btnSubmitApplication;
        private Button btnCancel;
        private Label lblPawfectMatch;
        private PictureBox picLogo;
    }
}