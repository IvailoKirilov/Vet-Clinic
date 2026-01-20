namespace WinFormsApp1
{
    public partial class IndexForm : Form
    {
        private readonly List<IAnimal> pets = new()
        {
            new Cat("Fluffy", new DateTime(2018, 5, 15), "Persian", "Regular Checkups", 4.5, "Golden", "Feather wand"),
            new Dog("Buddy", new DateTime(2016, 8, 20), "Golden Retriever", "Vaccinated", 25.5, "Golden")
        };
        private void OnLoad(object sender, EventArgs e)
        {
            LoadAllPets();
        }
        private void LoadAllPets()
        {
            this.PetListView.Items.Clear();

            foreach (var pet in pets)
            {
                this.PetListView.Items.Add(pet.Name, pet.GetType() == typeof(Cat) ? 0 : 1);
            }
        }
        private void ListViewPetsMouseClick(object sender, MouseEventArgs e)
        {
            IAnimal selectedPet = pets[this.PetListView.SelectedItems[0].Index];

            if (selectedPet != null)
            {
                using PetDetailsForm detailsForm = new(selectedPet);
                detailsForm.ShowDialog();
            }
        }
        private void ButtonAddNewPetClick(object sender, EventArgs e)
        {
            using (NewPetForm1 newPetForm1 = new())
            {
                if (newPetForm1.ShowDialog() == DialogResult.OK)
                {
                    this.pets.Add(newPetForm1.Animal);
                }
            }

            LoadAllPets();
        }
        public IndexForm()
        {
            InitializeComponent();
        }
    }
}
