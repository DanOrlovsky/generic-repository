namespace GenericRepositoryExample.Infrastructure.EntityFrameworkCore;

using GenericRepositoryExample.Application.Authors;
using GenericRepositoryExample.Application.Books;
using GenericRepositoryExample.Infrastructure.Books;
using Microsoft.EntityFrameworkCore;

internal sealed class ApplicationDbContext : DbContext
{
    public DbSet<Author> Authors { get; set; }
    public DbSet<AuthorBookEntity> AuthorBooks { get; set; }
    public DbSet<Book> Books { get; set; }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Author>(e =>
        {
            e.HasKey(e => e.Id);
            e.HasMany(a => a.Books).WithMany().UsingEntity<AuthorBookEntity>(
                ab => ab.HasOne<Book>().WithMany().HasForeignKey(ab => ab.BookId),
                ab => ab.HasOne<Author>().WithMany().HasForeignKey(ab => ab.AuthorId),
                ab =>
                {
                    ab.HasKey(e => e.Id);
                    ab.ToTable("AuthorBooks");
                });
        });
    }
}
