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
            label1 = new Label();
            lblSelectedAnimal = new Label();
            lblAdopterProfileSummary = new Label();
            label2 = new Label();
            txtSelectedAnimal = new TextBox();
            txtAdopterProfileSummary = new TextBox();
            textBox1 = new TextBox();
            lblAdditionalMessage = new Label();
            textBox2 = new TextBox();
            checkBox1 = new CheckBox();
            btnSubmitApplication = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(311, 48);
            label1.TabIndex = 0;
            label1.Text = "Application Form";
            // 
            // lblSelectedAnimal
            // 
            lblSelectedAnimal.AutoSize = true;
            lblSelectedAnimal.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSelectedAnimal.Location = new Point(12, 90);
            lblSelectedAnimal.Name = "lblSelectedAnimal";
            lblSelectedAnimal.Size = new Size(229, 38);
            lblSelectedAnimal.TabIndex = 1;
            lblSelectedAnimal.Text = "Selected Animal";
            // 
            // lblAdopterProfileSummary
            // 
            lblAdopterProfileSummary.AutoSize = true;
            lblAdopterProfileSummary.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAdopterProfileSummary.Location = new Point(12, 222);
            lblAdopterProfileSummary.Name = "lblAdopterProfileSummary";
            lblAdopterProfileSummary.Size = new Size(327, 36);
            lblAdopterProfileSummary.TabIndex = 2;
            lblAdopterProfileSummary.Text = "Adopter Profile Summary";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(19, 387);
            label2.Name = "label2";
            label2.Size = new Size(304, 36);
            label2.TabIndex = 3;
            label2.Text = "Compatibility Summary";
            // 
            // txtSelectedAnimal
            // 
            txtSelectedAnimal.Location = new Point(12, 143);
            txtSelectedAnimal.Multiline = true;
            txtSelectedAnimal.Name = "txtSelectedAnimal";
            txtSelectedAnimal.ReadOnly = true;
            txtSelectedAnimal.Size = new Size(600, 50);
            txtSelectedAnimal.TabIndex = 4;
            // 
            // txtAdopterProfileSummary
            // 
            txtAdopterProfileSummary.Location = new Point(21, 272);
            txtAdopterProfileSummary.Multiline = true;
            txtAdopterProfileSummary.Name = "txtAdopterProfileSummary";
            txtAdopterProfileSummary.ReadOnly = true;
            txtAdopterProfileSummary.Size = new Size(600, 80);
            txtAdopterProfileSummary.TabIndex = 5;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(21, 441);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(600, 80);
            textBox1.TabIndex = 6;
            // 
            // lblAdditionalMessage
            // 
            lblAdditionalMessage.AutoSize = true;
            lblAdditionalMessage.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAdditionalMessage.Location = new Point(21, 552);
            lblAdditionalMessage.Name = "lblAdditionalMessage";
            lblAdditionalMessage.Size = new Size(254, 36);
            lblAdditionalMessage.TabIndex = 7;
            lblAdditionalMessage.Text = "Additional Message";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(21, 617);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(600, 100);
            textBox2.TabIndex = 8;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(21, 754);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(420, 29);
            checkBox1.TabIndex = 9;
            checkBox1.Text = "I confirm that the information is true and correct";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // btnSubmitApplication
            // 
            btnSubmitApplication.BackColor = Color.LightGreen;
            btnSubmitApplication.FlatStyle = FlatStyle.Flat;
            btnSubmitApplication.ForeColor = Color.Black;
            btnSubmitApplication.Location = new Point(19, 830);
            btnSubmitApplication.Name = "btnSubmitApplication";
            btnSubmitApplication.Size = new Size(112, 34);
            btnSubmitApplication.TabIndex = 10;
            btnSubmitApplication.Text = "Submit Application";
            btnSubmitApplication.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.LightGray;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Location = new Point(182, 830);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(112, 34);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // ApplicationForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1078, 944);
            Controls.Add(btnCancel);
            Controls.Add(btnSubmitApplication);
            Controls.Add(checkBox1);
            Controls.Add(textBox2);
            Controls.Add(lblAdditionalMessage);
            Controls.Add(textBox1);
            Controls.Add(txtAdopterProfileSummary);
            Controls.Add(txtSelectedAnimal);
            Controls.Add(label2);
            Controls.Add(lblAdopterProfileSummary);
            Controls.Add(lblSelectedAnimal);
            Controls.Add(label1);
            Name = "ApplicationForm";
            Text = "Application Form";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblSelectedAnimal;
        private Label lblAdopterProfileSummary;
        private Label label2;
        private TextBox txtAdopterProfileSummary;
        private TextBox textBox1;
        private Label lblAdditionalMessage;
        private TextBox textBox2;
        private TextBox txtSelectedAnimal;
        private CheckBox checkBox1;
        private Button btnSubmitApplication;
        private Button btnCancel;
    }
}