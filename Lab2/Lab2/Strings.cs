//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace Lab2
//{
//    internal class Strings
//    {
//        static void Main(String[] args)
//        {
//            String s1 = "This is my path of file D:\\Documents\\6th Sem Data";
//            String s2 = @"This is my path of D:\Documents\6th Sem Data";
//            Console.WriteLine(s1);
//            Console.WriteLine(s2);

//            //important

//            String str = "This string has 5 words.";
//            //int startPosition = str.IndexOf(" ") + 1;
//            //string word = str.Substring(startPosition,str.IndexOf(" ",startPosition)-startPosition);

//            int startPosition = str.IndexOf("5 ") + 2;
//            string word = str.Substring(startPosition, str.IndexOf(".", startPosition) - startPosition);
//            // 5, (0,5)-5
//            Console.WriteLine(word);

//        }
//    }
//}
