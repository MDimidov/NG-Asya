namespace ZooManager
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (rbLion.Checked)
            {
                LionForm lionForm = new LionForm();
                lionForm.ShowDialog(this);
            }

            if (rbCat.Checked)
            {
                CatForm catForm = new CatForm();
                catForm.ShowDialog(this);
            }

            if (rbMonkey.Checked)
            {
                MonkeyForm monkeyForm = new MonkeyForm();
                monkeyForm.ShowDialog(this);
            }

            if (rbDog.Checked)
            {
                DogForm dogForm = new DogForm();
                dogForm.ShowDialog(this);
            }
        }
    }
}
