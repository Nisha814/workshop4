using System;

public class ParameterDemo
{
    // 1. ref parameter method: increases number by 10
    public void Increase(ref int number)
    {
        number = number + 10;
    }

    // 2. out parameter method: assigns full name
    public void GetFullName(out string fullname)
    {
        fullname = "Nisha Subedi";   // your full name here
    }

    // 3. params method: sum of all numbers
    public int SumAll(params int[] numbers)
    {
        int sum = 0;
        foreach (int n in numbers)
        {
            sum += n;
        }
        return sum;
    }
}

