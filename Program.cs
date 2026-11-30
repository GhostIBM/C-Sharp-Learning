// var ok = "Hello, World!";
// Console.WriteLine(ok);

// // bool SomeValue (string str) {
// //     return str.Length > 0;
// // }

// string str = Console.ReadLine() ?? string.Empty;
// int ConvertToInteger(string str)
// {
//     try
//     {
//         return Convert.ToInt32(str);
//     }
//     catch (FormatException)
//     {
//         Console.WriteLine("Invalid input. Please enter a valid integer.");
//         return 0;
//     }
// }

// Console.WriteLine("The integer value is: " + ConvertToInteger(str));



// // Console.WriteLine(SomeValue(""));
// // Console.WriteLine("");
// Console.WriteLine("Press any key to continue...");
// Console.ReadKey();

using System;
namespace Program
{
    class Program
    {
        static void Main(string[] args)
        {
        //    Area.Program.Run(args);
            // Person person = new Person();
            // person.Name = "John Doe";
            // person.displayInfo();

            Console.WriteLine("Welcome to the Library Management System!");

            Console.Write("Enter the name of the library: ");
            string libraryName = Console.ReadLine() ?? string.Empty;

            Console.Write("Enter the maximum number of books the library can hold: ");
            int maxBooks;
            while (!int.TryParse(Console.ReadLine(), out maxBooks) || maxBooks <= 0)
            {
                Console.WriteLine("Invalid input. Please enter a positive integer for the maximum number of books.");
            }

            Library library = new Library(libraryName, maxBooks);

            do
            {
                Console.Write("Enter the title of the book to add (or type 'exit' to quit): ");
                string bookTitle = Console.ReadLine() ?? string.Empty;

                if (bookTitle.ToLower() == "exit")
                {
                    break;
                }

                library.AddBook(bookTitle);
                maxBooks--;
            } while (maxBooks >= 0);

            library.DisplayLibraryInfo();
        }
    }
}