using System;
 
    internal class Library
    {
        private string _name = string.Empty;
        private int _booksEntered;
        private int _booksCount = 0;

        public Library(string name, int maxBooks)
        {
            _name = name;
            _booksEntered = maxBooks;
            Console.WriteLine($"Library '{_name}' has been created successfully.");
        }

        public string LibraryName
        {
            get { return _name; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    _name = value;
                }
                else
                {
                    throw new ArgumentException("Library name cannot be null or empty.");
                }
            }
        }

        public void AddBook(string bookTitle)
        {
            if (_booksEntered > 0)
            {
                _booksCount++;
                Console.WriteLine($"Book '{bookTitle}' has been added to the library.");
                _booksEntered--;
            }
            else
            {
                Console.WriteLine("Cannot add more books. The library is full.");
            }
        }

        public void DisplayLibraryInfo()
        {
            Console.WriteLine($"Library Name: {_name}");
            Console.WriteLine($"Books Entered: {_booksCount}");
            Console.WriteLine($"Remaining Capacity: {_booksEntered}");
        }

        ~Library()
        {
            Console.WriteLine($"Library '{_name}' is being destroyed.");
        }
    }

