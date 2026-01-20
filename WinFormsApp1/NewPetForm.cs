using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace WinFormsApp1
{
    public partial class NewPetForm1 : Form
    {
        public NewPetForm1()
        {
            InitializeComponent();
        }
        public IAnimal Animal { get; set; }

        private string? petImage;

        private void addButton_MouseClick(object sender, EventArgs e)
        {
            if (!CheckIfInputsAreValid())
            {
                return;
            }

            IAnimal newAnimal = CreateNewAnimal();
            if (newAnimal != null)
            {
                this.Animal = newAnimal;
                DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private bool CheckIfInputsAreValid()
            => CheckIfValid(this.nameTextBox1, 3, this.nameInfoLabel) &
               CheckIfValid(this.breedTextBox1, 5, this.breedInfoLabel) &
               CheckIfValid(this.medicalHistoryTextBox1, 10, this.medicalHistoryInfoLabel) &
               CheckIfValid(this.colorTextBox1, 3, this.colorInfoLabel) &
               CheckIfValidDouble(this.weightTextBox1, this.weightInfoLabel, 0.5) &
               CheckIfNotEmpty(this.petImage, this.imageInfoLabel);

        private static bool CheckIfValid(TextBox textBox, int minLength, Label errorLabel)
        {
            bool isValid = textBox.Text.Trim().Length >= minLength;
            ShowValidationError(errorLabel, isValid);
            return isValid;
        }

        private static void ShowValidationError(Label label, bool isValid)
        {
            label.Visible = !isValid;
        }

        private static bool CheckIfValidDouble(TextBox textBox, Label errorLabel, double min)
        {
            bool isValid = double.TryParse(textBox.Text.Trim(), out double parsedValue)
                && parsedValue > min;
            ShowValidationError(errorLabel, isValid);
            return isValid;
        }

        private static bool CheckIfNotEmpty(string value, Label errorLabel)
        {
            bool isValid = !string.IsNullOrWhiteSpace(value?.Trim());
            ShowValidationError(errorLabel, isValid);
            return isValid;
        }

        private IAnimal CreateNewAnimal()
        {
            string name = this.nameTextBox1.Text.Trim();
            string breed = this.breedTextBox1.Text.Trim();
            string medicalHistory = this.medicalHistoryTextBox1.Text.Trim();
            string color = this.colorTextBox1.Text.Trim();
            DateTime birthday = this.birthdayDateTimePicker1.Value;
            double weight = double.Parse(this.weightTextBox1.Text.Trim());

            IAnimal animal;
            if (this.catRadioButton.Checked)
            {
                animal = CreateCat(name, birthday, breed, medicalHistory, weight, color);
            }
            else
            {
                animal = new Dog(name, birthday, breed, medicalHistory, weight, color);
            }

            animal.Image = petImage;
            return animal;
        }

        private Cat CreateCat(string name, DateTime birthday, string breed, string medicalHistory, double weight, string color)
        {
            string favToy = this.favouriteToyTextBox1.Text.Trim();
            if (!CheckIfValid(this.favouriteToyTextBox1, 3, this.favouriteToyInfoLabel))
            {
                return null;
            }
            return new Cat(name, birthday, breed, medicalHistory, weight, color, favToy);
        }

        private void TextBoxPhotoMouseDown(object sender, MouseEventArgs e)
        {
            using OpenFileDialog openFileDialog = new();

            openFileDialog.Filter = "Image Files (*.jpg; *.jpeg; *.png; *.bmp)|*.jpg; *.jpeg; *.png; *.bmp";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                petImage = openFileDialog.FileName;
                this.imageTextBox1.Text = Path.GetFileName(petImage);
            }
        }


        private void catRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            this.favouriteToyLabel.Visible = true;
            this.favouriteToyTextBox1.Visible = true;
        }

        private void dogRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            this.favouriteToyLabel.Visible = false;
            this.favouriteToyTextBox1.Visible = false;
        }


    }
}
