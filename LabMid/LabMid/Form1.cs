
using System;
using System.Linq;
using System.Windows.Forms;

namespace LabMid
{
    public partial class Form1 : Form
    {
        int attempts = 3;
        string card = "123456";
        string pin = "1234";
        double balance = 25000;

        public Form1()
        {
            InitializeComponent();

            button1.Click += button1_Click;
            button2.Click += button2_Click;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;

            textBox2.PasswordChar = '*';
            label1.Text = "Attempts left: 3";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "")
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            if (textBox2.Text.Length != 4 ||
                !textBox2.Text.All(char.IsDigit))
            {
                MessageBox.Show("PIN must be exactly 4 digits.");
                return;
            }

            if (attempts == 0)
            {
                MessageBox.Show("Card blocked.");
                return;
            }

            if (textBox1.Text != card)
            {
                MessageBox.Show("Invalid card number.");
                return;
            }

            if (textBox2.Text == pin)
            {
                Form2 f = new Form2(balance);
                f.Show();
                this.Hide();
            }
            else
            {
                attempts--;
                label1.Text = "Attempts left: " + attempts;

                if (attempts == 0)
                {
                    label1.Text = "Card blocked";
                    textBox2.Enabled = false;
                    button1.Enabled = false;
                    MessageBox.Show("Your card is blocked.");
                }
                else
                {
                    MessageBox.Show("Wrong PIN.");
                }
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
                textBox2.PasswordChar = '\0';
            else
                textBox2.PasswordChar = '*';
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            checkBox1.Checked = false;
            textBox1.Focus();
        }
    }
}
