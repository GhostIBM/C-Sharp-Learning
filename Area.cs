using System;

namespace Area
{
    public class Program
    {
        public static void Run(string[] args)
        {
            Console.WriteLine("Choose a shape to calculate the area (Enter the number):");
            Console.WriteLine("1. Rectangle");
            Console.WriteLine("2. Circle");
            Console.WriteLine("3. Triangle");
            int choice = Convert.ToInt32(Console.ReadLine());

            double HandleCaseOne()
            {
                Console.WriteLine("Enter the length and width of the rectangle (press enter after each):");
                return CalculateArea(
                    Convert.ToDouble(Console.ReadLine()),
                    Convert.ToDouble(Console.ReadLine())
                );
            }

            double HandleCaseTwo()
            {
                Console.WriteLine("Enter the radius of the circle:");
                return CalculateArea(Convert.ToDouble(Console.ReadLine()));
            }

            double HandleCaseThree()
            {
                Console.WriteLine("Enter the base length and height of the triangle (press enter after each):");
                return CalculateArea(
                    Convert.ToDouble(Console.ReadLine()),
                    Convert.ToDouble(Console.ReadLine()),
                    true
                );
            }


            double result = choice switch
            {
                1 => HandleCaseOne(),
                2 => HandleCaseTwo(),
                3 => HandleCaseThree(),
                _ => throw new ArgumentException("Invalid choice.")
            };

            Console.WriteLine($"The area of {choice} is: {result}");

            Console.Write("Do you want to calculate another area? (y/n): ");
            string continueChoice = Console.ReadLine() ?? "n";
            if (continueChoice.ToLower() == "y")
            {
                Run(args); // Restart the process
            }
            else
            {
                Console.WriteLine("Thank you for using the area calculator!");
            }
        }

        public static double CalculateArea(double length, double width)
        {
            return length * width;
        }

        public static double CalculateArea(double radius)
        {
            return Math.PI * radius * radius;
        }

        public static double CalculateArea(double baseLength, double height, bool isTriangle)
        {
            if (isTriangle)
            {
                return 0.5 * baseLength * height;
            }
            else
            {
                throw new ArgumentException("Invalid parameters for area calculation.");
            }
        }
    }
}