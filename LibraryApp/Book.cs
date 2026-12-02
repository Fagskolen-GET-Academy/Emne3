namespace LibraryApp;

public class Book
{
    public string Title { get; }
    public string Author { get; }
    public bool IsLoaned { get; private set; }

    public string AsText => $"{Title} - {Author} er {(IsLoaned ? "utlånt" : "tilgjengelig")}";

    public Book(string title, string author)
    {
        Title = title;
        Author = author;
        IsLoaned = false;
    }

    public bool Lend()
    {
        if (IsLoaned)
        {
            return false;
        }

        IsLoaned = true;
        return true;
    }

    public bool Return()
    {
        if (!IsLoaned)
        {
            return false;
        }

        IsLoaned = false;
        return true;
    }
}