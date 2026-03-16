using Books;

namespace GraphQLDemo
{
    public class BookQuery
    {
        private readonly List<Book> _books;

        public BookQuery(List<Book> books)
        {
            _books = books;
        }

        public IEnumerable<Book> GetBooks() => _books;

        public Book? GetBookById(int id) => _books.FirstOrDefault(b => b.Id == id);
    }
}