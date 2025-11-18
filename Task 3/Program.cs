using System;

class Program
{
    static void Main(string[] args)
    {
        // Create object
        ParameterDemo demo = new ParameterDemo();

        // 1. Calling Increase(ref int number)
        int value = 15;
        demo.Increase(ref value);
        Console.WriteLine("After Increase: " + value);

        // 2. Calling GetFullName(out string fullname)
        demo.GetFullName(out string myFullName);
        Console.WriteLine("Full Name: " + myFullName);

        // 3. Calling SumAll(params int[] numbers)
        int total = demo.SumAll(5, 10, 15, 20);
        Console.WriteLine("Sum of all numbers: " + total);
    }
}

