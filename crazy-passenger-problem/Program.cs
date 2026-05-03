using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace crazy_passenger_problem
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Random _random = new Random();

            
            int capacity = 100;
            decimal numberOfRuns = 10000;
            decimal lastPassengerSeatedAtDesiredSeatCount = 0;

            for (int i = 0; i < numberOfRuns; i++)
            {
                Console.WriteLine($"#######--------Processing Run: {i}---------#######");
                Aeroplane aeroplane = new Aeroplane(capacity);
                
                int crazyPassenger = _random.Next(0, capacity);
                aeroplane.ProcessBoarding(crazyPassenger);


                int lastPassengerIndex = aeroplane.GetLastPassengerSeatIndex();
                if (lastPassengerIndex == capacity - 1)
                    lastPassengerSeatedAtDesiredSeatCount++;

                
            }

            decimal probability = (lastPassengerSeatedAtDesiredSeatCount / numberOfRuns) ;
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"Probability = {probability.ToString("P2")} based on {numberOfRuns.ToString("N0")} Runs");
            Console.ForegroundColor = ConsoleColor.White;
        }

    }
}
