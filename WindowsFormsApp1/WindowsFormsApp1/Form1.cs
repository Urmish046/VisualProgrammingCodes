using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            ShowAllRecords();
        }

        public void ShowAllRecords()
        {
            SqlConnection con = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=D:\\Documents\\database_class.mdf;Integrated Security=True;Connect Timeout=30");
            try{
                con.Open();
                MessageBox.Show("Connection established successfully.");
                string sqlquery = "select * from [Table]";
                SqlCommand command = new SqlCommand(sqlquery, con);
                SqlDataReader reader = command.ExecuteReader();
                DataTable datatable = new DataTable();
                datatable.Load(reader);       
                dataGridView1.DataSource = datatable;

            }
            catch
            {
                MessageBox.Show("Error occurred while establishing connection.");
            }
                
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=D:\\Documents\\database_class.mdf;Integrated Security=True;Connect Timeout=30");
            try
            {
                con.Open();
                MessageBox.Show("Connection established successfully.");
                string name = textBox1.Text;
                int age = int.Parse(textBox2.Text);
                string disease = textBox3.Text;
                int id = int.Parse(textBox4.Text);
                string sqlquery = "insert into [Table] (Name, Age, Disease, Id) values ('" + name + "', " + age + ", '" + disease + "', " + id + ")";
                SqlCommand command = new SqlCommand(sqlquery, con);
                int result = command.ExecuteNonQuery();
                if (result > 0)
                {
                    MessageBox.Show("Record inserted successfully.");
                    ShowAllRecords();
                }
                else
                {
                    MessageBox.Show("Error occurred while inserting record.");
                }
            }
            catch(SqlException)
            {
                MessageBox.Show("Error occurred while establishing connection.");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=D:\\Documents\\database_class.mdf;Integrated Security=True;Connect Timeout=30");
            try
            {
                con.Open();
                MessageBox.Show("Connection established successfully.");
                string name = textBox1.Text;
                int age = int.Parse(textBox2.Text);
                string disease = textBox3.Text;
                int id = int.Parse(textBox4.Text);
                string sqlquery = "update [Table] set Name = '" + name + "', Age = " + age + ", Disease = '" + disease + "' where Id = " + id;
                SqlCommand command = new SqlCommand(sqlquery, con);
                int result = command.ExecuteNonQuery();
                if (result > 0)
                {
                    MessageBox.Show("Record updated successfully.");
                    ShowAllRecords();
                }
                else
                {
                    MessageBox.Show("Error occurred while updating record.");
                }
            }
            catch (SqlException)
            {
                MessageBox.Show("Error occurred while establishing connection.");
            }
        }


    }
}
