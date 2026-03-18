using System;
using System.Windows.Forms;

namespace ZamawianieJedzenia
{
	public partial class FormTransport : Form
	{
		public float DodatkowyKoszt { get; private set; }


		public bool DowozWybrany { get; private set; }
		public bool OdbiorOsobistyWybrany { get; private set; }
		public bool EkologiczneOpakowanieWybrane { get; private set; }

		public FormTransport(float aktualnaCena)
		{
			InitializeComponent();	}

		private void FormTransport_Load(object sender, EventArgs e)
		{
		}

		private void button1_Click(object sender, EventArgs e)
		{
			DodatkowyKoszt = 0;

			DowozWybrany = checkBox1.Checked;
			OdbiorOsobistyWybrany = checkBox2.Checked;
			EkologiczneOpakowanieWybrane = checkBox3.Checked;

			if (DowozWybrany && OdbiorOsobistyWybrany)
			{
				MessageBox.Show("Wybierz tylko jedną formę dostawy: dowóz albo odbiór osobisty.");
				
				return;
			}

			if (DowozWybrany)
			{
				DodatkowyKoszt += 10;
			}

			if (EkologiczneOpakowanieWybrane){
				DodatkowyKoszt += 2;}

			this.DialogResult = DialogResult.OK;
			this.Close();
		}
	}
}