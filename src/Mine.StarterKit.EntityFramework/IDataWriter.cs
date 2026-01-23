namespace Mine.StarterKit.EntityFramework
{
    public interface IDataWriter<TEntity> where TEntity : BaseEntity 
    {
        /// <summary>
        /// Create an entity of type <see cref="TEntity"/> that derived from <see cref="BaseEntity"/>
        /// </summary>
        /// <param name="entity"><see cref="TEntity"/> to create must derived from <see cref="BaseEntity"/></param>
        /// <param name="cancellationToken">to observe while waiting for the task to complete.</param>
        /// <returns><see cref="Task"/></returns>
        Task<bool> CreateAsync(TEntity entity, CancellationToken cancellationToken = default);

        /// <summary>
        /// Create or update an entity of type <see cref="TEntity"/> that derived from <see cref="BaseEntity"/>
        /// </summary>
        /// <param name="entity"><see cref="TEntity"/> to create must derived from <see cref="BaseEntity"/></param>
        /// <param name="cancellationToken">to observe while waiting for the task to complete.</param>
        /// <returns><see cref="Task"/></returns>
        Task<bool> CreateOrUpdateAsync(TEntity entity, CancellationToken cancellationToken = default);

        /// <summary>
        /// Update an entity of type <see cref="TEntity"/> that derived from <see cref="BaseEntity"/>
        /// </summary>
        /// <param name="entity"><see cref="TEntity"/> to create must derived from <see cref="BaseEntity"/></param>
        /// <param name="cancellationToken">to observe while waiting for the task to complete.</param>
        /// <returns><see cref="Task"/></returns>
        Task<bool> UpdateAsync(TEntity entity, CancellationToken cancellationToken = default);
    }
}
