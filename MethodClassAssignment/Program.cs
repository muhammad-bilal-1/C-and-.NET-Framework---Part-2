using System;

namespace MethodClassAssignment
{
    // Define a class named MathOperations to hold our custom method
    class MathOperations
    {
        // Create a void method that takes two integer parameters: num1 and num2
        // 'public' allows Main() to call it, and 'void' means it returns no value
        public void PerformOperation(int num1, int num2)
        {
            // Perform the math operation on the first integer (multiply num1 by 2)
            int answer = num1 * 2;

            // Display the result of the math operation on the first integer
            Console.WriteLine($"First integer ({num1}) * 2 = {answer}");

            // Display the second integer (the answer passed in from Main)
            Console.WriteLine($"Second integer (answer): {num2}");
        }
    }

    // Main program class containing the entry point of the console application
    class Program
    {
        // Helper method to read and validate a single integer from the user
        static int ReadInteger(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                // Convert text input to an int; repeat if invalid
                if (int.TryParse(input, out int value))
                {
                    return value;
                }

                Console.WriteLine("Please enter a valid whole number (for example, 5).");
            }
        }

        // The Main method is where the program begins execution
        static void Main(string[] args)
        {
            // Instantiate the MathOperations class
            MathOperations mathOps = new MathOperations();

            // Ask the user for only the first integer
            int firstInput = ReadInteger("Enter an integer: ");

            // Calculate the second integer as the answer (firstInput * 2)
            int secondAnswer = firstInput * 2;

            // 1. Call the method using positional arguments
            Console.WriteLine("\nCalling method with positional arguments:");
            mathOps.PerformOperation(firstInput, secondAnswer);

            // 2. Call the method using named parameters
            Console.WriteLine("\nCalling method with named parameters:");
            mathOps.PerformOperation(num1: firstInput, num2: secondAnswer);

            // Keep the console window open until a key is pressed
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}