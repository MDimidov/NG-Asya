namespace ZooManager1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (rbDog.Checked)
            {
                MessageBox.Show("You selected Dog.");
            }
            else if (rbCat.Checked)
            {
                MessageBox.Show("You selected Cat.");
            }
            else if (rbMonkey.Checked)
            {
                MessageBox.Show("You selected Monkey.");
            }
            else if (rbLion.Checked)
            {
                LionForm lionForm = new LionForm();
                lionForm.ShowDialog(this);
            }
            else
            {
                MessageBox.Show("Please select an animal.");
            }
        }
    }
}
