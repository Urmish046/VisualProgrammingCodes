using System;
using System.Windows.Forms;

namespace LabMid
{
    public partial class Form2 : Form
    {
        double balance;

        public Form2()
        {
            InitializeComponent();
            this.FormClosed += Form2_FormClosed;
        }

        public Form2(double amount) : this()
        {
            balance = amount;

            label1.Text = "Welcome";
            label2.Text = "Current Balance: Rs. " + balance.ToString("N2");
            label3.Text = "Login Date & Time: " + DateTime.Now.ToString("dd-MMM-yyyy hh:mm:ss tt");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form2_FormClosed(object sender, FormClosedEventArgs e)
        {
            foreach (Form f in Application.OpenForms)
            {
                if (f is Form1)
                {
                    f.Show();
                    break;
                }
            }
        }
    }
}