using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace ZamawianieJedzenia
{
	public partial class FormProdukty : Form
	{
		
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string? WybraneDanie { get; set; }

		public FormProdukty()
		{
			InitializeComponent();
		}

		private void FormProdukty_Load(object sender, EventArgs e)
		{
		}

		private void button1_Click(object sender, EventArgs e)
		{
			if (listBox1.SelectedItem != null)
			{
				WybraneDanie = listBox1.SelectedItem.ToString();
				this.DialogResult = DialogResult.OK;
				this.Close();
			}else{
				MessageBox.Show("Wybierz danie z listy.");
			}
		}
	}
}