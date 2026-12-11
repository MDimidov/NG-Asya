namespace Zoo;

public partial class Form1 : Form
{
    public Form1() => InitializeComponent();

    private void showInformationButton_Click(object sender, EventArgs e)
    {
        if (lionRadioButton.Checked) new LionForm().ShowDialog(this);
        else if (catRadioButton.Checked) new CatForm().ShowDialog(this);
        else if (monkeyRadioButton.Checked) new MonkeyForm().ShowDialog(this);
        else if (dogRadioButton.Checked) new DogForm().ShowDialog(this);
    }
}
