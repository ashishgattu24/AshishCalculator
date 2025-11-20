using System;
using System.Numerics; // Required for the Complex type
class Ashish
{
    static void Main(string[] args)
    {
        //Calculator 
        Console.Write("Enter a:");
        int a = Convert.ToInt32(Console.ReadLine());
        Console.Write("Enter b:");
        int b = Convert.ToInt32(Console.ReadLine());
        int A = a;
        int B = b;
        int AA = A;
        int BB = B;

        Console.WriteLine("Addition:" + (a+b));
        Console.WriteLine("Subtraction:" + (a-b));
        Console.WriteLine("Mutiplication:" + (a*b));
        { 
        if (b!= 0)
         {
            Console.WriteLine("Divison:" + (a / b));
            Console.WriteLine("Modulus:" + (a % b));
         }
        else
         {
            Console.WriteLine("Denominator Cannot be zero");
            Console.WriteLine("Modulus cannot be done");
         }
        }
        int c= (++a);
        Console.WriteLine("Increment of a:" + c);
        int d = (--A);
        Console.WriteLine("Decrement of a:" + d);
        int e = (++b);
        Console.WriteLine("Increment of b:" + e);
        int f = (--B);
        Console.WriteLine("Decrement of b:" + f);
        Console.WriteLine("Max of both numbers:" + (Math.Max(AA, BB)));
        Console.WriteLine("Sqrt of a:" + (Math.Sqrt(AA)));
        Console.WriteLine("Sqrt of b:" + (Math.Sqrt(BB)));


    }
}