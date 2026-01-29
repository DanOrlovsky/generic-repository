namespace GenericRepositoryExample.Application.Authors
{
    using GenericRepositoryExample.Common.Authors;

    public sealed class AuthorsService
    {
        private readonly IRepository<Author, Guid> _authorsRepository;

        public AuthorsService(IRepository<Author, Guid> authorsRepository)
        {
            _authorsRepository = authorsRepository;
        }

        public async Task<AuthorDto> Create(string name)
        {
            var author = new Author
            {
                Name = name,
            };
            
            await _authorsRepository.InsertAsync(author);
            return author.ToDto();
        }
    }
}
