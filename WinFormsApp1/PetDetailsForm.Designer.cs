namespace WinFormsApp1
{
    partial class PetDetailsForm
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
            petPictureBox = new PictureBox();
            petsNameLabel = new Label();
            typeTextBox = new TextBox();
            breedTextBox = new TextBox();
            medicalHistoryTextBox = new TextBox();
            statusTextBox = new TextBox();
            favouriteToyTextBox = new TextBox();
            weightTextBox = new TextBox();
            colorTextBox = new TextBox();
            adoptButton = new Button();
            typeLabel = new Label();
            breedLabel = new Label();
            medicalHistoryLabel = new Label();
            weightLabel = new Label();
            colorLabel = new Label();
            favouriteToyLabel = new Label();
            statusLabel = new Label();
            birthdayDateTimePicker = new DateTimePicker();
            birthdayLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)petPictureBox).BeginInit();
            SuspendLayout();
            // 
            // petPictureBox
            // 
            petPictureBox.Anchor = AnchorStyles.Top;
            petPictureBox.Location = new Point(88, 26);
            petPictureBox.Name = "petPictureBox";
            petPictureBox.Size = new Size(91, 84);
            petPictureBox.TabIndex = 0;
            petPictureBox.TabStop = false;
            // 
            // petsNameLabel
            // 
            petsNameLabel.Anchor = AnchorStyles.Top;
            petsNameLabel.AutoSize = true;
            petsNameLabel.Font = new Font("Segoe UI", 45F);
            petsNameLabel.Location = new Point(261, 29);
            petsNameLabel.Name = "petsNameLabel";
            petsNameLabel.Size = new Size(332, 81);
            petsNameLabel.TabIndex = 1;
            petsNameLabel.Text = "Pet's Name";
            // 
            // typeTextBox
            // 
            typeTextBox.Anchor = AnchorStyles.Top;
            typeTextBox.Location = new Point(158, 145);
            typeTextBox.Name = "typeTextBox";
            typeTextBox.Size = new Size(200, 23);
            typeTextBox.TabIndex = 2;
            // 
            // breedTextBox
            // 
            breedTextBox.Anchor = AnchorStyles.Top;
            breedTextBox.Location = new Point(158, 261);
            breedTextBox.Name = "breedTextBox";
            breedTextBox.Size = new Size(200, 23);
            breedTextBox.TabIndex = 3;
            // 
            // medicalHistoryTextBox
            // 
            medicalHistoryTextBox.Anchor = AnchorStyles.Top;
            medicalHistoryTextBox.Location = new Point(158, 316);
            medicalHistoryTextBox.Name = "medicalHistoryTextBox";
            medicalHistoryTextBox.Size = new Size(200, 23);
            medicalHistoryTextBox.TabIndex = 4;
            // 
            // statusTextBox
            // 
            statusTextBox.Anchor = AnchorStyles.Top;
            statusTextBox.Location = new Point(504, 316);
            statusTextBox.Name = "statusTextBox";
            statusTextBox.Size = new Size(200, 23);
            statusTextBox.TabIndex = 7;
            // 
            // favouriteToyTextBox
            // 
            favouriteToyTextBox.Anchor = AnchorStyles.Top;
            favouriteToyTextBox.Location = new Point(504, 261);
            favouriteToyTextBox.Name = "favouriteToyTextBox";
            favouriteToyTextBox.Size = new Size(200, 23);
            favouriteToyTextBox.TabIndex = 6;
            // 
            // weightTextBox
            // 
            weightTextBox.Anchor = AnchorStyles.Top;
            weightTextBox.Location = new Point(504, 145);
            weightTextBox.Name = "weightTextBox";
            weightTextBox.Size = new Size(200, 23);
            weightTextBox.TabIndex = 5;
            // 
            // colorTextBox
            // 
            colorTextBox.Anchor = AnchorStyles.Top;
            colorTextBox.Location = new Point(504, 203);
            colorTextBox.Name = "colorTextBox";
            colorTextBox.Size = new Size(200, 23);
            colorTextBox.TabIndex = 8;
            // 
            // adoptButton
            // 
            adoptButton.Anchor = AnchorStyles.Top;
            adoptButton.Font = new Font("Segoe UI", 14F);
            adoptButton.Location = new Point(551, 376);
            adoptButton.Name = "adoptButton";
            adoptButton.Size = new Size(100, 42);
            adoptButton.TabIndex = 9;
            adoptButton.Text = "Adopt";
            adoptButton.UseVisualStyleBackColor = true;
            adoptButton.MouseClick += adoptButton_MouseClick;
            // 
            // typeLabel
            // 
            typeLabel.Anchor = AnchorStyles.Top;
            typeLabel.AutoSize = true;
            typeLabel.Location = new Point(93, 148);
            typeLabel.Name = "typeLabel";
            typeLabel.Size = new Size(32, 15);
            typeLabel.TabIndex = 10;
            typeLabel.Text = "Type";
            // 
            // breedLabel
            // 
            breedLabel.Anchor = AnchorStyles.Top;
            breedLabel.AutoSize = true;
            breedLabel.Location = new Point(88, 264);
            breedLabel.Name = "breedLabel";
            breedLabel.Size = new Size(37, 15);
            breedLabel.TabIndex = 11;
            breedLabel.Text = "Breed";
            // 
            // medicalHistoryLabel
            // 
            medicalHistoryLabel.Anchor = AnchorStyles.Top;
            medicalHistoryLabel.AutoSize = true;
            medicalHistoryLabel.Location = new Point(35, 319);
            medicalHistoryLabel.Name = "medicalHistoryLabel";
            medicalHistoryLabel.Size = new Size(90, 15);
            medicalHistoryLabel.TabIndex = 12;
            medicalHistoryLabel.Text = "Medical History";
            // 
            // weightLabel
            // 
            weightLabel.Anchor = AnchorStyles.Top;
            weightLabel.AutoSize = true;
            weightLabel.Location = new Point(422, 148);
            weightLabel.Name = "weightLabel";
            weightLabel.Size = new Size(45, 15);
            weightLabel.TabIndex = 13;
            weightLabel.Text = "Weight";
            // 
            // colorLabel
            // 
            colorLabel.Anchor = AnchorStyles.Top;
            colorLabel.AutoSize = true;
            colorLabel.Location = new Point(431, 206);
            colorLabel.Name = "colorLabel";
            colorLabel.Size = new Size(36, 15);
            colorLabel.TabIndex = 14;
            colorLabel.Text = "Color";
            // 
            // favouriteToyLabel
            // 
            favouriteToyLabel.Anchor = AnchorStyles.Top;
            favouriteToyLabel.AutoSize = true;
            favouriteToyLabel.Location = new Point(389, 264);
            favouriteToyLabel.Name = "favouriteToyLabel";
            favouriteToyLabel.Size = new Size(78, 15);
            favouriteToyLabel.TabIndex = 15;
            favouriteToyLabel.Text = "Favourite Toy";
            // 
            // statusLabel
            // 
            statusLabel.Anchor = AnchorStyles.Top;
            statusLabel.AutoSize = true;
            statusLabel.Location = new Point(428, 319);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(39, 15);
            statusLabel.TabIndex = 16;
            statusLabel.Text = "Status";
            // 
            // birthdayDateTimePicker
            // 
            birthdayDateTimePicker.Anchor = AnchorStyles.Top;
            birthdayDateTimePicker.Location = new Point(158, 198);
            birthdayDateTimePicker.Name = "birthdayDateTimePicker";
            birthdayDateTimePicker.Size = new Size(200, 23);
            birthdayDateTimePicker.TabIndex = 17;
            // 
            // birthdayLabel
            // 
            birthdayLabel.Anchor = AnchorStyles.Top;
            birthdayLabel.AutoSize = true;
            birthdayLabel.Location = new Point(74, 204);
            birthdayLabel.Name = "birthdayLabel";
            birthdayLabel.Size = new Size(51, 15);
            birthdayLabel.TabIndex = 18;
            birthdayLabel.Text = "Birthday";
            // 
            // PetDetailsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(birthdayLabel);
            Controls.Add(birthdayDateTimePicker);
            Controls.Add(statusLabel);
            Controls.Add(favouriteToyLabel);
            Controls.Add(colorLabel);
            Controls.Add(weightLabel);
            Controls.Add(medicalHistoryLabel);
            Controls.Add(breedLabel);
            Controls.Add(typeLabel);
            Controls.Add(adoptButton);
            Controls.Add(colorTextBox);
            Controls.Add(statusTextBox);
            Controls.Add(favouriteToyTextBox);
            Controls.Add(weightTextBox);
            Controls.Add(medicalHistoryTextBox);
            Controls.Add(breedTextBox);
            Controls.Add(typeTextBox);
            Controls.Add(petsNameLabel);
            Controls.Add(petPictureBox);
            Name = "PetDetailsForm";
            Text = "PetDetailsForm";
            ((System.ComponentModel.ISupportInitialize)petPictureBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox petPictureBox;
        private Label petsNameLabel;
        private TextBox typeTextBox;
        private TextBox breedTextBox;
        private TextBox medicalHistoryTextBox;
        private TextBox statusTextBox;
        private TextBox favouriteToyTextBox;
        private TextBox weightTextBox;
        private TextBox colorTextBox;
        private Button adoptButton;
        private Label typeLabel;
        private Label breedLabel;
        private Label medicalHistoryLabel;
        private Label weightLabel;
        private Label colorLabel;
        private Label favouriteToyLabel;
        private Label statusLabel;
        private DateTimePicker birthdayDateTimePicker;
        private Label birthdayLabel;
    }
}