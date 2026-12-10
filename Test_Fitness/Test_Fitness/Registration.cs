namespace Test_Fitness
{
    public partial class Registration : Form
    {
        public Registration()
        {
            InitializeComponent();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (rbGroup.Checked == true)
            {
                GroupTran groupTran = new GroupTran();
                groupTran.ShowDialog(this);
            }
            else if (rbIndividual.Checked == true)
            {
                MessageBox.Show("Individual Registration Successful!");
            }
            else
            {
                MessageBox.Show("Please select a registration type.");
            }
        }
    }
}
