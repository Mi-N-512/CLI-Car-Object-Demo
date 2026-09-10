using System;

class Car
{
    //vars
    private string brand;
    private string model;
    private string colour;
    private int milage;

    //constructor
    public Car(string brand, string model, string colour, int milage)
    {
        this.brand = brand;
        this.model = model;
        this.colour = colour;
        this.milage = milage;
    }

    //methods
    public void driveCar()
    {
        Console.WriteLine("The car is driving");
    }

}
