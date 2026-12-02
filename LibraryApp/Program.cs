namespace LibraryApp;

class Program
{
    static void Main(string[] args)
    {
        var registry = new LoanRegistry();
        
        registry.AddBook(new Book("Sult", "Knut Hamsun"));
        registry.AddBook(new Book("Et dukkehjem", "Henrik Ibsen"));

        Console.WriteLine(registry.Count);
        
    }
}