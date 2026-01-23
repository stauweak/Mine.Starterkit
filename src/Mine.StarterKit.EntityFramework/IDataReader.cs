namespace Mine.StarterKit.EntityFramework
{
    public interface IDataReader<TEntity> where TEntity : BaseEntity
    {
        /// <summary>
        /// Return a <see cref="IQueryable{TEntity}"/>
        /// </summary>
        /// <returns><see cref="IQueryable{TEntity}"/></returns>
        IQueryable<TEntity> GetEntities();

        /// <summary>
        /// Get a <see cref="TEntity"/> by id
        /// </summary>
        /// <param name="id"><see cref="TEntity"/> <see cref="Guid"/> identifier</param>
        /// <returns><see cref="TEntity"/> find, if not <see cref="null"/></returns>
        TEntity? GetById(Guid id);

        /// <summary>
        /// Get a <see cref="TEntity"/> by id
        /// </summary>
        /// <param name="id"><see cref="TEntity"/> <see cref="Guid"/> identifier</param>
        /// <param name="cancellationToken">to observe while waiting for the task to complete.</param>
        /// <returns><see cref="TEntity"/> find, if not <see cref="null"/></returns>
        Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
