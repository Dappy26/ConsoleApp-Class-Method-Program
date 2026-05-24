using System;

namespace ClassMethodAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            // Call the static class method directly without instantiating it.
            StaticUtility.DisplayWelcomeMessage();
            Console.WriteLine();

            // 2. In the Main() method, instantiate the MathDivision class.
            MathDivision mathObj = new MathDivision();

            // 3. Have the user enter a number.
            Console.Write("Please enter a whole number: ");
            int userNumber = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("\n--- Executing Methods ---");

            // 3. Call the method on that number to display the input divided by six.
            mathObj.DivideBySix(userNumber);

            // Demonstration of Step 5: Calling the overloaded decimal method variations
            decimal decimalValue = 7.5m;
            mathObj.DivideBySix(decimalValue);

            // Demonstration of Step 4: Calling the method utilizing output parameters
            // Declare empty variables to receive the out parameters
            int outTriple;
            int outSquare;

            // Pass variables using the 'out' keyword to populate them inside the method
            mathObj.GetMathOutputs(userNumber, out outTriple, out outSquare);

            Console.WriteLine($"\nOutput Parameter Results for {userNumber}:");
            Console.WriteLine($"-> Tripled: {outTriple}");
            Console.WriteLine($"-> Squared: {outSquare}");

            // Keep the console open until the user presses enter.
            Console.ReadLine();
        }
    }
}
