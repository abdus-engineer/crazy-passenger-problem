using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace crazy_passenger_problem.Exceptions
{
    public class InvalidSeatIndex: Exception
    {
        public InvalidSeatIndex() { }
        public InvalidSeatIndex(string message) : base(message) { }
        public InvalidSeatIndex(string message, Exception innerException) : base(message, innerException) { }
    }
}
