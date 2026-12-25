using System;

namespace PolymorphismAssignment
{
    // 1. Define the IQuittable interface with a void Quit() method contract.
    public interface IQuittable
    {
        void Quit();
    }

    // Base class representing a person (matches typical prior drill structure).
    public class Person
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public virtual void SayName()
        {
            // Output the person's full name to the console.
            Console.WriteLine($"Name: {FirstName} {LastName}");
        }
    }

    // 2. Employee inherits from Person and implements the IQuittable interface.
    public class Employee : Person, IQuittable
    {
        public int Id { get; set; }

        // Implement the Quit() method required by IQuittable.
        public void Quit()
        {
            // Print a message showing the employee has quit.
            Console.WriteLine($"{FirstName} {LastName} (ID: {Id}) has quit the job.");
        }

        public override void SayName()
        {
            // Reuse the base implementation or customize employee output.
            base.SayName();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Instantiate an Employee object and populate its properties.
            Employee employee = new Employee
            {
                Id = 101,
                FirstName = "Sample",
                LastName = "Student"
            };

            // 3. Use polymorphism: assign the Employee instance to an IQuittable reference.
            IQuittable quittableEmployee = employee;

            // Call Quit() through the interface reference to invoke Employee.Quit().
            quittableEmployee.Quit();

            // Pause so the console window stays visible when run directly.
            Console.ReadLine();
        }
    }
}