// using System;
//
// interface ILength
// {
//     double GetLength();
// }
//
// interface IBreadth
// {
//     double GetBreadth();
// }
//
// class Rectangle : ILength, IBreadth
// {
//     private double length;
//     private double breadth;
//
//     public Rectangle(double l, double b)
//     {
//         length = l;
//         breadth = b;
//     }
//
//     public double GetLength()
//     {
//         return length;
//     }
//
//     public double GetBreadth()
//     {
//         return breadth;
//     }
//
//     public double CalculateArea()
//     {
//         return GetLength() * GetBreadth();
//     }
// }
//
// class Program
// {
//     static void Main()
//     {
//         Rectangle rect = new Rectangle(16, 4);
//         Console.WriteLine("Area of Rectangle: " + rect.CalculateArea());
//     }
// }