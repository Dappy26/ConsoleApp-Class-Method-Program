using System;

namespace ClassMethodAssignment
{
    /// <summary>
    /// A class containing diverse method types to demonstrate void functions,
    /// out parameters, and method overloading.
    /// </summary>
    public class MathDivision
    {
        // 1. Create a void method that outputs an integer, dividing the data passed to it by 6.
        public void DivideBySix(int inputNumber)
        {
            int result = inputNumber / 6;
            Console.WriteLine($"Result from Void Method: {inputNumber} divided by 6 equals: {result}");
        }

        // 4. Create a method with output parameters (using the 'out' keyword).
        // This allows a method to return multiple values or output data directly into external variables.
        public void GetMathOutputs(int inputNumber, out int tripledResult, out int squaredResult)
        {
            tripledResult = inputNumber * 3;
            squaredResult = inputNumber * inputNumber;
        }

        // 5. Overload a method. This shares the name 'DivideBySix' but takes a decimal parameter instead of an int.
        public void DivideBySix(decimal inputDecimal)
        {
            decimal result = inputDecimal / 6m;
            Console.WriteLine($"Result from Overloaded Method (Decimal): {inputDecimal} divided by 6 equals: {result}");
        }
    }
}
