using System;

public class Books
{
    private string book1 = "";
    private string book2 = "";
    private string book3 = "";
    private string book4 = "";
    private string book5 = "";

    public void AddBook()
    {
        Console.WriteLine("Enter the name of the book to add:");
        string bookName = Console.ReadLine();

        if (book1 == "") book1 = bookName;
        else if (book2 == "") book2 = bookName;
        else if (book3 == "") book3 = bookName;
        else if (book4 == "") book4 = bookName;
        else if (book5 == "") book5 = bookName;
        else Console.WriteLine("Library is full. Cannot add more books.");
    }

    public void ViewBooks()
    {
        Console.WriteLine("Books in the library:");

        if (book1 != "") Console.WriteLine(book1);
        if (book2 != "") Console.WriteLine(book2);
        if (book3 != "") Console.WriteLine(book3);
        if (book4 != "") Console.WriteLine(book4);
        if (book5 != "") Console.WriteLine(book5);
    }

    public void RemoveBook()
    {
        Console.WriteLine("Enter the name of the book to remove:");
        string bookName = Console.ReadLine();

        if (book1 == bookName) book1 = "";
        else if (book2 == bookName) book2 = "";
        else if (book3 == bookName) book3 = "";
        else if (book4 == bookName) book4 = "";
        else if (book5 == bookName) book5 = "";
        else Console.WriteLine("Book not found in the library.");
    }

    // Entry point
    public static void Main(string[] args)
    {
        Books library = new Books();   // created instance
        Console.WriteLine("Library Management System");

        bool runTheCode = true;
        while (runTheCode)
        {
            Console.WriteLine("\n1. Add Book\n2. View Books\n3. Remove Book\n4.searchforabook5. Exit");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    library.AddBook();
                    break;

                case "2":
                    library.ViewBooks();
                    break;

                case "3":
                    library.RemoveBook();
                    break;

                case "4":
                    runTheCode = false;
                    break;

                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }
}
