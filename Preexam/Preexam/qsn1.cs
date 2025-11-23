using System;

abstract class Shape
{
    public abstract double GetArea(); // abstract method

    public void Display()
    {
        Console.WriteLine("This is a shape");
    }
}

class Circle : Shape
{
    public double Radius { get; set; }

    public Circle(double radius)
    {
        Radius = radius;
    }

    public override double GetArea()  // Must implement abstract method
    {
        return Math.PI * Radius * Radius;
    }
}

class Qsn1
{
    static void Qsn()
    {
        Circle c = new Circle(5);
        c.Display();
        Console.WriteLine("Area of circle: " + c.GetArea());
    }
}


class invalidexpection : Exception
{
    public invalidexpection(string messgage) : base(message)
    {
   
    }
}