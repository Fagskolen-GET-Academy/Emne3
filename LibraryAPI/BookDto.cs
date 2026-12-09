using LibraryApp;

namespace LibraryAPI;

public class BookDto
{
    public int Number { get; }
    public string Title { get; }
    public string Author { get; }
    public bool IsLoaned { get; }
    
    
    public BookDto(int number, Book book)
    {
        Number = number;
        Title = book.Title;
        Author = book.Author;
        IsLoaned = book.IsLoaned;
    }
}