using calculator;
using calculator.services;

public class Program
{
	public static void Main()
    {
        Console.WriteLine("THE calculator(type 'exit' to exit))");
        while (true)
        {
            try
            {
                string firstInput = InputAnalyzer.AnalyzeTheInput("Enter first number:");
                if (InputAnalyzer.IsExitCommand(firstInput)) break;
                double firstNumber = InputAnalyzer.AnalyzeTheNumber(firstInput);

                string secondInput = InputAnalyzer.AnalyzeTheInput("Enter second number:");
                if (InputAnalyzer.IsExitCommand(secondInput)) break;
                double secondNumber = InputAnalyzer.AnalyzeTheNumber(secondInput);

                string operationInput = InputAnalyzer.AnalyzeTheInput("Enter operation (add, subtract, multiply, divide):");
                if (InputAnalyzer.IsExitCommand(operationInput)) break;
                Operations operation = InputAnalyzer.AnalyzeTheOperation(operationInput);

                double result = CalculateService.Calculate(firstNumber, secondNumber, operation);
                Console.WriteLine($"Result: {result}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
	}
}