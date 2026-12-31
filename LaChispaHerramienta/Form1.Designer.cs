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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label1 = new Label();
            label3 = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            pictureBox1 = new PictureBox();
            linkLabel2 = new LinkLabel();
            groupBox1 = new GroupBox();
            label2 = new Label();
            groupBox2 = new GroupBox();
            label4 = new Label();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Comic Sans MS", 12.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Purple;
            label1.ImageAlign = ContentAlignment.TopCenter;
            label1.Location = new Point(23, 86);
            label1.Name = "label1";
            label1.Size = new Size(456, 50);
            label1.TabIndex = 0;
            label1.Text = "Herramienta para limpiar y actualizar los archivos de \r\ntu ordenador personal de manera rápida y sencilla";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.Green;
            label3.Location = new Point(12, 512);
            label3.Name = "label3";
            label3.Size = new Size(140, 15);
            label3.TabIndex = 2;
            label3.Text = "© 2026 Miguel Morejudo";
            label3.Click += label3_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(82, 24);
            button1.Name = "button1";
            button1.Size = new Size(222, 35);
            button1.TabIndex = 3;
            button1.Text = "Actualizar programas\r\n";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(128, 255, 128);
            button2.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.Location = new Point(82, 65);
            button2.Name = "button2";
            button2.Size = new Size(222, 36);
            button2.TabIndex = 4;
            button2.Text = "Limpiar papelera y temporales";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button3.Location = new Point(82, 22);
            button3.Name = "button3";
            button3.Size = new Size(222, 38);
            button3.TabIndex = 5;
            button3.Text = "Comprobar Windows";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.Red;
            button4.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            button4.ForeColor = Color.Yellow;
            button4.Location = new Point(82, 66);
            button4.Name = "button4";
            button4.Size = new Size(222, 42);
            button4.TabIndex = 6;
            button4.Text = "Reparar Windows";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button5.Location = new Point(84, 114);
            button5.Name = "button5";
            button5.Size = new Size(220, 35);
            button5.TabIndex = 7;
            button5.Text = "Reparar archivos de sistema";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(191, 2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(134, 81);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            // 
            // linkLabel2
            // 
            linkLabel2.AutoSize = true;
            linkLabel2.Location = new Point(371, 512);
            linkLabel2.Name = "linkLabel2";
            linkLabel2.Size = new Size(125, 15);
            linkLabel2.TabIndex = 10;
            linkLabel2.TabStop = true;
            linkLabel2.Text = "Buscar actualizaciones\r\n";
            linkLabel2.LinkClicked += linkLabel2_LinkClicked;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(192, 255, 192);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(button2);
            groupBox1.Controls.Add(button1);
            groupBox1.Font = new Font("Times New Roman", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(76, 149);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(363, 110);
            groupBox1.TabIndex = 11;
            groupBox1.TabStop = false;
            // 
            // label2
            // 
            label2.Location = new Point(82, 6);
            label2.Name = "label2";
            label2.Size = new Size(222, 15);
            label2.TabIndex = 5;
            label2.Text = "Utilizar al menos una vez por semana";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.FromArgb(255, 192, 128);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(button4);
            groupBox2.Controls.Add(button3);
            groupBox2.Controls.Add(button5);
            groupBox2.Location = new Point(76, 269);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(363, 164);
            groupBox2.TabIndex = 12;
            groupBox2.TabStop = false;
            // 
            // label4
            // 
            label4.Font = new Font("Times New Roman", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Red;
            label4.Location = new Point(84, 0);
            label4.Name = "label4";
            label4.Size = new Size(220, 19);
            label4.TabIndex = 8;
            label4.Text = "Solo de manera puntual";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Comic Sans MS", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Blue;
            label5.Location = new Point(104, 436);
            label5.Name = "label5";
            label5.Size = new Size(321, 60);
            label5.TabIndex = 13;
            label5.Text = "Dedicado a mis niños, \r\nson el motor de mi vida ❤❤";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 255, 192);
            ClientSize = new Size(517, 536);
            Controls.Add(label5);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(linkLabel2);
            Controls.Add(pictureBox1);
            Controls.Add(label3);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "La Chispa Herramienta v1.2 (Proyecto personal)";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label3;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private PictureBox pictureBox1;
        private LinkLabel linkLabel2;
        private GroupBox groupBox1;
        private Label label2;
        private GroupBox groupBox2;
        private Label label4;
        private Label label5;
    }
}
