namespace Zoo;
public sealed class CatForm : BaseAnimalForm
{
    public CatForm()
    {
        SetAnimal("Котка", Color.SandyBrown, "🐱");
        Label breedLabel = new Label { Name = "breedLabel", Text = "Порода:", AutoSize = true, Location = new Point(25, 196) };
        TextBox breedTextBox = new TextBox { Name = "breedTextBox", Location = new Point(145, 193), Size = new Size(190, 25) };
        Controls.Add(breedLabel); Controls.Add(breedTextBox);
    }
}
