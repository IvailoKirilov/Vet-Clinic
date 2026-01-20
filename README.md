# 🐾 Vet Clinic – WinForms Application

A Windows Forms application for managing pets in a veterinary clinic.
The app allows creating pets, validating input, viewing pet details, assigning images, and adopting pets.

✨ Features

Add new pets (Cat / Dog)

Input validation with visual error labels

Select pet image using file dialog

View detailed pet information

Show pet image in details view

Adopt pets and update their status

Disable editing in details view (read-only mode)

🛠 Technologies

.NET (WinForms)

C#

Windows Forms UI

Object-oriented design with interfaces and models

How to Run

Open the solution in Visual Studio

Build the project

Run the application (F5)

➕ Adding a New Pet

Click Add New Pet

Fill in all required fields:

Name

Breed

Color

Medical History

Weight

Birthday

Choose Cat or Dog

Select an image by clicking the image textbox

Click Add

Validation errors will appear if any field is invalid.

🖼 Image Handling

Images are selected using an OpenFileDialog

The full file path is stored in Animal.Image

Test animals can use images from the /Images folder

Image files must have:

Build Action: Content

Copy to Output Directory: Copy if newer

🔍 Pet Details View

Displays:

Name

Type

Birthday

Breed

Color

Weight

Medical History

Status

Favourite toy (cats only)

All fields are read-only

Image is loaded from file path

🏠 Adoption

Click Adopt to mark pet as adopted

Status updates to Adopted

Adopt button becomes disabled after adoption

⚠️ Notes

Only cats require a favourite toy

Dogs hide the favourite toy fields automatically

Validation runs when clicking Add

Images are loaded safely using FileStream to avoid file locking

