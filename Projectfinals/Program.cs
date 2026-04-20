namespace Projectfinals;
    using System.Collections.Generic;
using System.Globalization;

    internal class Program
{
    static List<string> history = new List<string>();

    static void Main(string[] args)
    {
        while (true)
        {
            Console.Clear();
           
            Console.WriteLine("1. Basic Operations (+, -, *, /)");
            Console.WriteLine("2. Power (x^y)");
            Console.WriteLine("3. Square Root");
            Console.WriteLine("4. Trigonometry (sin, cos, tan)");
            Console.WriteLine("5. Logarithm (log, log10)");
            Console.WriteLine("6. View History");
            Console.WriteLine("7. Exit");
            Console.Write("Choose option: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1": BasicOperations(); break;
                case "2": Power(); break;
                case "3": SquareRoot(); break;
                case "4": Trigonometry(); break;
                case "5": Logarithm(); break;
                case "6": ShowHistory(); break;
                case "7": return;
                default:
                    Console.WriteLine("Invalid option.");
                    Pause();
                    break;
            }
        }
    }

    static double ReadNumber(string message)
    {
        while (true)
        {
            Console.Write(message);
            string? input = Console.ReadLine();

            if (double.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out double result))
                return result;

            Console.WriteLine("Invalid number. Try again (use '.' for decimals).");
        }
    }

    static void BasicOperations()
    {
        double a = ReadNumber("Enter first number: ");
        Console.Write("Enter operator (+ - * /): ");
        string? op = Console.ReadLine();

        double b = ReadNumber("Enter second number: ");

        double result;

        if (op == "+") result = a + b;
        else if (op == "-") result = a - b;
        else if (op == "*") result = a * b;
        else if (op == "/")
        {
            if (b == 0)
            {
                Console.WriteLine("Cannot divide by zero.");
                Pause();
                return;
            }
            result = a / b;
        }
        else
        {
            Console.WriteLine("Invalid operator.");
            Pause();
            return;
        }

        Console.WriteLine($"Result: {result}");
        history.Add($"{a} {op} {b} = {result}");
        Pause();
    }

    static void Power()
    {
        double a = ReadNumber("Enter base: ");
        double b = ReadNumber("Enter exponent: ");

        double result = Math.Pow(a, b);

        Console.WriteLine($"Result: {result}");
        history.Add($"{a}^{b} = {result}");
        Pause();
    }

    static void SquareRoot()
    {
        double a = ReadNumber("Enter number: ");

        if (a < 0)
        {
            Console.WriteLine("Cannot take square root of negative number.");
            Pause();
            return;
        }

        double result = Math.Sqrt(a);

        Console.WriteLine($"Result: {result}");
        history.Add($"√{a} = {result}");
        Pause();
    }

    static void Trigonometry()
    {
        double angle = ReadNumber("Enter angle (degrees): ");
        double radians = angle * Math.PI / 180;

        Console.Write("Choose function (sin / cos / tan): ");
        string? func = Console.ReadLine()?.ToLower();

        double result;

        if (func == "sin") result = Math.Sin(radians);
        else if (func == "cos") result = Math.Cos(radians);
        else if (func == "tan") result = Math.Tan(radians);
        else
        {
            Console.WriteLine("Invalid function.");
            Pause();
            return;
        }

        Console.WriteLine($"Result: {result}");
        history.Add($"{func}({angle}) = {result}");
        Pause();
    }

    static void Logarithm()
    {
        double a = ReadNumber("Enter number: ");

        if (a <= 0)
        {
            Console.WriteLine("Log undefined for zero or negative numbers.");
            Pause();
            return;
        }

        Console.Write("Choose (log / log10): ");
        string? type = Console.ReadLine()?.ToLower();

        double result;

        if (type == "log") result = Math.Log(a);
        else if (type == "log10") result = Math.Log10(a);
        else
        {
            Console.WriteLine("Invalid type.");
            Pause();
            return;
        }

        Console.WriteLine($"Result: {result}");
        history.Add($"{type}({a}) = {result}");
        Pause();
    }

    static void ShowHistory()
    {
        Console.WriteLine("=== History ===");

        if (history.Count == 0)
        {
            Console.WriteLine("No history yet.");
        }
        else
        {
            foreach (var item in history)
            {
                Console.WriteLine(item);
            }
        }

        Pause();
    }

    static void Pause()
    {
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }
}
