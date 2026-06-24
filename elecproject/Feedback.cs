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
    public partial class Feedback : Form
    {
        public Feedback()
        {
            InitializeComponent();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            string name = textBox1.Text.Trim();
            string phone = textBox2.Text.Trim();
            string email = textBox3.Text.Trim();
            string satisfaction = "";
            string comment = textBox4.Text.Trim();

            // Get selected radio button value
            if (radioButton1.Checked) satisfaction = "Very Satisfied";
            else if (radioButton2.Checked) satisfaction = "Satisfied";
            else if (radioButton3.Checked) satisfaction = "Neutral";
            else if (radioButton4.Checked) satisfaction = "Unsatisfied";
            else if (radioButton5.Checked) satisfaction = "Very Unsatisfied";

            // Insert into SQL Server
           SqlConnection conn = new SqlConnection(@"Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\Dell\Documents\inventorydb.mdf;Integrated Security=True;Connect Timeout=30;User Instance=True");
            {
                string query = "INSERT INTO Feedtab (Name, PhoneNumber, Emailid, Satisfactionlevel, Comment) " +
                               "VALUES (@Name, @Phonenumber, @Emailid, @Satisfactionlevel, @Comment)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Phonenumber", phone);
                cmd.Parameters.AddWithValue("@Emailid", email);
                cmd.Parameters.AddWithValue("@Satisfactionlevel", satisfaction);
                cmd.Parameters.AddWithValue("@Comment", comment);

                conn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Feedback submitted successfully!",
                                "Success",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                conn.Close();

            }
        }




        private void Feedback_Load(object sender, EventArgs e)
        {
          
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();

            radioButton1.Checked = false;
            radioButton2.Checked = false;
            radioButton3.Checked = false;
            radioButton4.Checked = false;
            radioButton5.Checked = false;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form2 fm2 = new Form2();
            fm2.Show();
        }
    }
}
