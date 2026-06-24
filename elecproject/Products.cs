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
    public partial class Products : Form
    {
        public Products()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\Dell\Documents\inventorydb.mdf;Integrated Security=True;Connect Timeout=30;User Instance=True");
            con.Open();
            var SqlQuery = "";
            SqlQuery = @"INSERT INTO protab([ProductID],[ProductName],[Price])
VALUES('" + textBox1.Text + "','" + textBox2.Text + "','" + textBox3.Text + "')";
            SqlCommand cnn = new SqlCommand(SqlQuery, con);
            cnn.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Recorded added successfully", "Add", MessageBoxButtons.OK, MessageBoxIcon.Information);
            showData();
        }
        public void showData()
        {
            SqlConnection con = new SqlConnection(@"Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\Dell\Documents\inventorydb.mdf;Integrated Security=True;Connect Timeout=30;User Instance=True");
            SqlDataAdapter db = new SqlDataAdapter("SELECT*FROM protab", con);
            DataTable table = new DataTable();
            con.Open();

            db.Fill(table);
            con.Close();

            dataGridView1.Rows.Clear();
            foreach (DataRow item in table.Rows)
            {
                int n = dataGridView1.Rows.Add();
                dataGridView1.Rows[n].Cells["tid"].Value = item["ProductID"].ToString();
                dataGridView1.Rows[n].Cells["tname"].Value = item["ProductName"].ToString();
                dataGridView1.Rows[n].Cells["tprice"].Value = item["Price"].ToString();
            }
        }

        private void Products_Load(object sender, EventArgs e)
        {
            showData();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\Dell\Documents\inventorydb.mdf;Integrated Security=True;Connect Timeout=30;User Instance=True");
            con.Open();
            var SqlQuery = "";
            SqlQuery = @"UPDATE protab SET [ProductName]='" + textBox2.Text + "',[Price]='" + textBox3.Text + "'WHERE[ProductID]='" + textBox1.Text + "'";
            SqlCommand cnn = new SqlCommand(SqlQuery, con);
            cnn.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Recorded updated successfully", "Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
            showData();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\Dell\Documents\inventorydb.mdf;Integrated Security=True;Connect Timeout=30;User Instance=True");
            con.Open();
            var SqlQuery = "";
            SqlQuery = @"DELETE FROM protab WHERE[ProductID]='" + textBox1.Text + "'";
            SqlCommand cnn = new SqlCommand(SqlQuery, con);
            cnn.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Recorded deleted successfully", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            showData();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Text = string.Empty;
            textBox2.Text = string.Empty;
            textBox3.Text = string.Empty;
            textBox1.Focus();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form2 fm2 = new Form2();
            fm2.Show();
        }

    }
}
