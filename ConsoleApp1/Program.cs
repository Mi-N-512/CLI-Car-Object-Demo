// See https://aka.ms/new-console-template for more information
using System;
using System.Security.AccessControl;

class Program
{
    static void Main(string[] args)
    {
        Car car = new Car("Audi","R8","Red",13350);
        car.driveCar();
    }
}
