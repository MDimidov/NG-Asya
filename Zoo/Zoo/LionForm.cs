namespace Zoo;
public sealed class LionForm : BaseAnimalForm
{
    public LionForm()
    {
        SetAnimal("Лъв", Color.DarkOrange, "🦁");
        Label maneLabel = new Label { Name = "maneLabel", Text = "Грива:", AutoSize = true, Location = new Point(25, 196) };
        TextBox maneTextBox = new TextBox { Name = "maneTextBox", Location = new Point(145, 193), Size = new Size(190, 25) };
        Controls.Add(maneLabel); Controls.Add(maneTextBox);
    }
}
