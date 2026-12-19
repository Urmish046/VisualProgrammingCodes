using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] tools = { "Visual Studio", "Visual Studio Code", "SQL Server Management Studio", "Azure Data Studio" };
            var list = from t in tools
                       select t;
            StringBuilder sb = new StringBuilder();
            foreach(string s in list)
            {
                sb.Append(s + Environment.NewLine);
                //query syNtax --> linq code plus execution
            }
            Console.WriteLine(sb.ToString(),"Tools");

        }
    }
}
