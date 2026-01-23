using Mine.StarterKit.EntityFramework;
using Microsoft.Extensions.Logging;

namespace Mine.StarterKit.UnitTests
{
    public class DumbProvider(IDataReader<DumbEntity> dumbEntityRepository, ILogger logger) : IDumbProvider
    {
        public IDataReader<DumbEntity> DumbEntityRepository { get; } = dumbEntityRepository ?? throw new ArgumentNullException(nameof(dumbEntityRepository));
        public ILogger Logger { get; } = logger ?? throw new ArgumentNullException(nameof(logger));
    }
}
