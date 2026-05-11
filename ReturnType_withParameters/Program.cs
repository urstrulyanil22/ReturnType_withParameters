using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReturnType_withParameters
{
    class Program
    {
        static string GetName(string name)
        {
            return name;
        }

        static void Main(string[] args)
        {
            string result = GetName("Ani Kumar");

            Console.WriteLine("My Name is: " + result);

            Console.ReadLine();
        }
    }
}