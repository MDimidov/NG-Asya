namespace ZooManager1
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
            groupBox1 = new GroupBox();
            rbDog = new RadioButton();
            rbMonkey = new RadioButton();
            rbCat = new RadioButton();
            rbLion = new RadioButton();
            btnSubmit = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rbDog);
            groupBox1.Controls.Add(rbMonkey);
            groupBox1.Controls.Add(rbCat);
            groupBox1.Controls.Add(rbLion);
            groupBox1.Location = new Point(81, 50);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(209, 201);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            // 
            // rbDog
            // 
            rbDog.AutoSize = true;
            rbDog.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold | FontStyle.Italic);
            rbDog.Location = new Point(38, 158);
            rbDog.Name = "rbDog";
            rbDog.Size = new Size(62, 24);
            rbDog.TabIndex = 3;
            rbDog.TabStop = true;
            rbDog.Text = "Куче";
            rbDog.UseVisualStyleBackColor = true;
            // 
            // rbMonkey
            // 
            rbMonkey.AutoSize = true;
            rbMonkey.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold | FontStyle.Italic);
            rbMonkey.Location = new Point(38, 117);
            rbMonkey.Name = "rbMonkey";
            rbMonkey.Size = new Size(96, 24);
            rbMonkey.TabIndex = 2;
            rbMonkey.TabStop = true;
            rbMonkey.Text = "Маймуна";
            rbMonkey.UseVisualStyleBackColor = true;
            // 
            // rbCat
            // 
            rbCat.AutoSize = true;
            rbCat.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold | FontStyle.Italic);
            rbCat.Location = new Point(38, 76);
            rbCat.Name = "rbCat";
            rbCat.Size = new Size(77, 24);
            rbCat.TabIndex = 1;
            rbCat.TabStop = true;
            rbCat.Text = "Котка";
            rbCat.UseVisualStyleBackColor = true;
            // 
            // rbLion
            // 
            rbLion.AutoSize = true;
            rbLion.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold | FontStyle.Italic);
            rbLion.Location = new Point(38, 35);
            rbLion.Name = "rbLion";
            rbLion.Size = new Size(56, 24);
            rbLion.TabIndex = 0;
            rbLion.TabStop = true;
            rbLion.Text = "Лъв";
            rbLion.UseVisualStyleBackColor = true;
            // 
            // btnSubmit
            // 
            btnSubmit.Location = new Point(93, 287);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(178, 46);
            btnSubmit.TabIndex = 1;
            btnSubmit.Text = "Покажи информация";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(363, 392);
            Controls.Add(btnSubmit);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private RadioButton rbDog;
        private RadioButton rbMonkey;
        private RadioButton rbCat;
        private RadioButton rbLion;
        private Button btnSubmit;
    }
}
