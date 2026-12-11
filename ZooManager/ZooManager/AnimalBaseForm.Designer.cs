namespace ZooManager
{
    partial class AnimalBaseForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        protected string animalType = "";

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
            lbTitle = new Label();
            lbName = new Label();
            tbName = new TextBox();
            tbAge = new TextBox();
            lbAge = new Label();
            tbSize = new TextBox();
            lbSize = new Label();
            chbAdditionalData = new CheckBox();
            tbFavoriteFood = new TextBox();
            lbFavoriteFood = new Label();
            tbLifeArea = new TextBox();
            lbLifeArea = new Label();
            tbProizhod = new TextBox();
            lbProizhod = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // lbTitle
            // 
            lbTitle.AutoSize = true;
            lbTitle.Font = new Font("Segoe UI Black", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            lbTitle.Location = new Point(289, 46);
            lbTitle.Name = "lbTitle";
            lbTitle.Size = new Size(118, 30);
            lbTitle.TabIndex = 0;
            lbTitle.Text = "Животно";
            // 
            // lbName
            // 
            lbName.AutoSize = true;
            lbName.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lbName.ForeColor = SystemColors.ControlText;
            lbName.Location = new Point(63, 117);
            lbName.Name = "lbName";
            lbName.Size = new Size(44, 21);
            lbName.TabIndex = 1;
            lbName.Text = "Име";
            // 
            // tbName
            // 
            tbName.Location = new Point(161, 117);
            tbName.Name = "tbName";
            tbName.Size = new Size(246, 23);
            tbName.TabIndex = 2;
            // 
            // tbAge
            // 
            tbAge.Location = new Point(161, 161);
            tbAge.Name = "tbAge";
            tbAge.Size = new Size(246, 23);
            tbAge.TabIndex = 4;
            // 
            // lbAge
            // 
            lbAge.AutoSize = true;
            lbAge.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lbAge.ForeColor = SystemColors.ControlText;
            lbAge.Location = new Point(63, 161);
            lbAge.Name = "lbAge";
            lbAge.Size = new Size(72, 21);
            lbAge.TabIndex = 3;
            lbAge.Text = "Възраст";
            // 
            // tbSize
            // 
            tbSize.Location = new Point(161, 205);
            tbSize.Name = "tbSize";
            tbSize.Size = new Size(246, 23);
            tbSize.TabIndex = 6;
            // 
            // lbSize
            // 
            lbSize.AutoSize = true;
            lbSize.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lbSize.ForeColor = SystemColors.ControlText;
            lbSize.Location = new Point(63, 205);
            lbSize.Name = "lbSize";
            lbSize.Size = new Size(54, 21);
            lbSize.TabIndex = 5;
            lbSize.Text = "Тегло";
            // 
            // chbAdditionalData
            // 
            chbAdditionalData.AutoSize = true;
            chbAdditionalData.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            chbAdditionalData.Location = new Point(63, 267);
            chbAdditionalData.Name = "chbAdditionalData";
            chbAdditionalData.Size = new Size(287, 25);
            chbAdditionalData.TabIndex = 7;
            chbAdditionalData.Text = "Покажи допълнителни свойства";
            chbAdditionalData.UseVisualStyleBackColor = true;
            chbAdditionalData.CheckedChanged += chbAdditionalData_CheckedChanged;
            // 
            // tbFavoriteFood
            // 
            tbFavoriteFood.Location = new Point(199, 306);
            tbFavoriteFood.Name = "tbFavoriteFood";
            tbFavoriteFood.Size = new Size(208, 23);
            tbFavoriteFood.TabIndex = 9;
            tbFavoriteFood.Visible = false;
            // 
            // lbFavoriteFood
            // 
            lbFavoriteFood.AutoSize = true;
            lbFavoriteFood.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lbFavoriteFood.ForeColor = SystemColors.ControlText;
            lbFavoriteFood.Location = new Point(83, 308);
            lbFavoriteFood.Name = "lbFavoriteFood";
            lbFavoriteFood.Size = new Size(98, 17);
            lbFavoriteFood.TabIndex = 8;
            lbFavoriteFood.Text = "Любима храна";
            lbFavoriteFood.Visible = false;
            // 
            // tbLifeArea
            // 
            tbLifeArea.Location = new Point(199, 342);
            tbLifeArea.Name = "tbLifeArea";
            tbLifeArea.Size = new Size(208, 23);
            tbLifeArea.TabIndex = 11;
            tbLifeArea.Visible = false;
            // 
            // lbLifeArea
            // 
            lbLifeArea.AutoSize = true;
            lbLifeArea.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lbLifeArea.ForeColor = SystemColors.ControlText;
            lbLifeArea.Location = new Point(83, 344);
            lbLifeArea.Name = "lbLifeArea";
            lbLifeArea.Size = new Size(110, 17);
            lbLifeArea.TabIndex = 10;
            lbLifeArea.Text = "Сревда на живот";
            lbLifeArea.Visible = false;
            // 
            // tbProizhod
            // 
            tbProizhod.Location = new Point(199, 381);
            tbProizhod.Name = "tbProizhod";
            tbProizhod.Size = new Size(208, 23);
            tbProizhod.TabIndex = 13;
            tbProizhod.Visible = false;
            // 
            // lbProizhod
            // 
            lbProizhod.AutoSize = true;
            lbProizhod.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lbProizhod.ForeColor = SystemColors.ControlText;
            lbProizhod.Location = new Point(83, 383);
            lbProizhod.Name = "lbProizhod";
            lbProizhod.Size = new Size(67, 17);
            lbProizhod.TabIndex = 12;
            lbProizhod.Text = "Произход";
            lbProizhod.Visible = false;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            button1.Location = new Point(617, 190);
            button1.Name = "button1";
            button1.Size = new Size(160, 50);
            button1.TabIndex = 14;
            button1.Text = "Добави животно";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // AnimalBaseForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 496);
            Controls.Add(button1);
            Controls.Add(tbProizhod);
            Controls.Add(lbProizhod);
            Controls.Add(tbLifeArea);
            Controls.Add(lbLifeArea);
            Controls.Add(tbFavoriteFood);
            Controls.Add(lbFavoriteFood);
            Controls.Add(chbAdditionalData);
            Controls.Add(tbSize);
            Controls.Add(lbSize);
            Controls.Add(tbAge);
            Controls.Add(lbAge);
            Controls.Add(tbName);
            Controls.Add(lbName);
            Controls.Add(lbTitle);
            Name = "AnimalBaseForm";
            Text = "AnimalBaseForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbTitle;
        private Label lbName;
        private TextBox tbName;
        private TextBox tbAge;
        private Label lbAge;
        private TextBox tbSize;
        private Label lbSize;
        private CheckBox chbAdditionalData;
        private TextBox tbFavoriteFood;
        private Label lbFavoriteFood;
        private TextBox tbLifeArea;
        private Label lbLifeArea;
        private TextBox tbProizhod;
        private Label lbProizhod;
        private Button button1;
    }
}