namespace GenericRepositoryExample.Application.Books;

public sealed class Book : BaseEntity<long>
{
    public required string Title { get; init; }
    public required DateOnly PublishDate { get; init; }
}
