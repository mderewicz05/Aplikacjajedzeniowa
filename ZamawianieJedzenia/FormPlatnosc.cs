using System;
using System.Windows.Forms;

namespace ZamawianieJedzenia
{
	public partial class FormPlatnosc : Form
	{
		public string? MetodaPlatnosci { get; private set; }
		public float KwotaDoZaplaty { get; private set; }

		public FormPlatnosc()
		{
			InitializeComponent();
		}
		private void FormPlatnosc_Load(object sender, EventArgs e)
		{
		}

		private void FormPlatnosc_Load_1(object sender, EventArgs e)
		{
		}

		public void UstawKwoteDoZaplaty(float kwota)
		{
			
			KwotaDoZaplaty = kwota;
		}

		private void button1_Click(object sender, EventArgs e)
		{
			if (radioButton1.Checked)
			{
				MetodaPlatnosci = "Karta";
			}
			else if (radioButton2.Checked){
				MetodaPlatnosci = "Gotówka";
			}
			else
			{
				MessageBox.Show("Wybierz metodę płatności.");
				return;
			}

			MessageBox.Show($"Opłacono zamówienie!\nKwota: {KwotaDoZaplaty:0.00} zł");
			this.DialogResult = DialogResult.OK;
			this.Close();
		}
	}
}