using Books;

namespace GraphQLDemo.GraphQL
{
    public class BookMutation
    {
        private readonly List<Book> _books;

        public BookMutation(List<Book> books)
        {
            _books = books;
        }

        public Book AddBook(string title, string author)
        {
            var book = new Book
            {
                Id = _books.Count + 1,
                Title = title,
                Author = author
            };
            _books.Add(book);
            return book;
        }
    }
}