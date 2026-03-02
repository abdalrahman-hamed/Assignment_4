using Assignment_4.classes;
using Assignment_4.Inetrfaces;
using System.Net.Http.Headers;

Car car = new Car("toyota");
Motorcycle bike = new Motorcycle("honda");
car.strat();
car.stop();
Console.WriteLine($"car fuel : {car.calculateFuelConsumption(100)}");
Console.WriteLine("_____________________________________________________________");
bike.strat();
bike.stop();
Console.WriteLine($"motorcycle fuel : {bike.calculateFuelConsumption(100)}");
