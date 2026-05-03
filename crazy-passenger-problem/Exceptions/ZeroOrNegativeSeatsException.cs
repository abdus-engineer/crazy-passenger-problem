using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace crazy_passenger_problem.Exceptions
{
    public class ZeroOrNegativeSeatsException : Exception
    {
        public ZeroOrNegativeSeatsException() { }
        public ZeroOrNegativeSeatsException(string message) : base(message) { }
        public ZeroOrNegativeSeatsException(string message, Exception innerException) : base(message, innerException) { }
    }
}
