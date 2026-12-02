namespace Fitness;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void btnContinue_Click(object sender, EventArgs e)
    {
        // След затваряне на избраната форма отново можем да направим избор.
        if (radioGroup.Checked)
        {
            using GroupForm form = new GroupForm();
            form.ShowDialog(this);
        }
        else if (radioIndividual.Checked)
        {
            using IndividualForm form = new IndividualForm();
            form.ShowDialog(this);
        }
        else
        {
            MessageBox.Show("Моля, изберете вид тренировки.", "Липсва избор");
        }
    }
}
