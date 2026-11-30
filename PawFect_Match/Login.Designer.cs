namespace PawFect_Match
{
    partial class Login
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
            picLogo = new PictureBox();
            lblTitle = new Label();
            lblUsername = new Label();
            txtUsername = new TextBox();
            picUsername = new PictureBox();
            picPassword = new PictureBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            chkPassword = new CheckBox();
            lnkForgot = new LinkLabel();
            bntLogin = new Button();
            lblError = new Label();
            lblAccunt = new Label();
            lnkCreate = new LinkLabel();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picUsername).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picPassword).BeginInit();
            SuspendLayout();
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.OldLace;
            picLogo.Image = Properties.Resources.Pawfect_Match_Adoption_Logo;
            picLogo.Location = new Point(130, 12);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(125, 62);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            picLogo.Click += picLogo_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(85, 89);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(219, 20);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "WELCOME TO PAWFECT MATCH";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(96, 133);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(134, 20);
            lblUsername.TabIndex = 2;
            lblUsername.Text = "Username or Email";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(61, 157);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(280, 27);
            txtUsername.TabIndex = 3;
            // 
            // picUsername
            // 
            picUsername.Image = Properties.Resources.download__1_;
            picUsername.Location = new Point(62, 127);
            picUsername.Name = "picUsername";
            picUsername.Size = new Size(28, 26);
            picUsername.SizeMode = PictureBoxSizeMode.Zoom;
            picUsername.TabIndex = 4;
            picUsername.TabStop = false;
            picUsername.Click += picUsername_Click;
            // 
            // picPassword
            // 
            picPassword.Image = Properties.Resources.download;
            picPassword.Location = new Point(60, 203);
            picPassword.Name = "picPassword";
            picPassword.Size = new Size(30, 22);
            picPassword.SizeMode = PictureBoxSizeMode.Zoom;
            picPassword.TabIndex = 5;
            picPassword.TabStop = false;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(96, 203);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(70, 20);
            lblPassword.TabIndex = 6;
            lblPassword.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(62, 231);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(280, 27);
            txtPassword.TabIndex = 7;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // chkPassword
            // 
            chkPassword.AutoSize = true;
            chkPassword.Location = new Point(61, 262);
            chkPassword.Name = "chkPassword";
            chkPassword.Size = new Size(132, 24);
            chkPassword.TabIndex = 8;
            chkPassword.Text = "Show Password";
            chkPassword.UseVisualStyleBackColor = true;
            // 
            // lnkForgot
            // 
            lnkForgot.AutoSize = true;
            lnkForgot.Location = new Point(62, 289);
            lnkForgot.Name = "lnkForgot";
            lnkForgot.Size = new Size(125, 20);
            lnkForgot.TabIndex = 9;
            lnkForgot.TabStop = true;
            lnkForgot.Text = "Forgot Password?";
            // 
            // bntLogin
            // 
            bntLogin.BackColor = Color.DarkGreen;
            bntLogin.ForeColor = SystemColors.Control;
            bntLogin.Location = new Point(62, 326);
            bntLogin.Name = "bntLogin";
            bntLogin.Size = new Size(280, 45);
            bntLogin.TabIndex = 10;
            bntLogin.Text = "Login";
            bntLogin.UseVisualStyleBackColor = false;
            // 
            // lblError
            // 
            lblError.AutoSize = true;
            lblError.ForeColor = Color.OrangeRed;
            lblError.Location = new Point(62, 374);
            lblError.Name = "lblError";
            lblError.Size = new Size(280, 20);
            lblError.TabIndex = 11;
            lblError.Text = "Error Invalid Username/Email or Passwor!";
            // 
            // lblAccunt
            // 
            lblAccunt.AutoSize = true;
            lblAccunt.Location = new Point(109, 409);
            lblAccunt.Name = "lblAccunt";
            lblAccunt.Size = new Size(168, 20);
            lblAccunt.TabIndex = 12;
            lblAccunt.Text = "Don't Have an Account?";
            // 
            // lnkCreate
            // 
            lnkCreate.AutoSize = true;
            lnkCreate.Location = new Point(108, 438);
            lnkCreate.Name = "lnkCreate";
            lnkCreate.Size = new Size(169, 20);
            lnkCreate.TabIndex = 13;
            lnkCreate.TabStop = true;
            lnkCreate.Text = "Create Adopter Account";
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.OldLace;
            ClientSize = new Size(412, 467);
            Controls.Add(lnkCreate);
            Controls.Add(lblAccunt);
            Controls.Add(lblError);
            Controls.Add(bntLogin);
            Controls.Add(lnkForgot);
            Controls.Add(chkPassword);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(picPassword);
            Controls.Add(picUsername);
            Controls.Add(txtUsername);
            Controls.Add(lblUsername);
            Controls.Add(lblTitle);
            Controls.Add(picLogo);
            Name = "Login";
            Text = "Login";
            Load += this.Login_Load;
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ((System.ComponentModel.ISupportInitialize)picUsername).EndInit();
            ((System.ComponentModel.ISupportInitialize)picPassword).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void Login_Load(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private PictureBox picLogo;
        private Label lblTitle;
        private Label lblUsername;
        private TextBox txtUsername;
        private PictureBox picUsername;
        private PictureBox picPassword;
        private Label lblPassword;
        private TextBox txtPassword;
        private CheckBox chkPassword;
        private LinkLabel lnkForgot;
        private Button bntLogin;
        private Label lblError;
        private Label lblAccunt;
        private LinkLabel lnkCreate;
    }
}