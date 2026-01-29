namespace GenericRepositoryExample.Application
{
    public interface IRepository<TEntity, TEntityId> where TEntity : BaseEntity<TEntityId>
    {
        /// <summary>
        /// Async method
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<TEntity?> GetByIdAsync(TEntityId id);

        /// <summary>
        /// Gets a collection of entities
        /// </summary>
        /// <returns></returns>
        IQueryable<TEntity> GetAll();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        Task InsertAsync(TEntity entity);

        /// <summary>
        /// Inserts a collection Async
        /// </summary>
        /// <param name="entities"></param>
        /// <returns></returns>
        Task InsertRangeAsync(List<TEntity> entities);

        /// <summary>
        /// Updates an entity Async
        /// </summary>
        /// <param name="entity"></param>
        Task UpdateAsync(TEntity entity);

        /// <summary>
        /// Updates a range of entities Async.
        /// </summary>
        /// <param name="entities"></param>
        /// <returns></returns>
        Task UpdateRangeAsync(IEnumerable<TEntity> entities);

        /// <summary>
        /// Deletes an entity
        /// </summary>
        /// <param name="entity"></param>
        Task Delete(TEntity entity);


        /// <summary>
        /// Deletes a range of entities
        /// </summary>
        /// <param name="entities"></param>
        Task DeleteRange(IEnumerable<TEntity> entities);
    }
}
