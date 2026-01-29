namespace GenericRepositoryExample.Application.Authors
{
    using GenericRepositoryExample.Application.Books;
    using GenericRepositoryExample.Common.Authors;

    internal static class AuthorsMapper
    {
        public static AuthorDto ToDto(this Author input)
        {
            return new AuthorDto
            {
                Id = input.Id,
                Name = input.Name,
                Books = input.Books.Select(BooksMapper.ToDto).ToList(),
            };
        }
    }
}
