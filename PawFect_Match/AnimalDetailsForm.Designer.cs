namespace PawFect_Match
{
    partial class AnimalDetailsForm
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
            pictureBox1 = new PictureBox();
            lblAnimalName = new Label();
            lblSpecies = new Label();
            lblAge = new Label();
            lblSize = new Label();
            lblDescriptionTitle = new Label();
            textBox1 = new TextBox();
            lblAdoptionInfo = new Label();
            label1 = new Label();
            lblAdoptionFee = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Location = new Point(39, 46);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(250, 200);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // lblAnimalName
            // 
            lblAnimalName.AutoSize = true;
            lblAnimalName.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAnimalName.Location = new Point(351, 46);
            lblAnimalName.Name = "lblAnimalName";
            lblAnimalName.Size = new Size(280, 54);
            lblAnimalName.TabIndex = 1;
            lblAnimalName.Text = "Animal Name";
            // 
            // lblSpecies
            // 
            lblSpecies.AutoSize = true;
            lblSpecies.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSpecies.Location = new Point(351, 132);
            lblSpecies.Name = "lblSpecies";
            lblSpecies.Size = new Size(97, 30);
            lblSpecies.TabIndex = 2;
            lblSpecies.Text = "Species: ";
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAge.Location = new Point(351, 181);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(57, 30);
            lblAge.TabIndex = 3;
            lblAge.Text = "Age:";
            // 
            // lblSize
            // 
            lblSize.AutoSize = true;
            lblSize.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSize.Location = new Point(351, 236);
            lblSize.Name = "lblSize";
            lblSize.Size = new Size(57, 30);
            lblSize.TabIndex = 4;
            lblSize.Text = "Size:";
            // 
            // lblDescriptionTitle
            // 
            lblDescriptionTitle.AutoSize = true;
            lblDescriptionTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDescriptionTitle.Location = new Point(39, 285);
            lblDescriptionTitle.Name = "lblDescriptionTitle";
            lblDescriptionTitle.Size = new Size(262, 38);
            lblDescriptionTitle.TabIndex = 5;
            lblDescriptionTitle.Text = "About This Animal";
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(39, 342);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(500, 100);
            textBox1.TabIndex = 6;
            // 
            // lblAdoptionInfo
            // 
            lblAdoptionInfo.AutoSize = true;
            lblAdoptionInfo.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAdoptionInfo.Location = new Point(39, 470);
            lblAdoptionInfo.Name = "lblAdoptionInfo";
            lblAdoptionInfo.Size = new Size(308, 38);
            lblAdoptionInfo.TabIndex = 7;
            lblAdoptionInfo.Text = "Adoption Information";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(39, 527);
            label1.Name = "label1";
            label1.Size = new Size(75, 30);
            label1.TabIndex = 8;
            label1.Text = "Status:";
            // 
            // lblAdoptionFee
            // 
            lblAdoptionFee.AutoSize = true;
            lblAdoptionFee.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAdoptionFee.Location = new Point(39, 576);
            lblAdoptionFee.Name = "lblAdoptionFee";
            lblAdoptionFee.Size = new Size(149, 30);
            lblAdoptionFee.TabIndex = 10;
            lblAdoptionFee.Text = "Adoption Fee:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(239, 576);
            label3.Name = "label3";
            label3.Size = new Size(0, 25);
            label3.TabIndex = 11;
            label3.Click += label3_Click;
            // 
            // AnimalDetailsForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(978, 744);
            Controls.Add(label3);
            Controls.Add(lblAdoptionFee);
            Controls.Add(label1);
            Controls.Add(lblAdoptionInfo);
            Controls.Add(textBox1);
            Controls.Add(lblDescriptionTitle);
            Controls.Add(lblSize);
            Controls.Add(lblAge);
            Controls.Add(lblSpecies);
            Controls.Add(lblAnimalName);
            Controls.Add(pictureBox1);
            Name = "AnimalDetailsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Animal Details";
            Load += AnimalDetailsForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label lblAnimalName;
        private Label lblSpecies;
        private Label lblAge;
        private Label lblSize;
        private Label lblDescriptionTitle;
        private TextBox textBox1;
        private Label lblAdoptionInfo;
        private Label label1;
        private Label lblAdoptionFee;
        private Label label3;
    }
}