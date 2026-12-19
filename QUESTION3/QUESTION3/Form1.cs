using System;
using System.IO;
using System.Windows.Forms;

namespace QUESTION3
{
    public partial class Form1 : Form
    {
        bool unsavedChanges = false;
        SaveFileDialog saveFileDialog1 = new SaveFileDialog();
        OpenFileDialog openFileDialog1 = new OpenFileDialog();

        public Form1()
        {
            InitializeComponent();

            saveFileDialog1.Filter = "Text files (*.txt)|*.txt";
            saveFileDialog1.Title = "Save Tasks";
            openFileDialog1.Filter = "Text files (*.txt)|*.txt";
            openFileDialog1.Title = "Load Tasks";

            button1.Click += button1_Click;   // Add
            button2.Click += button2_Click;   // Remove
            button3.Click += button3_Click;   // Save
            button4.Click += button4_Click;   // Load

            UpdateCount();
        }

        private void UpdateCount()
        {
            label2.Text = "Total Tasks: " + listBox1.Items.Count;
        }

        // Add
        private void button1_Click(object sender, EventArgs e)
        {
            string task = textBox1.Text.Trim();

            if (task == "")
            {
                MessageBox.Show("Please type a task first.");
                textBox1.Focus();
                return;
            }

            listBox1.Items.Add(task);
            textBox1.Clear();
            textBox1.Focus();
            unsavedChanges = true;
            UpdateCount();
        }

        // Remove
        private void button2_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a task to remove.");
                return;
            }

            listBox1.Items.RemoveAt(listBox1.SelectedIndex);
            unsavedChanges = true;
            UpdateCount();
        }

        // Save: returns true if saved, false if cancelled or failed
        private bool SaveTasks()
        {
            if (saveFileDialog1.ShowDialog() != DialogResult.OK)
                return false;

            try
            {
                string[] tasks = new string[listBox1.Items.Count];
                for (int i = 0; i < listBox1.Items.Count; i++)
                    tasks[i] = listBox1.Items[i].ToString();

                File.WriteAllLines(saveFileDialog1.FileName, tasks);
                unsavedChanges = false;
                MessageBox.Show("Tasks saved successfully.");
                return true;
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Access denied. Choose another folder or file.");
            }
            catch (IOException ex)
            {
                MessageBox.Show("File error: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save the file: " + ex.Message);
            }
            return false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SaveTasks();
        }

        // Load
        private void button4_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                string[] tasks = File.ReadAllLines(openFileDialog1.FileName);

                listBox1.Items.Clear();
                foreach (string t in tasks)
                {
                    if (t.Trim() != "")
                        listBox1.Items.Add(t);
                }

                unsavedChanges = false;
                UpdateCount();
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show("File not found.");
            }
        }
    }
}