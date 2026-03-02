using Assignment_4.Inetrfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_4.abstraction
{
    public abstract class VeicleBase : IVehicle
    {
        public  string Brand { get; set; }
        public VeicleBase(string brand)
        {
           Brand = brand;
        }
        public void Log(string message)
        {
            Console.WriteLine($"{Brand} : {message}");
        }
        public virtual double calculateFuelConsumption(double distance)
        {
           return distance*0.1;
        }

        public abstract void stop();

        public virtual void strat()
        {
            Log("Vehicle started ..");
        }
    }
}
