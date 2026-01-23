
namespace Mine.StarterKit.EntityFramework
{
    public interface ICrudService<TEntity> where TEntity : BaseEntity
    {
        Task<Guid> Create(TEntity entity, CancellationToken cancellationToken = default);
        Task Delete(Guid id, CancellationToken cancellationToken = default);
        TEntity? Get(Guid id);
        Task Update(TEntity entity, CancellationToken cancellationToken = default);
    }
}