using System;

namespace AbstractClassAssignment
{
    // abstract class means you can't make a Person object directly
    abstract class Person
    {
        // first name
        public string FirstName { get; set; }

        // last name
        public string LastName { get; set; }

        // abstract method that MUST be implemented by child classes
        public abstract void SayName();
    }
}
