using System;
using System.Windows.Forms;

namespace ZamawianieJedzenia
{
	public partial class Form1 : Form
	{
		float sumaProduktow = 0;
		float kosztTransportu = 0;
		float rabat = 0;
		bool rabatZastosowany = false;

		public Form1()
		{
			InitializeComponent();
		}
		private void Form1_Load(object sender, EventArgs e)
		{
			AktualizujCene();
		}
		 

		private void button1_Click(object sender, EventArgs e)
		{
			FormProdukty formProd = new FormProdukty();

			if (formProd.ShowDialog() == DialogResult.OK)
			{
				if (!string.IsNullOrEmpty(formProd.WybraneDanie))
				{
					Koszyk.Items.Add(formProd.WybraneDanie);
					sumaProduktow += 20;
					AktualizujCene();
				}
			}
		}

		private void button2_Click(object sender, EventArgs e)
		{
			FormTransport formTrans = new FormTransport(kosztTransportu);

			if (formTrans.ShowDialog() == DialogResult.OK)
			{
				kosztTransportu = formTrans.DodatkowyKoszt;
				AktualizujCene();}
		}

		private void button3_Click(object sender, EventArgs e)
		{
			float sumaCalkowita = ObliczSume();

			if (sumaCalkowita <= 0)
			{
				MessageBox.Show("Koszyk jest pusty.");
				return;
			}

			FormPlatnosc formPay = new FormPlatnosc();
			formPay.UstawKwoteDoZaplaty(sumaCalkowita);
			formPay.ShowDialog();
		}

		private void button4_Click(object sender, EventArgs e)
		{
			FormPromka formPromo = new FormPromka();

			if (formPromo.ShowDialog() == DialogResult.OK)
			{
				
				string wpisanyKod = Globals.RabatKod;

				if (rabatZastosowany)
				{
					MessageBox.Show("Rabat zosta³ ju¿ wczeœniej u¿yty.");
				return;
				}

				if (wpisanyKod == "ZIZKA10")
				{
					rabat = 10;
					 rabatZastosowany = true;
					AktualizujCene();
					MessageBox.Show("Zastosowano rabat 10 z³!");
				}
				else
				{
					MessageBox.Show("Niepoprawny kod rabatowy.");
				}}
		}

		private float ObliczSume()
		{
			float suma = sumaProduktow + kosztTransportu - rabat;
			if (suma < 0) suma = 0;
			return suma;
		}

		private void AktualizujCene()
		{
			labelcena.Text = "Cena:  " + ObliczSume().ToString("0.00") + " z³";
		}
	}
}