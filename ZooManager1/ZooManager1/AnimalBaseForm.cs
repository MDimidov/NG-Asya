using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ZooManager1
{
    public partial class AnimalBaseForm : Form
    {
        public AnimalBaseForm()
        {
            InitializeComponent();
        }

        protected void SetAnimal(string type, Image image)
        {
            //animalType = type;
            Text = type;
            lbTitle.Text = type;

            PictureBox animalPictureBox = new PictureBox();
            animalPictureBox.Name = "animalPictureBox";
            animalPictureBox.Size = new Size(160, 160);
            animalPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            animalPictureBox.BackColor = Color.White;
            animalPictureBox.Location = new Point(ClientSize.Width - animalPictureBox.Width - 20, 20);
            animalPictureBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            animalPictureBox.Image = image;
            Controls.Add(animalPictureBox);
        }
    }
}
