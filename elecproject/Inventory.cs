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
    public partial class Inventory : Form
    {
        public Inventory()
        {
            InitializeComponent();
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\Dell\Documents\inventorydb.mdf;Integrated Security=True;Connect Timeout=30;User Instance=True");
            con.Open();
            var SqlQuery = "";
            SqlQuery = @"UPDATE invtab SET [ProductName]='" + textBox5.Text + "',[CustomerName]='" + textBox4.Text + "',[Price]='" + textBox7.Text + "',[Quantity]='"+textBox8.Text+"'WHERE[ProductID]='" + textBox6.Text + "'";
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
            SqlQuery = @"DELETE FROM invtab WHERE[ProductID]='" + textBox6.Text + "'";
            SqlCommand cnn = new SqlCommand(SqlQuery, con);
            cnn.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Recorded deleted successfully", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            showData();
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\Dell\Documents\inventorydb.mdf;Integrated Security=True;Connect Timeout=30;User Instance=True");
            con.Open();
            var SqlQuery = "";
            SqlQuery = @"INSERT INTO invtab([ProductID],[ProductName],[CustomerName],[Price],[Quantity],[Date])
VALUES('" + textBox6.Text + "','" + textBox5.Text + "','" + textBox4.Text + "','" + textBox7.Text + "','" + textBox8.Text + "','" + dateTimePicker1.Value.ToString("MM/dd/yyyy") + "')";

            SqlCommand cnn = new SqlCommand(SqlQuery, con);
            cnn.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Recorded added successfully", "Add", MessageBoxButtons.OK, MessageBoxIcon.Information);
            showData();
        }
        public void showData()
        {
            SqlConnection con = new SqlConnection(@"Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\Dell\Documents\inventorydb.mdf;Integrated Security=True;Connect Timeout=30;User Instance=True");
            SqlDataAdapter db = new SqlDataAdapter("SELECT*FROM invtab", con);
            DataTable table = new DataTable();
            con.Open();

            db.Fill(table);
            con.Close();

            dataGridView1.Rows.Clear();
            foreach (DataRow item in table.Rows)
            {
                int n = dataGridView1.Rows.Add();
                dataGridView1.Rows[n].Cells["pid"].Value = item["ProductID"].ToString();
                dataGridView1.Rows[n].Cells["pname"].Value = item["ProductName"].ToString();
                dataGridView1.Rows[n].Cells["cname"].Value = item["CustomerName"].ToString();
                dataGridView1.Rows[n].Cells["cquantity"].Value = item["Quantity"].ToString();
                dataGridView1.Rows[n].Cells["cprice"].Value = item["Price"].ToString();
                dataGridView1.Rows[n].Cells["cdate"].Value = Convert.ToDateTime(item["Date"].ToString()).ToString("dd/MM/yyyy");
            }
            if (dataGridView1.Rows.Count > 0)
            {
                label12.Text = dataGridView1.Rows.Count.ToString();
                label14.Text = dataGridView1.Rows.Count.ToString();
                float totalQuantity = 0;
                for (int i = 0; i < dataGridView1.Rows.Count; ++i)
                {
                    totalQuantity += float.Parse(dataGridView1.Rows[i].Cells["cquantity"].Value.ToString());
                    label16.Text = totalQuantity.ToString();
                }
            }
            else
            {
                label12.Text = "0";
                label14.Text = "0";

            }

            


        }

        private void Inventory_Load(object sender, EventArgs e)
        {
            showData();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            textBox6.Text = string.Empty;
            textBox5.Text = string.Empty;
            textBox4.Text = string.Empty;
            textBox7.Text = string.Empty;
            textBox8.Text = string.Empty;
           
            textBox6.Focus();
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form2 fm2 = new Form2();
            fm2.Show();
        }
    }
}

