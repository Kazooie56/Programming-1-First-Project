using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Programming_1_First_Project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello World");
            int health = 100;
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine(health);

            //ouch
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Ouch, you got hit by a meteor or something");
            Console.ForegroundColor = ConsoleColor.Yellow;
            health -=20;

            Console.WriteLine(health);
            Console.ForegroundColor = ConsoleColor.White;
        }
    }
}
