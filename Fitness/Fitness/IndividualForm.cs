using System.Globalization;
using System.Text;

namespace Fitness;

public partial class IndividualForm : Form
{
    public IndividualForm()
    {
        // Създаваме контролите, описани във файла на дизайнера.
        InitializeComponent();
    }

    // Полетата за количества се показват само при избрана услуга.
    private void chkFirst_CheckedChanged(object sender, EventArgs e)
    {
        lblFirst.Visible = chkFirst.Checked;
        txtFirst.Visible = chkFirst.Checked;
    }

    private void chkSecond_CheckedChanged(object sender, EventArgs e)
    {
        lblSecond.Visible = chkSecond.Checked;
        txtSecond.Visible = chkSecond.Checked;
    }

    private void btnReceipt_Click(object sender, EventArgs e)
    {
        // Проверяваме задължителните данни преди изчисленията.
        if (string.IsNullOrWhiteSpace(txtName.Text))
        {
            MessageBox.Show("Въведете име на клиента.", "Невалидни данни");
            txtName.Focus();
            return;
        }
        // TryParse проверява дали текстът е цяло число, без да предизвиква грешка.
        if (!int.TryParse(txtCount.Text, out int trainingCount) || trainingCount <= 0)
        {
            MessageBox.Show("Въведете положителен цял брой тренировки.", "Невалидни данни");
            txtCount.Focus();
            return;
        }

        if (cmbTraining.SelectedIndex == -1)
        {
            MessageBox.Show("Изберете вид тренировка.", "Невалидни данни");
            cmbTraining.Focus();
            return;
        }

        // Проверяваме количеството само когато услугата е избрана.
        int firstCount = 0;
        int secondCount = 0;
        if (chkFirst.Checked && (!int.TryParse(txtFirst.Text, out firstCount) || firstCount <= 0))
        {
            MessageBox.Show("Въведете положителен цял брой за: Хранителна консултация.", "Невалидни данни");
            txtFirst.Focus();
            return;
        }

        if (chkSecond.Checked && (!int.TryParse(txtSecond.Text, out secondCount) || secondCount <= 0))
        {
            MessageBox.Show("Въведете положителен цял брой за: Измерване на телесен състав.", "Невалидни данни");
            txtSecond.Focus();
            return;
        }

        // Цената зависи от избрания ред в списъка.
        decimal price = 0;
        switch (cmbTraining.SelectedIndex)
        {
            case 0:
                price = 25;
                break;
            case 1:
                price = 22;
                break;
            case 2:
                price = 20;
                break;
        }

        // Умножаваме броя по единичната цена и започваме да съставяме касовия бон.
        decimal trainingTotal = trainingCount * price;
        decimal total = trainingTotal;
        StringBuilder receipt = new StringBuilder();
        receipt.AppendLine($"Клиент: {txtName.Text.Trim()}");
        receipt.AppendLine("Вид регистрация: Индивидуални тренировки");
        receipt.AppendLine();
        receipt.AppendLine($"{cmbTraining.Text}: {trainingCount} × {Money(price)} = {Money(trainingTotal)}");

        // Прибавяме цената на всяка отметната услуга.
        if (chkFirst.Checked)
        {
            decimal serviceTotal = firstCount * 12m;
            total += serviceTotal;
            receipt.AppendLine($"Хранителна консултация: {firstCount} × {Money(12m)} = {Money(serviceTotal)}");
        }

        if (chkSecond.Checked)
        {
            decimal serviceTotal = secondCount * 8m;
            total += serviceTotal;
            receipt.AppendLine($"Измерване на телесен състав: {secondCount} × {Money(8m)} = {Money(serviceTotal)}");
        }

        if (!chkFirst.Checked && !chkSecond.Checked)
        {
            receipt.AppendLine("Без допълнителни услуги");
        }

        receipt.AppendLine();
        receipt.AppendLine($"КРАЙНА СУМА: {Money(total)}");
        MessageBox.Show(receipt.ToString(), "Касов бон");
    }

    // Показваме цените с два знака след десетичната запетая.
    private string Money(decimal amount)
    {
        return amount.ToString("N2", CultureInfo.GetCultureInfo("bg-BG")) + " €";
    }
}
