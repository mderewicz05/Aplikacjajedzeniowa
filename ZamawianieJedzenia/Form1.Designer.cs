namespace ZamawianieJedzenia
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
            Koszyk = new ListView();
            labelcena = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            SuspendLayout();
            // 
            // Koszyk
            // 
            Koszyk.BackColor = SystemColors.HighlightText;
            Koszyk.Location = new Point(37, 27);
            Koszyk.Name = "Koszyk";
            Koszyk.Size = new Size(575, 565);
            Koszyk.TabIndex = 0;
            Koszyk.UseCompatibleStateImageBehavior = false;
            Koszyk.View = View.List;
            // 
            // labelcena
            // 
            labelcena.AutoSize = true;
            labelcena.Location = new Point(210, 610);
            labelcena.Name = "labelcena";
            labelcena.Size = new Size(172, 48);
            labelcena.TabIndex = 1;
            labelcena.Text = "Cena: 0 zł";
            // 
            // button1
            // 
            button1.Location = new Point(660, 150);
            button1.Name = "button1";
            button1.Size = new Size(225, 69);
            button1.TabIndex = 2;
            button1.Text = "Dodaj";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(660, 225);
            button2.Name = "button2";
            button2.Size = new Size(225, 69);
            button2.TabIndex = 3;
            button2.Text = "Transport";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(660, 300);
            button3.Name = "button3";
            button3.Size = new Size(225, 69);
            button3.TabIndex = 4;
            button3.Text = "Zapłać";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Location = new Point(660, 375);
            button4.Name = "button4";
            button4.Size = new Size(225, 69);
            button4.TabIndex = 5;
            button4.Text = "Kupony";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(20F, 48F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(923, 667);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(labelcena);
            Controls.Add(Koszyk);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListView Koszyk;
        private Label labelcena;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
    }
}
