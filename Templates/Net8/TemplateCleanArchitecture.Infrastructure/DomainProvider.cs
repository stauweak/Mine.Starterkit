using Mine.StarterKit;
using $ext_safeprojectname$.Domain;
using $ext_safeprojectname$.Application.ProviderInterfaces;
using $ext_safeprojectname$.Infrastructure.Repositories;

namespace $ext_safeprojectname$.Infrastructure
{
    public class DomainProvider : IDomainProvider
    {
        public IDataWriter<DomainEntity> DomainEntityDataWriter { get; }

        public IDataReader<DomainEntity> DomainEntityDataReader { get; }

        public DomainProvider(
            IDataWriter<DomainEntity> writer,
            IDataReader<DomainEntity> reader)
        {
            DomainEntityDataReader = reader ?? throw new ArgumentNullException(nameof(reader));
            DomainEntityDataWriter = writer ?? throw new ArgumentNullException(nameof(writer));
        }

        public async Task<Guid> CreateAsync(DomainEntity entity)
        {
            await DomainEntityDataWriter.CreateAsync(entity);

            return entity.Id;
        }

        public async Task<DomainEntity> GetByIdAsync(Guid id) 
            => await DomainEntityDataReader.GetByIdAsync(id) ?? throw new ArgumentOutOfRangeException(nameof(id));
    }
}
