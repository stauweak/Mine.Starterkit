namespace Mine.StarterKit.EntityFramework
{
    public abstract class CrudService<TEntity>(IDataWriter<TEntity> writer, IDataReader<TEntity> reader, IDataDeleter<TEntity> deleter) : ICrudService<TEntity> where TEntity : BaseEntity
    {
        public IDataWriter<TEntity> Writer { get; } = writer ?? throw new ArgumentNullException(nameof(writer));
        public IDataReader<TEntity> Reader { get; } = reader ?? throw new ArgumentNullException(nameof(reader));
        public IDataDeleter<TEntity> Deleter { get; } = deleter ?? throw new ArgumentNullException(nameof(deleter));

        public async Task<Guid> Create(TEntity entity, CancellationToken cancellationToken = default)
        {
            await Writer.CreateAsync(entity, cancellationToken);
            return entity.Id;
        }

        public async Task Update(TEntity entity, CancellationToken cancellationToken = default)
        {
            await Writer.UpdateAsync(entity, cancellationToken);
        }

        public async Task Delete(Guid id, CancellationToken cancellationToken = default)
        {
            await Deleter.DeleteAsync(id, cancellationToken);
        }

        public TEntity? Get(Guid id)
        {
            return Reader.GetById(id);
        }
    }
}
