namespace WinFormsApp1
{
    partial class NewPetForm1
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
            catRadioButton = new RadioButton();
            dogRadioButton = new RadioButton();
            nameTextBox1 = new TextBox();
            breedTextBox1 = new TextBox();
            medicalHistoryTextBox1 = new TextBox();
            weightTextBox1 = new TextBox();
            colorTextBox1 = new TextBox();
            imageTextBox1 = new TextBox();
            favouriteToyTextBox1 = new TextBox();
            nameLabel1 = new Label();
            breedLabel1 = new Label();
            medicalHistoryLabel1 = new Label();
            favouriteToyLabel = new Label();
            imageLabel1 = new Label();
            colorLabel1 = new Label();
            weightLabel1 = new Label();
            newPetLabel = new Label();
            addButton = new Button();
            birthdayDateTimePicker1 = new DateTimePicker();
            birthdayLabel1 = new Label();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            nameInfoLabel = new Label();
            breedInfoLabel = new Label();
            medicalHistoryInfoLabel = new Label();
            weightInfoLabel = new Label();
            colorInfoLabel = new Label();
            imageInfoLabel = new Label();
            favouriteToyInfoLabel = new Label();
            SuspendLayout();
            // 
            // catRadioButton
            // 
            catRadioButton.Anchor = AnchorStyles.Top;
            catRadioButton.AutoSize = true;
            catRadioButton.Location = new Point(154, 114);
            catRadioButton.Name = "catRadioButton";
            catRadioButton.Size = new Size(43, 19);
            catRadioButton.TabIndex = 0;
            catRadioButton.TabStop = true;
            catRadioButton.Text = "Cat";
            catRadioButton.UseVisualStyleBackColor = true;
            catRadioButton.CheckedChanged += catRadioButton_CheckedChanged;
            // 
            // dogRadioButton
            // 
            dogRadioButton.Anchor = AnchorStyles.Top;
            dogRadioButton.AutoSize = true;
            dogRadioButton.Location = new Point(233, 114);
            dogRadioButton.Name = "dogRadioButton";
            dogRadioButton.Size = new Size(47, 19);
            dogRadioButton.TabIndex = 1;
            dogRadioButton.TabStop = true;
            dogRadioButton.Text = "Dog";
            dogRadioButton.UseVisualStyleBackColor = true;
            dogRadioButton.CheckedChanged += dogRadioButton_CheckedChanged;
            // 
            // nameTextBox1
            // 
            nameTextBox1.Anchor = AnchorStyles.Top;
            nameTextBox1.Location = new Point(123, 165);
            nameTextBox1.Name = "nameTextBox1";
            nameTextBox1.Size = new Size(200, 23);
            nameTextBox1.TabIndex = 1;
            // 
            // breedTextBox1
            // 
            breedTextBox1.Anchor = AnchorStyles.Top;
            breedTextBox1.Location = new Point(123, 270);
            breedTextBox1.Name = "breedTextBox1";
            breedTextBox1.Size = new Size(200, 23);
            breedTextBox1.TabIndex = 3;
            // 
            // medicalHistoryTextBox1
            // 
            medicalHistoryTextBox1.Anchor = AnchorStyles.Top;
            medicalHistoryTextBox1.Location = new Point(123, 322);
            medicalHistoryTextBox1.Name = "medicalHistoryTextBox1";
            medicalHistoryTextBox1.Size = new Size(200, 23);
            medicalHistoryTextBox1.TabIndex = 4;
            // 
            // weightTextBox1
            // 
            weightTextBox1.Anchor = AnchorStyles.Top;
            weightTextBox1.Location = new Point(518, 171);
            weightTextBox1.Name = "weightTextBox1";
            weightTextBox1.Size = new Size(200, 23);
            weightTextBox1.TabIndex = 5;
            // 
            // colorTextBox1
            // 
            colorTextBox1.Anchor = AnchorStyles.Top;
            colorTextBox1.Location = new Point(518, 217);
            colorTextBox1.Name = "colorTextBox1";
            colorTextBox1.Size = new Size(200, 23);
            colorTextBox1.TabIndex = 6;
            // 
            // imageTextBox1
            // 
            imageTextBox1.Anchor = AnchorStyles.Top;
            imageTextBox1.Location = new Point(518, 265);
            imageTextBox1.Name = "imageTextBox1";
            imageTextBox1.Size = new Size(200, 23);
            imageTextBox1.TabIndex = 7;
            imageTextBox1.MouseDown += TextBoxPhotoMouseDown;
            // 
            // favouriteToyTextBox1
            // 
            favouriteToyTextBox1.Anchor = AnchorStyles.Top;
            favouriteToyTextBox1.Location = new Point(518, 314);
            favouriteToyTextBox1.Name = "favouriteToyTextBox1";
            favouriteToyTextBox1.Size = new Size(200, 23);
            favouriteToyTextBox1.TabIndex = 8;
            // 
            // nameLabel1
            // 
            nameLabel1.Anchor = AnchorStyles.Top;
            nameLabel1.AutoSize = true;
            nameLabel1.Location = new Point(63, 168);
            nameLabel1.Name = "nameLabel1";
            nameLabel1.Size = new Size(39, 15);
            nameLabel1.TabIndex = 9;
            nameLabel1.Text = "Name";
            // 
            // breedLabel1
            // 
            breedLabel1.Anchor = AnchorStyles.Top;
            breedLabel1.AutoSize = true;
            breedLabel1.Location = new Point(63, 273);
            breedLabel1.Name = "breedLabel1";
            breedLabel1.Size = new Size(37, 15);
            breedLabel1.TabIndex = 10;
            breedLabel1.Text = "Breed";
            // 
            // medicalHistoryLabel1
            // 
            medicalHistoryLabel1.Anchor = AnchorStyles.Top;
            medicalHistoryLabel1.AutoSize = true;
            medicalHistoryLabel1.Location = new Point(12, 325);
            medicalHistoryLabel1.Name = "medicalHistoryLabel1";
            medicalHistoryLabel1.Size = new Size(90, 15);
            medicalHistoryLabel1.TabIndex = 11;
            medicalHistoryLabel1.Text = "Medical History";
            // 
            // favouriteToyLabel
            // 
            favouriteToyLabel.Anchor = AnchorStyles.Top;
            favouriteToyLabel.AutoSize = true;
            favouriteToyLabel.Location = new Point(415, 317);
            favouriteToyLabel.Name = "favouriteToyLabel";
            favouriteToyLabel.Size = new Size(78, 15);
            favouriteToyLabel.TabIndex = 12;
            favouriteToyLabel.Text = "Favourite Toy";
            // 
            // imageLabel1
            // 
            imageLabel1.Anchor = AnchorStyles.Top;
            imageLabel1.AutoSize = true;
            imageLabel1.Location = new Point(453, 268);
            imageLabel1.Name = "imageLabel1";
            imageLabel1.Size = new Size(40, 15);
            imageLabel1.TabIndex = 13;
            imageLabel1.Text = "Image";
            // 
            // colorLabel1
            // 
            colorLabel1.Anchor = AnchorStyles.Top;
            colorLabel1.AutoSize = true;
            colorLabel1.Location = new Point(457, 220);
            colorLabel1.Name = "colorLabel1";
            colorLabel1.Size = new Size(36, 15);
            colorLabel1.TabIndex = 14;
            colorLabel1.Text = "Color";
            // 
            // weightLabel1
            // 
            weightLabel1.Anchor = AnchorStyles.Top;
            weightLabel1.AutoSize = true;
            weightLabel1.Location = new Point(448, 174);
            weightLabel1.Name = "weightLabel1";
            weightLabel1.Size = new Size(45, 15);
            weightLabel1.TabIndex = 15;
            weightLabel1.Text = "Weight";
            // 
            // newPetLabel
            // 
            newPetLabel.Anchor = AnchorStyles.Top;
            newPetLabel.AutoSize = true;
            newPetLabel.Font = new Font("Segoe UI", 45F);
            newPetLabel.Location = new Point(271, 9);
            newPetLabel.Name = "newPetLabel";
            newPetLabel.Size = new Size(253, 81);
            newPetLabel.TabIndex = 16;
            newPetLabel.Text = "New Pet";
            // 
            // addButton
            // 
            addButton.Anchor = AnchorStyles.Top;
            addButton.Font = new Font("Segoe UI", 15F);
            addButton.Location = new Point(570, 367);
            addButton.Name = "addButton";
            addButton.Size = new Size(100, 40);
            addButton.TabIndex = 9;
            addButton.Text = "Add";
            addButton.UseVisualStyleBackColor = true;
            addButton.MouseClick += addButton_MouseClick;
            // 
            // birthdayDateTimePicker1
            // 
            birthdayDateTimePicker1.Anchor = AnchorStyles.Top;
            birthdayDateTimePicker1.Location = new Point(123, 214);
            birthdayDateTimePicker1.Name = "birthdayDateTimePicker1";
            birthdayDateTimePicker1.Size = new Size(200, 23);
            birthdayDateTimePicker1.TabIndex = 2;
            // 
            // birthdayLabel1
            // 
            birthdayLabel1.Anchor = AnchorStyles.Top;
            birthdayLabel1.AutoSize = true;
            birthdayLabel1.Location = new Point(50, 220);
            birthdayLabel1.Name = "birthdayLabel1";
            birthdayLabel1.Size = new Size(51, 15);
            birthdayLabel1.TabIndex = 19;
            birthdayLabel1.Text = "Birthday";
            // 
            // nameInfoLabel
            // 
            nameInfoLabel.AutoSize = true;
            nameInfoLabel.ForeColor = Color.Red;
            nameInfoLabel.Location = new Point(123, 191);
            nameInfoLabel.Name = "nameInfoLabel";
            nameInfoLabel.Size = new Size(230, 15);
            nameInfoLabel.TabIndex = 20;
            nameInfoLabel.Text = "Name should be at least 3 characters long!";
            nameInfoLabel.Visible = false;
            // 
            // breedInfoLabel
            // 
            breedInfoLabel.AutoSize = true;
            breedInfoLabel.ForeColor = Color.Red;
            breedInfoLabel.Location = new Point(123, 296);
            breedInfoLabel.Name = "breedInfoLabel";
            breedInfoLabel.Size = new Size(228, 15);
            breedInfoLabel.TabIndex = 21;
            breedInfoLabel.Text = "Breed should be at least 5 characters long!";
            breedInfoLabel.Visible = false;
            // 
            // medicalHistoryInfoLabel
            // 
            medicalHistoryInfoLabel.AutoSize = true;
            medicalHistoryInfoLabel.ForeColor = Color.Red;
            medicalHistoryInfoLabel.Location = new Point(123, 348);
            medicalHistoryInfoLabel.Name = "medicalHistoryInfoLabel";
            medicalHistoryInfoLabel.Size = new Size(287, 15);
            medicalHistoryInfoLabel.TabIndex = 22;
            medicalHistoryInfoLabel.Text = "Medical History should be at least 10 characters long!";
            medicalHistoryInfoLabel.Visible = false;
            // 
            // weightInfoLabel
            // 
            weightInfoLabel.AutoSize = true;
            weightInfoLabel.ForeColor = Color.Red;
            weightInfoLabel.Location = new Point(518, 197);
            weightInfoLabel.Name = "weightInfoLabel";
            weightInfoLabel.Size = new Size(97, 15);
            weightInfoLabel.TabIndex = 23;
            weightInfoLabel.Text = "Weight is invalid!";
            weightInfoLabel.Visible = false;
            // 
            // colorInfoLabel
            // 
            colorInfoLabel.AutoSize = true;
            colorInfoLabel.ForeColor = Color.Red;
            colorInfoLabel.Location = new Point(518, 243);
            colorInfoLabel.Name = "colorInfoLabel";
            colorInfoLabel.Size = new Size(97, 15);
            colorInfoLabel.TabIndex = 24;
            colorInfoLabel.Text = "Color is required!";
            colorInfoLabel.Visible = false;
            // 
            // imageInfoLabel
            // 
            imageInfoLabel.AutoSize = true;
            imageInfoLabel.ForeColor = Color.Red;
            imageInfoLabel.Location = new Point(518, 291);
            imageInfoLabel.Name = "imageInfoLabel";
            imageInfoLabel.Size = new Size(101, 15);
            imageInfoLabel.TabIndex = 25;
            imageInfoLabel.Text = "Image is required!";
            imageInfoLabel.Visible = false;
            // 
            // favouriteToyInfoLabel
            // 
            favouriteToyInfoLabel.AutoSize = true;
            favouriteToyInfoLabel.ForeColor = Color.Red;
            favouriteToyInfoLabel.Location = new Point(518, 340);
            favouriteToyInfoLabel.Name = "favouriteToyInfoLabel";
            favouriteToyInfoLabel.Size = new Size(139, 15);
            favouriteToyInfoLabel.TabIndex = 26;
            favouriteToyInfoLabel.Text = "Favourite Toy is required!";
            favouriteToyInfoLabel.Visible = false;
            // 
            // NewPetForm1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(favouriteToyInfoLabel);
            Controls.Add(imageInfoLabel);
            Controls.Add(colorInfoLabel);
            Controls.Add(weightInfoLabel);
            Controls.Add(medicalHistoryInfoLabel);
            Controls.Add(breedInfoLabel);
            Controls.Add(nameInfoLabel);
            Controls.Add(birthdayLabel1);
            Controls.Add(birthdayDateTimePicker1);
            Controls.Add(addButton);
            Controls.Add(newPetLabel);
            Controls.Add(weightLabel1);
            Controls.Add(colorLabel1);
            Controls.Add(imageLabel1);
            Controls.Add(favouriteToyLabel);
            Controls.Add(medicalHistoryLabel1);
            Controls.Add(breedLabel1);
            Controls.Add(nameLabel1);
            Controls.Add(favouriteToyTextBox1);
            Controls.Add(imageTextBox1);
            Controls.Add(colorTextBox1);
            Controls.Add(weightTextBox1);
            Controls.Add(medicalHistoryTextBox1);
            Controls.Add(breedTextBox1);
            Controls.Add(nameTextBox1);
            Controls.Add(dogRadioButton);
            Controls.Add(catRadioButton);
            Name = "NewPetForm1";
            Text = "NewPetForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RadioButton catRadioButton;
        private RadioButton dogRadioButton;
        private TextBox nameTextBox1;
        private TextBox breedTextBox1;
        private TextBox medicalHistoryTextBox1;
        private TextBox weightTextBox1;
        private TextBox colorTextBox1;
        private TextBox imageTextBox1;
        private TextBox favouriteToyTextBox1;
        private Label nameLabel1;
        private Label breedLabel1;
        private Label medicalHistoryLabel1;
        private Label favouriteToyLabel;
        private Label imageLabel1;
        private Label colorLabel1;
        private Label weightLabel1;
        private Label newPetLabel;
        private Button addButton;
        private DateTimePicker birthdayDateTimePicker1;
        private Label birthdayLabel1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Label nameInfoLabel;
        private Label breedInfoLabel;
        private Label medicalHistoryInfoLabel;
        private Label weightInfoLabel;
        private Label colorInfoLabel;
        private Label imageInfoLabel;
        private Label favouriteToyInfoLabel;
    }
}