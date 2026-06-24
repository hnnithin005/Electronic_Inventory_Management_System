using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.Sql;
using System.Data.SqlClient;


namespace elecproject
{
    public partial class Signup : Form
    {


        public Signup()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
               
        // 1. Get user input
        string username = txtName.Text;
        string password = txtPassword.Text; // In a real application, hash passwords before storing!
        string confirmPassword = txtCon.Text;

        // 2. Input validation (e.g., check for empty fields, password matching)
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(confirmPassword))
        {
            MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        if (password != confirmPassword)
        {
            MessageBox.Show("Passwords do not match.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        // 3. Database operation
        
          SqlConnection con = new SqlConnection(@"Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\Dell\Documents\inventorydb.mdf;Integrated Security=True;Connect Timeout=30;User Instance=True");
            {
                con.Open();
               
                var SqlQuery = "";
            SqlQuery = @"INSERT INTO Logintab([Username],[Password])
VALUES('" + txtName.Text + "','" + txtPassword.Text + "')";
            SqlCommand cnn = new SqlCommand(SqlQuery, con);
            cnn.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("✅Registration successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            // Optionally, clear fields or navigate to a login page
        }
            Form2 fm2 = new Form2();
            fm2.Show();
       
            
            
           
        
    }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkShow.Checked == false)
            {
                txtPassword.UseSystemPasswordChar = true;
            }

            else
            {
                txtPassword.UseSystemPasswordChar = false;
            }
            if (checkShow.Checked == false)
            {
                txtCon.UseSystemPasswordChar = true;
            }

            else
            {
                txtCon.UseSystemPasswordChar = false;
            }
        }

        

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
        
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtName.Text = string.Empty;
            txtPassword.Text = string.Empty;
            txtCon.Text = string.Empty;
            txtName.Focus();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form1 fm1 = new Form1();
            fm1.Show();
            this.Hide();

        }

        }
    }


