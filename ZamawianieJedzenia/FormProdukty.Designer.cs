namespace ZamawianieJedzenia
{
	partial class FormProdukty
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
			listBox1 = new ListBox();
			button1 = new Button();
			SuspendLayout();
			// 
			// listBox1
			// 
			listBox1.FormattingEnabled = true;
			listBox1.Items.AddRange(new object[] { "Zupa Pomidorowa", "Zupa Szparagowa", "Sałatka Cezar", "Sałatka z kozim serem", "Makaron z krewetkami", "Lasagne", "Kotlet Schabowy", "Smashburger", "Pizza Bianca", "Pizza Rosa", "Sernik Baskijski", "Tiramisu" });
			listBox1.Location = new Point(133, 45);
			listBox1.Name = "listBox1";
			listBox1.Size = new Size(437, 388);
			listBox1.TabIndex = 0;
			// 
			// button1
			// 
			button1.Location = new Point(222, 466);
			button1.Name = "button1";
			button1.Size = new Size(225, 69);
			button1.TabIndex = 1;
			button1.Text = "Dodaj";
			button1.UseVisualStyleBackColor = true;
			button1.Click += button1_Click;
			// 
			// FormProdukty
			// 
			AutoScaleDimensions = new SizeF(20F, 48F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 592);
			Controls.Add(button1);
			Controls.Add(listBox1);
			Name = "FormProdukty";
			Text = "Form2";
			Load += FormProdukty_Load;
			ResumeLayout(false);
		}

		#endregion

		private ListBox listBox1;
		private Button button1;
	}
}