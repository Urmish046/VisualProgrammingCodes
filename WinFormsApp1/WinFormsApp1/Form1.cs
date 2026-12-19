namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Text = label2.Name;
            textBox2.Text = label3.Name;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox1.ReadOnly = false;
            textBox2.Enabled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
           Form2 f2 = new Form2();
            f2.Show();
            this.Hide();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // jesy hi form load hota jaye without event
            textBox1.Text= "Enter Username";
            textBox2.Text = "Enter Password";
            textBox2.Enabled = false;
            textBox1.ReadOnly = true;
           // textBox2.PasswordChar = '*';
        }
    }
}
