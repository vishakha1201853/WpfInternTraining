using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POC01_ConsoleCalculator
{
     class Program
    {
       
        static void Main(string[] args)
        {
            Console.WriteLine("=== Simple Calculator");
            Console.WriteLine("Addition");
            Console.WriteLine("Multiplication");
            Console.WriteLine("Division");
            Console.WriteLine("Exit");


            Console.WriteLine("Enter First Number");
            int num1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter Second number");
            int num2 = Convert.ToInt32(Console.ReadLine());

            

            Console.WriteLine("Choose the Operations from following List");
            Console.WriteLine("Press 1 for Addition");
            Console.WriteLine("Press 2 for Subtract");
            Console.WriteLine("Press 3 for Multiply");
            Console.WriteLine("Press 4 for Divide");

            int Result;

           string op = Console.ReadLine();


            switch(op)
            {
                case "1":
                   
                    Console.WriteLine($"Your result: {num1} + {num2}");
                    Result = num1 + num2;
                    Console.WriteLine(Result);
                    break;

                case "2":
                    Console.WriteLine($"Your result: {num1} - {num2}");
                    Result = num1 - num2;
                    Console.WriteLine(Result);
                    break;

                case "3":
                    Console.WriteLine($"Your result: {num1} * {num2}");
                    Result = num1 * num2;
                    Console.WriteLine(Result);
                    break;
                case "4":
                    Console.WriteLine($"Your result: {num1} / {num2}");
                    Result = num1 * num2
                    Console.WriteLine(Result);

            }
           
        }
    }
}
