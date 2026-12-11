namespace Zoo;
public sealed class MonkeyForm : BaseAnimalForm
{
    public MonkeyForm()
    {
        SetAnimal("Маймуна", Color.SaddleBrown, "🐵");
        Label climbingLabel = new Label { Name = "climbingLabel", Text = "Катерене:", AutoSize = true, Location = new Point(25, 196) };
        TextBox climbingTextBox = new TextBox { Name = "climbingTextBox", Location = new Point(145, 193), Size = new Size(190, 25) };
        Controls.Add(climbingLabel); Controls.Add(climbingTextBox);
    }
}
