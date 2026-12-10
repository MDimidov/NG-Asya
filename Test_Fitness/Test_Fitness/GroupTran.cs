using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Test_Fitness
{
    public partial class GroupTran : Form
    {
        public GroupTran()
        {
            InitializeComponent();
        }

        private void chbRent_CheckedChanged(object sender, EventArgs e)
        {
            if (chbRent.Checked)
            {
                lbRent.Show();
                tbRent.Show();
            }
            else
            {
                lbRent.Hide();
                tbRent.Hide();
            }
        }

        private void chbSportDrink_CheckedChanged(object sender, EventArgs e)
        {
            if (chbSportDrink.Checked)
            {
                lbCountDrinks.Show();
                tbCountDrinks.Show();
            }
            else
            {
                lbCountDrinks.Hide();
                tbCountDrinks.Hide();
            }
        }

        private void btnBill_Click(object sender, EventArgs e)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine($"Вид регистрации: {this.Text}");

            sb.AppendLine();


            double price = GetPrice(cmbTranType.Text);

            sb.AppendLine($"{cmbTranType.Text}: {tbTranCount.Text} X ");
        }

        private double GetPrice(string tranType)
        {
            switch (tranType)
            {
                case "Пилатес":
                    return 10.00;
                case "Йога":
                    return 800;
                case "Групповые занятия":
                    return 600;
                default:
                    return 0;
            }
        }
    }
}
