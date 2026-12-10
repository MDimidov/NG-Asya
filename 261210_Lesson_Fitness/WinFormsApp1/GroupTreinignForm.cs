using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class GroupTreinignForm : Form
    {
        public GroupTreinignForm()
        {
            InitializeComponent();
        }

        private void chbNaemPostelka_CheckedChanged(object sender, EventArgs e)
        {
            if (chbNaemPostelka.Checked)
            {
                lbBroiNaemi.Show();
                tbBroiNaemi.Show();
            }
            else
            {
                lbBroiNaemi.Hide();
                tbBroiNaemi.Hide();
            }
        }

        private void chbSportnaNapitka_CheckedChanged(object sender, EventArgs e)
        {
            if (chbSportnaNapitka.Checked)
            {
                lbBroiNapitki.Show();
                tbBroiNapitki.Show();
            }
            else
            {
                lbBroiNapitki.Hide();
                tbBroiNapitki.Hide();
            }

        }

        private void btnShowBill_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbName.Text))
            {
                MessageBox.Show("Моля въвдете Име");
                return;
            }

            if (string.IsNullOrWhiteSpace(tbBroiTrenirowki.Text))
            {
                MessageBox.Show("Моя въведете брой тренировки");
                return;
            }

            int broiTrenirowki = int.Parse(tbBroiTrenirowki.Text);

            if (broiTrenirowki <= 0)
            {
                MessageBox.Show("Въведете валиден брой тренировки");
                return;
            }

            if (cmbVidTrenirowka.SelectedIndex < 0)
            {
                MessageBox.Show("Моля изберете тренировка");
                return;
            }

            int broiPostelki = 0;
            if (chbNaemPostelka.Checked)
            {
                if (string.IsNullOrWhiteSpace(tbBroiNaemi.Text))
                {
                    MessageBox.Show("Моля въведете брой наеми");
                    return;
                }

                broiPostelki = int.Parse(tbBroiNaemi.Text);

                if (broiPostelki <= 0)
                {
                    MessageBox.Show("Въведете валиден брой постелки");
                    return;
                }
            }

            int broiNapitki = 0;
            if (chbSportnaNapitka.Checked)
            {
                if (string.IsNullOrWhiteSpace(tbBroiNapitki.Text))
                {
                    MessageBox.Show("Моля въведете брой наеми");
                    return;
                }

                broiNapitki = int.Parse(tbBroiNapitki.Text);

                if (broiNapitki <= 0)
                {
                    MessageBox.Show("Въведете валиден брой Напитки");
                    return;
                }
            }

            string result = string.Empty;

            result += $"Клиент: {tbName.Text}";
            result += Environment.NewLine;

            result += "Вид регистрация: Групови тренировки";
            result += Environment.NewLine;

            double price = 0;

            if (cmbVidTrenirowka.Text == "Йога")
            {
                price = 8.0;
            }
            else if (cmbVidTrenirowka.Text == "Пилатес")
            {
                price = 10d;
            }
            else if (cmbVidTrenirowka.Text == "Зумба")
            {
                price = 9d;
            }



            result += $"{cmbVidTrenirowka.Text}: {broiTrenirowki} X {price:F2} евро = {(broiTrenirowki * price).ToString("F2")} евро";
            result += Environment.NewLine;

            if (chbNaemPostelka.Checked)
            {
                result += $"Наем на постелка: {broiPostelki} × 2,00 € = {(broiPostelki * 2).ToString("F2")} €";
                result += Environment.NewLine;
            }


            if (chbSportnaNapitka.Checked)
            {
                result += $"Наем на постелка: {broiNapitki} × 2,00 € = {(broiNapitki * 2).ToString("F2")} €";
                result += Environment.NewLine;
            }


            MessageBox.Show(result, "Касов бон", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
