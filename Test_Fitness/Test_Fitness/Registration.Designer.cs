namespace Test_Fitness
{
    partial class Registration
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
            rbGroup = new RadioButton();
            rbIndividual = new RadioButton();
            btnSubmit = new Button();
            SuspendLayout();
            // 
            // rbGroup
            // 
            rbGroup.AutoSize = true;
            rbGroup.Location = new Point(111, 92);
            rbGroup.Name = "rbGroup";
            rbGroup.Size = new Size(139, 19);
            rbGroup.TabIndex = 0;
            rbGroup.TabStop = true;
            rbGroup.Text = "Групови тренировки";
            rbGroup.UseVisualStyleBackColor = true;
            // 
            // rbIndividual
            // 
            rbIndividual.AutoSize = true;
            rbIndividual.Location = new Point(111, 129);
            rbIndividual.Name = "rbIndividual";
            rbIndividual.Size = new Size(174, 19);
            rbIndividual.TabIndex = 1;
            rbIndividual.TabStop = true;
            rbIndividual.Text = "Индивидуални тренировки";
            rbIndividual.UseVisualStyleBackColor = true;
            // 
            // btnSubmit
            // 
            btnSubmit.Location = new Point(132, 188);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(141, 44);
            btnSubmit.TabIndex = 2;
            btnSubmit.Text = "Продължи";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // Registration
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(416, 270);
            Controls.Add(btnSubmit);
            Controls.Add(rbIndividual);
            Controls.Add(rbGroup);
            Name = "Registration";
            Text = "В";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RadioButton rbGroup;
        private RadioButton rbIndividual;
        private Button btnSubmit;
    }
}
