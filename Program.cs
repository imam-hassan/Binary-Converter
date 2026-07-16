using System;
using System.Globalization;


public class BinaryConverter
{
    public static void Bin()
    {
    string Bin = ""; 
    int number;
    while (true)
    {
    Console.Write("Enter a number: ");
    string input = Console.ReadLine()!;
    if (int.TryParse(input, out number))
    {
        break;
    }
    Console.WriteLine("That's not a valid integer. Try again.");
    }
    Console.WriteLine($"Your number is {number}");
    if (number == 0 )
        {
            Console.WriteLine(0);
            return;
        } 
    if (number == 1)
        {
            Console.WriteLine(1);
            return;
        }
    while (number > 0)
        {
            int digit = number % 2;
            Bin = digit.ToString() + Bin;
           
            number /=2;
             
        } 
        Console.WriteLine(Bin);
    }
}

class Program
{
    static void Main()
    {
        BinaryConverter.Bin();
    }
}