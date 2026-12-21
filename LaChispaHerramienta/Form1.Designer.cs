namespace LaChispaHerramienta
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
            label2 = new Label();
            label3 = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Comic Sans MS", 12.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Purple;
            label1.ImageAlign = ContentAlignment.TopCenter;
            label1.Location = new Point(109, 116);
            label1.Name = "label1";
            label1.Size = new Size(349, 75);
            label1.TabIndex = 0;
            label1.Text = "Herramienta para limpiar y actualizar los\r\narchivos de tu ordenador personal de\r\nmanera rápida y sencilla";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("MV Boli", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Red;
            label2.Location = new Point(476, 684);
            label2.Name = "label2";
            label2.Size = new Size(75, 17);
            label2.TabIndex = 1;
            label2.Text = "Versión 1.0";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.Blue;
            label3.Location = new Point(12, 686);
            label3.Name = "label3";
            label3.Size = new Size(140, 15);
            label3.TabIndex = 2;
            label3.Text = "© 2026 Miguel Morejudo";
            // 
            // button1
            // 
            button1.Location = new Point(172, 215);
            button1.Name = "button1";
            button1.Size = new Size(222, 49);
            button1.TabIndex = 3;
            button1.Text = "Actualizar programas";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(172, 283);
            button2.Name = "button2";
            button2.Size = new Size(222, 49);
            button2.TabIndex = 4;
            button2.Text = "Limpiar papelera y temporales";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(172, 352);
            button3.Name = "button3";
            button3.Size = new Size(222, 51);
            button3.TabIndex = 5;
            button3.Text = "Comprobar Windows";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.Red;
            button4.ForeColor = Color.Yellow;
            button4.Location = new Point(172, 488);
            button4.Name = "button4";
            button4.Size = new Size(222, 51);
            button4.TabIndex = 6;
            button4.Text = "Reparar Windows";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.Location = new Point(172, 545);
            button5.Name = "button5";
            button5.Size = new Size(222, 44);
            button5.TabIndex = 7;
            button5.Text = "Reparar archivos de sistema";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(563, 710);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "Form1";
            Text = "La Chispa Herramienta v1.0";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
    }
}
