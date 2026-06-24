using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace elecproject
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkPass.Checked == false)
            {
                txtPass.UseSystemPasswordChar = true;
            }

            else
            {
                txtPass.UseSystemPasswordChar = false;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void labClear_Click(object sender, EventArgs e)
        {
            txtUser.Text = string.Empty;
            txtPass.Text = string.Empty; 
            txtUser.Focus();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\Dell\Documents\inventorydb.mdf;Integrated Security=True;Connect Timeout=30;User Instance=True");
            SqlDataAdapter sqa = new SqlDataAdapter("Select count(*) from Logintab where Username = '" + txtUser.Text + "' and  Password = '" + txtPass.Text + "'", con);
            DataTable dt = new DataTable();
            con.Open();
            sqa.Fill(dt);
            con.Close();
            if (dt.Rows[0][0].ToString() == "1")
            {
                MessageBox.Show("✅You are logged in successfully");
                this.Hide();
                Form fm1 = new Form2();
                fm1.Show();

            }

           
            else
            {
                MessageBox.Show("❌Username/Password is incorrect.Please try again!");

            }
        }

        private void label5_Click(object sender, EventArgs e)
        {
            this.Hide();
            Signup sg = new Signup();
            sg.Show();
        }
    }
}
