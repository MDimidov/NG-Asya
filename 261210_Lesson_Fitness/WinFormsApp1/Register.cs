namespace WinFormsApp1
{
    public partial class Register : Form
    {
        public Register()
        {
            InitializeComponent();
        }

        private void btnProdulji_Click(object sender, EventArgs e)
        {
            if (rbGroupTrening.Checked)
            {
                GroupTreinignForm groupTreinignForm = new GroupTreinignForm();
                groupTreinignForm.ShowDialog(this);
            }

            if (rbIndiwidualTrening.Checked)
            {
                IndividualTreinignForm individualTreinignForm = new IndividualTreinignForm();
                individualTreinignForm.ShowDialog(this);
            }

            if (!rbGroupTrening.Checked && !rbIndiwidualTrening.Checked)
            {
                MessageBox.Show("Избери вид тренировка!");
            }
        }
    }
}
