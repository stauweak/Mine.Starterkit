using Mine.StarterKit;
using $ext_safeprojectname$.Domain;

namespace $ext_safeprojectname$.Application.ProviderInterfaces
{
    public interface IDomainProvider : IProvider
    {
        Task<Guid> CreateAsync(DomainEntity entity);

        Task<DomainEntity> GetByIdAsync(Guid id);
    }
}
