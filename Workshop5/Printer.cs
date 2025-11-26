using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Workshop5
{
    internal class Printer
    {
        public void Print(string message)
        {
            Console.WriteLine("Message: " + message);
        }

        // Print the integer number
        public void Print(int number)
        {
            Console.WriteLine("Number: " + number);
        }

        //  Print the message multiple times
        public void Print(string message, int count)
        {
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"[{i + 1}] {message}");
            }
        }
    }
}
