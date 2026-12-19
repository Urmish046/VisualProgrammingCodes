using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace Lab2
{
    internal class FileHandeling1
    {
        static void Main(String[] args)
        {
            /*writing into file*/
            Console.WriteLine("Enter your text here: ");
            string text = Console.ReadLine();
            string path = "C:\\Users\\DELL\\source\\repos\\Lab2\\Lab2\\bin\\Debug\\net10.0\\xyz.txt";
            //File.WriteAllText("path.txt",text);
            File.WriteAllText(path, text);

            
            string path = "C:\\Users\\DELL\\source\\repos\\Lab2\\Lab2\\bin\\Debug\\net10.0\\xyz.txt";
            string text =File.ReadAllText(path);
            Console.WriteLine(text);
            

            Console.WriteLine("Enter your text here: ");
            string text = Console.ReadLine();
            string path = "C:\\Users\\DELL\\source\\repos\\Lab2\\Lab2\\bin\\Debug\\net10.0\\task.txt";
            File.WriteAllText(path, text);

            string output = File.ReadAllText(path);
            Console.WriteLine("This is the content of the file: " + output);

            // Deleting -- contents of file || deleting the file itself
            // to delete contents just puth text = " "

            File.Delete(path);
            File.AppendAllText(path, text);

            if (File.Exists(path))
            {
                Console.WriteLine("File exists you may continue :)");
            }
            else
            {
                Console.WriteLine("File doesn't exist");
            }

        }
    }
}
