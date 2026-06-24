using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace elecproject
{
    public partial class Print : Form
    {
        public Print()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtOutput.Text += "** Inventory Details ** \n";

            txtOutput.Text += "ProductID:" + txtId.Text + "\n\n";
            txtOutput.Text += "ProductName:" + txtPname.Text+ "\n\n";
            txtOutput.Text += "CustomerName:" + txtCname.Text + "\n\n";
            txtOutput.Text += "Quantity:" + txtQuantity.Text + "\n\n";
            txtOutput.Text += "Price:" + txtPrice.Text + "\n\n";
            txtOutput.Text += "Date:" + DateTime.Now + "\n\n";


        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            e.Graphics.DrawString(txtOutput.Text, new Font("Microsoft sans serif", 18, FontStyle.Bold), Brushes.Black, new Point(10, 10));
        }

        private void button2_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog();

        }

        private void button7_Click(object sender, EventArgs e)
        {
            txtId.Text = string.Empty;
            txtPname.Text = string.Empty;
            txtCname.Text = string.Empty;
            txtQuantity.Text = string.Empty;
            txtPrice.Text = string.Empty;
            txtDate.Text = string.Empty;


            txtId.Focus();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form2 fm2 = new Form2();
            fm2.Show();
        }

        private void txtOutput_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

