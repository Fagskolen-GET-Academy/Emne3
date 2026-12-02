namespace LibraryApp;

public class LoanRegistry
{
    private readonly List<Book> _books = new List<Book>();
    public int Count => _books.Count;

    public void AddBook(Book book)
    {
        _books.Add(book);
    }
    
    public Book[] GetAllBooks()
    {
        return _books.ToArray();
    }

    public bool Lend(int number)
    {
        Book? book = GetBook(number);
        return book.Lend();
    }

    public bool Return(int number)
    {
        Book? book = GetBook(number);
        return book.Return();
    }

    private Book GetBook(int number)
    {
        int index = number - 1;
        return _books[index];
    }
    

}