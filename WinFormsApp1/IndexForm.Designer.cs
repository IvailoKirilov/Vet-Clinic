namespace WinFormsApp1
{
    partial class IndexForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(IndexForm));
            Heading = new Label();
            PetListView = new ListView();
            imageList1 = new ImageList(components);
            addPetButton = new Button();
            SuspendLayout();
            // 
            // Heading
            // 
            Heading.Anchor = AnchorStyles.Top;
            Heading.AutoSize = true;
            Heading.Font = new Font("Segoe UI", 50F);
            Heading.Location = new Point(249, 9);
            Heading.Name = "Heading";
            Heading.Size = new Size(310, 89);
            Heading.TabIndex = 0;
            Heading.Text = "Vet Clinic";
            // 
            // PetListView
            // 
            PetListView.Anchor = AnchorStyles.Top;
            PetListView.LargeImageList = imageList1;
            PetListView.Location = new Point(54, 101);
            PetListView.Name = "PetListView";
            PetListView.Size = new Size(687, 248);
            PetListView.SmallImageList = imageList1;
            PetListView.TabIndex = 1;
            PetListView.UseCompatibleStateImageBehavior = false;
            PetListView.MouseClick += ListViewPetsMouseClick;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth16Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "icons8-cat-100.png");
            imageList1.Images.SetKeyName(1, "icons8-dog-100.png");
            // 
            // addPetButton
            // 
            addPetButton.Anchor = AnchorStyles.Top;
            addPetButton.Font = new Font("Segoe UI", 12F);
            addPetButton.Location = new Point(609, 364);
            addPetButton.Name = "addPetButton";
            addPetButton.Size = new Size(132, 47);
            addPetButton.TabIndex = 2;
            addPetButton.Text = "Add New Pet";
            addPetButton.UseVisualStyleBackColor = true;
            addPetButton.MouseClick += ButtonAddNewPetClick;
            // 
            // IndexForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(addPetButton);
            Controls.Add(PetListView);
            Controls.Add(Heading);
            Name = "IndexForm";
            Text = "Vet Clinic";
            Load += OnLoad;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Heading;
        private ListView PetListView;
        private Button addPetButton;
        private ImageList imageList1;
    }
}
