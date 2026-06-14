using System;

class Calculator
{
    static void Main()
    {
        while (true)
        {
            Console.Write("Enter first number (or 'exit' to quit): ");
            string input = Console.ReadLine();
            if (input == null) continue;
            if (input.Trim().ToLower() == "exit") break;

            if (!double.TryParse(input.Trim(), out double
                a))
            {
                Console.WriteLine("Invalid number. Try again.");
                continue;
            }
            Console.Write("Enter second number (or 'exit' to quit): ");
            string input2 = Console.ReadLine();
            if (input2 == null) continue;
            if (input2.Trim().ToLower() == "exit") break;

            if (!double.TryParse(input2.Trim(), out double b))
            {
                Console.WriteLine("Invalid number. Try again");
                continue;
            }
            Console.Write("Enter operation (+,-,*,/): ");
            string op = Console.ReadLine();
            if (op == null) continue;
            op = op.Trim();

            double result = 0;
            bool validOp = true;

            switch (op)
            {
                case "+":
                    result = a + b;
                    break;
                case "-":
                    result = a - b;
                    break;
                case "*":
                case "x":
                case "X":
                    result = a * b;
                    break;
                case "/":
                    if (b == 0) { Console.WriteLine("Error: Division by zero."); continue; }
                    result = a / b;
                    break;
                default:
                    Console.WriteLine("Unknown operation. Use +,-,*, or /.");
                    validOp = false;
                    break;
            }
            if (validOp)
            {
                Console.WriteLine($"Result: {result}");
            }
        }
        Console.WriteLine("Thanks for using the calculator!:>");
        //this is me trying to have a second commit and push
    }
}