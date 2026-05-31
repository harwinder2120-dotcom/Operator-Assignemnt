using System;

// This class represents an Employee with an Id, FirstName, and LastName.
public class Employee
{
    // Property to store the employee's ID number.
    public int Id { get; set; }

    // Property to store the employee's first name.
    public string FirstName { get; set; }

    // Property to store the employee's last name.
    public string LastName { get; set; }

    // -------------------------------------------------------------
    // OPERATOR OVERLOADING
    // Overload the == operator to compare two Employee objects by Id.
    // -------------------------------------------------------------
    public static bool operator ==(Employee emp1, Employee emp2)
    {
        // If both are null, they are equal.
        if (ReferenceEquals(emp1, emp2))
            return true;

        // If one is null and the other is not, they are not equal.
        if (emp1 is null || emp2 is null)
            return false;

        // Compare by Id property.
        return emp1.Id == emp2.Id;
    }

    // -------------------------------------------------------------
    // Overload the != operator (must be overloaded in pairs).
    // -------------------------------------------------------------
    public static bool operator !=(Employee emp1, Employee emp2)
    {
        return !(emp1 == emp2);
    }

    // -------------------------------------------------------------
    // Override Equals() and GetHashCode() to avoid warnings.
    // -------------------------------------------------------------
    public override bool Equals(object obj)
    {
        if (obj is Employee employee)
            return this.Id == employee.Id;

        return false;
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}
