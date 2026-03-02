using Assignment_4.abstraction;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_4.classes
{
    internal class Motorcycle : VeicleBase
    {
        public Motorcycle(string brand) : base(brand)
        {
        }

        public override void stop()
        {
            Log("motorcycle stopped ..");
        }
    }
}
