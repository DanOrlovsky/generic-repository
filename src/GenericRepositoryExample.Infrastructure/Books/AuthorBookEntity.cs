namespace GenericRepositoryExample.Infrastructure.Books
{
    internal class AuthorBookEntity
    {
        public long Id { get; set; }
        public Guid AuthorId { get; set; }
        public long BookId { get; set; }
    }
}
