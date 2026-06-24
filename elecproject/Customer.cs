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
    public partial class Customer : Form
    {
        public Customer()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
             SqlConnection con = new SqlConnection(@"Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\Dell\Documents\inventorydb.mdf;Integrated Security=True;Connect Timeout=30;User Instance=True");
            con.Open();
            var SqlQuery = "";
            SqlQuery = @"INSERT INTO custab([CustomerID],[CustomerName],[Age],[Address])
VALUES('" + textBox6.Text + "','" + textBox5.Text + "','" + textBox4.Text + "','"+ textBox7.Text + "')";
            SqlCommand cnn = new SqlCommand(SqlQuery, con);
            cnn.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Recorded added successfully", "Add", MessageBoxButtons.OK, MessageBoxIcon.Information);
            showData();

        }
        public void showData()
        {
            SqlConnection con = new SqlConnection(@"Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\Dell\Documents\inventorydb.mdf;Integrated Security=True;Connect Timeout=30;User Instance=True");
            SqlDataAdapter db = new SqlDataAdapter("SELECT*FROM custab", con);
            DataTable table = new DataTable();
            con.Open();

            db.Fill(table);
            con.Close();

            dataGridView1.Rows.Clear();
            foreach (DataRow item in table.Rows)
            {
                int n = dataGridView1.Rows.Add();
                dataGridView1.Rows[n].Cells["cid"].Value = item["CustomerID"].ToString();
                dataGridView1.Rows[n].Cells["cname"].Value = item["CustomerName"].ToString();
                dataGridView1.Rows[n].Cells["cage"].Value = item["Age"].ToString();
                dataGridView1.Rows[n].Cells["caddress"].Value = item["Address"].ToString();
            }
        }

        private void Customer_Load(object sender, EventArgs e)
        {
            showData();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\Dell\Documents\inventorydb.mdf;Integrated Security=True;Connect Timeout=30;User Instance=True");
            con.Open();
            var SqlQuery = "";
            SqlQuery = @"UPDATE custab SET [CustomerName]='" + textBox5.Text + "',[Age]='" + textBox4.Text + "',[Address]='" + textBox7.Text + "'WHERE[CustomerID]='" + textBox6.Text + "'";
            SqlCommand cnn = new SqlCommand(SqlQuery, con);
            cnn.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Recorded updated successfully", "Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
            showData();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\Dell\Documents\inventorydb.mdf;Integrated Security=True;Connect Timeout=30;User Instance=True");
            con.Open();
            var SqlQuery = "";
            SqlQuery = @"DELETE FROM custab WHERE[CustomerID]='" + textBox6.Text + "'";
            SqlCommand cnn = new SqlCommand(SqlQuery, con);
            cnn.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Recorded deleted successfully", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            showData();

        }

        private void button7_Click(object sender, EventArgs e)
        {
            textBox6.Text = string.Empty;
            textBox5.Text = string.Empty;
            textBox4.Text = string.Empty;
            textBox7.Text = string.Empty;
            textBox6.Focus();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form2 fm2 = new Form2();
            fm2.Show();
        }


        }
    }

