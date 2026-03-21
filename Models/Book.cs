using System;

namespace LibraryManagementSystem
{
    /// <summary>
    /// Represents a book in the library.
    /// ISBN is auto-generated (ISBN-1, ISBN-2, ...) and read-only.
    /// </summary>
    public class Book
    {
        // Properties
        public string ISBN { get; }              // Read-only, set in constructor
        public string Title { get; set; }
        public string Author { get; set; }
        public bool IsBorrowed { get; set; }      // Defaults to false

        // Static counter for generating unique ISBNs
        private static int _nextId = 1;

        /// <summary>
        /// Constructor – auto-generates ISBN and initialises title/author.
        /// </summary>
        public Book(string title, string author)
        {
            ISBN = $"ISBN-{_nextId++}";          // Format: ISBN-1, ISBN-2, ...
            Title = title;
            Author = author;
            IsBorrowed = false;
        }

        /// <summary>
        /// Displays book information (useful for lists).
        /// </summary>
        public void Display()
        {
            Console.WriteLine($"ISBN: {ISBN}, Title: {Title}, Author: {Author}, Borrowed: {IsBorrowed}");
        }
    }
}
