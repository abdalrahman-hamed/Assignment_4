using Assignment_4.abstraction;
using Assignment_4.Inetrfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_4.classes
{
    public class Car : VeicleBase
    {
        public Car ( string brand ) : base ( brand ) { }

        public override void stop()
        {
            Log("car stopped ..");
        }
        public override double calculateFuelConsumption(double distance)
        {
            return base.calculateFuelConsumption(distance) * 0.9;
        }
    }
}
