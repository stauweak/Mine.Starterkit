using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Mine.StarterKit.EntityFramework
{
    public class DataRepository<TEntity, TDbContext>(
        TDbContext context,
        ILogger<DataRepository<TEntity, TDbContext>> logger) : IDataReader<TEntity>, IDataWriter<TEntity>, IDataDeleter<TEntity> 
        where TEntity : BaseEntity
        where TDbContext : DbContext
    {
        public DbContext Context { get; } = context ?? throw new ArgumentNullException(nameof(context));
        public ILogger Logger { get; } = logger ?? throw new ArgumentNullException(nameof(logger));

        public async Task<bool> CreateAsync(TEntity entity, CancellationToken cancellationToken = default)
        {
            await Context.AddAsync(entity, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<bool> CreateOrUpdateAsync(TEntity entity, CancellationToken cancellationToken = default)
        {
            if(entity.Id == Guid.Empty)
            {
                return await CreateAsync(entity, cancellationToken);                
            }

            return await UpdateAsync(entity, cancellationToken);
        }

        public async Task DeleteAsync(TEntity entity, CancellationToken cancellationToken = default)
        {
            Context.Remove(entity);
            await context.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(Guid entityId, CancellationToken cancellationToken = default)
        {
            var entity = await Context.FindAsync<TEntity>(entityId);
            if (entity != null)
            {
                Context.Remove(entity);
                await context.SaveChangesAsync(cancellationToken);
            }            
        }

        public TEntity? GetById(Guid id)
        {
            return Context.Find<TEntity>(id);
        }

        public async Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await Context.FindAsync<TEntity>(id, cancellationToken);
        }

        public IQueryable<TEntity> GetEntities()
        {
            return Context.Set<TEntity>();
        }

        public async Task<bool> UpdateAsync(TEntity entity, CancellationToken cancellationToken = default)
        {
            Context.Update(entity);

            await Context.SaveChangesAsync(cancellationToken);

            return true;
        }

        protected async Task<bool> ActionWithTransactionWrapperAsync(Action action, CancellationToken cancellationToken = default)
        {
            using var transaction = await Context.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                action();

                await Context.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);

                return true;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, message: "{Method} failed for type: {entityType}", nameof(CreateAsync), typeof(TEntity));

                await transaction.RollbackAsync(CancellationToken.None);

                return false;
            }
        }
    }
}
