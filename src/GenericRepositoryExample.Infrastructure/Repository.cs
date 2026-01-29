namespace GenericRepositoryExample.Infrastructure;

using GenericRepositoryExample.Application;
using GenericRepositoryExample.Infrastructure.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

internal class Repository<TEntity, TEntityId> : IRepository<TEntity, TEntityId> where TEntity : BaseEntity<TEntityId>
{
    private readonly ApplicationDbContext _context;
    private readonly DbSet<TEntity> _entities;

    public Repository(ApplicationDbContext context)
    {
        _context = context;
        _entities = context.Set<TEntity>();
    }

    protected string GetFullErrorTextAndRollbackEntityChanges(DbUpdateException exception)
    {
        //rollback entity changes
        if (_context is DbContext dbContext)
        {
            var entries = dbContext.ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified).ToList();

            entries.ForEach(entry => entry.State = EntityState.Unchanged);
        }

        _context.SaveChanges();
        return exception.ToString();
    }

    public Task InsertAsync(TEntity entity)
    {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity));

        try
        {
            _entities.Add(entity);
            return _context.SaveChangesAsync();
        }
        catch (DbUpdateException exception)
        {
            throw new Exception(GetFullErrorTextAndRollbackEntityChanges(exception), exception);
        }
    }

    public IQueryable<TEntity> GetAll()
    {
        return _entities;
    }

    public Task<TEntity?> GetByIdAsync(TEntityId id)
    {
        return _entities.Where(x => x.Id != null)
            .FirstOrDefaultAsync(x => x.Id!.Equals(id));
    }

    public async Task InsertRangeAsync(List<TEntity> entities)
    {
        if (entities.Count == 0)
            throw new ArgumentException(nameof(entities));

        try
        {
            await _entities.AddRangeAsync(entities);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException exception)
        {
            throw new Exception(GetFullErrorTextAndRollbackEntityChanges(exception), exception);
        }
    }

    public Task Delete(TEntity entity)
    {
        _entities.Remove(entity);
        return _context.SaveChangesAsync();
    }

    public Task DeleteRange(IEnumerable<TEntity> entities)
    {
        _entities.RemoveRange(entities);
        return _context.SaveChangesAsync(); 
    }

    public Task UpdateAsync(TEntity entity)
    {
        _entities.Update(entity);
        return _context.SaveChangesAsync();
    }

    public Task UpdateRangeAsync(IEnumerable<TEntity> entities)
    {
        _entities.UpdateRange(entities);
        return _context.SaveChangesAsync();
    }
}
