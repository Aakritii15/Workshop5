using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Workshop5
{
    internal class Bike : Vehicles
    {
        // Implement abstract method of StartEngine
        public override void StartEngine()
        {
            Console.WriteLine("Bike engine started.");
        }

        // Implement abstract method of  StopEngine
        public override void StopEngine()
        {
            Console.WriteLine("Bike engine stopped.");
        }
    }
}
