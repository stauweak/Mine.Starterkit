using Microsoft.EntityFrameworkCore;

namespace Mine.StarterKit.UnitTests
{
    public class DumbDbContext : DbContext
    {
        public DumbDbContext(DbContextOptions<DumbDbContext> options) : base(options)
        {
        }
    }
}
