namespace ZooManager
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            groupBox1 = new GroupBox();
            rbDog = new RadioButton();
            rbMonkey = new RadioButton();
            rbCat = new RadioButton();
            rbLion = new RadioButton();
            button1 = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label1.Location = new Point(111, 55);
            label1.Name = "label1";
            label1.Size = new Size(144, 30);
            label1.TabIndex = 0;
            label1.Text = "Zoo Магазин";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rbDog);
            groupBox1.Controls.Add(rbMonkey);
            groupBox1.Controls.Add(rbCat);
            groupBox1.Controls.Add(rbLion);
            groupBox1.Location = new Point(88, 151);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(213, 172);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            // 
            // rbDog
            // 
            rbDog.AutoSize = true;
            rbDog.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            rbDog.Location = new Point(20, 130);
            rbDog.Name = "rbDog";
            rbDog.Size = new Size(63, 25);
            rbDog.TabIndex = 3;
            rbDog.TabStop = true;
            rbDog.Text = "Куче";
            rbDog.UseVisualStyleBackColor = true;
            // 
            // rbMonkey
            // 
            rbMonkey.AutoSize = true;
            rbMonkey.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            rbMonkey.Location = new Point(20, 99);
            rbMonkey.Name = "rbMonkey";
            rbMonkey.Size = new Size(98, 25);
            rbMonkey.TabIndex = 2;
            rbMonkey.TabStop = true;
            rbMonkey.Text = "Маймуна";
            rbMonkey.UseVisualStyleBackColor = true;
            // 
            // rbCat
            // 
            rbCat.AutoSize = true;
            rbCat.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            rbCat.Location = new Point(20, 68);
            rbCat.Name = "rbCat";
            rbCat.Size = new Size(78, 25);
            rbCat.TabIndex = 1;
            rbCat.TabStop = true;
            rbCat.Text = "Котка";
            rbCat.UseVisualStyleBackColor = true;
            // 
            // rbLion
            // 
            rbLion.AutoSize = true;
            rbLion.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            rbLion.Location = new Point(20, 37);
            rbLion.Name = "rbLion";
            rbLion.Size = new Size(57, 25);
            rbLion.TabIndex = 0;
            rbLion.TabStop = true;
            rbLion.Text = "Лъв";
            rbLion.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            button1.Location = new Point(88, 361);
            button1.Name = "button1";
            button1.Size = new Size(213, 52);
            button1.TabIndex = 2;
            button1.Text = "Покажи информация";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(389, 450);
            Controls.Add(button1);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "ZooМагазин";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox groupBox1;
        private RadioButton rbLion;
        private RadioButton rbDog;
        private RadioButton rbMonkey;
        private RadioButton rbCat;
        private Button button1;
    }
}
