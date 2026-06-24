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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        

        private void userToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            User us = new User();
            us.Show();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

       

       

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void fEEDBACKToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Feedback fd= new Feedback();
            fd.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            Print pt = new Print();
            pt.Show();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Products ps = new Products();
            ps.Show();

        }

        private void button2_Click(object sender, EventArgs e)
        {

            this.Hide();
            Customer cs = new Customer();
            cs.Show();

        }

        private void button3_Click(object sender, EventArgs e)
        {
             this.Hide();
            Order os = new Order();
            os.Show();

        }

        private void button4_Click(object sender, EventArgs e)
        {

            this.Hide();
            Inventory ns = new Inventory();
            ns.Show();

        }

        private void button6_Click(object sender, EventArgs e)
        {

            DialogResult result = MessageBox.Show("Are you sure you want to logout?", "Logout Confirmation",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question);
            if (result == DialogResult.OK)
            {
                this.Hide();
                Form1 fm1 = new Form1();
                fm1.Show();

            }

        }
    }
}
