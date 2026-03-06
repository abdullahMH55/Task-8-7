using System;

namespace Task_8_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ========== PROJECT 1: Point3D ==========
            Console.WriteLine("========== PROJECT 1: Point3D ==========");
            
            // Basic usage
            Point3D P = new Point3D(10, 10, 10);
            Console.WriteLine(P.ToString());

            // Read coordinates from user
            Point3D P1 = ReadPointFromUser("P1");
            Point3D P2 = ReadPointFromUser("P2");

            // Test equality operator
            Console.WriteLine($"P1 == P2: {P1 == P2}");
            Console.WriteLine($"P1 != P2: {P1 != P2}");

            // Array sorting
            Point3D[] points = new Point3D[]
            {
                new Point3D(5, 3, 1),
                new Point3D(2, 8, 4),
                new Point3D(5, 1, 2),
                new Point3D(1, 5, 3)
            };

            foreach (var point in points)
                Console.WriteLine(point);

            Array.Sort(points);

            foreach (var point in points)
                Console.WriteLine(point);

            // Test cloning
            Point3D clonedPoint = (Point3D)P1.Clone();
            Console.WriteLine($"Cloned: {clonedPoint}");

            
            Console.WriteLine($"Add(10, 5) = {Maths.Add(10, 5)}");
            Console.WriteLine($"Subtract(10, 5) = {Maths.Subtract(10, 5)}");
            Console.WriteLine($"Multiply(10, 5) = {Maths.Multiply(10, 5)}");
            Console.WriteLine($"Divide(10, 5) = {Maths.Divide(10, 5)}");


        static Point3D ReadPointFromUser(string pointName)
        {
            Console.WriteLine($"\nEnter coordinates for {pointName}:");
            
            int x = ReadIntFromUser("X");
            int y = ReadIntFromUser("Y");
            int z = ReadIntFromUser("Z");

            return new Point3D(x, y, z);
        }

        static int ReadIntFromUser(string coordinateName)
        {
            while (true)
            {
                Console.Write($"{coordinateName}: ");
                string input = Console.ReadLine();

                // Using TryParse for validation
                if (int.TryParse(input, out int result))
                {
                    return result;
                }
                
                Console.WriteLine("Invalid input. Please enter a valid integer.");
            }
        }
    }
}
