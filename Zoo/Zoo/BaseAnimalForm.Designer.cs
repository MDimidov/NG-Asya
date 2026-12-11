namespace Zoo;

partial class BaseAnimalForm
{
    private Label animalTitleLabel = null!;
    private Button addAnimalButton = null!;
    private void InitializeComponent()
    {
        animalTitleLabel = new Label { Name = "animalTitleLabel", AutoSize = true, Font = new Font("Segoe UI", 14F, FontStyle.Bold), Location = new Point(25, 20) };
        Label nameLabel = new Label { Name = "nameLabel", Text = "Име:", AutoSize = true, Location = new Point(25, 76) };
        nameTextBox = new TextBox { Name = "nameTextBox", Location = new Point(145, 73), Size = new Size(190, 25) };
        Label ageLabel = new Label { Name = "ageLabel", Text = "Възраст:", AutoSize = true, Location = new Point(25, 116) };
        ageTextBox = new TextBox { Name = "ageTextBox", Location = new Point(145, 113), Size = new Size(190, 25) };
        Label weightLabel = new Label { Name = "weightLabel", Text = "Тегло (кг):", AutoSize = true, Location = new Point(25, 156) };
        weightTextBox = new TextBox { Name = "weightTextBox", Location = new Point(145, 153), Size = new Size(190, 25) };
        showAdditionalPropertiesCheckBox = new CheckBox { Name = "showAdditionalPropertiesCheckBox", Text = "Покажи допълнителни свойства", AutoSize = true, Location = new Point(25, 245) };
        showAdditionalPropertiesCheckBox.CheckedChanged += showAdditionalPropertiesCheckBox_CheckedChanged;
        favoriteFoodLabel = new Label { Name = "favoriteFoodLabel", Text = "Любима храна:", AutoSize = true, Location = new Point(25, 280), Visible = false };
        favoriteFoodTextBox = new TextBox { Name = "favoriteFoodTextBox", Location = new Point(145, 277), Size = new Size(190, 25), Visible = false };
        habitatLabel = new Label { Name = "habitatLabel", Text = "Среда на живот:", AutoSize = true, Location = new Point(25, 320), Visible = false };
        habitatTextBox = new TextBox { Name = "habitatTextBox", Location = new Point(145, 317), Size = new Size(190, 25), Visible = false };
        originLabel = new Label { Name = "originLabel", Text = "Произход:", AutoSize = true, Location = new Point(25, 360), Visible = false };
        originTextBox = new TextBox { Name = "originTextBox", Location = new Point(145, 357), Size = new Size(190, 25), Visible = false };
        addAnimalButton = new Button { Name = "addAnimalButton", Text = "Добави животно", Size = new Size(180, 38), Location = new Point(390, 350) };
        addAnimalButton.Click += addAnimalButton_Click;
        AutoScaleMode = AutoScaleMode.Font; ClientSize = new Size(590, 420); Controls.Add(animalTitleLabel); Controls.Add(nameLabel); Controls.Add(nameTextBox); Controls.Add(ageLabel); Controls.Add(ageTextBox); Controls.Add(weightLabel); Controls.Add(weightTextBox); Controls.Add(showAdditionalPropertiesCheckBox); Controls.Add(favoriteFoodLabel); Controls.Add(favoriteFoodTextBox); Controls.Add(habitatLabel); Controls.Add(habitatTextBox); Controls.Add(originLabel); Controls.Add(originTextBox); Controls.Add(addAnimalButton); Font = new Font("Segoe UI", 10F); FormBorderStyle = FormBorderStyle.FixedSingle; MaximizeBox = false; StartPosition = FormStartPosition.CenterParent;
    }
}
