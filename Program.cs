using System;

namespace LibraryManagementSystem
{
    /// <summary>
    /// Console user interface. Handles all menu navigation and user input.
    /// Provides "X" option at any prompt to return to the main menu.
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Library library = new Library();   // Contains one default staff (S-1)

            while (true)
            {
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("   Library Management System");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Staff Area");
                Console.WriteLine("2. Member Area");
                Console.WriteLine("0. Exit");
                Console.WriteLine("========================================");
                Console.Write("Choose an option: ");
                string choice = Console.ReadLine()?.Trim() ?? "";

                if (choice == "0") break;

                switch (choice)
                {
                    case "1":
                        StaffArea(library);
                        break;
                    case "2":
                        MemberArea(library);
                        break;
                    default:
                        Console.WriteLine("Invalid option. Press any key to continue...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        // ---------- STAFF AREA ----------
        static void StaffArea(Library library)
        {
            Console.Write("Enter your Staff ID: ");
            string staffId = Console.ReadLine()?.Trim() ?? "";
            if (staffId.ToUpper() == "X") return;

            Staff? staff = library.GetStaffById(staffId);
            if (staff == null)
            {
                Console.WriteLine("Unauthorized. Returning to main menu.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"Welcome, {staff.Name}!");
            Console.ReadKey();

            while (true)
            {
                Console.Clear();
                Console.WriteLine($"========================================");
                Console.WriteLine($"   Staff Area — {staff.Name}");
                Console.WriteLine($"========================================");
                Console.WriteLine("1. Book Management");
                Console.WriteLine("2. Member Management");
                Console.WriteLine("3. Staff Management");
                Console.WriteLine("0. Back");
                Console.WriteLine("========================================");
                Console.Write("Choose an option: ");
                string choice = Console.ReadLine()?.Trim() ?? "";

                if (choice == "0") break;
                if (choice.ToUpper() == "X") return;

                switch (choice)
                {
                    case "1":
                        BookManagement(library, staffId);
                        break;
                    case "2":
                        MemberManagement(library, staffId);
                        break;
                    case "3":
                        StaffManagement(library, staffId);
                        break;
                    default:
                        Console.WriteLine("Invalid option. Press any key...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void BookManagement(Library library, string staffId)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- Book Management ---");
                Console.WriteLine("1. Add a Book");
                Console.WriteLine("2. Remove a Book");
                Console.WriteLine("3. List All Books");
                Console.WriteLine("0. Back");
                Console.Write("Choose: ");
                string choice = Console.ReadLine()?.Trim() ?? "";

                if (choice == "0") break;
                if (choice.ToUpper() == "X") return;

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter book title: ");
                        string title = Console.ReadLine()?.Trim() ?? "";
                        if (title.ToUpper() == "X") return;
                        Console.Write("Enter book author: ");
                        string author = Console.ReadLine()?.Trim() ?? "";
                        if (author.ToUpper() == "X") return;

                        Book newBook = new Book(title, author);
                        library.AddBook(newBook, staffId);
                        Console.ReadKey();
                        break;

                    case "2":
                        Console.Write("Enter ISBN of book to remove: ");
                        string isbn = Console.ReadLine()?.Trim() ?? "";
                        if (isbn.ToUpper() == "X") return;
                        library.RemoveBook(isbn, staffId);
                        Console.ReadKey();
                        break;

                    case "3":
                        library.ListAllBooks(staffId);
                        Console.ReadKey();
                        break;

                    default:
                        Console.WriteLine("Invalid.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void MemberManagement(Library library, string staffId)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- Member Management ---");
                Console.WriteLine("1. Register a Member");
                Console.WriteLine("2. Remove a Member");
                Console.WriteLine("3. List All Members");
                Console.WriteLine("0. Back");
                Console.Write("Choose: ");
                string choice = Console.ReadLine()?.Trim() ?? "";

                if (choice == "0") break;
                if (choice.ToUpper() == "X") return;

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter member's first name: ");
                        string firstName = Console.ReadLine()?.Trim() ?? "";
                        if (firstName.ToUpper() == "X") return;

                        Console.Write("Enter member's middle name (optional, press Enter to skip): ");
                        string middle = Console.ReadLine()?.Trim();
                        if (middle?.ToUpper() == "X") return;
                        if (string.IsNullOrWhiteSpace(middle)) middle = null;

                        Console.Write("Enter contact number: ");
                        string contact = Console.ReadLine()?.Trim() ?? "";
                        if (contact.ToUpper() == "X") return;

                        Console.Write("Membership Type (Basic/Premium): ");
                        string type = Console.ReadLine()?.Trim() ?? "";
                        if (type.ToUpper() == "X") return;
                        if (type != Member.MEMBERSHIP_BASIC && type != Member.MEMBERSHIP_PREMIUM)
                        {
                            Console.WriteLine("Invalid type. Defaulting to Basic.");
                            type = Member.MEMBERSHIP_BASIC;
                        }

                        Member newMember = new Member(firstName, contact, type, middle);
                        library.AddMember(newMember, staffId);
                        Console.ReadKey();
                        break;

                    case "2":
                        Console.Write("Enter Member ID to remove: ");
                        string memberId = Console.ReadLine()?.Trim() ?? "";
                        if (memberId.ToUpper() == "X") return;
                        library.RemoveMember(memberId, staffId);
                        Console.ReadKey();
                        break;

                    case "3":
                        library.ListAllMembers(staffId);
                        Console.ReadKey();
                        break;

                    default:
                        Console.WriteLine("Invalid.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void StaffManagement(Library library, string staffId)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- Staff Management ---");
                Console.WriteLine("1. Add Staff");
                Console.WriteLine("2. Remove Staff");
                Console.WriteLine("3. List All Staff");
                Console.WriteLine("0. Back");
                Console.Write("Choose: ");
                string choice = Console.ReadLine()?.Trim() ?? "";

                if (choice == "0") break;
                if (choice.ToUpper() == "X") return;

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter new staff name: ");
                        string name = Console.ReadLine()?.Trim() ?? "";
                        if (name.ToUpper() == "X") return;
                        Console.Write("Enter contact number: ");
                        string contact = Console.ReadLine()?.Trim() ?? "";
                        if (contact.ToUpper() == "X") return;

                        Staff newStaff = new Staff(name, contact);
                        library.AddStaff(newStaff, staffId);
                        Console.ReadKey();
                        break;

                    case "2":
                        // First show list of staff so user knows IDs
                        Console.WriteLine("\nCurrent Staff Members:");
                        library.ListAllStaff(staffId);  // This will show all staff with their IDs

                        Console.Write("\nEnter Staff ID to remove: ");
                        string staffIdToRemove = Console.ReadLine()?.Trim() ?? "";
                        if (staffIdToRemove.ToUpper() == "X") return;

                        // Confirm deletion
                        Console.Write($"Are you sure you want to remove staff {staffIdToRemove}? (Y/N): ");
                        string confirm = Console.ReadLine()?.Trim().ToUpper() ?? "";

                        if (confirm == "Y")
                        {
                            library.RemoveStaff(staffIdToRemove, staffId);
                        }
                        else
                        {
                            Console.WriteLine("Removal cancelled.");
                        }
                        Console.ReadKey();
                        break;

                    case "3":
                        library.ListAllStaff(staffId);
                        Console.ReadKey();
                        break;

                    default:
                        Console.WriteLine("Invalid.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        // ---------- MEMBER AREA ----------
        static void MemberArea(Library library)
        {
            Console.Write("Enter your Member ID: ");
            string memberId = Console.ReadLine()?.Trim() ?? "";
            if (memberId.ToUpper() == "X") return;

            Member? member = library.GetMemberById(memberId);
            if (member == null)
            {
                Console.WriteLine("Member not found. Returning to main menu.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"Welcome, {member.Name}! You have {member.BorrowedCount} book(s) borrowed.");
            Console.ReadKey();

            while (true)
            {
                Console.Clear();
                Console.WriteLine($"========================================");
                Console.WriteLine($"   Member Area — {member.Name}");
                Console.WriteLine($"========================================");
                Console.WriteLine("1. Borrow a Book");
                Console.WriteLine("2. Return a Book");
                Console.WriteLine("3. View My Borrowed Books");
                Console.WriteLine("0. Back");
                Console.WriteLine("========================================");
                Console.Write("Choose: ");
                string choice = Console.ReadLine()?.Trim() ?? "";

                if (choice == "0") break;
                if (choice.ToUpper() == "X") return;

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter ISBN of book to borrow: ");
                        string borrowIsbn = Console.ReadLine()?.Trim() ?? "";
                        if (borrowIsbn.ToUpper() == "X") return;
                        library.BorrowBook(borrowIsbn, memberId);
                        Console.ReadKey();
                        break;

                    case "2":
                        Console.Write("Enter ISBN of book to return: ");
                        string returnIsbn = Console.ReadLine()?.Trim() ?? "";
                        if (returnIsbn.ToUpper() == "X") return;
                        library.ReturnBook(returnIsbn, memberId);
                        Console.ReadKey();
                        break;

                    case "3":
                        library.ViewMyBooks(memberId);
                        Console.ReadKey();
                        break;

                    default:
                        Console.WriteLine("Invalid option.");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}