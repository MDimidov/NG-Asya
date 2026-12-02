namespace Fitness;
partial class Form1
{
    private System.ComponentModel.IContainer components = null;
    private RadioButton radioGroup;
    private RadioButton radioIndividual;
    private Button btnContinue;
    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        radioGroup = new RadioButton();
        radioIndividual = new RadioButton();
        btnContinue = new Button();
        SuspendLayout();
        radioGroup.AutoSize = true;
        radioGroup.Location = new Point(35, 55);
        radioGroup.Name = "radioGroup";
        radioGroup.Text = "Групови тренировки";
        radioIndividual.AutoSize = true;
        radioIndividual.Location = new Point(35, 100);
        radioIndividual.Name = "radioIndividual";
        radioIndividual.Text = "Индивидуални тренировки";
        btnContinue.Location = new Point(90, 180);
        btnContinue.Name = "btnContinue";
        btnContinue.Size = new Size(240, 42);
        btnContinue.Text = "Продължи";
        btnContinue.Click += btnContinue_Click;
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(420, 290);
        Controls.Add(radioGroup);
        Controls.Add(radioIndividual);
        Controls.Add(btnContinue);
        Font = new Font("Segoe UI", 11F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Регистрация за фитнес";
        ResumeLayout(false);
        PerformLayout();
    }
}
