using System;

namespace OperatorsAssignment
{
    // Define the Employee class
    public class Employee
    {
        // Auto-implemented property to store the employee's unique ID
        public int Id { get; set; }

        // Auto-implemented property to store the employee's first name
        public string FirstName { get; set; }

        // Auto-implemented property to store the employee's last name
        public string LastName { get; set; }

        // Overload the "==" operator to compare two Employee objects by their Id property
        public static bool operator ==(Employee emp1, Employee emp2)
        {
            // If both references point to the same object (or both are null), return true
            if (ReferenceEquals(emp1, emp2))
                return true;

            // If only one of the objects is null, return false to prevent NullReferenceException
            if (emp1 is null || emp2 is null)
                return false;

            // Compare the Id properties of both Employee objects and return the result
            return emp1.Id == emp2.Id;
        }

        // Overload the "!=" operator as required (comparison operators must be overloaded in pairs)
        public static bool operator !=(Employee emp1, Employee emp2)
        {
            // Return the opposite of the overloaded "==" operator
            return !(emp1 == emp2);
        }

        // Override Equals to match the "==" operator behavior and prevent compiler warnings
        public override bool Equals(object obj)
        {
            // Check if the object being compared is an Employee and compare using "=="
            return obj is Employee other && this == other;
        }

        // Override GetHashCode whenever Equals is overridden to prevent compiler warnings
        public override int GetHashCode()
        {
            // Return the hash code of the Id property since equality is based on Id
            return Id.GetHashCode();
        }
    }
}