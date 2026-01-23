using Mine.StarterKit.EntityFramework;
using System.ComponentModel.DataAnnotations;

namespace $ext_safeprojectname$.Domain
{
    public class DomainEntity : BaseEntity
    {
        [StringLength(100)]
        public string? MyProperty { get; private set; }
    }
}
