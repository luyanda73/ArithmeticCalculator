using System;

namespace ArithmeticCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Write("Enter the first number: ");
                double num1 = Convert.ToDouble(Console.ReadLine());

                Console.Write("Enter the second number: ");
                double num2 = Convert.ToDouble(Console.ReadLine());

                Console.Write("Enter an operator (+, -, *, /): ");
                char op = Console.ReadKey().KeyChar;
                Console.WriteLine();

                double result = 0;
                bool isValidOperation = true;

                switch (op)
                {
                    case '+':
                        result = num1 + num2;
                        break;
                    case '-':
                        result = num1 - num2;
                        break;
                    case '*':
                        result = num1 * num2;
                        break;
                    case '/':
                        if (num2 != 0)
                        {
                            result = num1 / num2;
                        }
                        else
                        {
                            Console.WriteLine("Error: Division by zero is not allowed.");
                            isValidOperation = false;
                        }
                        break;
                    default:
                        Console.WriteLine("Error: Invalid operator entered.");
                        isValidOperation = false;
                        break;
                }

                if (isValidOperation)
                {
                    Console.WriteLine("-----------------------------");
                    Console.WriteLine($"Result: {num1} {op} {num2} = {result}");
                    Console.WriteLine("-----------------------------");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("\nError: Please enter valid numeric values.");
            }
        }
    }
}