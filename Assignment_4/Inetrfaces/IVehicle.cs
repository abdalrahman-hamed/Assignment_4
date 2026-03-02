using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_4.Inetrfaces
{
    public interface IVehicle
    {
        public void strat();
        public void stop();
        public double calculateFuelConsumption(double distance);
    }
}
