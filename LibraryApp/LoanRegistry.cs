namespace LibraryApp
{
    public class LoanRegistry
    {
        private readonly List<Book> _books = new List<Book>();

        public int Count => _books.Count;

        public void AddBook(Book book)
        {
            _books.Add(book);
        }

        public Book[] GetBooks()
        {
            return _books.ToArray();
        }

        public bool Lend(int number)
        {
            Book? book = GetBook(number);
            if (book == null) return false;
            return book.Lend();
        }

        public bool Return(int number)
        {
            Book? book = GetBook(number);
            if (book == null) return false;
            return book.Return();
        }

        public bool RemoveBook(int number)
        {
            Book? book = GetBook(number);
            if (book == null || book.IsLoaned) return false;
            _books.Remove(book);
            return true;
        }

        private Book? GetBook(int number)
        {
            int index = number - 1;
            if (index < 0 || index >= _books.Count) return null;
            return _books[index];
        }
    }
}