using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class IndividualTreinignForm : Form
    {
        public IndividualTreinignForm()
        {
            InitializeComponent();
        }

        private void chbNaemPostelka_CheckedChanged(object sender, EventArgs e)
        {
            if (chbHranitelnaKonsultacia.Checked)
            {
                lbBroiKonsultacii.Show();
                tbBroiKonsultacii.Show();
            }
            else
            {
                lbBroiKonsultacii.Hide();
                tbBroiKonsultacii.Hide();
            }
        }

        private void chbSportnaNapitka_CheckedChanged(object sender, EventArgs e)
        {
            if (chbIzmervaneKrav.Checked)
            {
                lbBroiIzmervania.Show();
                tbBroiIzmervania.Show();
            }
            else
            {
                lbBroiIzmervania.Hide();
                tbBroiIzmervania.Hide();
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

            int broiKonsultacii = 0;
            if (chbHranitelnaKonsultacia.Checked)
            {
                if (string.IsNullOrWhiteSpace(tbBroiKonsultacii.Text))
                {
                    MessageBox.Show("Моля въведете брой консултации");
                    return;
                }

                broiKonsultacii = int.Parse(tbBroiKonsultacii.Text);

                if (broiKonsultacii <= 0)
                {
                    MessageBox.Show("Въведете валиден брой консултации");
                    return;
                }
            }

            int broiIzmervania = 0;
            if (chbIzmervaneKrav.Checked)
            {
                if (string.IsNullOrWhiteSpace(tbBroiIzmervania.Text))
                {
                    MessageBox.Show("Моля въведете брой измервания");
                    return;
                }

                broiIzmervania = int.Parse(tbBroiIzmervania.Text);

                if (broiIzmervania <= 0)
                {
                    MessageBox.Show("Въведете валиден брой измервания");
                    return;
                }
            }

            string result = string.Empty;

            result += $"Клиент: {tbName.Text}";
            result += Environment.NewLine;

            result += "Вид регистрация: Индивидуални тренировки";
            result += Environment.NewLine;

            double price = 0;

            if (cmbVidTrenirowka.Text == "Силова тренировка")
            {
                price = 25.0;
            }
            else if (cmbVidTrenirowka.Text == "Функционална тренировка")
            {
                price = 22d;
            }
            else if (cmbVidTrenirowka.Text == "Тренировка за начинаещи")
            {
                price = 20d;
            }



            result += $"{cmbVidTrenirowka.Text}: {broiTrenirowki} X {price:F2} евро = {(broiTrenirowki * price).ToString("F2")} евро";
            result += Environment.NewLine;

            if (chbHranitelnaKonsultacia.Checked)
            {
                result += $"Хранителна консултация: {broiKonsultacii} × 12,00 € = {(broiKonsultacii * 12).ToString("F2")} €";
                result += Environment.NewLine;
            }


            if (chbIzmervaneKrav.Checked)
            {
                result += $"Измерване на телесен състав: {broiIzmervania} × 8,00 € = {(broiIzmervania * 8).ToString("F2")} €";
                result += Environment.NewLine;
            }


            MessageBox.Show(result, "Касов бон", MessageBoxButtons.OK, MessageBoxIcon.None);
        }
    }
}
