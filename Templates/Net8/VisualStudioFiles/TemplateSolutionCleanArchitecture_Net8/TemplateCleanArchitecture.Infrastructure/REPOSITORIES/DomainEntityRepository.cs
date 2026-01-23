using Mine.StarterKit.EntityFramework;
using Microsoft.Extensions.Logging;
using $ext_safeprojectname$.Domain;
using $ext_safeprojectname$.Infrastructure.Context;

namespace $ext_safeprojectname$.Infrastructure.Repositories
{
    public class DomainEntityRepository : DataRepository<DomainEntity, DomainContext>
    {
        public DomainEntityRepository(DomainContext context, ILogger<DataRepository<DomainEntity, DomainContext>> logger) : base(context, logger)
        {
        }
    }
}
