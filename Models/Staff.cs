using System;

namespace LibraryManagementSystem
{
    /// <summary>
    /// Represents a library staff member. Inherits from Person.
    /// No additional properties – role is defined by system permissions.
    /// Generates its own ID (S-1, S-2, ...) using a static counter.
    /// </summary>
    public class Staff : Person
    {
        // Static counter for generating unique Staff IDs
        private static int _nextId = 1;

        /// <summary>
        /// Constructor – calls base constructor and sets ID.
        /// </summary>
        public Staff(string name, string contactNumber)
            : base(name, contactNumber)
        {
            ID = $"S-{_nextId++}";          // Format: S-1, S-2, ...
        }

        /// <summary>
        /// Overrides DisplayInfo to show staff-specific label.
        /// </summary>
        public override void DisplayInfo()
        {
            Console.WriteLine($"Staff: {Name}, ID: {ID}, Contact: {ContactNumber}");
        }
    }
}