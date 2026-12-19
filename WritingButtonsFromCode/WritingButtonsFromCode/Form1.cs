using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WritingButtonsFromCode
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button15_Click(object sender, EventArgs e)
        {
            textBox1.Text = "3";

        }

        private void button23_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox1.Text = "3 +";
        }

        private void button16_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox1.Text = "3 + 6";
        }

        private void button20_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "3 + 6")
            {
                textBox1.Clear();
                textBox1.Text = "3 + 6 = 9";    
            }
            else
            {
                textBox1.Clear();
                textBox1.Text = "8 - 4 = 4";

            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox1.Text = "8";
        }

        private void button22_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox1.Text = "8 -";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox1.Text = "8 - 4";
        }
    }
}
