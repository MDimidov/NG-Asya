namespace Fitness;
partial class IndividualForm
{
    private System.ComponentModel.IContainer components = null;
    private Label lblName;
    private TextBox txtName;
    private Label lblCount;
    private TextBox txtCount;
    private Label lblTraining;
    private ComboBox cmbTraining;
    private CheckBox chkFirst;
    private Label lblFirst;
    private TextBox txtFirst;
    private CheckBox chkSecond;
    private Label lblSecond;
    private TextBox txtSecond;
    private Button btnReceipt;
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
        lblName = new Label();
        txtName = new TextBox();
        lblCount = new Label();
        txtCount = new TextBox();
        lblTraining = new Label();
        cmbTraining = new ComboBox();
        chkFirst = new CheckBox();
        lblFirst = new Label();
        txtFirst = new TextBox();
        chkSecond = new CheckBox();
        lblSecond = new Label();
        txtSecond = new TextBox();
        btnReceipt = new Button();
        SuspendLayout();
        lblName.Name = "lblName";
        lblName.Location = new Point(25, 30);
        lblName.Text = "Име";
        lblName.AutoSize = true;
        txtName.Name = "txtName";
        txtName.Location = new Point(225, 26);
        txtName.Size = new Size(245, 27);
        lblCount.Name = "lblCount";
        lblCount.Location = new Point(25, 78);
        lblCount.Text = "Брой тренировки";
        lblCount.AutoSize = true;
        txtCount.Name = "txtCount";
        txtCount.Location = new Point(225, 74);
        txtCount.Size = new Size(245, 27);
        lblTraining.Name = "lblTraining";
        lblTraining.Location = new Point(25, 126);
        lblTraining.Text = "Вид тренировка";
        lblTraining.AutoSize = true;
        cmbTraining.Name = "cmbTraining";
        cmbTraining.Location = new Point(225, 122);
        cmbTraining.Size = new Size(245, 27);
        chkFirst.Name = "chkFirst";
        chkFirst.Location = new Point(25, 180);
        chkFirst.Text = "Хранителна консултация";
        chkFirst.AutoSize = true;
        lblFirst.Name = "lblFirst";
        lblFirst.Location = new Point(60, 222);
        lblFirst.Text = "Брой консултации";
        lblFirst.AutoSize = true;
        lblFirst.Visible = false;
        txtFirst.Name = "txtFirst";
        txtFirst.Location = new Point(255, 218);
        txtFirst.Size = new Size(215, 27);
        txtFirst.Visible = false;
        chkSecond.Name = "chkSecond";
        chkSecond.Location = new Point(25, 290);
        chkSecond.Text = "Измерване на телесен състав";
        chkSecond.AutoSize = true;
        lblSecond.Name = "lblSecond";
        lblSecond.Location = new Point(60, 332);
        lblSecond.Text = "Брой измервания";
        lblSecond.AutoSize = true;
        lblSecond.Visible = false;
        txtSecond.Name = "txtSecond";
        txtSecond.Location = new Point(255, 328);
        txtSecond.Size = new Size(215, 27);
        txtSecond.Visible = false;
        btnReceipt.Name = "btnReceipt";
        btnReceipt.Location = new Point(110, 415);
        btnReceipt.Text = "Покажи касов бон";
        btnReceipt.Size = new Size(280, 42);
        cmbTraining.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTraining.Items.AddRange(new object[] { "Силова тренировка", "Функционална тренировка", "Тренировка за начинаещи" });
        chkFirst.CheckedChanged += chkFirst_CheckedChanged;
        chkSecond.CheckedChanged += chkSecond_CheckedChanged;
        btnReceipt.Click += btnReceipt_Click;
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(500, 485);
        Controls.Add(lblName);
        Controls.Add(txtName);
        Controls.Add(lblCount);
        Controls.Add(txtCount);
        Controls.Add(lblTraining);
        Controls.Add(cmbTraining);
        Controls.Add(chkFirst);
        Controls.Add(lblFirst);
        Controls.Add(txtFirst);
        Controls.Add(chkSecond);
        Controls.Add(lblSecond);
        Controls.Add(txtSecond);
        Controls.Add(btnReceipt);
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "IndividualForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Индивидуални тренировки";
        ResumeLayout(false);
        PerformLayout();
    }
}
