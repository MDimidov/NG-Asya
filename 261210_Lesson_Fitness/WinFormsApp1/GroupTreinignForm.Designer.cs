namespace WinFormsApp1
{
    partial class GroupTreinignForm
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
            chbNaemPostelka = new CheckBox();
            tbBroiNaemi = new TextBox();
            lbBroiNaemi = new Label();
            tbBroiNapitki = new TextBox();
            lbBroiNapitki = new Label();
            chbSportnaNapitka = new CheckBox();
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
            cmbVidTrenirowka.Items.AddRange(new object[] { "Йога", "Пилатес", "Зумба" });
            cmbVidTrenirowka.Location = new Point(189, 120);
            cmbVidTrenirowka.Name = "cmbVidTrenirowka";
            cmbVidTrenirowka.Size = new Size(243, 23);
            cmbVidTrenirowka.TabIndex = 5;
            // 
            // chbNaemPostelka
            // 
            chbNaemPostelka.AutoSize = true;
            chbNaemPostelka.Location = new Point(41, 182);
            chbNaemPostelka.Name = "chbNaemPostelka";
            chbNaemPostelka.Size = new Size(128, 19);
            chbNaemPostelka.TabIndex = 6;
            chbNaemPostelka.Text = "Наем на постелка ";
            chbNaemPostelka.UseVisualStyleBackColor = true;
            chbNaemPostelka.CheckedChanged += chbNaemPostelka_CheckedChanged;
            // 
            // tbBroiNaemi
            // 
            tbBroiNaemi.Location = new Point(215, 218);
            tbBroiNaemi.Name = "tbBroiNaemi";
            tbBroiNaemi.Size = new Size(217, 23);
            tbBroiNaemi.TabIndex = 8;
            tbBroiNaemi.Visible = false;
            // 
            // lbBroiNaemi
            // 
            lbBroiNaemi.Location = new Point(67, 218);
            lbBroiNaemi.Name = "lbBroiNaemi";
            lbBroiNaemi.Size = new Size(121, 23);
            lbBroiNaemi.TabIndex = 7;
            lbBroiNaemi.Text = "Брой наеми";
            lbBroiNaemi.TextAlign = ContentAlignment.MiddleLeft;
            lbBroiNaemi.Visible = false;
            // 
            // tbBroiNapitki
            // 
            tbBroiNapitki.Location = new Point(215, 306);
            tbBroiNapitki.Name = "tbBroiNapitki";
            tbBroiNapitki.Size = new Size(217, 23);
            tbBroiNapitki.TabIndex = 11;
            tbBroiNapitki.Visible = false;
            // 
            // lbBroiNapitki
            // 
            lbBroiNapitki.Location = new Point(67, 306);
            lbBroiNapitki.Name = "lbBroiNapitki";
            lbBroiNapitki.Size = new Size(121, 23);
            lbBroiNapitki.TabIndex = 10;
            lbBroiNapitki.Text = "Брой напитки";
            lbBroiNapitki.TextAlign = ContentAlignment.MiddleLeft;
            lbBroiNapitki.Visible = false;
            // 
            // chbSportnaNapitka
            // 
            chbSportnaNapitka.AllowDrop = true;
            chbSportnaNapitka.AutoSize = true;
            chbSportnaNapitka.Location = new Point(41, 270);
            chbSportnaNapitka.Name = "chbSportnaNapitka";
            chbSportnaNapitka.Size = new Size(120, 19);
            chbSportnaNapitka.TabIndex = 9;
            chbSportnaNapitka.Text = "Спортна напитка";
            chbSportnaNapitka.UseVisualStyleBackColor = true;
            chbSportnaNapitka.CheckedChanged += chbSportnaNapitka_CheckedChanged;
            // 
            // btnShowBill
            // 
            btnShowBill.Location = new Point(59, 354);
            btnShowBill.Name = "btnShowBill";
            btnShowBill.Size = new Size(320, 60);
            btnShowBill.TabIndex = 12;
            btnShowBill.Text = "Покажи касов бон";
            btnShowBill.UseVisualStyleBackColor = true;
            btnShowBill.Click += btnShowBill_Click;
            // 
            // GroupTreinignForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(444, 450);
            Controls.Add(btnShowBill);
            Controls.Add(tbBroiNapitki);
            Controls.Add(lbBroiNapitki);
            Controls.Add(chbSportnaNapitka);
            Controls.Add(tbBroiNaemi);
            Controls.Add(lbBroiNaemi);
            Controls.Add(chbNaemPostelka);
            Controls.Add(cmbVidTrenirowka);
            Controls.Add(lbVidTrenirowka);
            Controls.Add(tbBroiTrenirowki);
            Controls.Add(lbBroiTrenirowki);
            Controls.Add(tbName);
            Controls.Add(lbName);
            Name = "GroupTreinignForm";
            Text = "Групови тренировки";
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
        private CheckBox chbNaemPostelka;
        private TextBox tbBroiNaemi;
        private Label lbBroiNaemi;
        private TextBox tbBroiNapitki;
        private Label lbBroiNapitki;
        private CheckBox chbSportnaNapitka;
        private Button btnShowBill;
    }
}