namespace Zoo;
public sealed class DogForm : BaseAnimalForm
{
    public DogForm()
    {
        SetAnimal("Куче", Color.Peru, "🐶");
        Label trainingLabel = new Label { Name = "trainingLabel", Text = "Дресировка:", AutoSize = true, Location = new Point(25, 196) };
        TextBox trainingTextBox = new TextBox { Name = "trainingTextBox", Location = new Point(145, 193), Size = new Size(190, 25) };
        Controls.Add(trainingLabel); Controls.Add(trainingTextBox);
    }
}
