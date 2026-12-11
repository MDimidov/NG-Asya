namespace Zoo;

public partial class BaseAnimalForm : Form
{
    protected string animalType = string.Empty;
    protected TextBox nameTextBox = null!;
    protected TextBox ageTextBox = null!;
    protected TextBox weightTextBox = null!;
    protected TextBox favoriteFoodTextBox = null!;
    protected TextBox habitatTextBox = null!;
    protected TextBox originTextBox = null!;
    protected CheckBox showAdditionalPropertiesCheckBox = null!;
    protected Label favoriteFoodLabel = null!;
    protected Label habitatLabel = null!;
    protected Label originLabel = null!;

    public BaseAnimalForm()
    {
        InitializeComponent();
    }

    protected void SetAnimal(string type, Color color, string emoji)
    {
        animalType = type;
        Text = type;
        animalTitleLabel.Text = type;

        PictureBox animalPictureBox = new PictureBox();
        animalPictureBox.Name = "animalPictureBox";
        animalPictureBox.Size = new Size(160, 160);
        animalPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
        animalPictureBox.BackColor = color;
        animalPictureBox.Location = new Point(ClientSize.Width - animalPictureBox.Width - 20, 20);
        animalPictureBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        Bitmap picture = new Bitmap(160, 160);
        using Graphics graphics = Graphics.FromImage(picture);
        graphics.Clear(color);
        using Font font = new Font("Segoe UI Emoji", 55F);
        graphics.DrawString(emoji, font, Brushes.White, new PointF(35, 44));
        animalPictureBox.Image = picture;
        Controls.Add(animalPictureBox);
    }

    private void showAdditionalPropertiesCheckBox_CheckedChanged(object sender, EventArgs e)
    {
        favoriteFoodLabel.Visible = showAdditionalPropertiesCheckBox.Checked;
        favoriteFoodTextBox.Visible = showAdditionalPropertiesCheckBox.Checked;
        habitatLabel.Visible = showAdditionalPropertiesCheckBox.Checked;
        habitatTextBox.Visible = showAdditionalPropertiesCheckBox.Checked;
        originLabel.Visible = showAdditionalPropertiesCheckBox.Checked;
        originTextBox.Visible = showAdditionalPropertiesCheckBox.Checked;
    }

    protected void addAnimalButton_Click(object sender, EventArgs e)
    {
        string additionalInfo = showAdditionalPropertiesCheckBox.Checked
            ? $"\nЛюбима храна: {favoriteFoodTextBox.Text}\nСреда на живот: {habitatTextBox.Text}\nПроизход: {originTextBox.Text}"
            : string.Empty;
        MessageBox.Show($"Животно: {animalType}\nИме: {nameTextBox.Text}\nВъзраст: {ageTextBox.Text} години\nТегло: {weightTextBox.Text} кг{additionalInfo}", $"Информация за {animalType}", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
    }
}
