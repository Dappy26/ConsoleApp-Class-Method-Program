using System;

namespace ClassMethodAssignment
{
    // 6. Declare a class to be static. 
    // Static classes cannot be instantiated using the 'new' keyword and can only contain static members.
    public static class StaticUtility
    {
        /// <summary>
        /// A static method belonging to the static class that prints a greeting.
        /// </summary>
        public static void DisplayWelcomeMessage()
        {
            Console.WriteLine("=== Welcome to my Class Method Application ===");
        }
    }
}