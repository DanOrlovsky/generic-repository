namespace GenericRepositoryExample.Application.Authors
{
    using GenericRepositoryExample.Application.Books;

    public sealed class Author : BaseEntity<Guid>
    {
        public required string Name { get; init; }

        private readonly List<Book> _books = new();
        public IReadOnlyCollection<Book> Books => _books.AsReadOnly();
    }
}
