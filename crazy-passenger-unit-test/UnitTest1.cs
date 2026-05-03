using crazy_passenger_problem;
using crazy_passenger_problem.Exceptions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace crazy_passenger_unit_test
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void LastPassengerAtLastSeat()
        {
            Aeroplane aeroplane = new Aeroplane(100);
            aeroplane.ProcessBoarding(0);

            Assert.IsTrue(aeroplane.GetLastPassengerSeatIndex() == 99);
        }

        [TestMethod]
        public void LastPassengerAtZeroOrLastLocation()
        {
            Aeroplane aeroplane = new Aeroplane(100);
            Random random = new Random();
            int crazy = random.Next(0,100);

            aeroplane.ProcessBoarding(crazy);

            Assert.IsTrue(aeroplane.GetLastPassengerSeatIndex() == 0 || aeroplane.GetLastPassengerSeatIndex() == 99);
        }

        [TestMethod]
        [ExpectedException(typeof(ZeroOrNegativeSeatsException))]
        public void InvalidCapacityTest()
        {
            Aeroplane aeroplane = new Aeroplane(0);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidSeatIndex))]
        public void InvalidCrazySeat()
        {
            Aeroplane aeroplane = new Aeroplane(100);
            aeroplane.ProcessBoarding(100);
        }
    }
}
