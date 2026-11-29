namespace PawFect_Match
{
    partial class LOG_IN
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LOG_IN));
            lblTitle = new Label();
            lblUsername = new Label();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            lblPassword = new Label();
            chkPassword = new CheckBox();
            lnkForgot = new LinkLabel();
            bntLogin = new Button();
            lblError = new Label();
            lblCreateAccount = new Label();
            lnkCreateAccount = new LinkLabel();
            picLogo = new PictureBox();
            picUsername = new PictureBox();
            picPassword = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picUsername).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picPassword).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(107, 72);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(219, 20);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "WELCOME TO PAWFECT MATCH";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(62, 115);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(134, 20);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "Username or Email";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(43, 138);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(320, 27);
            txtUsername.TabIndex = 2;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(43, 232);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(320, 27);
            txtPassword.TabIndex = 3;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(62, 209);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(70, 20);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Password";
            // 
            // chkPassword
            // 
            chkPassword.AutoSize = true;
            chkPassword.Location = new Point(43, 265);
            chkPassword.Name = "chkPassword";
            chkPassword.Size = new Size(132, 24);
            chkPassword.TabIndex = 5;
            chkPassword.Text = "Show Password";
            chkPassword.UseVisualStyleBackColor = true;
            // 
            // lnkForgot
            // 
            lnkForgot.AutoSize = true;
            lnkForgot.Location = new Point(43, 292);
            lnkForgot.Name = "lnkForgot";
            lnkForgot.Size = new Size(125, 20);
            lnkForgot.TabIndex = 6;
            lnkForgot.TabStop = true;
            lnkForgot.Text = "Forgot Password?";
            // 
            // bntLogin
            // 
            bntLogin.BackColor = Color.Green;
            bntLogin.ForeColor = Color.White;
            bntLogin.Location = new Point(43, 335);
            bntLogin.Name = "bntLogin";
            bntLogin.Size = new Size(320, 45);
            bntLogin.TabIndex = 7;
            bntLogin.Text = "Log-In";
            bntLogin.UseVisualStyleBackColor = false;
            // 
            // lblError
            // 
            lblError.AutoSize = true;
            lblError.ForeColor = Color.Red;
            lblError.Location = new Point(75, 393);
            lblError.Name = "lblError";
            lblError.Size = new Size(251, 20);
            lblError.TabIndex = 9;
            lblError.Text = "Invalid Username/Email Or Password";
            // 
            // lblCreateAccount
            // 
            lblCreateAccount.AutoSize = true;
            lblCreateAccount.Location = new Point(91, 437);
            lblCreateAccount.Name = "lblCreateAccount";
            lblCreateAccount.Size = new Size(227, 20);
            lblCreateAccount.TabIndex = 10;
            lblCreateAccount.Text = "Don't Have an Adopter Account?";
            // 
            // lnkCreateAccount
            // 
            lnkCreateAccount.AutoSize = true;
            lnkCreateAccount.Location = new Point(117, 466);
            lnkCreateAccount.Name = "lnkCreateAccount";
            lnkCreateAccount.Size = new Size(169, 20);
            lnkCreateAccount.TabIndex = 11;
            lnkCreateAccount.TabStop = true;
            lnkCreateAccount.Text = "Create Adopter Account";
            // 
            // picLogo
            // 
            picLogo.ErrorImage = (Image)resources.GetObject("picLogo.ErrorImage");
            picLogo.Image = Properties.Resources.Pawfect_Match_Adoption_Logo;
            picLogo.Location = new Point(147, 7);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(125, 62);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 12;
            picLogo.TabStop = false;
            // 
            // picUsername
            // 
            picUsername.Image = Properties.Resources.download__1_;
            picUsername.Location = new Point(43, 115);
            picUsername.Name = "picUsername";
            picUsername.Size = new Size(19, 20);
            picUsername.SizeMode = PictureBoxSizeMode.Zoom;
            picUsername.TabIndex = 13;
            picUsername.TabStop = false;
            // 
            // picPassword
            // 
            picPassword.Image = Properties.Resources.download;
            picPassword.Location = new Point(43, 209);
            picPassword.Name = "picPassword";
            picPassword.Size = new Size(19, 20);
            picPassword.SizeMode = PictureBoxSizeMode.Zoom;
            picPassword.TabIndex = 14;
            picPassword.TabStop = false;
            // 
            // LOG_IN
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.OldLace;
            ClientSize = new Size(432, 515);
            Controls.Add(picPassword);
            Controls.Add(picUsername);
            Controls.Add(picLogo);
            Controls.Add(lnkCreateAccount);
            Controls.Add(lblCreateAccount);
            Controls.Add(lblError);
            Controls.Add(bntLogin);
            Controls.Add(lnkForgot);
            Controls.Add(chkPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            Controls.Add(lblUsername);
            Controls.Add(lblTitle);
            Name = "LOG_IN";
            Text = "LOG_IN";
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ((System.ComponentModel.ISupportInitialize)picUsername).EndInit();
            ((System.ComponentModel.ISupportInitialize)picPassword).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblUsername;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Label lblPassword;
        private CheckBox chkPassword;
        private LinkLabel lnkForgot;
        private Button bntLogin;
        private Label lblError;
        private Label lblCreateAccount;
        private LinkLabel lnkCreateAccount;
        private PictureBox picLogo;
        private PictureBox picUsername;
        private PictureBox picPassword;
    }
}