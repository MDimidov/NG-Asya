namespace WinFormsApp1
{
    partial class IndividualTreinignForm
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
            tbBroiTrenirowki = new TextBox();
            lbBroiTrenirowki = new Label();
            lbVidTrenirowka = new Label();
            cmbVidTrenirowka = new ComboBox();
            chbHranitelnaKonsultacia = new CheckBox();
            tbBroiKonsultacii = new TextBox();
            lbBroiKonsultacii = new Label();
            tbBroiIzmervania = new TextBox();
            lbBroiIzmervania = new Label();
            chbIzmervaneKrav = new CheckBox();
            btnShowBill = new Button();
            SuspendLayout();
            // 
            // lbName
            // 
            lbName.Location = new Point(41, 12);
            lbName.Name = "lbName";
            lbName.Size = new Size(100, 23);
            lbName.TabIndex = 0;
            lbName.Text = "Име";
            lbName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tbName
            // 
            tbName.Location = new Point(189, 12);
            tbName.Name = "tbName";
            tbName.Size = new Size(243, 23);
            tbName.TabIndex = 1;
            // 
            // tbBroiTrenirowki
            // 
            tbBroiTrenirowki.Location = new Point(189, 70);
            tbBroiTrenirowki.Name = "tbBroiTrenirowki";
            tbBroiTrenirowki.Size = new Size(243, 23);
            tbBroiTrenirowki.TabIndex = 3;
            // 
            // lbBroiTrenirowki
            // 
            lbBroiTrenirowki.Location = new Point(41, 70);
            lbBroiTrenirowki.Name = "lbBroiTrenirowki";
            lbBroiTrenirowki.Size = new Size(128, 23);
            lbBroiTrenirowki.TabIndex = 2;
            lbBroiTrenirowki.Text = "Брой тренировки";
            lbBroiTrenirowki.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbVidTrenirowka
            // 
            lbVidTrenirowka.Location = new Point(41, 119);
            lbVidTrenirowka.Name = "lbVidTrenirowka";
            lbVidTrenirowka.Size = new Size(100, 23);
            lbVidTrenirowka.TabIndex = 4;
            lbVidTrenirowka.Text = "Вид тренировка";
            lbVidTrenirowka.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cmbVidTrenirowka
            // 
            cmbVidTrenirowka.FormattingEnabled = true;
            cmbVidTrenirowka.Items.AddRange(new object[] { "Силова тренировка", "Функционална тренировка", "Тренировка за начинаещи" });
            cmbVidTrenirowka.Location = new Point(189, 120);
            cmbVidTrenirowka.Name = "cmbVidTrenirowka";
            cmbVidTrenirowka.Size = new Size(243, 23);
            cmbVidTrenirowka.TabIndex = 5;
            // 
            // chbHranitelnaKonsultacia
            // 
            chbHranitelnaKonsultacia.AutoSize = true;
            chbHranitelnaKonsultacia.Location = new Point(41, 182);
            chbHranitelnaKonsultacia.Name = "chbHranitelnaKonsultacia";
            chbHranitelnaKonsultacia.Size = new Size(164, 19);
            chbHranitelnaKonsultacia.TabIndex = 6;
            chbHranitelnaKonsultacia.Text = "Хранителна консултация";
            chbHranitelnaKonsultacia.UseVisualStyleBackColor = true;
            chbHranitelnaKonsultacia.CheckedChanged += chbNaemPostelka_CheckedChanged;
            // 
            // tbBroiKonsultacii
            // 
            tbBroiKonsultacii.Location = new Point(215, 218);
            tbBroiKonsultacii.Name = "tbBroiKonsultacii";
            tbBroiKonsultacii.Size = new Size(217, 23);
            tbBroiKonsultacii.TabIndex = 8;
            tbBroiKonsultacii.Visible = false;
            // 
            // lbBroiKonsultacii
            // 
            lbBroiKonsultacii.Location = new Point(67, 218);
            lbBroiKonsultacii.Name = "lbBroiKonsultacii";
            lbBroiKonsultacii.Size = new Size(121, 23);
            lbBroiKonsultacii.TabIndex = 7;
            lbBroiKonsultacii.Text = "Брой консултации";
            lbBroiKonsultacii.TextAlign = ContentAlignment.MiddleLeft;
            lbBroiKonsultacii.Visible = false;
            // 
            // tbBroiIzmervania
            // 
            tbBroiIzmervania.Location = new Point(215, 306);
            tbBroiIzmervania.Name = "tbBroiIzmervania";
            tbBroiIzmervania.Size = new Size(217, 23);
            tbBroiIzmervania.TabIndex = 11;
            tbBroiIzmervania.Visible = false;
            // 
            // lbBroiIzmervania
            // 
            lbBroiIzmervania.Location = new Point(67, 306);
            lbBroiIzmervania.Name = "lbBroiIzmervania";
            lbBroiIzmervania.Size = new Size(121, 23);
            lbBroiIzmervania.TabIndex = 10;
            lbBroiIzmervania.Text = "Брой измервания";
            lbBroiIzmervania.TextAlign = ContentAlignment.MiddleLeft;
            lbBroiIzmervania.Visible = false;
            // 
            // chbIzmervaneKrav
            // 
            chbIzmervaneKrav.AllowDrop = true;
            chbIzmervaneKrav.AutoSize = true;
            chbIzmervaneKrav.Location = new Point(41, 270);
            chbIzmervaneKrav.Name = "chbIzmervaneKrav";
            chbIzmervaneKrav.Size = new Size(188, 19);
            chbIzmervaneKrav.TabIndex = 9;
            chbIzmervaneKrav.Text = "Измерване на телесен състав";
            chbIzmervaneKrav.UseVisualStyleBackColor = true;
            chbIzmervaneKrav.CheckedChanged += chbSportnaNapitka_CheckedChanged;
            // 
            // btnShowBill
            // 
            btnShowBill.Location = new Point(59, 354);
            btnShowBill.Name = "btnShowBill";
            btnShowBill.Size = new Size(300, 60);
            btnShowBill.TabIndex = 12;
            btnShowBill.Text = "Покажи касов бон";
            btnShowBill.UseVisualStyleBackColor = true;
            btnShowBill.Click += btnShowBill_Click;
            // 
            // IndividualTreinignForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(444, 450);
            Controls.Add(btnShowBill);
            Controls.Add(tbBroiIzmervania);
            Controls.Add(lbBroiIzmervania);
            Controls.Add(chbIzmervaneKrav);
            Controls.Add(tbBroiKonsultacii);
            Controls.Add(lbBroiKonsultacii);
            Controls.Add(chbHranitelnaKonsultacia);
            Controls.Add(cmbVidTrenirowka);
            Controls.Add(lbVidTrenirowka);
            Controls.Add(tbBroiTrenirowki);
            Controls.Add(lbBroiTrenirowki);
            Controls.Add(tbName);
            Controls.Add(lbName);
            Name = "IndividualTreinignForm";
            Text = "Индивидуални тренировки";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbName;
        private TextBox tbName;
        private TextBox tbBroiTrenirowki;
        private Label lbBroiTrenirowki;
        private Label lbVidTrenirowka;
        private ComboBox cmbVidTrenirowka;
        private CheckBox chbHranitelnaKonsultacia;
        private TextBox tbBroiKonsultacii;
        private Label lbBroiKonsultacii;
        private TextBox tbBroiIzmervania;
        private Label lbBroiIzmervania;
        private CheckBox chbIzmervaneKrav;
        private Button btnShowBill;
    }
}