using System;

namespace LibraryManagementSystem
{
    /// <summary>
    /// Represents a library member. Inherits from Person.
    /// Includes membership type, optional middle name, and borrow count.
    /// Generates its own ID (M-1, M-2, ...) using a static counter.
    /// </summary>
    public class Member : Person
    {
        // Constants for membership types (avoids magic strings)
        public const string MEMBERSHIP_BASIC = "Basic";
        public const string MEMBERSHIP_PREMIUM = "Premium";

        // Additional properties
        public string MembershipType { get; set; }
        public string? MiddleName { get; set; }      // Nullable – optional
        public int BorrowedCount { get; set; }

        // Static counter for generating unique Member IDs
        private static int _nextId = 1;

        /// <summary>
        /// Constructor – calls base constructor, sets ID, and initialises member-specific fields.
        /// </summary>
        public Member(string name, string contactNumber, string membershipType, string? middleName = null)
            : base(name, contactNumber)
        {
            ID = $"M-{_nextId++}";          // Format: M-1, M-2, ...
            MembershipType = membershipType;
            MiddleName = middleName;
            BorrowedCount = 0;
        }

        /// <summary>
        /// Overrides DisplayInfo to include member details.
        /// </summary>
        public override void DisplayInfo()
        {
            string middle = string.IsNullOrEmpty(MiddleName) ? "" : $" {MiddleName}";
            Console.WriteLine($"Member: {Name}{middle}, ID: {ID}, Contact: {ContactNumber}, Type: {MembershipType}, Borrowed: {BorrowedCount}");
        }

        /// <summary>
        /// Returns the borrowing limit based on membership type.
        /// </summary>
        public int GetBorrowLimit()
        {
            return MembershipType == MEMBERSHIP_PREMIUM ? 5 : 2;
        }
    }
}
