using System;

namespace calculator
{
    public class InputAnalyzer
    {
        public static string AnalyzeTheInput(string line)
        {
            Console.WriteLine(line);
            string input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                throw new ArgumentException("Input cannot be empty");
            }

            return input;
        }

        public static Operations AnalyzeTheOperation(string operation)
        {
            return operation.ToLower().Trim() switch
            {
                "add" => Operations.Add,
                "+" => Operations.Add,
                "subtract" => Operations.Subtract,
                "-" => Operations.Subtract,
                "multiply" => Operations.Multiply,
                "*" => Operations.Multiply,
                "divide" => Operations.Divide,
                "/" => Operations.Divide,
                _ => throw new ArgumentException("Invalid operation")
            };
        }

        public static double AnalyzeTheNumber(string number)
        {
            if (!double.TryParse(number, out double result))
            {
                throw new ArgumentException("Invalid number format");
            }
            return result;
        }

        public static bool IsExitCommand(string input)
        {
            return input.ToLower().Trim().Equals("exit");
        }
    }
}
