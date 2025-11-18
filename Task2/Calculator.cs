using System;

public class Calculator
{
    // 1. Void method that prints welcome message
    public void PrintWelcome()
    {
        Console.WriteLine("Welcome to the Calculator");
    }

    // 2. Method Add() that returns addition of two numbers
    public int Add(int num1, int num2)
    {
        return num1 + num2;
    }

    // 3. Method Multiply() with optional parameter (num2 default = 1)
    public int Multiply(int num1, int num2 = 1)
    {
        return num1 * num2;
    }
}


