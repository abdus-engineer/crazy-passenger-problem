using crazy_passenger_problem.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace crazy_passenger_problem
{
    public class Aeroplane
    {
        /// <summary>
        /// Array of Seats. Index is the Seat Number, Value is the Passenger Number. 
        /// Ex: _Seats[1] = 10 Means, 11th Passenger is assigned at Seat Number 2.
        /// </summary>
        private int[] _Seats;

        //Seating Capacity of the Aeroplane
        private int _Capacity;

        //Assigned -1 for available seat. 
        private const int _FreeSeat = -1;

        private readonly Random random;

        public Aeroplane(int capacity)
        {
            if (capacity <= 0)
                throw new ZeroOrNegativeSeatsException("Capacity must be positive and greater than 0.");
                        
            random = new Random();

            _Seats = new int[capacity];
            _Capacity = capacity;

            //Assinging 
            for (int i = 0; i < _Seats.Length; i++)
                _Seats[i] = _FreeSeat;

        }
        /// <summary>
        /// Method to Assgin Seats to each passenger
        /// </summary>        
        /// <returns>Seating Configuration of all passengers</returns>
        public int[] ProcessBoarding(int crazyPassengerSeatIndex)
        {
            if(crazyPassengerSeatIndex < 0 || crazyPassengerSeatIndex >= _Capacity)
                throw new InvalidSeatIndex($"Seat index has to be within a range of 0 and {_Capacity}.");


            _Seats[crazyPassengerSeatIndex] = 0;

            Console.WriteLine($"Creazy Passenger seated at Seat Number: {crazyPassengerSeatIndex}");
            
            for (int i = 1; i < _Seats.Length; i++)
            {
                if (_Seats[i] == _FreeSeat)
                {
                    _Seats[i] = i;
                }                    
                else
                {
                    int nextAvailableRandomSeat = GetRandomlyAvailableSeat();
                    _Seats[nextAvailableRandomSeat] = i;
                }
            }
            return _Seats;
        }

        public int GetLastPassengerSeatIndex()
        {
            for (int i = 0; i < _Seats.Length; i++)
            {
                if (_Seats[i] == _Capacity - 1)
                {
                    Console.WriteLine($"Last Passenger seated at Seat Number: {i}");
                    return i;
                }                    
            }
            throw new PassengerOverflowException("Last Passenger is not Seated.");
        }

        /// <summary>
        /// Visual Representation of the Seats by Passender Number.
        /// Used of Debug/Testing purpose. 
        /// </summary>
        public void PrintSeats()
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Current Seat Situation");
            for (int i = 0; i < _Seats.Length; i++)
            {
                if (_Seats[i] != _FreeSeat) Console.ForegroundColor = ConsoleColor.Red;
                else Console.ForegroundColor = ConsoleColor.Green;

                Console.WriteLine($"Seat #{i}: Passenger #{_Seats[i]}");
            }
            Console.ReadKey();
        }

        /// <summary>
        /// Returns an Index of randomly available seat. 
        /// </summary>
        /// <returns></returns>
        private int GetRandomlyAvailableSeat()
        {
            List<int> availableSeats = new List<int>();

            for (int i = 0; i < _Seats.Length; i++)
            {
                if (_Seats[i] == _FreeSeat)
                    availableSeats.Add(i);
            }
            if(availableSeats.Count == 0)
                throw new PassengerOverflowException("No available Seat to assign, total passenger count is more than seat count.");

            
            int availableSeatIndex = random.Next(0, availableSeats.Count);

            if (availableSeatIndex < 0 || availableSeatIndex >= _Capacity)
                throw new InvalidSeatIndex($"Seat index has to be within a range of 0 and {_Capacity}.");


            return availableSeats[availableSeatIndex];
        }

    }
}
