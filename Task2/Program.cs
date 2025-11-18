using System;

class Program
{
    static void Main(string[] args)
    {
        // Creating object
        Calculator calc = new Calculator();

        // Calling PrintWelcome()
        calc.PrintWelcome();

        // Calling Add method
        int sum = calc.Add(5, 10);
        Console.WriteLine("Addition: " + sum);

        // Calling Multiply method with both parameters
        int mul1 = calc.Multiply(4, 3);
        Console.WriteLine("Multiplication (4 * 3): " + mul1);

        // Calling Multiply method with only one parameter (num2 = default 1)
        int mul2 = calc.Multiply(7);
        Console.WriteLine("Multiplication with default value (7 * 1): " + mul2);
    }
}

