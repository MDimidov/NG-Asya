namespace Test_Fitness
{
    partial class GroupTran
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lbName = new Label();
            tbName = new TextBox();
            tbTranCount = new TextBox();
            lbTranCount = new Label();
            lbTranType = new Label();
            cmbTranType = new ComboBox();
            chbRent = new CheckBox();
            tbRent = new TextBox();
            lbRent = new Label();
            tbCountDrinks = new TextBox();
            lbCountDrinks = new Label();
            chbSportDrink = new CheckBox();
            btnBill = new Button();
            SuspendLayout();
            // 
            // lbName
            // 
            lbName.Location = new Point(25, 52);
            lbName.Name = "lbName";
            lbName.Size = new Size(152, 23);
            lbName.TabIndex = 0;
            lbName.Text = "Име";
            lbName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tbName
            // 
            tbName.Location = new Point(183, 52);
            tbName.Name = "tbName";
            tbName.Size = new Size(215, 23);
            tbName.TabIndex = 1;
            // 
            // tbTranCount
            // 
            tbTranCount.Location = new Point(183, 81);
            tbTranCount.Name = "tbTranCount";
            tbTranCount.Size = new Size(215, 23);
            tbTranCount.TabIndex = 3;
            // 
            // lbTranCount
            // 
            lbTranCount.Location = new Point(25, 81);
            lbTranCount.Name = "lbTranCount";
            lbTranCount.Size = new Size(152, 23);
            lbTranCount.TabIndex = 2;
            lbTranCount.Text = "Брой тренировки";
            lbTranCount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbTranType
            // 
            lbTranType.Location = new Point(25, 110);
            lbTranType.Name = "lbTranType";
            lbTranType.Size = new Size(152, 23);
            lbTranType.TabIndex = 4;
            lbTranType.Text = "Вид тренировка";
            lbTranType.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cmbTranType
            // 
            cmbTranType.FormattingEnabled = true;
            cmbTranType.Items.AddRange(new object[] { "Йога", "Пилатес", "Зумба" });
            cmbTranType.Location = new Point(183, 110);
            cmbTranType.Name = "cmbTranType";
            cmbTranType.Size = new Size(215, 23);
            cmbTranType.TabIndex = 6;
            // 
            // chbRent
            // 
            chbRent.AutoSize = true;
            chbRent.Location = new Point(25, 160);
            chbRent.Name = "chbRent";
            chbRent.Size = new Size(125, 19);
            chbRent.TabIndex = 7;
            chbRent.Text = "Наем на постелка";
            chbRent.UseVisualStyleBackColor = true;
            chbRent.CheckedChanged += chbRent_CheckedChanged;
            // 
            // tbRent
            // 
            tbRent.Location = new Point(216, 185);
            tbRent.Name = "tbRent";
            tbRent.Size = new Size(182, 23);
            tbRent.TabIndex = 9;
            tbRent.Visible = false;
            // 
            // lbRent
            // 
            lbRent.Location = new Point(58, 185);
            lbRent.Name = "lbRent";
            lbRent.Size = new Size(119, 23);
            lbRent.TabIndex = 8;
            lbRent.Text = "Брой тренировки";
            lbRent.TextAlign = ContentAlignment.MiddleLeft;
            lbRent.Visible = false;
            // 
            // tbCountDrinks
            // 
            tbCountDrinks.Location = new Point(216, 247);
            tbCountDrinks.Name = "tbCountDrinks";
            tbCountDrinks.Size = new Size(182, 23);
            tbCountDrinks.TabIndex = 12;
            tbCountDrinks.Visible = false;
            // 
            // lbCountDrinks
            // 
            lbCountDrinks.Location = new Point(58, 247);
            lbCountDrinks.Name = "lbCountDrinks";
            lbCountDrinks.Size = new Size(119, 23);
            lbCountDrinks.TabIndex = 11;
            lbCountDrinks.Text = "Брой напитки";
            lbCountDrinks.TextAlign = ContentAlignment.MiddleLeft;
            lbCountDrinks.Visible = false;
            // 
            // chbSportDrink
            // 
            chbSportDrink.AutoSize = true;
            chbSportDrink.Location = new Point(25, 222);
            chbSportDrink.Name = "chbSportDrink";
            chbSportDrink.Size = new Size(120, 19);
            chbSportDrink.TabIndex = 10;
            chbSportDrink.Text = "Спортна напитка";
            chbSportDrink.UseVisualStyleBackColor = true;
            chbSportDrink.CheckedChanged += chbSportDrink_CheckedChanged;
            // 
            // btnBill
            // 
            btnBill.Location = new Point(124, 330);
            btnBill.Name = "btnBill";
            btnBill.Size = new Size(167, 43);
            btnBill.TabIndex = 13;
            btnBill.Text = "Покажи касов бон";
            btnBill.UseVisualStyleBackColor = true;
            btnBill.Click += btnBill_Click;
            // 
            // GroupTran
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(410, 419);
            Controls.Add(btnBill);
            Controls.Add(tbCountDrinks);
            Controls.Add(lbCountDrinks);
            Controls.Add(chbSportDrink);
            Controls.Add(tbRent);
            Controls.Add(lbRent);
            Controls.Add(chbRent);
            Controls.Add(cmbTranType);
            Controls.Add(lbTranType);
            Controls.Add(tbTranCount);
            Controls.Add(lbTranCount);
            Controls.Add(tbName);
            Controls.Add(lbName);
            Name = "GroupTran";
            Text = "Групови тренировки";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbName;
        private TextBox tbName;
        private TextBox tbTranCount;
        private Label lbTranCount;
        private Label lbTranType;
        private ComboBox cmbTranType;
        private CheckBox chbRent;
        private TextBox tbRent;
        private Label lbRent;
        private TextBox tbCountDrinks;
        private Label lbCountDrinks;
        private CheckBox chbSportDrink;
        private Button btnBill;
    }
}