namespace PawFect_Match
{
    partial class AnimalBrowseForm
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
            components = new System.ComponentModel.Container();
            lblTitle = new Label();
            lblSearchAnimal = new Label();
            txtSearchAnimal = new TextBox();
            lblSpecies = new Label();
            textBox1 = new TextBox();
            cmbSize = new ComboBox();
            lblSize = new Label();
            contextMenuStrip1 = new ContextMenuStrip(components);
            lblAgeRange = new Label();
            numMinAge = new NumericUpDown();
            numMaxAge = new DomainUpDown();
            lblSortBy = new Label();
            comboBox1 = new ComboBox();
            flpAnimals = new FlowLayoutPanel();
            btnRefresh = new Button();
            ((System.ComponentModel.ISupportInitialize)numMinAge).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Linen;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.SaddleBrown;
            lblTitle.Location = new Point(28, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(272, 48);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Animal Browse";
            // 
            // lblSearchAnimal
            // 
            lblSearchAnimal.AutoSize = true;
            lblSearchAnimal.BackColor = Color.White;
            lblSearchAnimal.ForeColor = Color.DimGray;
            lblSearchAnimal.Location = new Point(28, 68);
            lblSearchAnimal.Name = "lblSearchAnimal";
            lblSearchAnimal.Size = new Size(128, 25);
            lblSearchAnimal.TabIndex = 1;
            lblSearchAnimal.Text = "Search Animal:";
            // 
            // txtSearchAnimal
            // 
            txtSearchAnimal.BackColor = Color.White;
            txtSearchAnimal.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearchAnimal.ForeColor = Color.DimGray;
            txtSearchAnimal.Location = new Point(162, 65);
            txtSearchAnimal.Name = "txtSearchAnimal";
            txtSearchAnimal.Size = new Size(150, 34);
            txtSearchAnimal.TabIndex = 2;
            // 
            // lblSpecies
            // 
            lblSpecies.AutoSize = true;
            lblSpecies.ForeColor = Color.SaddleBrown;
            lblSpecies.Location = new Point(81, 113);
            lblSpecies.Name = "lblSpecies";
            lblSpecies.Size = new Size(75, 25);
            lblSpecies.TabIndex = 3;
            lblSpecies.Text = "Species:";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(162, 113);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(150, 31);
            textBox1.TabIndex = 4;
            // 
            // cmbSize
            // 
            cmbSize.FormattingEnabled = true;
            cmbSize.Items.AddRange(new object[] { "All", "Small", "Medium", "Large" });
            cmbSize.Location = new Point(162, 169);
            cmbSize.Name = "cmbSize";
            cmbSize.Size = new Size(182, 33);
            cmbSize.TabIndex = 5;
            // 
            // lblSize
            // 
            lblSize.AutoSize = true;
            lblSize.ForeColor = Color.SaddleBrown;
            lblSize.Location = new Point(109, 177);
            lblSize.Name = "lblSize";
            lblSize.Size = new Size(47, 25);
            lblSize.TabIndex = 6;
            lblSize.Text = "Size:";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(24, 24);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // lblAgeRange
            // 
            lblAgeRange.AutoSize = true;
            lblAgeRange.ForeColor = Color.SaddleBrown;
            lblAgeRange.Location = new Point(53, 242);
            lblAgeRange.Name = "lblAgeRange";
            lblAgeRange.Size = new Size(103, 25);
            lblAgeRange.TabIndex = 8;
            lblAgeRange.Text = "Age Range:";
            // 
            // numMinAge
            // 
            numMinAge.Location = new Point(162, 224);
            numMinAge.Name = "numMinAge";
            numMinAge.Size = new Size(180, 31);
            numMinAge.TabIndex = 9;
            // 
            // numMaxAge
            // 
            numMaxAge.Location = new Point(162, 261);
            numMaxAge.Name = "numMaxAge";
            numMaxAge.Size = new Size(180, 31);
            numMaxAge.TabIndex = 10;
            numMaxAge.SelectedItemChanged += numMaxAge_SelectedItemChanged;
            // 
            // lblSortBy
            // 
            lblSortBy.AutoSize = true;
            lblSortBy.ForeColor = Color.SaddleBrown;
            lblSortBy.Location = new Point(83, 331);
            lblSortBy.Name = "lblSortBy";
            lblSortBy.Size = new Size(73, 25);
            lblSortBy.TabIndex = 11;
            lblSortBy.Text = "Sort By:";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Name", "Age", "Highest compatible score" });
            comboBox1.Location = new Point(162, 331);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(182, 33);
            comboBox1.TabIndex = 12;
            // 
            // flpAnimals
            // 
            flpAnimals.AutoScroll = true;
            flpAnimals.BackColor = Color.White;
            flpAnimals.BorderStyle = BorderStyle.FixedSingle;
            flpAnimals.Location = new Point(83, 416);
            flpAnimals.Name = "flpAnimals";
            flpAnimals.Size = new Size(750, 180);
            flpAnimals.TabIndex = 13;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.BurlyWood;
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(466, 330);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(112, 34);
            btnRefresh.TabIndex = 14;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // AnimalBrowseForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Linen;
            ClientSize = new Size(978, 644);
            Controls.Add(btnRefresh);
            Controls.Add(flpAnimals);
            Controls.Add(comboBox1);
            Controls.Add(lblSortBy);
            Controls.Add(numMaxAge);
            Controls.Add(numMinAge);
            Controls.Add(lblAgeRange);
            Controls.Add(lblSize);
            Controls.Add(cmbSize);
            Controls.Add(textBox1);
            Controls.Add(lblSpecies);
            Controls.Add(txtSearchAnimal);
            Controls.Add(lblSearchAnimal);
            Controls.Add(lblTitle);
            Name = "AnimalBrowseForm";
            Text = "Animal Browse";
            ((System.ComponentModel.ISupportInitialize)numMinAge).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSearchAnimal;
        private TextBox txtSearchAnimal;
        private Label lblSpecies;
        private TextBox textBox1;
        private ComboBox cmbSize;
        private Label lblSize;
        private ContextMenuStrip contextMenuStrip1;
        private Label lblAgeRange;
        private NumericUpDown numMinAge;
        private DomainUpDown numMaxAge;
        private Label lblSortBy;
        private ComboBox comboBox1;
        private FlowLayoutPanel flpAnimals;
        private Button btnRefresh;
    }
}