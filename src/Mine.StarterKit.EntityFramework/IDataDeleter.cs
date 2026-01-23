namespace Mine.StarterKit.EntityFramework
{
    public interface IDataDeleter<in TEntity> where TEntity : BaseEntity
    {
        /// <summary>
        /// Delete an entity of type <see cref="TEntity"/> that derived from <see cref="BaseEntity"/>
        /// </summary>
        /// <param name="entity"><see cref="TEntity"/> to delete must derived from <see cref="BaseEntity"/></param>
        /// <param name="cancellationToken">to observe while waiting for the task to complete.</param>
        /// <returns><see cref="Task"/></returns>
        Task DeleteAsync(TEntity entity, CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete an entity of type <see cref="TEntity"/> that derived from <see cref="BaseEntity"/>
        /// </summary>
        /// <param name="entityId"><see cref="Guid"/> of the <see cref="TEntity"/> to delete</param>
        /// <param name="cancellationToken">to observe while waiting for the task to complete.</param>
        /// <returns><see cref="Task"/></returns>
        Task DeleteAsync(Guid entityId, CancellationToken cancellationToken = default);
    }
}
