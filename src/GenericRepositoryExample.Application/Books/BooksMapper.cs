namespace GenericRepositoryExample.Application.Books
{
    using GenericRepositoryExample.Common.Books;

    internal static class BooksMapper
    {
        public static BookDto ToDto(this Book input)
        {
            return new BookDto
            {
                Id = input.Id,
                Title = input.Title,
                PublishDate = input.PublishDate,
            };
        }
    }
}
