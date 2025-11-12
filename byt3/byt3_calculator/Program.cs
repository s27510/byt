using System;
using byt3_calculator;

class Program
{
    static void Main()
    {
        Calculator calc1 = new Calculator(10, 5, '+');
        Console.WriteLine("10 + 5 = " + calc1.Calculate());

        Calculator calc2 = new Calculator(10, 5, '-');
        Console.WriteLine("10 - 5 = " + calc2.Calculate());

        Calculator calc3 = new Calculator(10, 5, '*');
        Console.WriteLine("10 * 5 = " + calc3.Calculate());

        Calculator calc4 = new Calculator(10, 5, '/');
        Console.WriteLine("10 / 5 = " + calc4.Calculate());
    }
}