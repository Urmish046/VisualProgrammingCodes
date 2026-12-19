
using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace Assignment4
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

        private void button1_Click(object sender, EventArgs e)
        {
            string projectName = textBox1.Text.Trim();

            if (string.IsNullOrWhiteSpace(projectName))
            {
                MessageBox.Show("Please enter project name!");
                return;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(
                projectName, @"^[a-zA-Z0-9_-]+$"))
            {
                MessageBox.Show("Enter a valid project name.");
                return;
            }

            string projectPath = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.Desktop),
                projectName);

            try
            {
                label3.Text = "Generating Project...";

                Directory.CreateDirectory(projectPath);

                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = "dotnet",
                    Arguments = "new mvc",
                    WorkingDirectory = projectPath,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                };

                using (Process process = Process.Start(startInfo))
                {
                    string output = process.StandardOutput.ReadToEnd();
                    string error = process.StandardError.ReadToEnd();

                    process.WaitForExit();

                    if (process.ExitCode != 0)
                    {
                        throw new Exception(error);
                    }
                }

                CreateMvcFiles(projectPath);

                label3.Text = "Project Created Successfully!";

                MessageBox.Show(
                    "ASP.NET Core MVC Application Created Successfully!\n\n" +
                    "Location: " + projectPath,
                    "Success");
            }
            catch (Exception ex)
            {
                label3.Text = "Generation Failed!";
                MessageBox.Show(ex.Message, "Error");
            }
        }

        private void CreateMvcFiles(string path)
        {
            // Create Custom Controller
            string controllerPath = Path.Combine(
                path, "Controllers", "HomeController.cs");

            string controllerCode = @"
using Microsoft.AspNetCore.Mvc;

namespace Assignment4.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.Message = ""Welcome to ASP.NET Core MVC Application!"";
            return View();
        }

        public IActionResult About()
        {
            ViewBag.Message = ""Welcome to About Page!"";
            return View();
        }

        public IActionResult Contact()
        {
            ViewBag.Message = ""Welcome to Contact Page!"";
            return View();
        }
    }
}";

            File.WriteAllText(controllerPath, controllerCode);

            // Create Home Views Folder
            string viewPath = Path.Combine(path, "Views", "Home");

            Directory.CreateDirectory(viewPath);

            // Home Page
            File.WriteAllText(
                Path.Combine(viewPath, "Index.cshtml"),
                @"<h1>Welcome to ASP.NET Core MVC Application!</h1>
                  <a href='/Home/About'>About</a>
                  <br/>
                  <a href='/Home/Contact'>Contact</a>");

            // About Page
            File.WriteAllText(
                Path.Combine(viewPath, "About.cshtml"),
                @"<h1>Welcome to About Page!</h1>
                  <p>This is About page.</p>
                  <a href='/'>Home</a>");

            // Contact Page
            File.WriteAllText(
                Path.Combine(viewPath, "Contact.cshtml"),
                @"<h1>Welcome to Contact Page!</h1>
                  <p>Contact us at info@example.com</p>
                  <a href='/'>Home</a>");
        }
    }
}
