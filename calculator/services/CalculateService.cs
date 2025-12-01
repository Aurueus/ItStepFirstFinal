using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace calculator.services
{
    public class CalculateService
    {
        public static double Calculate(double firstNumber, double secondNumber, Operations operation)
        {
            return operation switch
            {
                Operations.Add => firstNumber + secondNumber,
                Operations.Subtract => firstNumber - secondNumber,
                Operations.Multiply => firstNumber * secondNumber,
                Operations.Divide => secondNumber != 0 ? firstNumber / secondNumber : throw new DivideByZeroException("Cannot divide by zero."),
                _ => throw new ArgumentException("Cannot divide by zero"),
            };
        }
    }
}