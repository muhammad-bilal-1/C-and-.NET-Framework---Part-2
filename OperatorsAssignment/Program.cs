using System;

namespace OperatorsAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            // Instantiate the first Employee object and assign values to its properties
            Employee employee1 = new Employee
            {
                Id = 101,
                FirstName = "Alice",
                LastName = "Smith"
            };

            // Instantiate the second Employee object and assign values to its properties
            // Change the Id to 101 to test the equal condition
            Employee employee2 = new Employee
            {
                Id = 102,
                FirstName = "Bob",
                LastName = "Johnson"
            };

            // Compare the two Employee objects using the overloaded "==" operator
            bool areEqual = employee1 == employee2;
            // Display the result of the equality comparison
            Console.WriteLine($"Are employee1 and employee2 equal (==)? {areEqual}");

            // Compare the two Employee objects using the overloaded "!=" operator
            bool areNotEqual = employee1 != employee2;
            // Display the result of the inequality comparison
            Console.WriteLine($"Are employee1 and employee2 not equal (!=)? {areNotEqual}");

            // Keep the console window open until the user presses a key
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}