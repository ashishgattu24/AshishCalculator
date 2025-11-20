// Online C# Editor for free
// Write, Edit and Run your C# code using C# Online Compiler

using System;

public class HelloWorld
{
    static void Main(string[] args)
    {
        Console.Write("Enter the text:");
        double Ashish =Convert.ToDouble(Console.ReadLine());
        double a = Ashish.Length;
        Console.WriteLine("Lenght of text:" + a);
        Console.WriteLine("Upper Case of text:" + Ashish.ToUpper());
        Console.WriteLine("Lower Case of text:" + Ashish.ToLower());
        Console.ReadLine();
    }
}