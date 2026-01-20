using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace WinFormsApp1;

public partial class PetDetailsForm : Form
{
    private readonly IAnimal pet;

    public PetDetailsForm(IAnimal selectedPet)
    {
        InitializeComponent();

        pet = selectedPet;

        // Lock inputs (user can’t edit)
        typeTextBox.ReadOnly = true;
        breedTextBox.ReadOnly = true;
        colorTextBox.ReadOnly = true;
        weightTextBox.ReadOnly = true;
        medicalHistoryTextBox.ReadOnly = true;
        statusTextBox.ReadOnly = true;
        favouriteToyTextBox.ReadOnly = true;

        // DateTimePicker can’t be typed into anyway, but disable changes:
        birthdayDateTimePicker.Enabled = false;

        // Ensure info loads even if the Load event isn't wired
        Load += FillPetInfo;
    }

    private void FillPetInfo(object sender, EventArgs e)
    {
        petsNameLabel.Text = pet.Name;
        typeTextBox.Text = pet.GetType().Name;
        birthdayDateTimePicker.Value = pet.Birthday;
        breedTextBox.Text = pet.Breed;
        colorTextBox.Text = pet.Color;
        weightTextBox.Text = pet.Weight.ToString();
        medicalHistoryTextBox.Text = pet.MedicalHistory;
        statusTextBox.Text = pet.Status.ToString();

        var imagePath = pet.Image;

        if (!string.IsNullOrWhiteSpace(imagePath))
        {
            if (!Path.IsPathRooted(imagePath))
                imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, imagePath);

            if (File.Exists(imagePath))
            {
                using var fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read);
                petPictureBox.Image = Image.FromStream(fs);
                petPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

        if (pet is Cat cat)
        {
            favouriteToyTextBox.Visible = true;
            favouriteToyLabel.Visible = true;
            favouriteToyTextBox.Text = cat.FavouriteToy;
        }
        else
        {
            favouriteToyTextBox.Visible = false;
            favouriteToyLabel.Visible = false;
        }

        adoptButton.Enabled = pet.Status != Status.Adopted;
    }


    private void adoptButton_MouseClick(object sender, EventArgs e)
    {
        pet.Status = Status.Adopted;
        statusTextBox.Text = pet.Status.ToString();
        adoptButton.Enabled = false;
    }
}
