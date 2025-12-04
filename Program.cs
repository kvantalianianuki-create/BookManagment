namespace BookManagement
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BookManager manager = new BookManager();
            bool exit = false;

            Console.WriteLine("Welcome to Book Management System!");
            Console.WriteLine();

            while (exit == false)
            {
                ShowMenu();
                Console.Write("Choose an option: ");
                string choice = Console.ReadLine() ?? "";

                if (choice == "1")
                {
                    AddBook(manager);
                }
                else if (choice == "2")
                {
                    ViewAllBooks(manager);
                }
                else if (choice == "3")
                {
                    SearchBooks(manager);
                }
                else if (choice == "4")
                {
                    exit = true;
                }
                else
                {
                    Console.WriteLine("Invalid option. Please try again.");
                }

                if (exit == false)
                {
                    Console.WriteLine();
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }

            Console.WriteLine();
            Console.WriteLine("Thank you for using Book Management System. Goodbye!");
        }

        static void ShowMenu()
        {
            Console.WriteLine("=== Book Management ===");
            Console.WriteLine("1. Add new book");
            Console.WriteLine("2. View all books");
            Console.WriteLine("3. Search books");
            Console.WriteLine("4. Exit");
            Console.WriteLine();
        }

        static void AddBook(BookManager manager)
        {
            Console.WriteLine();
            Console.WriteLine("--- Add New Book ---");
            Console.Write("Enter title: ");
            string title = GetStringInput("Title");

            Console.Write("Enter author: ");
            string author = GetStringInput("Author");

            Console.Write("Enter year: ");
            int year = GetYearInput();

            try
            {
                Book book = new Book(title, author, year);
                manager.AddBook(book);
                Console.WriteLine();
                Console.WriteLine("Book added successfully!");
                Console.WriteLine("  " + book.ToString());
            }
            catch (Exception ex)
            {
                Console.WriteLine();
                Console.WriteLine("Error adding book: " + ex.Message);
            }
        }

        static void ViewAllBooks(BookManager manager)
        {
            Console.WriteLine();
            Console.WriteLine("--- All Books ---");
            List<Book> books = manager.GetAllBooks();

            if (books.Count == 0)
            {
                Console.WriteLine("No books in the list.");
                return;
            }

            Console.WriteLine("Total books: " + books.Count);
            Console.WriteLine();
            for (int i = 0; i < books.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + books[i].ToString());
            }
        }

        static void SearchBooks(BookManager manager)
        {
            Console.WriteLine();
            Console.WriteLine("--- Search Books ---");
            Console.WriteLine("1. Search by title");
            Console.WriteLine("2. Search by author");
            Console.WriteLine("3. Search by year");
            Console.WriteLine("4. General search (title or author)");
            Console.WriteLine();
            Console.Write("Choose search type: ");
            string choice = Console.ReadLine() ?? "";

            List<Book> results = new List<Book>();

            if (choice == "1")
            {
                Console.Write("Enter title to search: ");
                string title = GetStringInput("Title");
                results = manager.SearchByTitle(title);
            }
            else if (choice == "2")
            {
                Console.Write("Enter author to search: ");
                string author = GetStringInput("Author");
                results = manager.SearchByAuthor(author);
            }
            else if (choice == "3")
            {
                Console.Write("Enter year to search: ");
                int year = GetYearInput();
                results = manager.SearchByYear(year);
            }
            else if (choice == "4")
            {
                Console.Write("Enter search term: ");
                string term = GetStringInput("Search term");
                results = manager.Search(term);
            }
            else
            {
                Console.WriteLine("Invalid option. Returning to main menu.");
                return;
            }

            Console.WriteLine();
            ShowSearchResults(results);
        }

        static void ShowSearchResults(List<Book> results)
        {
            if (results.Count == 0)
            {
                Console.WriteLine("No books found matching your search criteria.");
                return;
            }

            Console.WriteLine("Found " + results.Count + " book(s):");
            Console.WriteLine();
            for (int i = 0; i < results.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + results[i].ToString());
            }
        }

        static string GetStringInput(string fieldName)
        {
            while (true)
            {
                string input = Console.ReadLine() ?? "";
                if (input.Trim() != "")
                {
                    return input.Trim();
                }
                Console.Write(fieldName + " cannot be empty. Please enter " + fieldName + ": ");
            }
        }

        static int GetYearInput()
        {
            while (true)
            {
                string input = Console.ReadLine() ?? "";
                int year;
                if (int.TryParse(input, out year))
                {
                    if (year >= 0 && year <= DateTime.Now.Year)
                    {
                        return year;
                    }
                }
                Console.Write("Invalid year. Enter a number between 0 and " + DateTime.Now.Year + ": ");
            }
        }
    }
}
