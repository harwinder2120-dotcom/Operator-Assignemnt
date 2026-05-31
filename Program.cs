using System;

class Program
{
    static void Main(string[] args)
    {
        // Instantiate the first Employee object and assign values.
        Employee emp1 = new Employee()
        {
            Id = 1,
            FirstName = "Sample",
            LastName = "Student"
        };

        // Instantiate the second Employee object and assign values.
        Employee emp2 = new Employee()
        {
            Id = 1,
            FirstName = "Another",
            LastName = "Employee"
        };

        // Compare the two Employee objects using the overloaded == operator.
        bool areEqual = emp1 == emp2;

        // Display the comparison result.
        Console.WriteLine("Are the two employees equal? " + areEqual);

        // Keep the console window open.
        Console.WriteLine("\nPress Enter to exit.");
        Console.ReadLine();
    }
}
