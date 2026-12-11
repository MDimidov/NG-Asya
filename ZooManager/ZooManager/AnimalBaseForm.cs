using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ZooManager
{
    public partial class AnimalBaseForm : Form
    {
        public AnimalBaseForm()
        {
            InitializeComponent();
        }

        protected void SetAnimalType(string type, Image image)
        {
            animalType = type;
            lbTitle.Text = animalType;
            Text = $"Информация за {animalType}";

            PictureBox pictureBox = new PictureBox();
            pictureBox.Image = image;
            pictureBox.Size = new Size(160, 160);
            pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox.BackColor = Color.Black;
            pictureBox.Location = new Point (
                ClientSize.Width - pictureBox.Width - 20
                , 20);

            pictureBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Controls.Add(pictureBox);
        }

        private void chbAdditionalData_CheckedChanged(object sender, EventArgs e)
        {
            if (chbAdditionalData.Checked)
            {
                tbFavoriteFood.Visible = true;
                lbFavoriteFood.Visible = true;
                tbLifeArea.Visible = true;
                lbLifeArea.Visible = true;
                tbProizhod.Visible = true;
                lbProizhod.Visible = true;
            }
            else
            {
                tbFavoriteFood.Visible = false;
                lbFavoriteFood.Visible = false;
                tbLifeArea.Visible = false;
                lbLifeArea.Visible = false;
                tbProizhod.Visible = false;
                lbProizhod.Visible = false;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string result = $"Животно: {animalType}";
            result += Environment.NewLine;

            result += $"Име: {tbName.Text}";
            result += Environment.NewLine;

            result += $"Възраст: {tbAge.Text} години";
            result += Environment.NewLine;

            result += $"Тегло: {tbSize.Text} кг";
            result += Environment.NewLine;

            if (chbAdditionalData.Checked)
            {
                result += $"Любима храна: {tbFavoriteFood.Text}";
                result += Environment.NewLine;

                result += $"Местообитание: {tbLifeArea.Text}";
                result += Environment.NewLine;

                result += $"Произход: {tbProizhod.Text}";
                result += Environment.NewLine;
            }

            MessageBox.Show(result, "Информация за животното", MessageBoxButtons.OKCancel, MessageBoxIcon.None);
        }
    }
}
