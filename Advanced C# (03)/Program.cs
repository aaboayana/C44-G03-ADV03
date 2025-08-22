namespace Advanced_C___03_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Book> books = new List<Book>
            {
                new Book("2211", "OOP C#", new string[] {"Ahmed Ayana", " Shereen"}, new DateTime(2015, 5, 5), 44.4m),
                new Book("1122", "Advanced C#", new string[] {"Omar Ayana"}, new DateTime(2020, 10, 10), 55.5m)
            };

            Console.WriteLine("=== Book Titles ===");
            LibraryEngine.ProcessBooks(books, BookFunctions.GetTitle);

            Console.WriteLine("\n=== Book Authors ===");
            LibraryEngine.ProcessBooks(books, BookFunctions.GetAuthors);

            Console.WriteLine("\n=== Book Prices ===");
            LibraryEngine.ProcessBooks(books, BookFunctions.GetPrice);

        }
    }
}
