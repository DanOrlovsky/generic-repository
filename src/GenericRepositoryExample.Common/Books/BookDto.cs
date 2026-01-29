namespace GenericRepositoryExample.Common.Books
{
    using System;

    public record BookDto
    {
        public long Id { get; init; }
        public required string Title { get; init; }
        public required DateOnly PublishDate { get; init; }
    }
}
