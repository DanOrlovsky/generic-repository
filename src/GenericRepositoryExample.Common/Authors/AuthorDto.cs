namespace GenericRepositoryExample.Common.Authors
{
    using GenericRepositoryExample.Common.Books;
    using System.Collections.Generic;

    public sealed record AuthorDto
    {
        public Guid Id { get; init; }
        public required string Name { get; init; }
        public List<BookDto> Books { get; init; } = new();
    }
}
