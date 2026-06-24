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
    public partial class User : Form
    {
        public User()
        {
            InitializeComponent();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\Dell\Documents\inventorydb.mdf;Integrated Security=True;Connect Timeout=30;User Instance=True");
            con.Open();
            var SqlQuery = "";
            SqlQuery = @"INSERT INTO usertab([UserID],[Name],[Phone],[Age],[Position])
VALUES('" + textBox6.Text + "','" + textBox5.Text + "','" + textBox4.Text + "','" + textBox7.Text + "','"+textBox8.Text+"')";
            SqlCommand cnn = new SqlCommand(SqlQuery, con);
            cnn.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Recorded added successfully", "Add", MessageBoxButtons.OK, MessageBoxIcon.Information);
            showData();
        }
        public void showData()
        {
            SqlConnection con = new SqlConnection(@"Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\Dell\Documents\inventorydb.mdf;Integrated Security=True;Connect Timeout=30;User Instance=True");
            SqlDataAdapter db = new SqlDataAdapter("SELECT*FROM usertab", con);
            DataTable table = new DataTable();
            con.Open();

            db.Fill(table);
            con.Close();

            dataGridView1.Rows.Clear();
            foreach (DataRow item in table.Rows)
            {
                int n = dataGridView1.Rows.Add();
                dataGridView1.Rows[n].Cells["uid"].Value = item["UserID"].ToString();
                dataGridView1.Rows[n].Cells["uname"].Value = item["Name"].ToString();
                dataGridView1.Rows[n].Cells["uphone"].Value = item["Phone"].ToString();
                dataGridView1.Rows[n].Cells["uage"].Value = item["Age"].ToString();
                dataGridView1.Rows[n].Cells["uposition"].Value = item["Position"].ToString();

            }
        }

        private void User_Load(object sender, EventArgs e)
        {
            showData();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\Dell\Documents\inventorydb.mdf;Integrated Security=True;Connect Timeout=30;User Instance=True");
            con.Open();
            var SqlQuery = "";
            SqlQuery = @"UPDATE usertab SET [Name]='" + textBox5.Text + "',[Phone]='" + textBox4.Text + "',[Age]='" + textBox7.Text + "',[Position]='"+textBox8.Text+"'WHERE[UserID]='" + textBox6.Text + "'";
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
            SqlQuery = @"DELETE FROM usertab WHERE[UserID]='" + textBox6.Text + "'";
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
            textBox8.Text = string.Empty;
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
