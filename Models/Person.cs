using System;

namespace LibraryManagementSystem
{
    /// <summary>
    /// Base class for all persons in the system (Staff and Members).
    /// Contains common properties and a virtual method for displaying info.
    /// </summary>
    public class Person
    {
        // Auto-implemented properties
        public string Name { get; set; }
        public string ID { get; protected set; }   // Protected set – only derived classes can assign
        public string ContactNumber { get; set; }

        /// <summary>
        /// Constructor – initialises name and contact number. ID is set by derived classes.
        /// </summary>
        public Person(string name, string contactNumber)
        {
            Name = name;
            ContactNumber = contactNumber;
        }

        /// <summary>
        /// Virtual method – can be overridden to provide additional details in derived classes.
        /// </summary>
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Name: {Name}, ID: {ID}, Contact: {ContactNumber}");
        }
    }
}