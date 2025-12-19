using System;

namespace AbstractClassAssignment
{
    class Employee : Person
    {
        // implementing the abstract method from Person
        public override void SayName()
        {
            Console.WriteLine("Name: " + FirstName + " " + LastName);
        }
    }
}
