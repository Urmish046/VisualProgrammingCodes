using System;
using System.Windows.Forms;

namespace QUESTION5
{
    public partial class Form1 : Form
    {
        int ticks = 0;          
        const int TOTAL = 50;   

        public Form1()
        {
            InitializeComponent();

            this.Opacity = 0;
            label2.Text = "Loading modules...";

            timer1.Interval = 100;
            timer1.Tick += timer1_Tick;
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            ticks++;

            // Fade-in: 0 se 1 tak
            this.Opacity = (double)ticks / TOTAL;

            // Loading messages
            if (ticks < 17)
                label2.Text = "Loading modules...";
            else if (ticks < 34)
                label2.Text = "Connecting to database...";
            else
                label2.Text = "Ready!";

            // 5 seconds ke baad
            if (ticks >= TOTAL)
            {
                timer1.Stop();

                Form2 dashboard = new Form2();
                dashboard.Show();
                this.Hide();
            }
        }
    }
}