namespace Zoo;

partial class Form1
{
    private System.ComponentModel.IContainer components = null!;
    protected override void Dispose(bool disposing) { if (disposing) components?.Dispose(); base.Dispose(disposing); }

    private void InitializeComponent()
    {
        animalSelectionGroupBox = new GroupBox(); lionRadioButton = new RadioButton(); catRadioButton = new RadioButton(); monkeyRadioButton = new RadioButton(); dogRadioButton = new RadioButton(); showInformationButton = new Button(); titleLabel = new Label();
        animalSelectionGroupBox.SuspendLayout(); SuspendLayout();
        titleLabel.AutoSize = true; titleLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold); titleLabel.Location = new Point(132, 28); titleLabel.Name = "titleLabel"; titleLabel.Text = "Zoo Manager";
        animalSelectionGroupBox.Controls.Add(dogRadioButton); animalSelectionGroupBox.Controls.Add(monkeyRadioButton); animalSelectionGroupBox.Controls.Add(catRadioButton); animalSelectionGroupBox.Controls.Add(lionRadioButton); animalSelectionGroupBox.Font = new Font("Segoe UI", 10F, FontStyle.Bold); animalSelectionGroupBox.Location = new Point(72, 90); animalSelectionGroupBox.Name = "animalSelectionGroupBox"; animalSelectionGroupBox.Size = new Size(275, 195); animalSelectionGroupBox.Text = "Изберете животно";
        lionRadioButton.AutoSize = true; lionRadioButton.Checked = true; lionRadioButton.Location = new Point(25, 38); lionRadioButton.Name = "lionRadioButton"; lionRadioButton.TabStop = true; lionRadioButton.Text = "Лъв"; lionRadioButton.UseVisualStyleBackColor = true;
        catRadioButton.AutoSize = true; catRadioButton.Location = new Point(25, 75); catRadioButton.Name = "catRadioButton"; catRadioButton.Text = "Котка"; catRadioButton.UseVisualStyleBackColor = true;
        monkeyRadioButton.AutoSize = true; monkeyRadioButton.Location = new Point(25, 112); monkeyRadioButton.Name = "monkeyRadioButton"; monkeyRadioButton.Text = "Маймуна"; monkeyRadioButton.UseVisualStyleBackColor = true;
        dogRadioButton.AutoSize = true; dogRadioButton.Location = new Point(25, 149); dogRadioButton.Name = "dogRadioButton"; dogRadioButton.Text = "Куче"; dogRadioButton.UseVisualStyleBackColor = true;
        showInformationButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold); showInformationButton.Location = new Point(72, 315); showInformationButton.Name = "showInformationButton"; showInformationButton.Size = new Size(275, 42); showInformationButton.Text = "Покажи информация"; showInformationButton.UseVisualStyleBackColor = true; showInformationButton.Click += showInformationButton_Click;
        AutoScaleDimensions = new SizeF(7F, 15F); AutoScaleMode = AutoScaleMode.Font; ClientSize = new Size(420, 395); Controls.Add(titleLabel); Controls.Add(showInformationButton); Controls.Add(animalSelectionGroupBox); FormBorderStyle = FormBorderStyle.FixedSingle; MaximizeBox = false; Name = "Form1"; StartPosition = FormStartPosition.CenterScreen; Text = "Zoo Manager";
        animalSelectionGroupBox.ResumeLayout(false); animalSelectionGroupBox.PerformLayout(); ResumeLayout(false); PerformLayout();
    }
    private GroupBox animalSelectionGroupBox = null!; private RadioButton lionRadioButton = null!; private RadioButton catRadioButton = null!; private RadioButton monkeyRadioButton = null!; private RadioButton dogRadioButton = null!; private Button showInformationButton = null!; private Label titleLabel = null!;
}
