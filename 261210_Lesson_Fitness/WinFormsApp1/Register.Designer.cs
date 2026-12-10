namespace WinFormsApp1
{
    partial class Register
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
            btnProdulji = new Button();
            rbIndiwidualTrening = new RadioButton();
            rbGroupTrening = new RadioButton();
            SuspendLayout();
            // 
            // btnProdulji
            // 
            btnProdulji.Location = new Point(35, 143);
            btnProdulji.Name = "btnProdulji";
            btnProdulji.Size = new Size(213, 50);
            btnProdulji.TabIndex = 0;
            btnProdulji.Text = "Продължи";
            btnProdulji.UseVisualStyleBackColor = true;
            btnProdulji.Click += btnProdulji_Click;
            // 
            // rbIndiwidualTrening
            // 
            rbIndiwidualTrening.AutoSize = true;
            rbIndiwidualTrening.Location = new Point(25, 85);
            rbIndiwidualTrening.Name = "rbIndiwidualTrening";
            rbIndiwidualTrening.Size = new Size(174, 19);
            rbIndiwidualTrening.TabIndex = 1;
            rbIndiwidualTrening.TabStop = true;
            rbIndiwidualTrening.Text = "Индивидуални тренировки";
            rbIndiwidualTrening.UseVisualStyleBackColor = true;
            // 
            // rbGroupTrening
            // 
            rbGroupTrening.AutoSize = true;
            rbGroupTrening.Location = new Point(25, 36);
            rbGroupTrening.Name = "rbGroupTrening";
            rbGroupTrening.Size = new Size(139, 19);
            rbGroupTrening.TabIndex = 2;
            rbGroupTrening.TabStop = true;
            rbGroupTrening.Text = "Групови тренировки";
            rbGroupTrening.UseVisualStyleBackColor = true;
            // 
            // Register
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(289, 263);
            Controls.Add(rbGroupTrening);
            Controls.Add(rbIndiwidualTrening);
            Controls.Add(btnProdulji);
            Name = "Register";
            Text = "Register";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnProdulji;
        private RadioButton rbIndiwidualTrening;
        private RadioButton rbGroupTrening;
    }
}
