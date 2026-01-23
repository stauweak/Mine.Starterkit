using Mine.StarterKit;
using Microsoft.Extensions.Logging;
using $ext_safeprojectname$.Domain;
using $ext_safeprojectname$.Application.ProviderInterfaces;

namespace $ext_safeprojectname$.Application
{
    public class DomainService : IService
    {
        public ILogger<DomainService> Logger { get; }
        public IDomainProvider DomainProvider { get; }

        public DomainService(
            ILogger<DomainService> logger,
            IDomainProvider domainProvider)
        {
            Logger = logger ?? throw new ArgumentNullException(nameof(logger));
            DomainProvider = domainProvider ?? throw new ArgumentNullException(nameof(domainProvider));
        }

        public async Task<DomainEntity> GetDomainAsync(Guid id)
        {
            return await DomainProvider.GetByIdAsync(id);
        }

        public async Task<Guid> CreateDomainAsync(DomainEntity domain)
        {
            return await DomainProvider.CreateAsync(domain);
        }
    }
}
