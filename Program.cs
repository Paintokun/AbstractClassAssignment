using System;

namespace AbstractClassAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            // creating an Employee object
            Employee employee = new Employee();

            // setting the name like the instructions say
            employee.FirstName = "Sample";
            employee.LastName = "Student";

            // calling the SayName method
            employee.SayName();

            // keeps the console open
            Console.ReadLine();
        }
    }
}
