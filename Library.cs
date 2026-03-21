using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryManagementSystem
{
    /// <summary>
    /// Manages all library operations: books, members, staff, and borrowing.
    /// Contains private collections and public methods with role-based authorization.
    /// </summary>
    public class Library
    {
        // Private collections
        private List<Book> _books = new List<Book>();
        private List<Member> _members = new List<Member>();
        private List<Staff> _staffList = new List<Staff>();

        // Dictionary: ISBN -> MemberID (tracks who borrowed which book)
        private Dictionary<string, string> _borrowedBooks = new Dictionary<string, string>();

        /// <summary>
        /// Constructor – pre‑loads one default staff member (ID will be S-1).
        /// </summary>
        public Library()
        {
            _staffList.Add(new Staff("Admin", "000-000-0000"));
        }

        // ---------- PRIVATE VALIDATION HELPERS ----------
        private bool IsValidStaff(string staffId) => _staffList.Any(s => s.ID == staffId);
        private bool IsValidMember(string memberId) => _members.Any(m => m.ID == memberId);

        // ---------- STAFF‑ONLY METHODS ----------
        // All staff methods first check IsValidStaff; if not, print "Unauthorized." and return.

        /// <summary>
        /// Adds a new book to the library. Staff only.
        /// </summary>
        public void AddBook(Book book, string staffId)
        {
            if (!IsValidStaff(staffId))
            {
                Console.WriteLine("Unauthorized.");
                return;
            }
            _books.Add(book);
            Console.WriteLine($"Book '{book.Title}' added successfully.");
        }

        /// <summary>
        /// Removes a book from the library. Book must not be borrowed. Staff only.
        /// </summary>
        public void RemoveBook(string isbn, string staffId)
        {
            if (!IsValidStaff(staffId))
            {
                Console.WriteLine("Unauthorized.");
                return;
            }

            Book? book = _books.FirstOrDefault(b => b.ISBN == isbn);
            if (book == null)
            {
                Console.WriteLine("Book not found.");
                return;
            }

            if (book.IsBorrowed)
            {
                Console.WriteLine("Cannot remove a borrowed book.");
                return;
            }

            _books.Remove(book);
            Console.WriteLine($"Book '{book.Title}' removed.");
        }

        /// <summary>
        /// Lists all books in the library. Staff only.
        /// </summary>
        public void ListAllBooks(string staffId)
        {
            if (!IsValidStaff(staffId))
            {
                Console.WriteLine("Unauthorized.");
                return;
            }

            if (_books.Count == 0)
            {
                Console.WriteLine("No books in the library.");
                return;
            }

            Console.WriteLine("\n--- All Books ---");
            foreach (var book in _books)
                book.Display();
        }

        /// <summary>
        /// Registers a new member. Staff only.
        /// </summary>
        public void AddMember(Member member, string staffId)
        {
            if (!IsValidStaff(staffId))
            {
                Console.WriteLine("Unauthorized.");
                return;
            }
            _members.Add(member);
            Console.WriteLine($"Member '{member.Name}' added with ID {member.ID}.");
        }

        /// <summary>
        /// Removes a member. Member must have 0 borrowed books. Staff only.
        /// </summary>
        public void RemoveMember(string memberId, string staffId)
        {
            if (!IsValidStaff(staffId))
            {
                Console.WriteLine("Unauthorized.");
                return;
            }

            Member? member = _members.FirstOrDefault(m => m.ID == memberId);
            if (member == null)
            {
                Console.WriteLine("Member not found.");
                return;
            }

            if (member.BorrowedCount > 0)
            {
                Console.WriteLine("Cannot remove a member who has borrowed books.");
                return;
            }

            _members.Remove(member);
            Console.WriteLine($"Member '{member.Name}' removed.");
        }

        /// <summary>
        /// Lists all registered members. Staff only.
        /// </summary>
        public void ListAllMembers(string staffId)
        {
            if (!IsValidStaff(staffId))
            {
                Console.WriteLine("Unauthorized.");
                return;
            }

            if (_members.Count == 0)
            {
                Console.WriteLine("No members registered.");
                return;
            }

            Console.WriteLine("\n--- All Members ---");
            foreach (var member in _members)
                member.DisplayInfo();
        }

        /// <summary>
        /// Adds a new staff member. Staff only.
        /// </summary>
        public void AddStaff(Staff staff, string staffId)
        {
            if (!IsValidStaff(staffId))
            {
                Console.WriteLine("Unauthorized.");
                return;
            }
            _staffList.Add(staff);
            Console.WriteLine($"Staff '{staff.Name}' added with ID {staff.ID}.");
        }

        /// <summary>
        /// Lists all staff members. Staff only.
        /// </summary>
        public void ListAllStaff(string staffId)
        {
            if (!IsValidStaff(staffId))
            {
                Console.WriteLine("Unauthorized.");
                return;
            }

            Console.WriteLine("\n--- All Staff ---");
            foreach (var staff in _staffList)
                staff.DisplayInfo();
        }

        /// <summary>
        /// Removes a staff member from the system.
        /// Staff cannot remove themselves.
        /// Only existing staff can remove other staff members.
        /// </summary>
        public void RemoveStaff(string staffIdToRemove, string requestingStaffId)
        {
            // Check if requesting staff is authorized
            if (!IsValidStaff(requestingStaffId))
            {
                Console.WriteLine("Unauthorized.");
                return;
            }

            // Cannot remove yourself
            if (staffIdToRemove == requestingStaffId)
            {
                Console.WriteLine("Error: You cannot remove yourself.");
                return;
            }

            // Find the staff member to remove
            Staff? staffToRemove = _staffList.FirstOrDefault(s => s.ID == staffIdToRemove);
            if (staffToRemove == null)
            {
                Console.WriteLine("Staff member not found.");
                return;
            }

            // Remove the staff member
            _staffList.Remove(staffToRemove);
            Console.WriteLine($"Staff '{staffToRemove.Name}' (ID: {staffIdToRemove}) removed successfully.");
        }

        // ---------- MEMBER‑ONLY METHODS ----------
        // All member methods first check IsValidMember; if not, print "Member not found." and return.

        /// <summary>
        /// Allows a member to borrow a book. Uses try/catch for error handling.
        /// Checks: member exists, book exists, book not borrowed, under limit.
        /// </summary>
        public void BorrowBook(string isbn, string memberId)
        {
            try
            {
                Member? member = _members.FirstOrDefault(m => m.ID == memberId);
                if (member == null)
                    throw new Exception("Member not found.");

                Book? book = _books.FirstOrDefault(b => b.ISBN == isbn);
                if (book == null)
                    throw new Exception("Book not found.");
                if (book.IsBorrowed)
                    throw new Exception("Book is already borrowed.");

                if (member.BorrowedCount >= member.GetBorrowLimit())
                    throw new Exception($"You have reached your borrow limit ({member.GetBorrowLimit()} books).");

                book.IsBorrowed = true;
                member.BorrowedCount++;
                _borrowedBooks[isbn] = memberId;

                Console.WriteLine($"Book '{book.Title}' borrowed successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Allows a member to return a book. Uses try/catch for error handling.
        /// Checks: member exists, book exists, member actually borrowed it.
        /// </summary>
        public void ReturnBook(string isbn, string memberId)
        {
            try
            {
                Member? member = _members.FirstOrDefault(m => m.ID == memberId);
                if (member == null)
                    throw new Exception("Member not found.");

                Book? book = _books.FirstOrDefault(b => b.ISBN == isbn);
                if (book == null)
                    throw new Exception("Book not found.");

                if (!_borrowedBooks.ContainsKey(isbn) || _borrowedBooks[isbn] != memberId)
                    throw new Exception("You did not borrow this book.");

                book.IsBorrowed = false;
                member.BorrowedCount--;
                _borrowedBooks.Remove(isbn);

                Console.WriteLine($"Book '{book.Title}' returned successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Displays all books currently borrowed by the member.
        /// Uses LINQ as specified in requirements.
        /// </summary>
        public void ViewMyBooks(string memberId)
        {
            if (!IsValidMember(memberId))
            {
                Console.WriteLine("Member not found.");
                return;
            }

            var myBooks = _borrowedBooks
                .Where(b => b.Value == memberId)
                .Select(b => _books.Find(book => book.ISBN == b.Key))
                .ToList();

            if (myBooks.Count == 0)
            {
                Console.WriteLine("You have no borrowed books.");
                return;
            }

            Console.WriteLine("\n--- Your Borrowed Books ---");
            foreach (var book in myBooks)
                book?.Display();
        }

        // ---------- PUBLIC HELPERS FOR LOGIN ----------
        public Member? GetMemberById(string memberId) => _members.FirstOrDefault(m => m.ID == memberId);
        public Staff? GetStaffById(string staffId) => _staffList.FirstOrDefault(s => s.ID == staffId);
    }
}