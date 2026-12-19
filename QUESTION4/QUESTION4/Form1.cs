using System;
using System.Windows.Forms;

namespace QUESTION4
{
    public partial class Form1 : Form
    {
        string homePage = "https://www.google.com";

        public Form1()
        {
            InitializeComponent();

            webBrowser1.ScriptErrorsSuppressed = true;
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;

            button1.Click += button1_Click;   // Go
            button2.Click += button2_Click;   // Home
            button3.Click += button3_Click;   // Add to Favorites
            button4.Click += button4_Click;   // Clear History

            listBox1.DoubleClick += listBox1_DoubleClick;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            webBrowser1.DocumentCompleted += webBrowser1_DocumentCompleted;
            this.Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = "Web Browser";
            GoTo(homePage);
        }

        private void GoTo(string url)
        {
            url = url.Trim();

            if (url == "")
            {
                MessageBox.Show("Please enter a URL.");
                return;
            }

            if (!url.StartsWith("http://") && !url.StartsWith("https://"))
                url = "https://" + url;

            try
            {
                webBrowser1.Navigate(url);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not open the page: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            GoTo(textBox1.Text);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            GoTo(homePage);
        }

        private void webBrowser1_DocumentCompleted(object sender, WebBrowserDocumentCompletedEventArgs e)
        {
            if (e.Url != webBrowser1.Url)
                return;

            string url = webBrowser1.Url.ToString();

            textBox1.Text = url;
            listBox1.Items.Add(url);

            if (webBrowser1.DocumentTitle != "")
                this.Text = webBrowser1.DocumentTitle;
            else
                this.Text = "Web Browser";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (webBrowser1.Url == null)
            {
                MessageBox.Show("No page is open.");
                return;
            }

            string url = webBrowser1.Url.ToString();

            if (comboBox1.Items.Contains(url))
            {
                MessageBox.Show("This page is already in Favorites.");
                return;
            }

            comboBox1.Items.Add(url);
            MessageBox.Show("Added to Favorites.");
        }

        private void listBox1_DoubleClick(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null)
                return;

            GoTo(listBox1.SelectedItem.ToString());
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
                return;

            GoTo(comboBox1.SelectedItem.ToString());
        }

        private void button4_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Do you want to clear the history?",
                "Clear History",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
                listBox1.Items.Clear();
        }
    }
}