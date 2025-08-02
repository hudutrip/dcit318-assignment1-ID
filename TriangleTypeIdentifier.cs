using System;

class TriangleTypeIdentifier
{
    static void Main(string[] args)
    {
        Console.WriteLine("Triangle Type Identifier");
        Console.Write("Enter first side length: ");
        double side1 = GetValidSide();

        Console.Write("Enter second side length: ");
        double side2 = GetValidSide();

        Console.Write("Enter third side length: ");
        double side3 = GetValidSide();

        if (IsValidTriangle(side1, side2, side3))
        {
            string triangleType;

            if (side1 == side2 && side2 == side3)
                triangleType = "Equilateral";
            else if (side1 == side2 || side2 == side3 || side1 == side3)
                triangleType = "Isosceles";
            else
                triangleType = "Scalene";

            Console.WriteLine($"Triangle Type: {triangleType}");
        }
        else
        {
            Console.WriteLine("Error: These side lengths cannot form a triangle.");
        }

        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }

    static double GetValidSide()
    {
        while (true)
        {
            if (double.TryParse(Console.ReadLine(), out double side) && side > 0)
                return side;
            Console.Write("Error: Please enter a valid positive number: ");
        }
    }

    static bool IsValidTriangle(double a, double b, double c)
    {
        return (a + b > c) && (b + c > a) && (a + c > b);
    }
}