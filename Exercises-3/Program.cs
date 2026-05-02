using System;

namespace FiveMoreExercises
{
    class Program
    {
        static void Main(string[] args)
        {
            // Bài 1: Máy tính cơ bản (+, -, *, x, /)
            Console.WriteLine("--- Exercise 1: Basic Calculator ---");
            Console.Write("Enter first number: ");
            double num1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter operation (+, -, *, x, /): ");
            char op = Console.ReadKey().KeyChar;
            Console.WriteLine();

            Console.Write("Enter second number: ");
            double num2 = Convert.ToDouble(Console.ReadLine());

            switch (op)
            {
                case '+': Console.WriteLine($"Result: {num1 + num2}"); break;
                case '-': Console.WriteLine($"Result: {num1 - num2}"); break;
                case '*':
                case 'x': Console.WriteLine($"Result: {num1 * num2}"); break;
                case '/':
                    if (num2 != 0) Console.WriteLine($"Result: {num1 / num2}");
                    else Console.WriteLine("Cannot divide by zero!");
                    break;
                default: Console.WriteLine("Invalid operation."); break;
            }

            // Bài 2: Tính giá trị hàm số x = y^2 + 2y + 1
            Console.WriteLine("\n--- Exercise 2: Function x = y^2 + 2y + 1 ---");
            for (int y = -5; y <= 5; y++)
            {
                int x = (y * y) + (2 * y) + 1;
                Console.WriteLine($"y = {y,2} -> x = {x}");
            }

            // Bài 3: Tính vận tốc km/h và miles/h
            Console.WriteLine("\n--- Exercise 3: Speed Calculator ---");
            Console.Write("Enter distance (in meters): ");
            double distance = Convert.ToDouble(Console.ReadLine());
            Console.Write("Enter time - hours: ");
            double hours = Convert.ToDouble(Console.ReadLine());
            Console.Write("Enter time - minutes: ");
            double minutes = Convert.ToDouble(Console.ReadLine());
            Console.Write("Enter time - seconds: ");
            double seconds = Convert.ToDouble(Console.ReadLine());

            // Quy đổi toàn bộ thời gian ra giờ
            double totalHours = hours + (minutes / 60.0) + (seconds / 3600.0);

            // 1 km = 1000 mét, 1 mile = 1609.34 mét
            double kmh = (distance / 1000.0) / totalHours;
            double mph = (distance / 1609.34) / totalHours;

            Console.WriteLine($"Speed in km/h: {kmh}");
            Console.WriteLine($"Speed in miles/h: {mph}");

            // Bài 4: Tính diện tích bề mặt và thể tích hình cầu
            Console.WriteLine("\n--- Exercise 4: Sphere Surface and Volume ---");
            Console.Write("Enter radius of the sphere: ");
            double radius = Convert.ToDouble(Console.ReadLine());

            // Công thức diện tích bề mặt
            double surface = 4 * Math.PI * radius * radius;

            double volume = (4.0 / 3.0) * Math.PI * Math.Pow(radius, 3);

            Console.WriteLine($"Surface Area = {surface}");
            Console.WriteLine($"Volume = {volume}");

            // Bài 5: Kiểm tra ký tự (Nguyên âm, số, hay ký tự khác)
            Console.WriteLine("\n--- Exercise 5: Check Character ---");
            Console.Write("Enter a character: ");
            char c = Console.ReadKey().KeyChar;
            Console.WriteLine();

            if (char.IsDigit(c))
            {
                Console.WriteLine("It's a digit.");
            }
           
            else if ("aeiouAEIOU".IndexOf(c) >= 0)
            {
                Console.WriteLine("It's a vowel.");
            }
            else
            {
                Console.WriteLine("It's another symbol (consonant or special character).");
            }

            Console.ReadLine();
        }
    }
}