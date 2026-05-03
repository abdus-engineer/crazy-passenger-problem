using System;

namespace crazy_passenger_problem.Exceptions
{
    public class PassengerOverflowException : Exception
    {
        public PassengerOverflowException() : base() { }

        public PassengerOverflowException(string message) : base(message) { }

        public PassengerOverflowException(string message, Exception innerException) : base(message, innerException) { }

    }
}
