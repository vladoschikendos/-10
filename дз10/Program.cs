using System;

namespace BooksApp
{
    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string Publisher { get; set; }

        public Book(string title, string author, string publisher)
        {
            Title = title;
            Author = author;
            Publisher = publisher;
        }

        public override string ToString()
        {
            return $"{Title,-20} | {Author,-15} | {Publisher}";
        }
    }

    public delegate int BookComparer(Book b1, Book b2);

    public class BookContainer
    {
        private Book[] _books;

        public BookContainer(Book[] books)
        {
            _books = books;
        }

        public void SortBooks(BookComparer comparer)
        {
            for (int i = 0; i < _books.Length - 1; i++)
            {
                for (int j = 0; j < _books.Length - 1 - i; j++)
                {
                    if (comparer(_books[j], _books[j + 1]) > 0)
                    {
                        Book temp = _books[j];
                        _books[j] = _books[j + 1];
                        _books[j + 1] = temp;
                    }
                }
            }
        }

        public void PrintBooks()
        {
            foreach (var book in _books)
            {
                Console.WriteLine(book);
            }
        }
    }

    class Program
    {
        static int CompareByTitle(Book b1, Book b2) => string.Compare(b1.Title, b2.Title);
        static int CompareByAuthor(Book b1, Book b2) => string.Compare(b1.Author, b2.Author);
        static int CompareByPublisher(Book b1, Book b2) => string.Compare(b1.Publisher, b2.Publisher);

        static void Main()
        {
            Book[] books = new Book[]
            {
                new Book("Война и мир", "Толстой", "АСТ"),
                new Book("Преступление и наказание", "Достоевский", "Эксмо"),
                new Book("Мастер и Маргарита", "Булгаков", "Азбука"),
                new Book("Анна Каренина", "Толстой", "Эксмо")
            };

            BookContainer container = new BookContainer(books);

            Console.WriteLine("--- Исходный список ---");
            container.PrintBooks();

            Console.WriteLine("\n--- Сортировка по названию ---");
            container.SortBooks(CompareByTitle);
            container.PrintBooks();

            Console.WriteLine("\n--- Сортировка по автору ---");
            container.SortBooks(CompareByAuthor);
            container.PrintBooks();

            Console.WriteLine("\n--- Сортировка по издательству ---");
            container.SortBooks(CompareByPublisher);
            container.PrintBooks();

            Console.ReadKey();
        }
    }
}