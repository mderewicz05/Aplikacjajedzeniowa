using System;
using System.Windows.Forms;

namespace ZamawianieJedzenia
{
    public partial class FormPromka : Form
    {
       
        public FormPromka()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(textBox1.Text))
            {
                Globals.RabatKod = textBox1.Text.Trim().ToUpper();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                 MessageBox.Show("Wpisz kod rabatowy.");
            }
        }

        private void FormPromka_Load(object sender, EventArgs e)
        {

        }
    }
}