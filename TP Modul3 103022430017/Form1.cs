using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TP_Modul3_103022430017
{
    public partial class Calculator : Form
    {
        public Calculator()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void calculationString(object sender, EventArgs e)
        {
            Button invokeBtn = sender as Button;
            if (invokeBtn != null)
            {
                textBox1.Text += invokeBtn.Text;
            }
        }

        private void calculationResult(object sender, EventArgs e)
        {
            string samaDengan = textBox1.Text;
            var hasil = new DataTable();
            try
            {
                var evaluasiHasil = Convert.ToDouble(hasil.Compute(samaDengan, null));
                if (double.IsInfinity(evaluasiHasil) || double.IsNaN(evaluasiHasil)){
                    MessageBox.Show("Error");
                    textBox1.Text = string.Empty;
                    return;
                }
                textBox1.Text = evaluasiHasil.ToString();
            }
            catch (System.Data.SyntaxErrorException)
            {
                MessageBox.Show("Error");
                textBox1.Text = string.Empty;
            }
        }
    }
}
